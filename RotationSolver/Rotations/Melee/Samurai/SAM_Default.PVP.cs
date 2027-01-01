namespace RotationSolver.Rotations.Melee.Samurai;

[Rotation("Default PVP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Melee/Samurai/SAM_Default.PVP.cs")]

public sealed class SAM_DefaultPvP : SamuraiRotation
{
	#region Configurations
	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "使用浴血的自身生命值阈值")]
	public float BloodBathPvPPercent { get; set; } = 0.75f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "使用 Smite 的敌人生命值阈值")]
	public float SmitePvPPercent { get; set; } = 0.25f;

	[RotationConfig(CombatType.PvP, Name = "允许对任意目标使用刀背击，而不只针对已有崩破状态的目标")]
	public bool MineuchiAny { get; set; } = false;

	[RotationConfig(CombatType.PvP, Name = "不论距离，允许对任意目标使用必杀剑·早天（请自担风险）")]
	public bool SotenYeet { get; set; } = false;
	#endregion

	#region oGCDs
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? action)
	{
		if (MeikyoShisuiPvP.CanUse(out action))
		{
			if (StatusHelper.PlayerHasStatus(false, StatusHelper.PurifyPvPStatuses))
			{
				return true;
			}
		}

		if (BloodbathPvP.CanUse(out action))
		{
			if (Player?.GetHealthRatio() < BloodBathPvPPercent)
			{
				return true;
			}
		}

		if (SwiftPvP.CanUse(out action))
		{
			return true;
		}

		if (SmitePvP.CanUse(out action, usedUp: true) && SmitePvP.Target.Target.GetHealthRatio() <= SmitePvPPercent)
		{
			return true;
		}

		if (HissatsuSotenPvP.CanUse(out action, usedUp: true))
		{
			if (!HasHostilesInRange && SotenYeet)
			{
				return true;
			}
		}

		return base.EmergencyAbility(nextGCD, out action);
	}

	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		if (HissatsuChitenPvP.CanUse(out action))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out action);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? action)
	{
		if (HissatsuSotenPvP.CanUse(out action, usedUp: true))
		{
			if (nextGCD.IsTheSameTo(false, ActionID.YukikazePvP, ActionID.GekkoPvP, ActionID.KashaPvP))
			{
				return true;
			}
		}

		if (ZanshinPvP.CanUse(out action, usedUp: true))
		{
			return true;
		}

		if (MineuchiPvP.CanUse(out action, skipTargetStatusNeedCheck: MineuchiAny))
		{
			return true;
		}

		if (HissatsuChitenPvP.CanUse(out action))
		{
			if (HasHostilesInRange)
			{
				return true;
			}
		}

		if (MeikyoShisuiPvP.CanUse(out action))
		{
			if (HasHostilesInRange)
			{
				return true;
			}
		}

		return base.AttackAbility(nextGCD, out action);
	}

	[RotationDesc(ActionID.HissatsuSotenPvP)]
	protected override bool MoveForwardAbility(IAction nextGCD, out IAction? action)
	{
		if (HissatsuSotenPvP.CanUse(out action))
		{
			return true;
		}

		return base.MoveForwardAbility(nextGCD, out action);
	}
	#endregion

	#region GCDs
	protected override bool GeneralGCD(out IAction? action)
	{
		if (TendoKaeshiSetsugekkaPvP.CanUse(out action))
		{
			return true;
		}

		if (TendoSetsugekkaPvP.CanUse(out action))
		{
			return true;
		}

		if (KaeshiNamikiriPvP.CanUse(out action))
		{
			return true;
		}

		if (OgiNamikiriPvP.CanUse(out action))
		{
			return true;
		}

		if (HyosetsuPvP.CanUse(out action))
		{
			return true;
		}

		if (MangetsuPvP.CanUse(out action))
		{
			return true;
		}

		if (OkaPvP.CanUse(out action))
		{
			return true;
		}

		if (KashaPvP.CanUse(out action))
		{
			return true;
		}

		if (GekkoPvP.CanUse(out action))
		{
			return true;
		}

		if (YukikazePvP.CanUse(out action))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}