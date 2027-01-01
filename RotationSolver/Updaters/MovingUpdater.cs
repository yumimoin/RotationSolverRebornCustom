using Dalamud.Game.ClientState.Conditions;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game;
using RotationSolver.Commands;

namespace RotationSolver.Updaters;

internal static class MovingUpdater
{
	internal static unsafe void UpdateCanMove(bool doNextAction)
	{
		var player = Player.Object;
		if (player == null || Svc.Condition[ConditionFlag.OccupiedInEvent])
		{
			Service.CanMove = true;
			return;
		}

		var slidecast = Service.Config.CombatSlidecast && Svc.Condition[ConditionFlag.InCombat];
		if (slidecast && player.IsCasting)
		{
			Service.CanMove = player.CastActionId == 0 || player.IsDead
				|| ActionBasicInfo.ActionsNoNeedCasting.Contains(player.CastActionId)
				|| player.CurrentCastTime >= player.TotalCastTime - Service.Config.SlidecastWindowMs / 1000f;
			return;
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