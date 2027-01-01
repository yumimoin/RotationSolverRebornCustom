namespace RotationSolver.Rotations.Duties;

[Rotation("Hardboiled Reborn", CombatType.PvE)]

internal class HardboiledDefault : HardboiledRotation
{
	public override void DisplayDutyStatus()
	{
		ImGui.Spacing();
		ImGui.Text($"射击已装备：{ShootHardPvE.Info.IsOnSlot}");
		ImGui.Text($"射击充能：{ShootHardPvE.Cooldown.CurrentCharges}");
		ImGui.Spacing();
		ImGui.Text($"强力射击已装备：{ShootHarderPvE.Info.IsOnSlot}");
		ImGui.Text($"强力射击充能：{ShootHarderPvE.Cooldown.CurrentCharges}");
		ImGui.Spacing();
		ImGui.Text($"冒烟枪已装备：{SmokingGunPvE.Info.IsOnSlot}");
		ImGui.Text($"冒烟枪充能：{SmokingGunPvE.Cooldown.CurrentCharges}");
		ImGui.Spacing();
		ImGui.Text($"碎浆分裂已装备：{PulpFissionPvE.Info.IsOnSlot}");
		ImGui.Text($"碎浆分裂充能：{PulpFissionPvE.Cooldown.CurrentCharges}");
		ImGui.Spacing();
		ImGui.Text($"蜕皮大蛇已装备：{MoltingPythonPvE.Info.IsOnSlot}");
		ImGui.Text($"蜕皮大蛇充能：{MoltingPythonPvE.Cooldown.CurrentCharges}");
		ImGui.Spacing();
		ImGui.Text($"夜神马已装备：{NightStallionPvE.Info.IsOnSlot}");
		ImGui.Text($"夜神马充能：{NightStallionPvE.Cooldown.CurrentCharges}");
		ImGui.Spacing();
		ImGui.Text($"厚皮已装备：{ThickSkinPvE.Info.IsOnSlot}");
		ImGui.Text($"厚皮充能：{ThickSkinPvE.Cooldown.CurrentCharges}");
		ImGui.Spacing();
		ImGui.Text($"短暂告别已装备：{TheShortGoodbyePvE.Info.IsOnSlot}");
		ImGui.Text($"短暂告别充能：{TheShortGoodbyePvE.Cooldown.CurrentCharges}");
		ImGui.Spacing();
	}

	public override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		if (DataCenter.IsLichCastingSpecialIndicator() || StatusHelper.PlayerHasStatus(false, StatusID.Bind_3776))
		{
			if (MoltingPythonPvE.CanUse(out act, usedUp: true, skipComboCheck: true))
			{
				return true;
			}
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	public override bool GeneralAbility(IAction nextGCD, out IAction? act)
	{
		if (NightStallionPvE.CanUse(out act))
		{
			return true;
		}

		return base.GeneralAbility(nextGCD, out act);
	}

	public override bool DefenseAreaGCD(out IAction? act)
	{
		if (ThickSkinPvE.CanUse(out act))
		{
			return true;
		}

		return base.DefenseAreaGCD(out act);
	}

	public override bool HealSingleGCD(out IAction? act)
	{
		if (ThickSkinPvE.CanUse(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		return base.HealSingleGCD(out act);
	}

	public override bool GeneralGCD(out IAction? act)
	{
		if (TheShortGoodbyePvE.CanUse(out act))
		{
			return true;
		}

		if (PulpFissionPvE.CanUse(out act, skipComboCheck: true))
		{
			return true;
		}

		if (SmokingGunPvE.Info.IsOnSlot)
		{
			if (SmokingGunPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (ShootHarderPvE.Info.IsOnSlot)
		{
			if (ShootHarderPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (ShootHardPvE.Info.IsOnSlot)
		{
			if (ShootHardPvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.GeneralGCD(out act);
	}
}