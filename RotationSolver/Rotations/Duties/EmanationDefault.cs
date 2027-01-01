namespace RotationSolver.Rotations.Duties;

[Rotation("Beauty's Wicked Wiles", CombatType.PvE)]

internal class EmanationDefault : EmanationRotation
{
	public override void DisplayDutyStatus()
	{
		ImGui.Spacing();
		ImGui.Text($"魂力已装备：{VrilPvE.Info.IsOnSlot}");
		ImGui.Text($"魂力充能：{VrilPvE.Cooldown.CurrentCharges}");
		ImGui.Spacing();
		ImGui.Text($"魂力（9345）已装备：{VrilPvE_9345.Info.IsOnSlot}");
		ImGui.Text($"魂力（9345）充能：{VrilPvE_9345.Cooldown.CurrentCharges}");
		ImGui.Spacing();
	}

	#region Configs
	[RotationConfig(CombatType.PvE, Name = "自动使用元气")]
	public bool AllowVril2 { get; set; } = true;
	#endregion

	public override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		if (AllowVril2)
		{
			if (VrilPvE.Cooldown.CurrentCharges > 0)
			{
				if (VrilPvE.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}

			if (VrilPvE_9345.Cooldown.CurrentCharges > 0)
			{
				if (VrilPvE_9345.CanUse(out act, usedUp: true))
				{
					return true;
				}
			}
		}

		return base.EmergencyAbility(nextGCD, out act);
	}
}