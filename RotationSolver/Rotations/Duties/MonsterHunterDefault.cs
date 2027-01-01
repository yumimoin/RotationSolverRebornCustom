namespace RotationSolver.Rotations.Duties;

[Rotation("Monster Hunter", CombatType.PvE)]

internal class MonsterHunterDefault : MonsterHunterRotation
{
	[RotationConfig(CombatType.PvE, Name = "使用火龙战回复药 G")]
	public static bool RathalosMegaPotionBool { get; set; } = false;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "使用火龙战回复药 G 的自身生命值阈值", Parent = nameof(RathalosMegaPotionBool))]
	public float RathalosMegaPotion { get; set; } = 0.66f;

	[RotationConfig(CombatType.PvE, Name = "使用锁刃龙战回复药 G")]
	public static bool ArkveldMegaPotionBool { get; set; } = false;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "使用锁刃龙战回复药 G 的自身生命值阈值", Parent = nameof(ArkveldMegaPotionBool))]
	public float ArkveldMegaPotion { get; set; } = 0.66f;

	public override bool GeneralAbility(IAction nextGCD, out IAction? act)
	{
		if (HasLockoutStatus)
		{
			return base.GeneralAbility(nextGCD, out act);
		}

		if (RathalosMegaPotionBool)
		{
			if (Player?.GetHealthRatio() <= RathalosMegaPotion)
			{
				if (MegaPotionPvE.Cooldown.CurrentCharges > 0 && MegaPotionPvE.Info.IsOnSlot)
				{
					if (MegaPotionPvE.CanUse(out act))
					{
						return true;
					}
				}
			}
		}

		if (ArkveldMegaPotionBool)
		{
			if (Player?.GetHealthRatio() <= ArkveldMegaPotion)
			{
				if (MegaPotionPvE_44247.Cooldown.CurrentCharges > 0 && MegaPotionPvE_44247.Info.IsOnSlot)
				{
					if (MegaPotionPvE_44247.CanUse(out act))
					{
						return true;
					}
				}
			}
		}

		return base.GeneralAbility(nextGCD, out act);
	}
}