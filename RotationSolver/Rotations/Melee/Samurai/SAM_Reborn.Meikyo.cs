namespace RotationSolver.Rotations.Melee.Samurai;

public sealed partial class SAM_Reborn
{
	private bool TryMeikyoOpener(out IAction? act)
	{
		act = null;
		if (!HasMeikyoShisui || SenCount >= 2)
		{
			return false;
		}

		// Re-evaluate each GCD. The self-centred AoEs reach beyond melee range.
		bool wantMoon = !HasGetsu;
		bool wantFlower = !HasKa;
		bool moonFirst = !HasFugetsu || HasFuka;
		if ((moonFirst && wantMoon && TryMeikyoAoe(MangetsuPvE, out act))
			|| (wantFlower && TryMeikyoAoe(OkaPvE, out act))
			|| (!moonFirst && wantMoon && TryMeikyoAoe(MangetsuPvE, out act)))
		{
			return true;
		}

		// Once both buffs are active, preserve the normal single-target priorities.
		if (HasFugetsuAndFuka)
		{
			return false;
		}

		return (wantFlower && !HasFuka && KashaPvE.CanUse(out act, skipComboCheck: true))
			|| (wantMoon && GekkoPvE.CanUse(out act, skipComboCheck: true))
			|| (wantFlower && HasFuka && KashaPvE.CanUse(out act, skipComboCheck: true));
	}

	private static bool TryMeikyoAoe(IBaseAction skill, out IAction? act)
		=> skill.CanUse(out act, skipStatusProvideCheck: true, skipComboCheck: true)
			&& skill.Target.AffectedTargets.Length >= 3;
}
