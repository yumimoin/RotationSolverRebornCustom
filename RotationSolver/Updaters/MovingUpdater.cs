using Dalamud.Game.ClientState.Conditions;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game;
using RotationSolver.Commands;

namespace RotationSolver.Updaters;

internal static class MovingUpdater
{
	// Queue acceptance can precede execution by an entire slide window.
	// Only stop movement near execution, then bridge the player cast snapshot.
	private const float QueueLeadSeconds = 0.08f;
	private const int CastStartTimeoutMs = 250;
	private static long _startingUntil;

	internal static void ReleaseMovement()
	{
		_startingUntil = 0;
		Service.CanMove = true;
	}

	private static bool NeedsLock(float total, float elapsed)
		=> elapsed < total - Service.Config.SlidecastWindowMs / 1000f;

	private static bool IsMounting => Svc.Condition[ConditionFlag.Mounting] || Svc.Condition[ConditionFlag.Mounting71];

	private static bool AllowsMovement(ActionType type, uint id)
		=> type == ActionType.Mount
			|| ((type is ActionType.Action or ActionType.None) && ActionBasicInfo.ActionsNoNeedCasting.Contains(id));

	private static unsafe bool IsHardCast(uint id)
		=> id != 0 && !AllowsMovement(ActionType.Action, id)
			&& ActionManager.GetAdjustedCastTime(ActionType.Action, id) > Service.Config.SlidecastWindowMs
			&& !StatusHelper.PlayerHasStatus(true, StatusHelper.SwiftcastStatus);

	// Called when the client actually executes an action, including a queued cast.
	internal static unsafe void OnActionExecuted(ActionType type, uint id, ActionManager* manager)
	{
		if (!Service.Config.CombatSlidecast || !Svc.Condition[ConditionFlag.InCombat]
			|| !DataCenter.IsActivatedIPC() || RotationSolverPlugin.Stopped
			|| Player.Object is not { IsDead: false } || Svc.Condition[ConditionFlag.OccupiedInEvent])
		{
			return;
		}

		if (IsMounting || AllowsMovement(type, id))
		{
			ReleaseMovement();
			return;
		}

		if (type != ActionType.Action || id == 0)
		{
			return;
		}

		// An instant action can advance the sequence while the previous cast timer is still visible.
		// Only the actual casting action may arm the short startup lock.
		if (!IsHardCast(id))
		{
			if (_startingUntil != 0 && Player.Object?.IsCasting != true)
			{
				ReleaseMovement();
			}
			return;
		}

		if (manager == null || manager->CastActionType != type
			|| (manager->CastActionId != id && manager->CastSpellId != id))
		{
			return;
		}

		var total = manager->CastTimeTotal;
		var elapsed = manager->CastTimeElapsed;
		if (!NeedsLock(total, elapsed))
		{
			return;
		}

		var remaining = (total - elapsed) * 1000 - Service.Config.SlidecastWindowMs;
		_startingUntil = Environment.TickCount64 + Math.Min(CastStartTimeoutMs, (int)Math.Ceiling(remaining));
		Service.CanMove = false;
	}

	internal static unsafe void UpdateCanMove(bool doNextAction)
	{
		var player = Player.Object;
		if (player == null || player.IsDead || Svc.Condition[ConditionFlag.OccupiedInEvent] || IsMounting
			|| (player.IsCasting && AllowsMovement((ActionType)player.CastActionType, player.CastActionId)))
		{
			ReleaseMovement();
			return;
		}

		var slidecast = Service.Config.CombatSlidecast && Svc.Condition[ConditionFlag.InCombat];
		if (!slidecast)
		{
			_startingUntil = 0;
		}
		else if (player.IsCasting && player.CastActionId != 0 && player.TotalCastTime > 0)
		{
			_startingUntil = 0;
			Service.CanMove = !NeedsLock(player.TotalCastTime, player.CurrentCastTime)
				|| ((ActionType)player.CastActionType == ActionType.Action
					&& ActionManager.GetAdjustedCastTime(ActionType.Action, player.CastActionId) == 0);
			return;
		}
		else
		{
			var am = ActionManager.Instance();
			uint next = 0;
			if (am != null && am->ActionQueued)
			{
				// A queued mount must not fall through to the rotation's predicted spell.
				if (AllowsMovement(am->QueuedActionType, am->QueuedActionId))
				{
					ReleaseMovement();
					return;
				}
				next = am->QueuedActionType == ActionType.Action ? am->QueuedActionId : 0;
			}
			else if (doNextAction && ActionUpdater.NextAction is IBaseAction skill)
			{
				next = skill.AdjustedID;
			}
			if (Environment.TickCount64 < _startingUntil
				|| (next != 0 && DataCenter.DefaultGCDRemain <= QueueLeadSeconds && IsHardCast(next)))
			{
				Service.CanMove = false;
				return;
			}
		}

		if (!Service.Config.PoslockCasting)
		{
			Service.CanMove = true;
			return;
		}

		if (!slidecast && Svc.Condition[ConditionFlag.Casting])
		{
			Service.CanMove = AllowsMovement((ActionType)player.CastActionType, player.CastActionId);
			return;
		}

		var cfgFlame = Service.Config?.PosFlameThrower == true;
		var cfgPassage = Service.Config?.PosPassageOfArms == true;
		var cfgImpro = Service.Config?.PosImprovisation == true;

		ActionID action;
		bool checkCastTime;
		if (DateTime.Now - RSCommands._lastUsedTime < TimeSpan.FromMilliseconds(100f))
		{
			action = (ActionID)RSCommands._lastActionID;
			checkCastTime = RSCommands._lastActionIsBaseAction;
		}
		else if (doNextAction)
		{
			action = (ActionID)(ActionUpdater.NextAction?.AdjustedID ?? 0);
			checkCastTime = ActionUpdater.NextAction is IBaseAction;
		}
		else
		{
			action = 0;
			checkCastTime = false;
		}

		var specialActions = (!slidecast && action != 0 && checkCastTime && !AllowsMovement(ActionType.Action, (uint)action) && ActionManager.GetAdjustedCastTime(ActionType.Action, (uint)action) > 0)
							  || (cfgFlame && Service.GetAdjustedActionId(ActionID.FlameThrowerPvE) == action)
							  || (cfgPassage && Service.GetAdjustedActionId(ActionID.PassageOfArmsPvE) == action)
							  || (cfgImpro && Service.GetAdjustedActionId(ActionID.ImprovisationPvE) == action);

		var specialStatus = (cfgFlame && StatusHelper.PlayerHasStatus(true, StatusID.Flamethrower))
							 || (cfgPassage && StatusHelper.PlayerHasStatus(true, StatusID.PassageOfArms))
							 || (cfgImpro && StatusHelper.PlayerHasStatus(true, StatusID.Improvisation));

		Service.CanMove = !specialStatus && !specialActions;
	}
}