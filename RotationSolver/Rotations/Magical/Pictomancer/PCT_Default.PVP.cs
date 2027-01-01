namespace RotationSolver.Rotations.Magical.Pictomancer;

[Rotation("Default PvP", CombatType.PvP, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Magical/Pictomancer/PCT_Default.PVP.cs")]

public class PCT_DefaultPvP : PictomancerRotation
{
	#region Configurations
	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "使用坦培拉涂层的生命值阈值")]
	public float TempuraThreshold { get; set; } = 0.8f;

	[RotationConfig(CombatType.PvP, Name = "自由使用爆发伤害能力技")]
	public bool FreeBurst { get; set; } = true;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvP, Name = "关闭上一选项时，允许使用爆发能力技的敌人生命值阈值")]
	public float BurstThreshold { get; set; } = 0.55f;
	#endregion

	#region oGCDs
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? action)
	{
		if (TemperaCoatPvP.CanUse(out action) && Player?.GetHealthRatio() <= TempuraThreshold)
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out action);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? action)
	{
		if (RustPvP.CanUse(out action))
		{
			return true;
		}

		if (PhantomDartPvP.CanUse(out action))
		{
			return true;
		}

		if (FreeBurst || CurrentTarget?.GetHealthRatio() <= BurstThreshold)
		{
			// Use all Muses in sequence for maximum burst
			if (PomMusePvP.CanUse(out action, usedUp: true))
			{
				return true;
			}

			if (WingedMusePvP.CanUse(out action, usedUp: true))
			{
				return true;
			}

			if (ClawedMusePvP.CanUse(out action, usedUp: true))
			{
				return true;
			}

			if (FangedMusePvP.CanUse(out action, usedUp: true))
			{
				return true;
			}
		}

		switch (IsMoving)
		{
			case true:
				if (ReleaseSubtractivePalettePvP.CanUse(out action))
				{
					return true;
				}

				break;
			case false:
				if (SubtractivePalettePvP.CanUse(out action))
				{
					return true;
				}

				break;
		}

		return base.AttackAbility(nextGCD, out action);
	}

	#endregion

	#region GCDs
	protected override bool GeneralGCD(out IAction? action)
	{
		if (CometPvP.CanUse(out action))
		{
			return true;
		}

		if (StarPrismPvP.CanUse(out action))
		{
			return true;
		}

		if (MogOfTheAgesPvP.CanUse(out action))
		{
			return true;
		}

		if (RetributionOfTheMadeenPvP.CanUse(out action))
		{
			return true;
		}

		if (CometInBlackPvP.CanUse(out action, usedUp: true))
		{
			return true;
		}

		if (PomMotifPvP.CanUse(out action))
		{
			return true;
		}

		if (WingMotifPvP.CanUse(out action))
		{
			return true;
		}

		if (ClawMotifPvP.CanUse(out action))
		{
			return true;
		}

		if (MawMotifPvP.CanUse(out action))
		{
			return true;
		}

		if (FireInRedPvP.CanUse(out action))
		{
			return true;
		}

		return base.GeneralGCD(out action);
	}
	#endregion
}