namespace RotationSolver.Rotations.Magical.Summoner;

[Rotation("Reborn", CombatType.PvE, GameVersion = "7.58", RotationType = RotationType.Reborn)]
[SourceCode(Path = "main/Rotations/Magical/Summoner/SMN_Reborn.cs")]

public sealed class SMN_Reborn : SummonerRotation
{
	#region Config Options

	public enum SummonOrderType : byte
	{
		[Description("黄玉-祖母绿-红宝石")] TopazEmeraldRuby,

		[Description("黄玉-红宝石-祖母绿")] TopazRubyEmerald,

		[Description("祖母绿-黄玉-红宝石")] EmeraldTopazRuby,

		[Description("红宝石-祖母绿-黄玉")] RubyEmeraldTopaz,
	}

	[RotationConfig(CombatType.PvE, Name = "使用公共冷却技能治疗（队伍没有存活治疗时忽略此设置）")]
	public bool GCDHeal { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "任意距离使用深红旋风，不检查安全性，请谨慎开启（忽略下方距离设置）")]
	public bool AddCrimsonCyclone { get; set; } = true;

	[Range(1, 20, ConfigUnitType.Yalms)]
	[RotationConfig(CombatType.PvE, Name = "允许使用深红旋风的最远目标距离")]
	public float CrimsonCycloneDistance { get; set; } = 3.0f;

	[RotationConfig(CombatType.PvE, Name = "移动时使用深红旋风")]
	public bool AddCrimsonCycloneMoving { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "烈日巴哈姆特期间允许复活")]
	public bool SBRaise { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "等级不足以使用红宝石之仪时，对红宝石毁灭使用即刻咏唱")]
	public bool AddSwiftcastOnLowST { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "等级不足以使用红宝石之仪时，对红宝石迸裂使用即刻咏唱")]
	public bool AddSwiftcastOnLowAOE { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "对迦楼罗阶段使用即刻咏唱")]
	public bool AddSwiftcastOnGaruda { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "等级不足以使用迦楼罗时，对红宝石之仪使用即刻咏唱")]
	public bool AddSwiftcastOnRuby { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "顺序")]
	public SummonOrderType SummonOrder { get; set; } = SummonOrderType.TopazEmeraldRuby;

	[RotationConfig(CombatType.PvE, Name = "战斗中守护之光冷却结束后即使用")]
	public bool RadiantOnCooldownSpam { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "30 级以上使用医术")]
	public bool Healbot { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "使用（太阳）巴哈姆特限制灼热之光")]
	public bool RestrictSearingLightToBahamut { get; set; } = true;

	public enum OpenWindowMode : byte
	{
		[Description("均衡")] Balance,
		[Description("0 GCD")] ZeroGcd,
	}

	[RotationConfig(CombatType.PvE, Name = "起手/爆发开启窗口")]
	public OpenWindowMode OpenWindow { get; set; } = OpenWindowMode.ZeroGcd;

	[RotationConfig(CombatType.PvE, Name = "已同调或持有伊弗利特/迦楼罗的恩宠时不要召唤新的蛮神")]
	public bool BlockSummonWhileAttunedOrFavor { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "为移动输出使用即刻咏唱：移动时仅用于红宝石仪式/滑流")]
	public bool SwiftcastMovementUptime { get; set; } = false;

	public enum SwiftcastMovementPriority : byte
	{
		[Description("最后手段（先消耗毁灭 IV/瞬发调谐）")]
		LastResort = 0,

		[Description("最高优先级（一旦持续移动就即刻咏唱）")]
		First = 2,
	}

	[RotationConfig(CombatType.PvE, Name = "    > 即刻咏唱移动优先级", Parent = nameof(SwiftcastMovementUptime))]
	public SwiftcastMovementPriority SwiftcastMovement { get; set; } = SwiftcastMovementPriority.LastResort;

	[RotationConfig(CombatType.PvE, Name = "动态蛮神顺序：静止且近用伊弗利特，静止且远用迦楼罗，移动用泰坦（回退到固定顺序）")]
	public bool DynamicSummonOrder { get; set; } = false;

	public enum PotTiming : byte
	{
		[Description("第一个灼热之光")] FirstSearingLight,
		[Description("从第二个灼热之光起")] FromSecondSearingLight,
	}

	[RotationConfig(CombatType.PvE, Name = "使用药水")]
	public bool UsePotion { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "药水时机", Parent = nameof(UsePotion))]
	public PotTiming PotionTiming { get; set; } = PotTiming.FirstSearingLight;

	[RotationConfig(CombatType.PvE, Name = "仅在大召唤（巴哈姆特/不死鸟/太阳巴哈姆特）期间使用药水", Parent = nameof(UsePotion))]
	public bool LimitPotToBigSummon { get; set; } = false;

	#endregion

	#region Tracking Properties
	public override void DisplayRotationStatus()
	{
		ImGui.Text($"能量抽取：冷却中：{EnergyDrainPvE.Cooldown.IsCoolingDown}");
	}
	#endregion

	#region Countdown Logic
	protected override IAction? CountDownAction(float remainTime)
	{
		if (SummonCarbunclePvE.CanUse(out var act))
		{
			return act;
		}
		if (HasSummon && remainTime <= RuinPvE.Info.CastTime + CountDownAhead
			&& RuinPvE.CanUse(out act))
		{
			return act;
		}

		return base.CountDownAction(remainTime);
	}
	#endregion

	#region Additional oGCD Logic
	[RotationDesc(ActionID.LuxSolarisPvE)]
	protected override bool HealAreaAbility(IAction nextGCD, out IAction? act)
	{
		if (LuxSolarisPvE.CanUse(out act))
		{
			return true;
		}
		return base.HealAreaAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.RekindlePvE)]
	protected override bool HealSingleAbility(IAction nextGCD, out IAction? act)
	{
		if (RekindlePvE.CanUse(out act, targetOverride: TargetType.LowHP))
		{
			return true;
		}
		return base.HealSingleAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.LuxSolarisPvE)]
	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		if (!IsLastAction(false, RadiantAegisPvE) && RadiantAegisPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}
		return base.DefenseAreaAbility(nextGCD, out act);
	}
	#endregion

	#region oGCD Logic
	[RotationDesc(ActionID.LuxSolarisPvE)]
	protected override bool GeneralAbility(IAction nextGCD, out IAction? act)
	{
		if (StatusHelper.PlayerWillStatusEndGCD(3, 0, true, StatusID.RefulgentLux))
		{
			if (LuxSolarisPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.FirebirdTrance))
		{
			if (RekindlePvE.CanUse(out act))
			{
				return true;
			}
		}

		if (StatusHelper.PlayerWillStatusEndGCD(3, 0, true, StatusID.FirebirdTrance))
		{
			if (RekindlePvE.CanUse(out act, targetOverride: TargetType.LowHP))
			{
				return true;
			}
		}

		if (RadiantOnCooldownSpam && !IsLastAction(false, RadiantAegisPvE) && InCombat)
		{
			if (RadiantAegisPvE.CanUse(out act, usedUp: true))
			{
				return true;
			}
		}

		return base.GeneralAbility(nextGCD, out act);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		var openerBlock = OpenWindow == OpenWindowMode.Balance && CombatTime < 5f;
		var inBigInvocation = !SummonBahamutPvE.EnoughLevel || InBahamut || InPhoenix || InSolarBahamut;
		var inSolarUnique = DataCenter.PlayerSyncedLevel() == 100 ? !InBahamut && !InPhoenix && InSolarBahamut : InBahamut && !InPhoenix;
		var burstInSolar = (SummonSolarBahamutPvE.EnoughLevel && InSolarBahamut) || (!SummonSolarBahamutPvE.EnoughLevel && InBahamut) || !SummonBahamutPvE.EnoughLevel;
		var bigSummonCd = SummonSolarBahamutPvE.EnoughLevel ? SummonSolarBahamutPvE.Cooldown : SummonBahamutPvE.Cooldown;
		var bigSummonSoon = SummonBahamutPvE.EnoughLevel && bigSummonCd.WillHaveOneCharge(1f);
		var restrictSearingLight = RestrictSearingLightToBahamut || bigSummonSoon;

		if ((!restrictSearingLight || burstInSolar) && !openerBlock)
		{
			if (SearingLightPvE.CanUse(out act))
			{
				return true;
			}
		}

		if ((inBigInvocation && !openerBlock) || HasSearingLight)
		{
			if (EnergySiphonPvE.CanUse(out act))
			{
				if ((EnergySiphonPvE.Target.Target.IsBossFromTTK() || EnergySiphonPvE.Target.Target.IsBossFromIcon()) && EnergySiphonPvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (EnergyDrainPvE.CanUse(out act))
			{
				if ((EnergyDrainPvE.Target.Target.IsBossFromTTK() || EnergyDrainPvE.Target.Target.IsBossFromIcon()) && EnergyDrainPvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (EnkindleBahamutPvE.CanUse(out act))
			{
				if ((EnkindleBahamutPvE.Target.Target.IsBossFromTTK() || EnkindleBahamutPvE.Target.Target.IsBossFromIcon()) && EnkindleBahamutPvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (EnkindleSolarBahamutPvE.CanUse(out act))
			{
				if ((EnkindleSolarBahamutPvE.Target.Target.IsBossFromTTK() || EnkindleSolarBahamutPvE.Target.Target.IsBossFromIcon()) && EnkindleSolarBahamutPvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (EnkindlePhoenixPvE.CanUse(out act))
			{
				if ((EnkindlePhoenixPvE.Target.Target.IsBossFromTTK() || EnkindlePhoenixPvE.Target.Target.IsBossFromIcon()) && EnkindlePhoenixPvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (DeathflarePvE.CanUse(out act))
			{
				if ((DeathflarePvE.Target.Target.IsBossFromTTK() || DeathflarePvE.Target.Target.IsBossFromIcon()) && DeathflarePvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (SunflarePvE.CanUse(out act))
			{
				if ((SunflarePvE.Target.Target.IsBossFromTTK() || SunflarePvE.Target.Target.IsBossFromIcon()) && SunflarePvE.Target.Target.IsDying())
				{
					return true;
				}
				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}

			if (SearingFlashPvE.CanUse(out act))
			{
				if ((SearingFlashPvE.Target.Target.IsBossFromTTK() || SearingFlashPvE.Target.Target.IsBossFromIcon()) && SearingFlashPvE.Target.Target.IsDying())
				{
					return true;
				}

				if (SummonTime > 0f || !SummonBahamutPvE.EnoughLevel)
				{
					return true;
				}
			}
		}

		if (MountainBusterPvE.CanUse(out act))
		{
			return true;
		}

		if (PainflarePvE.CanUse(out act))
		{
			if ((inSolarUnique && HasSearingLight) || !SearingLightPvE.EnoughLevel)
			{
				return true;
			}
			if ((PainflarePvE.Target.Target.IsBossFromTTK() || PainflarePvE.Target.Target.IsBossFromIcon()) && PainflarePvE.Target.Target.IsDying())
			{
				return true;
			}
		}

		if (NecrotizePvE.CanUse(out act))
		{
			if ((inSolarUnique && HasSearingLight) || !SearingLightPvE.EnoughLevel)
			{
				return true;
			}
			if ((NecrotizePvE.Target.Target.IsBossFromTTK() || NecrotizePvE.Target.Target.IsBossFromIcon()) && NecrotizePvE.Target.Target.IsDying())
			{
				return true;
			}
			if (EnergyDrainPvE.Cooldown.WillHaveOneChargeGCD(2))
			{
				return true;
			}
		}

		if (FesterPvE.CanUse(out act))
		{
			if ((inSolarUnique && HasSearingLight) || !SearingLightPvE.EnoughLevel)
			{
				return true;
			}
			if ((FesterPvE.Target.Target.IsBossFromTTK() || FesterPvE.Target.Target.IsBossFromIcon()) && FesterPvE.Target.Target.IsDying())
			{
				return true;
			}
			if (EnergyDrainPvE.Cooldown.WillHaveOneChargeGCD(2))
			{
				return true;
			}
		}

		if (SearingFlashPvE.CanUse(out act))
		{
			if ((SearingFlashPvE.Target.Target.IsBossFromTTK() || SearingFlashPvE.Target.Target.IsBossFromIcon()) && SearingFlashPvE.Target.Target.IsDying())
			{
				return true;
			}
		}
		return base.AttackAbility(nextGCD, out act);
	}

	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		var potInBigSummon = !SummonBahamutPvE.EnoughLevel || InBahamut || InPhoenix || InSolarBahamut;

		if (UsePotion && HasSearingLight && InCombat
			&& (PotionTiming == PotTiming.FirstSearingLight || CombatTime > 30f)
			&& (!LimitPotToBigSummon || potInBigSummon)
			&& UseBurstMedicine(out act))
		{
			return true;
		}

		if (SwiftcastPvE.CanUse(out act))
		{
			if (Service.Config.RaisePlayerBySwift && nextGCD.IsTheSameTo(false, ResurrectionPvE))
			{
				return true;
			}
			if (SwiftcastMovementUptime && !HasSwift && !ShouldHoldRaiseSwift)
			{
				if (ShouldSwiftcastForMovement())
				{
					return true;
				}
				if (!MovingPastGrace && nextGCD.IsTheSameTo(false, RubyRitePvE, SlipstreamPvE) && !IsGarudaReady && !IsIfritReady)
				{
					return true;
				}
			}
			if (AddSwiftcastOnLowST && !RubyRitePvE.EnoughLevel && nextGCD.IsTheSameTo(false, RubyRuinPvE, RubyRuinIiPvE, RubyRuinIiiPvE))
			{
				return true;
			}
			if (AddSwiftcastOnLowAOE && !RubyRitePvE.EnoughLevel && nextGCD.IsTheSameTo(false, RubyOutburstPvE))
			{
				return true;
			}
			if (!SwiftcastMovementUptime && AddSwiftcastOnRuby && nextGCD.IsTheSameTo(false, RubyRitePvE) && !ElementalMasteryTrait.EnoughLevel)
			{
				return true;
			}
			if (!SwiftcastMovementUptime && AddSwiftcastOnGaruda && nextGCD.IsTheSameTo(false, SlipstreamPvE) && ElementalMasteryTrait.EnoughLevel && !InBahamut && !InPhoenix && !InSolarBahamut)
			{
				return true;
			}
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	#endregion

	#region GCD Logic
	[RotationDesc(ActionID.CrimsonCyclonePvE)]
	protected override bool MoveForwardGCD(out IAction? act)
	{
		if (CrimsonCyclonePvE.CanUse(out act))
		{
			return true;
		}
		return base.MoveForwardGCD(out act);
	}

	[RotationDesc(ActionID.PhysickPvE)]
	protected override bool HealSingleGCD(out IAction? act)
	{
		if ((Healbot || DataCenter.PlayerSyncedLevel() <= 30) && PhysickPvE.CanUse(out act))
		{
			return true;
		}
		return base.HealSingleGCD(out act);
	}

	[RotationDesc(ActionID.ResurrectionPvE)]
	protected override bool RaiseGCD(out IAction? act)
	{
		if ((InSolarBahamut && SBRaise) || !InSolarBahamut)
		{
			if (ResurrectionPvE.CanUse(out act))
			{
				return true;
			}
		}
		return base.RaiseGCD(out act);
	}

	protected override bool GeneralGCD(out IAction? act)
	{
		if (SummonCarbunclePvE.CanUse(out act))
		{
			return true;
		}

		if (SummonBahamutPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonBahamutPvE.Info.EnoughLevelAndQuest() && DreadwyrmTrancePvE.CanUse(out act))
		{
			return true;
		}

		if (SlipstreamPvE.CanUse(out act, skipCastingCheck: !SwiftcastMovementUptime && AddSwiftcastOnGaruda && ((!SwiftcastPvE.Cooldown.IsCoolingDown && MovingPastGrace) || HasSwift)))
		{
			return true;
		}

		if ((!MovingPastGrace || AddCrimsonCycloneMoving) && CrimsonCyclonePvE.CanUse(out act) && (AddCrimsonCyclone || CrimsonCyclonePvE.Target.Target.DistanceToPlayer() <= CrimsonCycloneDistance))
		{
			return true;
		}

		if (CrimsonStrikePvE.CanUse(out act))
		{
			return true;
		}

		if (PreciousBrillianceTime(out act))
		{
			return true;
		}

		if (GemshineTime(out act))
		{
			return true;
		}

		if (!DreadwyrmTrancePvE.Info.EnoughLevelAndQuest() && HasHostilesInRange && AetherchargePvE.CanUse(out act))
		{
			return true;
		}

		if (RubyAttunement && AttunementCount != 0 && HasFurtherRuin && RuinIvPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		var attunedOrFavor = AttunementCount != 0 || HasIfritFavor || HasGarudaFavor || HasCrimsonStrike;

		if (!InBahamut && !InPhoenix && !InSolarBahamut && !(BlockSummonWhileAttunedOrFavor && attunedOrFavor))
		{
			if (DynamicSummonOrder && DynamicSummonTime(out act))
			{
				return true;
			}

			switch (SummonOrder)
			{
				case SummonOrderType.TopazEmeraldRuby:
				default:
					if (TitanTime(out act))
					{
						return true;
					}

					if (GarudaTime(out act))
					{
						return true;
					}

					if (IfritTime(out act))
					{
						return true;
					}

					break;

				case SummonOrderType.TopazRubyEmerald:
					if (TitanTime(out act))
					{
						return true;
					}

					if (IfritTime(out act))
					{
						return true;
					}

					if (GarudaTime(out act))
					{
						return true;
					}

					break;

				case SummonOrderType.EmeraldTopazRuby:
					if (GarudaTime(out act))
					{
						return true;
					}

					if (TitanTime(out act))
					{
						return true;
					}

					if (IfritTime(out act))
					{
						return true;
					}

					break;

				case SummonOrderType.RubyEmeraldTopaz:
					if (IfritTime(out act))
					{
						return true;
					}

					if (GarudaTime(out act))
					{
						return true;
					}

					if (TitanTime(out act))
					{
						return true;
					}

					break;
			}
		}

		if (SummonTimeEndAfterGCD() && AttunmentTimeEndAfterGCD() && !InBahamut && !InPhoenix && !InSolarBahamut &&
			RuinIvPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (BrandOfPurgatoryPvE.CanUse(out act))
		{
			return true;
		}
		if (UmbralFlarePvE.CanUse(out act))
		{
			return true;
		}
		if (AstralFlarePvE.CanUse(out act))
		{
			return true;
		}
		if (OutburstPvE.CanUse(out act))
		{
			return true;
		}

		if (FountainOfFirePvE.CanUse(out act))
		{
			return true;
		}
		if (UmbralImpulsePvE.CanUse(out act))
		{
			return true;
		}
		if (AstralImpulsePvE.CanUse(out act))
		{
			return true;
		}
		if (RuinIiiPvE.EnoughLevel && RuinIiiPvE.CanUse(out act))
		{
			return true;
		}
		if (!RuinIiiPvE.Info.EnoughLevelAndQuest() && RuinIiPvE.EnoughLevel && RuinIiPvE.CanUse(out act))
		{
			return true;
		}
		if (!RuinIiPvE.Info.EnoughLevelAndQuest() && RuinPvE.CanUse(out act))
		{
			return true;
		}
		return base.GeneralGCD(out act);
	}
	#endregion

	#region Extra Methods
	private bool TitanTime(out IAction? act)
	{
		if (SummonTitanIiPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonTitanIiPvE.EnoughLevel && SummonTitanPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonTitanPvE.Info.EnoughLevelAndQuest() && SummonTopazPvE.CanUse(out act))
		{
			return true;
		}
		return false;
	}

	private bool GarudaTime(out IAction? act)
	{
		if (SummonGarudaIiPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonGarudaIiPvE.EnoughLevel && SummonGarudaPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonGarudaPvE.Info.EnoughLevelAndQuest() && SummonEmeraldPvE.CanUse(out act))
		{
			return true;
		}
		return false;
	}

	private bool IfritTime(out IAction? act)
	{
		if (SummonIfritIiPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonIfritIiPvE.EnoughLevel && SummonIfritPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonIfritPvE.Info.EnoughLevelAndQuest() && SummonRubyPvE.CanUse(out act))
		{
			return true;
		}
		return false;
	}

	private bool GemshineTime(out IAction? act)
	{
		if (RubyRitePvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldRitePvE.CanUse(out act))
		{
			return true;
		}
		if (TopazRitePvE.CanUse(out act))
		{
			return true;
		}

		if (RubyRuinIiiPvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldRuinIiiPvE.CanUse(out act))
		{
			return true;
		}
		if (TopazRuinIiiPvE.CanUse(out act))
		{
			return true;
		}

		if (RubyRuinIiPvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldRuinIiPvE.CanUse(out act))
		{
			return true;
		}
		if (TopazRuinIiPvE.CanUse(out act))
		{
			return true;
		}

		if (!SummonIfritPvE.Info.EnoughLevelAndQuest() && RubyRuinPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonGarudaPvE.Info.EnoughLevelAndQuest() && EmeraldRuinPvE.CanUse(out act))
		{
			return true;
		}
		if (!SummonTitanPvE.Info.EnoughLevelAndQuest() && TopazRuinPvE.CanUse(out act))
		{
			return true;
		}
		return false;
	}

	private bool PreciousBrillianceTime(out IAction? act)
	{
		if (RubyCatastrophePvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldCatastrophePvE.CanUse(out act))
		{
			return true;
		}
		if (TopazCatastrophePvE.CanUse(out act))
		{
			return true;
		}

		if (RubyDisasterPvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldDisasterPvE.CanUse(out act))
		{
			return true;
		}
		if (TopazDisasterPvE.CanUse(out act))
		{
			return true;
		}

		if (RubyOutburstPvE.CanUse(out act))
		{
			return true;
		}
		if (EmeraldOutburstPvE.CanUse(out act))
		{
			return true;
		}
		if (TopazOutburstPvE.CanUse(out act))
		{
			return true;
		}
		return false;
	}

	public override bool CanHealSingleSpell
	{
		get
		{
			var aliveHealerCount = 0;
			var healers = PartyMembers.GetJobCategory(JobRole.Healer);
			foreach (var h in healers)
			{
				if (!h.IsDead)
				{
					aliveHealerCount++;
				}
			}

			return base.CanHealSingleSpell && (GCDHeal || aliveHealerCount == 0);
		}
	}

	#region Movement

	private const float MovementGraceSeconds = 0.3f;
	private const float MovementTimeThreshold = 1.0f;
	private const float MovementLeadSeconds = 0.5f;

	// Ignore stutter-steps / slidecast adjustments.
	private bool MovingPastGrace =>
		InCombat &&
		IsMoving &&
		MovingTime > MovementGraceSeconds;

	// Movement long enough to justify spending a resource.
	private bool HasSufficientMovement =>
		InCombat &&
		IsMoving &&
		MovingTime > MovementTimeThreshold;

	private bool ShouldHoldRaiseSwift =>
		(HasSwift || IsLastAction(ActionID.SwiftcastPvE)) &&
		MergedStatus.HasFlag(AutoStatus.Raise);

	private bool SwiftcastReadyForMovement =>
		SwiftcastMovementUptime &&
		HasSufficientMovement &&
		MovingTime > MovementTimeThreshold + MovementLeadSeconds &&
		!HasSwift &&
		SwiftcastPvE.EnoughLevel &&
		SwiftcastPvE.IsEnabled &&
		!SwiftcastPvE.Cooldown.IsCoolingDown &&
		!ShouldHoldRaiseSwift;

	// Instants that cover movement without burning Swiftcast.
	private bool HasCheaperMovementOption =>
		HasFurtherRuin ||
		HasCrimsonStrike ||
		TopazAttunement ||
		EmeraldAttunement ||
		InBahamut || InPhoenix || InSolarBahamut ||
		(AddCrimsonCycloneMoving && HasIfritFavor);

	private bool HasSwiftcastMovementTarget =>
		(AttunementCount == 0 && SlipstreamPvE.CanUse(out _, skipCastingCheck: true)) ||
		RubyRitePvE.CanUse(out _, skipCastingCheck: true);

	private bool ShouldSwiftcastForMovement()
	{
		if (!SwiftcastReadyForMovement ||
			IsLastAction(ActionID.SwiftcastPvE) ||
			!HasSwiftcastMovementTarget)
		{
			return false;
		}

		return SwiftcastMovement == SwiftcastMovementPriority.First || !HasCheaperMovementOption;
	}

	#endregion

	private bool DynamicSummonTime(out IAction? act)
	{
		act = null;
		var target = HostileTarget;
		if (target == null)
		{
			return false;
		}

		if (MovingPastGrace)
		{
			return TitanTime(out act);
		}

		if (target.DistanceToPlayer() <= CrimsonCycloneDistance)
		{
			return IfritTime(out act);
		}

		return GarudaTime(out act);
	}

	#endregion
}