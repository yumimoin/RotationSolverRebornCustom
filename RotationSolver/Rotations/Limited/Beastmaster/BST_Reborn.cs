namespace RotationSolver.Rotations.Limited.Beastmaster;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58")]
[SourceCode(Path = "main/Rotations/Limited/Beastmaster/BST_Reborn.cs")]
public sealed class BST_Reborn : BeastmasterRotation
{
	[RotationConfig(CombatType.PvE, Name = "第一号角")]
	private HornOrder FirstHorn { get; set; } = HornOrder.FirstBattlehorn;

	[RotationConfig(CombatType.PvE, Name = "第二号角")]
	private HornOrder SecondHorn { get; set; } = HornOrder.SecondBattlehorn;

	[RotationConfig(CombatType.PvE, Name = "第三号角")]
	private HornOrder ThirdHorn { get; set; } = HornOrder.ThirdBattlehorn;

	[RotationConfig(CombatType.PvE, Name = "第一号角的 One with Nature 使用对象")]
	private OneWithNatureOrder HornNatureFirst { get; set; } = OneWithNatureOrder.Tempered;

	[RotationConfig(CombatType.PvE, Name = "第二号角的 One with Nature 使用对象")]
	private OneWithNatureOrder HornNatureSecond { get; set; } = OneWithNatureOrder.Tempered;

	[RotationConfig(CombatType.PvE, Name = "第三号角的 One with Nature 使用对象")]
	private OneWithNatureOrder HornNatureThird { get; set; } = OneWithNatureOrder.Borrow;

