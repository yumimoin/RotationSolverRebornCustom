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

	private static unsafe bool IsHardCast(uint id)
		=> id != 0 && !ActionBasicInfo.ActionsNoNeedCasting.Contains(id)
			&& ActionManager.GetAdjustedCastTime(ActionType.Action, id) > Service.Config.SlidecastWindowMs
			&& !StatusHelper.PlayerHasStatus(true, StatusHelper.SwiftcastStatus);

	// Called when the client actually executes an action, including a queued cast.
	internal static void OnCastStarted(uint id, float total, float elapsed)
	{
		if (!Service.Config.CombatSlidecast || !Svc.Condition[ConditionFlag.InCombat]
			|| !DataCenter.IsActivatedIPC() || RotationSolverPlugin.Stopped
			|| Player.Object is not { IsDead: false } || Svc.Condition[ConditionFlag.OccupiedInEvent]
			|| id == 0 || ActionBasicInfo.ActionsNoNeedCasting.Contains(id) || !NeedsLock(total, elapsed))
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
		if (player == null || player.IsDead || Svc.Condition[ConditionFlag.OccupiedInEvent])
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
			Service.CanMove = ActionBasicInfo.ActionsNoNeedCasting.Contains(player.CastActionId)
				|| !NeedsLock(player.TotalCastTime, player.CurrentCastTime);
			return;
		}
		else
		{
			var am = ActionManager.Instance();
			var queued = am != null && am->ActionQueued && am->QueuedActionType == ActionType.Action;
			var next = queued ? am->QueuedActionId
				: doNextAction && ActionUpdater.NextAction is IBaseAction skill ? skill.AdjustedID : 0u;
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
			Service.CanMove = ActionBasicInfo.ActionsNoNeedCasting.Contains(player.CastActionId);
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

		var specialActions = (!slidecast && action != 0 && checkCastTime && Array.IndexOf(ActionBasicInfo.ActionsNoNeedCasting, (uint)action) < 0 && ActionManager.GetAdjustedCastTime(ActionType.Action, (uint)action) > 0)
							  || (cfgFlame && Service.GetAdjustedActionId(ActionID.FlameThrowerPvE) == action)
							  || (cfgPassage && Service.GetAdjustedActionId(ActionID.PassageOfArmsPvE) == action)
							  || (cfgImpro && Service.GetAdjustedActionId(ActionID.ImprovisationPvE) == action);

		var specialStatus = (cfgFlame && StatusHelper.PlayerHasStatus(true, StatusID.Flamethrower))
							 || (cfgPassage && StatusHelper.PlayerHasStatus(true, StatusID.PassageOfArms))
							 || (cfgImpro && StatusHelper.PlayerHasStatus(true, StatusID.Improvisation));

		Service.CanMove = !specialStatus && !specialActions;
	}
}