	[RotationConfig(CombatType.PvE, Name = "根据你与使魔的生命值使用 Snarl 和 Challenge（仅限试炼场）",
		Tooltip = "关闭：不使用 Snarl。\n开启：按下方设置，用 Snarl 将伤害转给使魔，再用 Challenge 收回。如果必须牺牲一方，将优先牺牲使魔。")]
	private bool FamiliarTankSwap { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "仅在最后一个号角时使用 Snarl 和 Challenge", Parent = nameof(FamiliarTankSwap))]
	private bool LasthornOnly { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "承伤对象判断方式", Parent = nameof(FamiliarTankSwap))]
	private TankSwapMode TankSwap { get; set; } = TankSwapMode.Thresholds;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "使魔生命值达到或高于此值时使用 Snarl", Parent = nameof(TankSwap), ParentValue = ThresholdsDescription)]
	private float SnarlFamiliarHp { get; set; } = 0.7f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "使魔生命值低于或等于此值时使用 Challenge", Parent = nameof(TankSwap), ParentValue = ThresholdsDescription)]
	private float ChallengeFamiliarHp { get; set; } = 0.3f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "你的生命值比使魔高出此值时使用 Challenge", Parent = nameof(TankSwap), ParentValue = DynamicDescription,
		Tooltip = "使魔生命值不低于你时由使魔承伤；你的生命值高出使魔此值后，用 Challenge 收回伤害。数值越大，切换越少。")]
	private float DynamicSwapMargin { get; set; } = 0.2f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "自身生命值下限：低于或等于此值时由使魔承担全部伤害，即使使魔会死亡", Parent = nameof(FamiliarTankSwap))]
	private float PlayerHpFloor { get; set; } = 0.3f;

	private const string ThresholdsDescription = "Familiar HP thresholds";
	private const string DynamicDescription = "Dynamic (compare your HP and the familiar's HP)";

	public enum TankSwapMode : byte
	{
		[Description(ThresholdsDescription)]
		Thresholds,

		[Description(DynamicDescription)]
		Dynamic,
	}

	#region Countdown logic
	// Defines logic for actions to take during the countdown before combat starts.
	protected override IAction? CountDownAction(float remainTime)
	{

		return base.CountDownAction(remainTime);
	}
	#endregion

	#region Emergency Logic
	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		if (InCombat && FamiliarTankSwap)
		{
			if (!LasthornOnly || (LasthornOnly && OnLastHorn))
			{
				if (FamiliarTankSwapAbility(out act))
				{
					return true;
				}
			}
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	private bool FamiliarTankSwapAbility(out IAction? act)
	{
		act = null;

		var familiar = Familiar;
		if (!FamiliarHasHp(familiar) || Player == null)
		{
			return false;
		}

		var playerHp = Player.GetHealthRatio();
		var familiarHp = familiar!.GetHealthRatio();

		// at or below the floor the player never takes damage back, so the familiar dies first.
		var playerCritical = playerHp <= PlayerHpFloor;

		bool shouldSnarl;
		bool shouldChallenge;
		if (TankSwap == TankSwapMode.Dynamic)
		{
			shouldSnarl = playerCritical || familiarHp >= playerHp;
			shouldChallenge = !playerCritical && playerHp > familiarHp + DynamicSwapMargin;
		}
		else
		{
			shouldSnarl = playerCritical || (familiarHp >= SnarlFamiliarHp && familiarHp > ChallengeFamiliarHp);
			shouldChallenge = !playerCritical && familiarHp <= ChallengeFamiliarHp;
		}

		if (shouldSnarl)
		{
			if (SnarlPvE.CanUse(out act, skipTargetStatusNeedCheck: true))
			{
				return true;
			}
		}

		if (shouldChallenge && IsFamiliarTanking(familiar))
		{
			if (ChallengePvE.CanUse(out act))
			{
				return true;
			}
		}

		return false;
	}
	#endregion

	#region oGCD Logic
	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		var resultingTP = TPCount + RallyTPRestore;

		var shouldRally =
			(MasteredInstinct == 3 && InstinctualMasteryTrait.EnoughLevel && (HasMoonstalker || HasSunstrider)) ||
			(resultingTP >= 100 && resultingTP <= 250 && !InstinctualMasteryTrait.EnoughLevel);

		if (shouldRally)
		{
			if (RallyPvE.CanUse(out act))
			{
				return true;
			}
		}

		var resultingPetTP = PetTPCount + RallyingCheerTPRestore;

		var shouldRallyCheer = resultingPetTP >= 100 && resultingPetTP <= 250;

		if (shouldRallyCheer)
		{
			if (RallyingCheerPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (BrutalRagePvE.CanUse(out act, usedUp: true))
		{
			return true;
		}
		if (HawkishTalonsPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}
		if (RisenFallPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}
		if (CalamityPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		if (NaturalInstinct == 3 || MasteredInstinct < 3)
		{
			if (TPCount >= 100 && !IsLastAction(true, PartingBlowPvE))
			{
				if (TrickPvE.CanUse(out act, skipStatusNeed: true))
				{
					return true;
				}
			}

			if (AvalancheAxePvE.CanUse(out act, usedUp: true))
			{
				return true;
			}
			if (MistralAxePvE.CanUse(out act, usedUp: true))
			{
				return true;
			}
			if (SpinningAxePvE.CanUse(out act, usedUp: true))
			{
				return true;
			}
			if (GaleAxePvE.CanUse(out act, usedUp: true))
			{
				return true;
			}
		}

		if (MasteredInstinct == 3 || NaturalInstinct < 3)
		{
			if (PetTPCount >= 100)
			{
				if (GaleAxePvE.CanUse(out act, skipStatusNeed: true, usedUp: true))
				{
					return true;
				}

				if (SpinningAxePvE.CanUse(out act, skipStatusNeed: true, usedUp: true))
				{
					return true;
				}

				if (MistralAxePvE.CanUse(out act, skipStatusNeed: true, usedUp: true))
				{
					return true;
				}

				if (AvalancheAxePvE.CanUse(out act, skipStatusNeed: true, usedUp: true))
				{
					return true;
				}
			}

			if (!IsLastAction(true, PartingBlowPvE))
			{
				if (TrickPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		if (ActiveBattlehorn == 1)
		{
			if (HornNatureFirst == OneWithNatureOrder.Tempered)
			{
				if (TemperedReleasePvE.IsEnabled)
				{
					if (TemperedReleasePvE_47092.CanUse(out act))
					{
						return true;
					}
				}

				if (TemperedReleasePvE.CanUse(out act))
				{
					return true;
				}
			}

			if (HornNatureFirst == OneWithNatureOrder.Borrow)
			{
				if (BorrowPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		if (ActiveBattlehorn == 2)
		{
			if (HornNatureSecond == OneWithNatureOrder.Tempered)
			{
				if (TemperedReleasePvE.IsEnabled)
				{
					if (TemperedReleasePvE_47092.CanUse(out act))
					{
						return true;
					}
				}

				if (TemperedReleasePvE.CanUse(out act))
				{
					return true;
				}
			}

			if (HornNatureSecond == OneWithNatureOrder.Borrow)
			{
				if (BorrowPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		if (ActiveBattlehorn == 3)
		{
			if (HornNatureThird == OneWithNatureOrder.Tempered)
			{
				if (TemperedReleasePvE.IsEnabled)
				{
					if (TemperedReleasePvE_47092.CanUse(out act))
					{
						return true;
					}
				}

				if (TemperedReleasePvE.CanUse(out act))
				{
					return true;
				}
			}

			if (HornNatureThird == OneWithNatureOrder.Borrow)
			{
				if (BorrowPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		if (!BorrowReady && !TemperedReleaseReady)
		{
			if (AnyBattlehornReady && ((!IsLastAction(true, TrickPvE) && TrickPvE.Cooldown.HasOneCharge) || !TrickPvE.EnoughLevel))
			{
				if (PartingBlowPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		if (BrutalRagePvE.CanUse(out act, usedUp: true, skipStatusNeed: true))
		{
			return true;
		}
		if (HawkishTalonsPvE.CanUse(out act, usedUp: true, skipStatusNeed: true))
		{
			return true;
		}
		if (RisenFallPvE.CanUse(out act, usedUp: true, skipStatusNeed: true))
		{
			return true;
		}
		if (CalamityPvE.CanUse(out act, usedUp: true, skipStatusNeed: true))
		{
			return true;
		}

		if (ShieldChargePvE.CanUse(out act, usedUp: CurrentPet != BeastmasterPet.None))
		{
			return true;
		}

		if (SoulCrushPvE.CanUse(out act))
		{
			return true;
		}

		if (SeedsowerPvE.CanUse(out act))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out act);
	}

	protected override bool GeneralAbility(IAction nextGCD, out IAction? act)
	{
		if (InCombat)
		{
			if (BeastskinPvE.CanUse(out act))
			{
				return true;
			}
		}

		// this unbound usage is for UnnamedStatus_2552, special mech in crucible board 1 fight 1
		if (InCombat)
		{
			if (SnarlPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (ActiveBattlehorn == 0)
		{
			act = null;

			if (FirstHorn switch
			{
				HornOrder.FirstBattlehorn => FirstBattlehornPvE.CanUse(out act),
				HornOrder.SecondBattlehorn => SecondBattlehornPvE.CanUse(out act),
				HornOrder.ThirdBattlehorn => ThirdBattlehornPvE.CanUse(out act),
				_ => false,
			})
			{
				return true;
			}

			if (SecondHorn switch
			{
				HornOrder.FirstBattlehorn => FirstBattlehornPvE.CanUse(out act),
				HornOrder.SecondBattlehorn => SecondBattlehornPvE.CanUse(out act),
				HornOrder.ThirdBattlehorn => ThirdBattlehornPvE.CanUse(out act),
				_ => false,
			})
			{
				return true;
			}

			if (ThirdHorn switch
			{
				HornOrder.FirstBattlehorn => FirstBattlehornPvE.CanUse(out act),
				HornOrder.SecondBattlehorn => SecondBattlehornPvE.CanUse(out act),
				HornOrder.ThirdBattlehorn => ThirdBattlehornPvE.CanUse(out act),
				_ => false,
			})
			{
				return true;
			}

			// Horn order fallback if the above fails for some reason
			if (FirstBattlehornPvE.CanUse(out act))
			{
				return true;
			}

			if (SecondBattlehornPvE.CanUse(out act))
			{
				return true;
			}

			if (ThirdBattlehornPvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.GeneralAbility(nextGCD, out act);
	}

	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		if (InCombat)
		{
			if (ScaleskinPvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.DefenseSingleAbility(nextGCD, out act);
	}

	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		if (InCombat)
		{
			if (ScaleskinPvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.DefenseAreaAbility(nextGCD, out act);
	}

	protected override bool DispelAbility(IAction nextGCD, out IAction? act)
	{
		if (ScouringAshPvE.CanUse(out act))
		{
			return true;
		}

		return base.DispelAbility(nextGCD, out act);
	}

	protected override bool AntiKnockbackAbility(IAction nextGCD, out IAction? act)
	{
		if (VileskinPvE.CanUse(out act))
		{
			return true;
		}

		return base.AntiKnockbackAbility(nextGCD, out act);
	}

	protected override bool MoveForwardAbility(IAction nextGCD, out IAction? act)
	{

		return base.MoveForwardAbility(nextGCD, out act);
	}
	#endregion

	#region GCD Logic
	protected override bool MoveForwardGCD(out IAction? act)
	{

		return base.MoveForwardGCD(out act);
	}

	protected override bool GeneralGCD(out IAction? act)
	{
		if (QuellingWavePvE.CanUse(out act))
		{
			return true;
		}

		if (ShieldsplitterPvE.CanUse(out act))
		{
			return true;
		}
		if (AxebladeBitePvE.CanUse(out act))
		{
			return true;
		}
		if (SmashAxePvE.CanUse(out act))
		{
			return true;
		}

		if (QuellingWavePvE.CanUse(out act, skipTargetStatusNeedCheck: true))
		{
			return true;
		}
		return base.GeneralGCD(out act);
	}
	#endregion
}