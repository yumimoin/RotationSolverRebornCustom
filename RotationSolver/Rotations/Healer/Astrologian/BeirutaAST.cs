namespace RotationSolver.Rotations.Healer.Astrologian;

[Rotation("BeirutaAST", CombatType.PvE, GameVersion = "7.58", RotationType = RotationType.Reborn, Description =
	"零式/绝境占星术士。输出与治疗自动进行；减伤来自你的 CD 规划器或你自己的按键。关闭 AutoBurst 即可保留爆发。将拦截设为仅 GCD，并取消勾选能力技拦截，这样规划器的 oGCD 会直接通过，而你额外按下的治疗或护盾 GCD 会被排队。有疑问？在 RSR Discord 找 @Beiruta。将鼠标悬停在每个设置上可查看详情。")]
[SourceCode(Path = "main/Rotations/Healer/Astrologian/BeirutaAST.cs")]
[ExtraRotation]

public sealed class BeirutaAST : AstrologianRotation
{
	#region Config Options

	#region Utility

	[RotationConfig(CombatType.PvE, Name = "[辅助] 守护模式（右键查看宏）", Tooltip =
		"在高压力阶段开启：保持所有人满血。\n- 一旦 3+ 人低于治疗完全利用线（约 85-90%），立即使用阳星/阳星合相。\n- 不等待 AOE oGCD、巨人统御或宏观宇宙；阈值使用真实 HP，忽略共同治疗者和 HoT。\n死亡、区域切换和倒计时时自动关闭。")]
	public bool WardMode { get; set; } = false;

	#endregion

	#region Prepull

	[RotationConfig(CombatType.PvE, Name = "[拉怪前] 倒计时护盾", Tooltip =
		"在约 5 秒时对姿态坦克使用吉星相位 + 星位合图，或对队伍使用中道学派 + 阳星合相。")]
	public CountdownShieldStrategy CountdownShield { get; set; } = CountdownShieldStrategy.None;

	[Range(4, 20, ConfigUnitType.Seconds)]
	[RotationConfig(CombatType.PvE, Name = "[拉怪前] 地星于", Tooltip =
		"放置地星时倒计时剩余秒数。需要地星 = 冷却时。")]
	public float UseEarthlyStarTime { get; set; } = 4;

	public enum CountdownShieldStrategy : byte
	{
		[Description("无")]
		None,

		[Description("对姿态坦克使用吉星相位 + 星位合图（5 秒）")]
		TankAspectedBeneficIntersection,

		[Description("中道学派 + 阳星合相")]
		NeutralSectHeliosConjunction,
	}

	#endregion

	#region Opener

	[RotationConfig(CombatType.PvE, Name = "[起手] 第一个占卜", Tooltip =
		"当第一个占卜发出时（需要 AutoBurst）。\n0 秒：在倒计时结束前不久使用，然后燃烧，然后在两个穿插窗口使用光速。")]
	public DivinationOpenerTiming DivinationOpener { get; set; } = DivinationOpenerTiming.ThreeGcd;

	public enum DivinationOpenerTiming : byte
	{
		[Description("0 秒")]
		ZeroSeconds,

		[Description("2.2 秒（1 GCD）")]
		OneGcd,

		[Description("5 秒（2 GCD）")]
		TwoGcd,

		[Description("7 秒（3 GCD）")]
		ThreeGcd,
	}

	#endregion

	#region Damage

	[RotationConfig(CombatType.PvE, Name = "[输出] 使用药水")]
	public bool UsePotion { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "    > 第一瓶药水", Parent = nameof(UsePotion), Tooltip =
		"起手：倒计时期间。2 分钟：第一瓶药水等待 2 分钟爆发。")]
	public PotTiming PotionTiming { get; set; } = PotTiming.Opener;

	[RotationConfig(CombatType.PvE, Name = "[输出] 在占卜后 5 秒延迟神谕", Tooltip =
		"爆发 oGCD 顺序：占卜 > 光速 > 药水 > 均衡/长枪 > 王冠之领主 > 抽卡 > 神谕。")]
	public bool DelayOracleForAlignment { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "[输出] 地星", Tooltip =
		"冷却时：在倒计时中放置，之后每次就绪都放置。地星/巨人统御存在时治疗方式会变化。")]
	public EarthlyStarUsage EarthlyStarMode { get; set; } = EarthlyStarUsage.OnCooldown;

	public enum PotTiming : byte
	{
		[Description("起手（倒计时）")]
		Opener,

		[Description("2 分钟")]
		TwoMinutes,
	}

	public enum EarthlyStarUsage : byte
	{
		[Description("冷却时（以及倒计时）")]
		OnCooldown,

		[Description("手动 / CD 规划器")]
		Manual,
	}

	#endregion

	#region Lightspeed

	[RotationConfig(CombatType.PvE, Name = "[光速] 备用层数", Tooltip =
		"始终保留一层用于爆发，并在占卜前约 5 秒使用。此设置决定另一层的用途。")]
	public LightspeedOtherChargeUsage LightspeedOtherCharge { get; set; } = LightspeedOtherChargeUsage.Manual;

	public enum LightspeedOtherChargeUsage : byte
	{
		[Description("手动")]
		Manual,

		[Description("移动")]
		Movement,

		[Description("移动时，以及溢出前")]
		MovementAndCap,
	}

	#endregion

	#region Macrocosmos

	[RotationConfig(CombatType.PvE, Name = "[宏观宇宙] 自定义触发器（关闭 = CD 规划器/手动）", Tooltip =
		"触发器是指你做的某个动作，使占星术士施放宏观宇宙。\n在 DMU 中，当 2+ 名玩家拥有 accretio，或土属性抗性下降 II 存在且只剩一人时，触发器被阻止。")]
	public bool UseMacrocosmosSignals { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "    > 你的沉稳咏唱", Parent = nameof(UseMacrocosmosSignals))]
	public bool MacrocosmosSignalSurecast { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "    > 你的疾跑", Parent = nameof(UseMacrocosmosSignals))]
	public bool MacrocosmosSignalSprint { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "    > 你的星位合图（此后星位合图不再自动）", Parent = nameof(UseMacrocosmosSignals))]
	public bool MacrocosmosSignalSynastry { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "    > 对自身使用星位合图（保留一层）", Parent = nameof(UseMacrocosmosSignals), Tooltip =
		"宏观宇宙在 30 秒内就绪时，保留一层星位合图用于触发。")]
	public bool MacrocosmosSignalIntersection { get; set; } = false;

	private bool SignalSurecast => UseMacrocosmosSignals && MacrocosmosSignalSurecast;
	private bool SignalSprint => UseMacrocosmosSignals && MacrocosmosSignalSprint;
	private bool SignalSynastry => UseMacrocosmosSignals && MacrocosmosSignalSynastry;
	private bool SignalIntersection => UseMacrocosmosSignals && MacrocosmosSignalIntersection;

	#endregion

	#region Movement

	[RotationConfig(CombatType.PvE, Name = "[移动] 提前刷新燃烧", Tooltip =
		"移动时提前刷新燃烧，作为瞬发 GCD。")]
	public bool EarlyDotRefreshWhenMoving { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "[移动] 使用即刻咏唱", Tooltip =
		"移动时的瞬发选项：光速 > 提前燃烧 > 吉星相位（坦克优先），然后即刻咏唱。\n光速或即刻咏唱存在时不额外使用技能。")]
	public bool UseSwiftcastForMovement { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "    > 何时使用", Parent = nameof(UseSwiftcastForMovement), Tooltip =
		"最后手段：仅在没有瞬发选项时。首选：在瞬发选项之前。\n仅复活和 AOE 治疗 GCD：保留用于复活和移动阳星 GCD。")]
	public SwiftcastMovementPriority SwiftcastMovement { get; set; } = SwiftcastMovementPriority.LastResort;

	public enum SwiftcastMovementPriority : byte
	{
		[Description("最后手段（保留用于复活）")]
		LastResort = 0,

		[Description("优先（例如死亡=狂暴）")]
		First = 2,

		[Description("仅复活和 AOE 治疗 GCD")]
		HealOnly = 3,
	}

	#endregion

	#region Healing

	[RotationConfig(CombatType.PvE, Name = "[治疗] 自定义治疗设置（关闭 = 默认）", Tooltip =
		"关闭：AOE 阈值来自每个治疗的威力、中道学派、共同治疗者最小的 GCD 治疗以及即将到来的 HoT 跳数，以免浪费治疗。\n关闭也意味着：星象后使用阳星合相、先天禀赋在 70% / 50% / 30% 以下（3 / 2 / 1 层）、星位合图第二目标低于 50%。\n开启：下方数值取代关闭守护阈值。范围治疗 = 3+ 名玩家低于该 HP，与 RSR 自身的范围治疗设置相同。守护模式始终使用自己的阈值。")]
	public bool UseCustomHPThreshold { get; set; } = false;

	[RotationConfig(CombatType.PvE, Name = "    > 星象后使用阳星合相", Parent = nameof(UseCustomHPThreshold), Tooltip =
		"在你按下星象后，下一个阳星合相会将其升级为星象阳星。")]
	public bool AutoUpgradeHoroscope { get; set; } = true;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "    > 王冠之贵妇：范围治疗（关闭守护）", Parent = nameof(UseCustomHPThreshold))]
	public float LadyOfHeals { get; set; } = 0.8f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "    > 星体爆炸：范围治疗（关闭守护）", Parent = nameof(UseCustomHPThreshold))]
	public float StellarDetonationHeal { get; set; } = 0.65f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "    > 星象：范围治疗，仅星象持有者（关闭守护）", Parent = nameof(UseCustomHPThreshold))]
	public float HoroscopeHeal { get; set; } = 0.8f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "    > 天星对立：范围治疗（关闭守护）", Parent = nameof(UseCustomHPThreshold))]
	public float CelestialOppositionHeal { get; set; } = 0.65f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "    > 阳星合相：范围治疗（关闭守护）", Parent = nameof(UseCustomHPThreshold))]
	public float HeliosConjunctionHeal { get; set; } = 0.65f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "    > 阳星：范围治疗（关闭守护）", Parent = nameof(UseCustomHPThreshold))]
	public float HeliosHeal { get; set; } = 0.6f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "    > 先天禀赋 3 层：低于", Parent = nameof(UseCustomHPThreshold))]
	public float EssentialDignityThird { get; set; } = 0.7f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "    > 先天禀赋 2 层：低于", Parent = nameof(UseCustomHPThreshold))]
	public float EssentialDignitySecond { get; set; } = 0.5f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "    > 先天禀赋 1 层：低于", Parent = nameof(UseCustomHPThreshold))]
	public float EssentialDignityLast { get; set; } = 0.3f;

	[Range(0, 1, ConfigUnitType.Percent)]
	[RotationConfig(CombatType.PvE, Name = "    > 星位合图第二目标：低于", Parent = nameof(UseCustomHPThreshold))]
	public float SynastryHeal { get; set; } = 0.5f;

	private bool AutoUpgradeHoroscopeValue => !UseCustomHPThreshold || AutoUpgradeHoroscope;
	private float EssentialDignityThirdValue => UseCustomHPThreshold ? EssentialDignityThird : 0.7f;
	private float EssentialDignitySecondValue => UseCustomHPThreshold ? EssentialDignitySecond : 0.5f;
	private float EssentialDignityLastValue => UseCustomHPThreshold ? EssentialDignityLast : 0.3f;
	private float SynastryHealValue => UseCustomHPThreshold ? SynastryHeal : 0.5f;

	#endregion

	#region DMU

	[RotationConfig(CombatType.PvE, Name = "[DMU] 实验性 accretio 补足", Tooltip =
		"按顺序补足 accretio 玩家：先治疗，土属性抗性下降 II 消失后补 DPS。\n等到除目标外的 3+ 名非坦克高于 30%，且 accretio 变化后 3 秒。\n占星：先天禀赋，先天用完后用福星 II。若最后的 accretio DPS 拥有你的宏观宇宙，则用微观宇宙补足（无 30% 检查）。\n在 DMU 中始终生效，即使此项关闭：一旦 accretio 玩家高于 50% 就停止群体治疗。")]
	public bool AccretionTopUp { get; set; } = false;

	#endregion

	#endregion

	#region Constants / Fields

	private const long DivinationFirst5sMs = 5_000;
	private const float BallparkPercent = 0.08f;
	private const float DivinationCombustRefreshSeconds = 11f;
	private const float MovementLeadSeconds = 0.5f;
	private const float MovementGraceSeconds = 0.3f;
	private const float MovementTimeThreshold = 1.0f;
	private const float CombustWorthRefreshSeconds = 15f;
	private const float LightspeedLocksSwiftcastSeconds = 18f;
	private const float SwiftcastLocksLightspeedSeconds = 3f;
	private const float LightspeedBurstLeadSeconds = 5f;

	private long _divinationUsedAtMs;
	private float _lastLightspeedUseCombatTime = float.MinValue;
	private float _lastSwiftcastUseCombatTime = float.MinValue;
	private DateTime _neutralSectStartedAt = DateTime.MinValue;
	private bool _neutralSectWasUp;
	private bool _lastWardMode;
	private readonly BeirutaRaidwide _raidwide = new();

	#endregion

	#region Burst / Opener

	private float DivinationOpenerSeconds => DivinationOpener switch
	{
		DivinationOpenerTiming.ZeroSeconds => 0f,
		DivinationOpenerTiming.OneGcd => 2.2f,
		DivinationOpenerTiming.TwoGcd => 5.1f,
		_ => 7.2f,
	};

	private bool IsOpen => InCombat && CombatTime < DivinationOpenerSeconds;

	private bool DivinationOpenerPassed => InCombat && !CombatElapsedLess(DivinationOpenerSeconds);

	private bool InFirst5sAfterDivination =>
		_divinationUsedAtMs != 0 &&
		Environment.TickCount64 - _divinationUsedAtMs < DivinationFirst5sMs;

	private bool OracleGatedByDivination => DelayOracleForAlignment && InFirst5sAfterDivination;

	private float DivIn =>
		DivinationPvE.Cooldown.CurrentCharges >= 1
			? 0f
			: DivinationPvE.Cooldown.RecastTimeRemainOneCharge;

	private float DivinationDueIn
	{
		get
		{
			if (!DivinationPvE.EnoughLevel)
			{
				return float.MaxValue;
			}

			var openerWait = InCombat ? MathF.Max(0f, DivinationOpenerSeconds - CombatTime) : DivinationOpenerSeconds;
			return MathF.Max(DivIn, openerWait);
		}
	}

	private bool BurstPrep => DivinationPvE.EnoughLevel && DivinationDueIn <= LightspeedBurstLeadSeconds;

	private bool BurstCardsAllowed => !DivinationPvE.EnoughLevel || HasDivination;

	private static bool IsPartyMedicated
	{
		get
		{
			foreach (var member in PartyMembers)
			{
				if (member != null && member.HasStatus(false, StatusID.Medicated))
				{
					return true;
				}
			}
			return false;
		}
	}

	private bool ShouldUsePotionInCombat =>
		UsePotion &&
		InCombat &&
		IsBurst &&
		!OpenerWeaveHold &&
		!(PotionTiming == PotTiming.TwoMinutes && CombatElapsedLess(30f)) &&
		(IsPartyMedicated || HasDivination || BurstPrep);

	private bool ShouldUseLightspeedForBurst =>
		IsBurst &&
		InCombat &&
		!HasLightspeed &&
		LightspeedPvE.EnoughLevel &&
		DivinationPvE.EnoughLevel &&
		(BurstPrep || InFirst5sAfterDivination);

	private bool DrawReadySoon(uint gcds) =>
		(AstralDrawPvE.EnoughLevel && AstralDrawPvE.Cooldown.WillHaveOneChargeGCD(gcds)) ||
		(UmbralDrawPvE.EnoughLevel && UmbralDrawPvE.Cooldown.WillHaveOneChargeGCD(gcds));

	private bool ShouldUseLord =>
		HasLord &&
		(HasDivination || !DivinationPvE.EnoughLevel);

	private bool TryPriorityWeaves(out IAction? act)
	{
		act = null;

		if (!InCombat)
		{
			return false;
		}

		if (IsBurst && DivinationOpenerPassed && DivinationPvE.CanUse(out act))
		{
			_divinationUsedAtMs = Environment.TickCount64;
			return true;
		}

		if (OpenerWeaveHold)
		{
			return false;
		}

		if (ShouldUseLightspeedForBurst && LightspeedPvE.CanUse(out act, usedUp: true))
		{
			return true;
		}

		if (ShouldUsePotionInCombat && UseBurstMedicine(out act))
		{
			return true;
		}

		if (BurstCardsAllowed && (TheBalancePvE.CanUse(out act) || TheSpearPvE.CanUse(out act)))
		{
			return true;
		}

		if (ShouldUseLord && LordOfCrownsPvE.CanUse(out act))
		{
			return true;
		}

		if (HasLady &&
			!HasDivination &&
			!AccretionGroupHealBlocked &&
			DrawReadySoon(1) &&
			LadyOfCrownsPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		if (TryDraw(out act))
		{
			return true;
		}

		if (!OracleGatedByDivination && OraclePvE.CanUse(out act))
		{
			return true;
		}

		act = null;
		return false;
	}

	private static bool HoldingDamageCard => HasBalance || HasSpear || HasLord;

	private bool TryDraw(out IAction? act)
	{
		act = null;
		return !HoldingDamageCard &&
			(AstralDrawPvE.CanUse(out act) || UmbralDrawPvE.CanUse(out act));
	}

	#endregion

	#region Lightspeed / Movement

	private bool MovingPastGrace => InCombat && IsMoving && MovingTime > MovementGraceSeconds;

	private bool HasSufficientMovement => InCombat && IsMoving && MovingTime > MovementTimeThreshold;

	private bool MovingPastLead => HasSufficientMovement && MovingTime > MovementTimeThreshold + MovementLeadSeconds;

	private bool ShouldHoldRaiseSwift =>
		(HasSwift || IsLastAction(ActionID.SwiftcastPvE)) &&
		MergedStatus.HasFlag(AutoStatus.Raise);

	private bool IsLightspeedLockingSwiftcastActive =>
		InCombat &&
		_lastLightspeedUseCombatTime > float.MinValue / 2 &&
		CombatTime - _lastLightspeedUseCombatTime <= LightspeedLocksSwiftcastSeconds;

	private bool IsSwiftcastLockingLightspeedActive =>
		InCombat &&
		_lastSwiftcastUseCombatTime > float.MinValue / 2 &&
		CombatTime - _lastSwiftcastUseCombatTime <= SwiftcastLocksLightspeedSeconds;

	private float LightspeedNextChargeIn =>
		LightspeedPvE.Cooldown.CurrentCharges >= LightspeedPvE.Cooldown.MaxCharges
			? 0f
			: LightspeedPvE.Cooldown.RecastTimeRemainOneCharge;

	private bool HoldLastLightspeedForDivination
	{
		get
		{
			if (!DivinationPvE.EnoughLevel ||
				DivinationDueIn > 60f ||
				BurstPrep ||
				LightspeedPvE.Cooldown.CurrentCharges != 1 ||
				HasLightspeed)
			{
				return false;
			}

			var lsMustBeBackBy = MathF.Max(0f, DivinationDueIn - LightspeedBurstLeadSeconds);
			return LightspeedNextChargeIn > lsMustBeBackBy;
		}
	}

	private void UpdateMovementCooldownTracking()
	{
		if (!InCombat)
		{
			_lastLightspeedUseCombatTime = float.MinValue;
			_lastSwiftcastUseCombatTime = float.MinValue;
			return;
		}

		if (IsLastAction(ActionID.LightspeedPvE))
		{
			_lastLightspeedUseCombatTime = CombatTime;
		}

		if (IsLastAction(ActionID.SwiftcastPvE))
		{
			_lastSwiftcastUseCombatTime = CombatTime;
		}
	}

	private bool LightspeedReadyForMovement =>
		LightspeedOtherCharge != LightspeedOtherChargeUsage.Manual &&
		MovingPastLead &&
		!HasLightspeed &&
		!HasSwift &&
		LightspeedPvE.EnoughLevel &&
		!HoldLastLightspeedForDivination &&
		!IsSwiftcastLockingLightspeedActive &&
		LightspeedPvE.CanUse(out _, usedUp: LightspeedPvE.Cooldown.CurrentCharges > 1);

	private bool LightspeedCapping =>
		LightspeedOtherCharge == LightspeedOtherChargeUsage.MovementAndCap &&
		InCombat &&
		!HasLightspeed &&
		LightspeedPvE.EnoughLevel &&
		LightspeedPvE.Cooldown.MaxCharges >= 2 &&
		LightspeedPvE.Cooldown.WillHaveXCharges(LightspeedPvE.Cooldown.MaxCharges, 5f);

	private bool SwiftcastReadyForMovement =>
		UseSwiftcastForMovement &&
		MovingPastLead &&
		!HasSwift &&
		!HasLightspeed &&
		SwiftcastPvE.EnoughLevel &&
		SwiftcastPvE.IsEnabled &&
		!SwiftcastPvE.Cooldown.IsCoolingDown &&
		!ShouldHoldRaiseSwift &&
		!IsLightspeedLockingSwiftcastActive;

	private bool MovementCombustDue(float expectedHPToLive12Seconds) =>
		EarlyDotRefreshWhenMoving &&
		HasSufficientMovement &&
		CurrentTarget != null &&
		CurrentTargetCombustMissingOrEnding(CombustWorthRefreshSeconds) &&
		CurrentTargetHasEnoughHpForCombust(expectedHPToLive12Seconds);

	private static IBattleChara? MovementAspectedBeneficTarget() =>
		FindLowest(SingleHealRange, static m => IsTankMember(m) && m.GetHealthRatio() < 1f && !HasAspectedBeneficFromSelf(m)) ??
		FindLowest(SingleHealRange, static m => m.GetHealthRatio() < 1f && !HasAspectedBeneficFromSelf(m));

	private bool HasCheaperMovementOption =>
		LightspeedReadyForMovement ||
		MovementCombustDue(GetExpectedHpToLive12Seconds()) ||
		(AspectedBeneficPvE.EnoughLevel && AspectedBeneficPvE.IsEnabled && MovementAspectedBeneficTarget() != null);

	private bool IsMovementPreferredNextGCD(IAction nextGCD)
	{
		if (nextGCD == null)
		{
			return false;
		}

		if (nextGCD.IsTheSameTo(false, AspectedBeneficPvE, MacrocosmosPvE))
		{
			return true;
		}

		return CanUseCurrentCombust(out var combustAct) && nextGCD == combustAct;
	}

	private bool ShouldUseSwiftcastForMovement(IAction nextGCD)
	{
		if (!SwiftcastReadyForMovement || IsLastAction(ActionID.SwiftcastPvE))
		{
			return false;
		}

		if (SwiftcastMovement == SwiftcastMovementPriority.HealOnly)
		{
			return !MergedStatus.HasFlag(AutoStatus.Raise) && HeliosGcdWanted;
		}

		if (IsMovementPreferredNextGCD(nextGCD))
		{
			return false;
		}

		return SwiftcastMovement == SwiftcastMovementPriority.First || !HasCheaperMovementOption;
	}

	private bool ShouldUseLightspeedForMovement(IAction nextGCD)
	{
		if (!LightspeedReadyForMovement ||
			IsLastAction(ActionID.LightspeedPvE) ||
			IsMovementPreferredNextGCD(nextGCD))
		{
			return false;
		}

		return !(SwiftcastMovement == SwiftcastMovementPriority.First && SwiftcastReadyForMovement);
	}

	private bool TryMovementGCD(float expectedHPToLive12Seconds, out IAction? act)
	{
		act = null;

		if (!MovingPastGrace || HasSwift || HasLightspeed || ShouldHoldRaiseSwift)
		{
			return false;
		}

		if ((SwiftcastMovement == SwiftcastMovementPriority.First && SwiftcastReadyForMovement) ||
			LightspeedReadyForMovement)
		{
			return false;
		}

		if (MovementCombustDue(expectedHPToLive12Seconds) &&
			CanUseCurrentCombust(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		if (MovementAspectedBeneficTarget() is { } target &&
			BeirutaAccretion.TryUseOn(AspectedBeneficPvE, target, out act))
		{
			return true;
		}

		act = null;
		return false;
	}

	#endregion

	#region Damage / DoT Helpers

	private bool CanUseCurrentCombust(out IAction? act, bool skipStatusProvideCheck = false)
	{
		if (CombustIiiPvE.EnoughLevel && CombustIiiPvE.CanUse(out act, skipStatusProvideCheck: skipStatusProvideCheck))
		{
			return true;
		}

		if (!CombustIiiPvE.EnoughLevel && CombustIiPvE.EnoughLevel && CombustIiPvE.CanUse(out act, skipStatusProvideCheck: skipStatusProvideCheck))
		{
			return true;
		}

		if (!CombustIiPvE.EnoughLevel && CombustPvE.EnoughLevel && CombustPvE.CanUse(out act, skipStatusProvideCheck: skipStatusProvideCheck))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool CanUseCurrentGravity(out IAction? act)
	{
		if (GravityIiPvE.EnoughLevel && GravityIiPvE.CanUse(out act))
		{
			return true;
		}

		if (!GravityIiPvE.EnoughLevel && GravityPvE.EnoughLevel && GravityPvE.CanUse(out act))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool CanUseCurrentMalefic(out IAction? act)
	{
		if (FallMaleficPvE.EnoughLevel && FallMaleficPvE.CanUse(out act))
		{
			return true;
		}

		if (!FallMaleficPvE.EnoughLevel && MaleficIvPvE.EnoughLevel && MaleficIvPvE.CanUse(out act))
		{
			return true;
		}

		if (!MaleficIvPvE.EnoughLevel && MaleficIiiPvE.EnoughLevel && MaleficIiiPvE.CanUse(out act))
		{
			return true;
		}

		if (!MaleficIiiPvE.EnoughLevel && MaleficIiPvE.EnoughLevel && MaleficIiPvE.CanUse(out act))
		{
			return true;
		}

		if (!MaleficIiPvE.Info.EnoughLevelAndQuest() && MaleficPvE.CanUse(out act))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool CurrentTargetCombustMissingOrEnding(float remainingSeconds)
	{
		if (CurrentTarget == null)
		{
			return false;
		}

		return
			(CombustIiiPvE.EnoughLevel &&
				(!CurrentTarget.HasStatus(true, StatusID.CombustIii) ||
				 CurrentTarget.WillStatusEnd(remainingSeconds, true, StatusID.CombustIii)))
			||
			(!CombustIiiPvE.EnoughLevel && CombustIiPvE.EnoughLevel &&
				(!CurrentTarget.HasStatus(true, StatusID.CombustIi) ||
				 CurrentTarget.WillStatusEnd(remainingSeconds, true, StatusID.CombustIi)))
			||
			(!CombustIiiPvE.EnoughLevel && !CombustIiPvE.EnoughLevel && CombustPvE.EnoughLevel &&
				(!CurrentTarget.HasStatus(true, StatusID.Combust) ||
				 CurrentTarget.WillStatusEnd(remainingSeconds, true, StatusID.Combust)));
	}

	private float GetExpectedHpToLive12Seconds()
	{
		if (Player == null)
		{
			return 0f;
		}

		var alive = 0;
		foreach (var member in PartyMembers)
		{
			if (!member.IsDead)
			{
				alive++;
			}
		}

		return BallparkPercent * Player.MaxHp * Math.Max(1, alive) * 12f;
	}

	private bool CurrentTargetHasEnoughHpForCombust(float expectedHpToLive12Seconds) =>
		CurrentTarget != null &&
		CurrentTarget.CurrentHp >= expectedHpToLive12Seconds;

	#endregion

	#region Healing Engine

	private const float SingleHealRange = 30f;
	private const float PartyHealRange = 20f;
	private const float HeliosRange = 15f;
	private const int AoeInjuredCount = 3;
	private const float CriticalHp = 0.3f;
	private const float CapTankHp = 0.9f;
	private const float NeutralSectTankHp = 0.9f;
	private const float UndeadReleaseSeconds = 1f;
	private const float EarthlyDominanceGateSeconds = 3f;
	private const float FreshMitigationSeconds = 6f;
	private const float RampartDuration = 20f;
	private const float BigMitigationDuration = 15f;
	private const float LadyPotency = 400f;
	private const float HoroscopeHeliosPotency = 400f;
	private const float StellarDetonationPotency = 720f;
	private const float OppositionDirectPotency = 400f;
	private const float OppositionHotCountedPotency = 100f * BeirutaHealModel.HotCreditTicks;
	private const float OppositionCountedPotency = OppositionDirectPotency + OppositionHotCountedPotency;
	private const float HeliosPotency = 400f;
	private const float HeliosWardOffCap = 0.6f;
	private const float ConjunctionDirectPotency = 250f;
	private const float ConjunctionHotCountedPotency = 175f * BeirutaHealModel.HotCreditTicks;
	private const float ConjunctionCountedPotency = ConjunctionDirectPotency + ConjunctionHotCountedPotency;
	private const float NeutralSectBoost = 1.2f;

	private static readonly StatusID[] FullInvulnStatus =
	[
		StatusID.HallowedGround,
		StatusID.HallowedGround_1302,
		StatusID.Superbolide,
	];

	private static readonly StatusID[] UndeadStatus =
	[
		StatusID.Holmgang_409,
		StatusID.WalkingDead,
	];

	private static readonly StatusID[] TankBigMitigationStatus =
	[
		StatusID.Rampart,
		StatusID.Rampart_1191,
		StatusID.Sentinel,
		StatusID.Guardian,
		StatusID.Vengeance,
		StatusID.Damnation,
		StatusID.ShadowWall,
		StatusID.ShadowedVigil,
		StatusID.Nebula,
		StatusID.GreatNebula,
	];

	private static readonly StatusID[] HeliosHotStatus =
	[
		StatusID.HeliosConjunction,
		StatusID.AspectedHelios,
	];

	private static readonly StatusID[] MacrocosmosStatus =
	[
		StatusID.Macrocosmos,
		StatusID.Macrocosmos_3104,
		StatusID.Macrocosmos_3989,
	];

	private static bool CanRunHealEngine => Service.Config.AutoHeal && InCombat;

	private static bool AccretionGroupHealBlocked => BeirutaAccretion.GroupHealBlocked(PartyMembers);

	private static bool IsTankMember(IBattleChara member) => member.IsJobCategory(JobRole.Tank);

	private static bool IsSelf(IBattleChara member) => member.GameObjectId == Player?.GameObjectId;

	private static bool IsHealBlocked(IBattleChara member) =>
		member.HasStatus(false, FullInvulnStatus) ||
		member.HasStatus(false, StatusID.LivingDead) ||
		(member.HasStatus(false, UndeadStatus) && member.StatusTime(false, UndeadStatus) > UndeadReleaseSeconds);

	private static bool IsJustOffUndead(IBattleChara member) =>
		member.HasStatus(false, UndeadStatus) &&
		member.StatusTime(false, UndeadStatus) <= UndeadReleaseSeconds;

	private static bool HasFreshBigMitigation(IBattleChara member)
	{
		foreach (var status in TankBigMitigationStatus)
		{
			if (!member.HasStatus(false, status))
			{
				continue;
			}

			var duration = status is StatusID.Rampart or StatusID.Rampart_1191 ? RampartDuration : BigMitigationDuration;
			if (duration - member.StatusTime(false, status) <= FreshMitigationSeconds)
			{
				return true;
			}
		}

		return false;
	}

	private static bool IsFreshMitigatingTank(IBattleChara member) =>
		IsTankMember(member) &&
		!IsHealBlocked(member) &&
		HasFreshBigMitigation(member);

	private float LandingHotPotency(IBattleChara member)
	{
		var potency = 0f;

		if (IsHealableInRange(member, PartyHealRange) &&
			!member.HasStatus(false, StatusID.Opposition) &&
			BeirutaHealWindow.OgcdJustUsed(CelestialOppositionPvE))
		{
			potency += OppositionHotCountedPotency;
		}

		if (IsHealableInRange(member, HeliosRange) &&
			!member.HasStatus(false, HeliosHotStatus) &&
			BeirutaHealWindow.GcdJustUsed(ActionID.AspectedHeliosPvE, ActionID.HeliosConjunctionPvE))
		{
			potency += ConjunctionHotCountedPotency;
		}

		return potency;
	}

	private float EffectiveHpRatio(IBattleChara member) =>
		BeirutaHealModel.EffectiveHpRatio(member, WardMode, LandingHotPotency(member));

	private bool CountsAsInjured(IBattleChara member, float threshold) =>
		member.GetHealthRatio() < BeirutaHealModel.AlwaysInjuredHp ||
		EffectiveHpRatio(member) < threshold;

	private static bool IsHealableInRange(IBattleChara? member, float range) =>
		member != null &&
		!member.IsDead &&
		member.DistanceToPlayer() <= range;

	private int CountInjured(float range, float threshold)
	{
		var count = 0;
		foreach (var member in PartyMembers)
		{
			if (IsHealableInRange(member, range) && !IsHealBlocked(member) && CountsAsInjured(member, threshold))
			{
				count++;
			}
		}
		return count;
	}

	private static bool AnyCritical(float range)
	{
		foreach (var member in PartyMembers)
		{
			if (IsHealableInRange(member, range) && !IsHealBlocked(member) && member.GetHealthRatio() < CriticalHp)
			{
				return true;
			}
		}
		return false;
	}

	private bool AoeNeeded(float range, float threshold) => CountInjured(range, threshold) >= AoeInjuredCount;

	private int CountInjuredWithHoroscope(float threshold)
	{
		var count = 0;
		foreach (var member in PartyMembers)
		{
			if (member != null &&
				!member.IsDead &&
				!IsHealBlocked(member) &&
				member.HasStatus(true, StatusID.HoroscopeHelios) &&
				CountsAsInjured(member, threshold))
			{
				count++;
			}
		}
		return count;
	}

	private static bool PartyBigHealSoon
	{
		get
		{
			foreach (var member in PartyMembers)
			{
				if (member == null || member.IsDead)
				{
					continue;
				}

				if (member.HasStatus(false, StatusID.GiantDominance) ||
					member.HasStatus(false, MacrocosmosStatus) ||
					(member.HasStatus(false, StatusID.EarthlyDominance) &&
					 member.StatusTime(false, StatusID.EarthlyDominance) < EarthlyDominanceGateSeconds))
				{
					return true;
				}
			}
			return false;
		}
	}

	private static bool HoldAoe => AccretionGroupHealBlocked || (PartyBigHealSoon && !AnyCritical(PartyHealRange));

	private static IBattleChara? FindLowest(float range, Func<IBattleChara, bool> filter)
	{
		IBattleChara? best = null;
		foreach (var member in PartyMembers)
		{
			if (!IsHealableInRange(member, range) || IsHealBlocked(member) || !filter(member))
			{
				continue;
			}

			if (best == null || member.GetHealthRatio() < best.GetHealthRatio())
			{
				best = member;
			}
		}
		return best;
	}

	private static IBattleChara? EnemyAggroTank
	{
		get
		{
			var aggroId = CurrentTarget?.TargetObject?.GameObjectId;
			if (aggroId == null)
			{
				return null;
			}

			foreach (var member in PartyMembers)
			{
				if (member.GameObjectId == aggroId && IsTankMember(member))
				{
					return member;
				}
			}
			return null;
		}
	}

	private static IBattleChara? MainTank => EnemyAggroTank ?? FindLowest(SingleHealRange, static m => IsTankMember(m));

	private static float HealBoost => HasNeutralSect ? NeutralSectBoost : 1f;

	private float AoeThreshold(float potency, float customWardOff, float wardOffCap = 1f) =>
		BeirutaHealModel.Threshold(potency, HealBoost, WardMode, UseCustomHPThreshold, customWardOff, PartyMembers, wardOffCap);

	private float DirectPartThreshold(float directPotency, float countedPotency, float customWardOff) =>
		WardMode
			? BeirutaHealModel.RoundToFive(BeirutaHealModel.FullUseHp(directPotency, HealBoost))
			: AoeThreshold(countedPotency, customWardOff);

	private float LadyHp => AoeThreshold(LadyPotency, LadyOfHeals);

	private float StellarHp => AoeThreshold(StellarDetonationPotency, StellarDetonationHeal);

	private float HoroscopeHp => AoeThreshold(HoroscopeHeliosPotency, HoroscopeHeal);

	private float OppositionHp => DirectPartThreshold(OppositionDirectPotency, OppositionCountedPotency, CelestialOppositionHeal);

	private float HeliosHp => AoeThreshold(HeliosPotency, HeliosHeal, HeliosWardOffCap);

	private float ConjunctionHp => DirectPartThreshold(ConjunctionDirectPotency, ConjunctionCountedPotency, HeliosConjunctionHeal);

	private static bool AoeHealGcdPending =>
		BeirutaHealWindow.GcdJustUsed(ActionID.HeliosPvE, ActionID.AspectedHeliosPvE, ActionID.HeliosConjunctionPvE);

	private static bool PartyHasHeliosHot
	{
		get
		{
			if (BeirutaHealWindow.GcdJustUsed(ActionID.AspectedHeliosPvE, ActionID.HeliosConjunctionPvE))
			{
				return true;
			}

			var total = 0;
			var withHot = 0;
			foreach (var member in PartyMembers)
			{
				if (!IsHealableInRange(member, HeliosRange))
				{
					continue;
				}

				total++;
				if (member.HasStatus(true, HeliosHotStatus))
				{
					withHot++;
				}
			}
			return total > 0 && withHot * 2 >= total;
		}
	}

	private static int CountWithoutNeutralSectShield(float range)
	{
		var count = 0;
		foreach (var member in PartyMembers)
		{
			if (IsHealableInRange(member, range) && !member.HasStatus(true, StatusID.NeutralSect_1921))
			{
				count++;
			}
		}
		return count;
	}

	private bool EssentialDignityReady =>
		EssentialDignityPvE.EnoughLevel &&
		EssentialDignityPvE.IsEnabled &&
		EssentialDignityPvE.Cooldown.HasOneCharge;

	private float EssentialDignityThreshold => EssentialDignityPvE.Cooldown.CurrentCharges switch
	{
		>= 3 => EssentialDignityThirdValue,
		2 => EssentialDignitySecondValue,
		_ => EssentialDignityLastValue,
	};

	private bool AoeOgcdHealReady =>
		(HasLady && LadyOfCrownsPvE.IsEnabled) ||
		HasGiantDominance ||
		HasHoroscopeHelios ||
		(CelestialOppositionPvE.EnoughLevel && CelestialOppositionPvE.IsEnabled && !CelestialOppositionPvE.Cooldown.IsCoolingDown);

	private static bool HasHoroscopeHelios => StatusHelper.PlayerHasStatus(true, StatusID.HoroscopeHelios);

	private static bool HasHoroscope => StatusHelper.PlayerHasStatus(true, StatusID.Horoscope);

	#endregion

	#region Macrocosmos Signal

	private const float SignalFreshSeconds = 5f;
	private const float SynastryDuration = 20f;
	private const float IntersectionDuration = 30f;
	private const float MacrocosmosReserveSeconds = 30f;

	private static bool PlayerStatusFresh(StatusID status, float duration) =>
		StatusHelper.PlayerHasStatus(true, status) &&
		StatusHelper.PlayerStatusTime(true, status) > duration - SignalFreshSeconds;

	private bool MacrocosmosSignalActive =>
		(SignalSurecast && StatusHelper.PlayerHasStatus(true, StatusID.Surecast)) ||
		(SignalSprint && StatusHelper.PlayerHasStatus(true, StatusID.Sprint)) ||
		(SignalSynastry && PlayerStatusFresh(StatusID.Synastry, SynastryDuration)) ||
		(SignalIntersection && PlayerStatusFresh(StatusID.Intersection, IntersectionDuration));

	private bool MacrocosmosReadySoon =>
		MacrocosmosPvE.EnoughLevel &&
		MacrocosmosPvE.Cooldown.WillHaveOneCharge(MacrocosmosReserveSeconds);

	private bool TryMacrocosmosSignal(out IAction? act)
	{
		act = null;
		return MacrocosmosSignalActive &&
			!HasMacrocosmos &&
			BeirutaAccretion.MicrocosmosSafe(PartyMembers) &&
			MacrocosmosPvE.CanUse(out act, skipAoeCheck: true);
	}

	#endregion

	#region Single-Target Helpers

	private static bool HasCelestialIntersection(IBattleChara target) => target.HasStatus(true, StatusID.Intersection);

	private static bool HasAspectedBeneficFromSelf(IBattleChara target) => target.HasStatus(true, StatusID.AspectedBenefic);

	private bool IntersectionAllowedOn(IBattleChara target) =>
		!HasCelestialIntersection(target) &&
		!(SignalIntersection && IsSelf(target)) &&
		!(SignalIntersection && MacrocosmosReadySoon && CelestialIntersectionPvE.Cooldown.CurrentCharges < 2);

	private bool TryIntersectionOn(IBattleChara target, out IAction? act)
	{
		act = null;
		return IntersectionAllowedOn(target) &&
			BeirutaAccretion.TryUseOn(CelestialIntersectionPvE, target, out act, usedUp: true);
	}

	private bool TryExaltationOn(IBattleChara target, out IAction? act)
	{
		act = null;
		return !target.HasStatus(true, StatusID.Exaltation) &&
			BeirutaAccretion.TryUseOn(ExaltationPvE, target, out act);
	}

	private bool TryTankMitigation(IBattleChara? tank, out IAction? act)
	{
		act = null;

		if (tank == null || !IsTankMember(tank) || IsHealBlocked(tank) || !IsHealableInRange(tank, SingleHealRange))
		{
			return false;
		}

		return TryIntersectionOn(tank, out act) || TryExaltationOn(tank, out act);
	}

	private bool TryRaidwideIntersection(out IAction? act)
	{
		act = null;
		var target = FindLowest(SingleHealRange, m => !IsTankMember(m) && IntersectionAllowedOn(m));
		return target != null && TryIntersectionOn(target, out act);
	}

	private bool TryEssentialDignityOn(IBattleChara target, out IAction? act) =>
		BeirutaAccretion.TryUseOn(EssentialDignityPvE, target, out act, usedUp: true);

	#endregion

	#region Countdown Logic

	private const long CountdownResponseDelayMs = 1_000;
	private long _countdownStartedAtMs;
	private long _countdownLastSeenMs;
	private float _countdownLastRemain;

	private bool CountdownDelayPassed(float remainTime)
	{
		var now = Environment.TickCount64;

		if (_countdownStartedAtMs == 0 ||
			now - _countdownLastSeenMs > 500 ||
			remainTime > _countdownLastRemain + 0.5f)
		{
			_countdownStartedAtMs = now;
		}

		_countdownLastSeenMs = now;
		_countdownLastRemain = remainTime;

		return now - _countdownStartedAtMs >= CountdownResponseDelayMs;
	}

	private const float OpenerBuffCountdownSeconds = 0.35f;
	private const long OpenerWeaveHoldMs = 3_500;

	private long _openerBuffSentMs;

	private bool OpenerWeaveHold =>
		_openerBuffSentMs != 0 &&
		Environment.TickCount64 - _openerBuffSentMs < OpenerWeaveHoldMs &&
		!IsLastGCD(true, CombustIiiPvE, CombustIiPvE, CombustPvE);

	private bool TryOpenerDivination(float remainTime, out IAction? act)
	{
		act = null;

		if (DivinationOpener != DivinationOpenerTiming.ZeroSeconds ||
			!IsBurst ||
			remainTime >= OpenerBuffCountdownSeconds ||
			ECommons.GameHelpers.Player.Object is not { IsCasting: false } ||
			!DivinationPvE.CanUse(out act, skipTTKCheck: true))
		{
			return false;
		}

		_openerBuffSentMs = Environment.TickCount64;
		_divinationUsedAtMs = _openerBuffSentMs;
		return true;
	}

	protected override IAction? CountDownAction(float remainTime)
	{
		if (WardMode)
		{
			BeirutaWard.SetWardMode(this, false);
		}

		if (!CountdownDelayPassed(remainTime))
		{
			return null;
		}

		if (remainTime < MaleficPvE.Info.CastTime + CountDownAhead && MaleficPvE.CanUse(out var act))
		{
			return act;
		}

		if (TryOpenerDivination(remainTime, out act))
		{
			return act;
		}

		if (remainTime < 3f &&
			UsePotion &&
			PotionTiming == PotTiming.Opener &&
			UseBurstMedicine(out act))
		{
			return act;
		}

		if (EarthlyStarMode == EarthlyStarUsage.OnCooldown &&
			remainTime < UseEarthlyStarTime &&
			EarthlyStarPvE.CanUse(out act, skipTTKCheck: true))
		{
			return act;
		}

		if (TryCountdownShield(remainTime, out act))
		{
			return act;
		}

		return remainTime < 30 && !HoldingDamageCard && AstralDrawPvE.CanUse(out act)
			? act
			: base.CountDownAction(remainTime);
	}

	private bool TryCountdownShield(float remainTime, out IAction? act)
	{
		act = null;

		switch (CountdownShield)
		{
			case CountdownShieldStrategy.TankAspectedBeneficIntersection:
				if (BeirutaWard.StanceTank(PartyMembers, SingleHealRange) is not { } tank)
				{
					return false;
				}

				if (remainTime is < 5.5f and > 4.5f &&
					!HasAspectedBeneficFromSelf(tank) &&
					BeirutaAccretion.TryUseOn(AspectedBeneficPvE, tank, out act))
				{
					return true;
				}

				return remainTime is < 5f and > 2f && TryIntersectionOn(tank, out act);

			case CountdownShieldStrategy.NeutralSectHeliosConjunction:
				if (remainTime is < 9f and > 7f && !HasNeutralSect && NeutralSectPvE.CanUse(out act))
				{
					return true;
				}

				return remainTime is < 7f and > 4.5f && HasNeutralSect && !NeutralSectHeliosDone && TryHeliosGCD(true, out act);

			default:
				return false;
		}
	}

	#endregion

	#region Healing Abilities

	private bool TryHealAbility(out IAction? act)
	{
		act = null;

		if (!CanRunHealEngine)
		{
			return false;
		}

		var undeadTank = FindLowest(SingleHealRange, static m => IsTankMember(m) && IsJustOffUndead(m));
		if (undeadTank != null && TryEssentialDignityOn(undeadTank, out act))
		{
			return true;
		}

		var critical = FindLowest(SingleHealRange, static m => m.GetHealthRatio() < CriticalHp);
		if (critical != null && TryEssentialDignityOn(critical, out act))
		{
			return true;
		}

		if (_raidwide.Coming && TryRaidwideIntersection(out act))
		{
			return true;
		}

		foreach (var member in PartyMembers)
		{
			if (IsFreshMitigatingTank(member) && TryTankMitigation(member, out act))
			{
				return true;
			}
		}

		if (CelestialIntersectionPvE.EnoughLevel &&
			CelestialIntersectionPvE.Cooldown.MaxCharges >= 2 &&
			CelestialIntersectionPvE.Cooldown.CurrentCharges >= CelestialIntersectionPvE.Cooldown.MaxCharges &&
			MainTank is { } capTank &&
			capTank.GetHealthRatio() < CapTankHp &&
			TryIntersectionOn(capTank, out act))
		{
			return true;
		}

		var edThreshold = EssentialDignityThreshold;
		var edTank = FindLowest(SingleHealRange, m => IsTankMember(m) && EffectiveHpRatio(m) < edThreshold);
		if (edTank != null && TryEssentialDignityOn(edTank, out act))
		{
			return true;
		}

		if (!AccretionGroupHealBlocked)
		{
			if (AoeNeeded(PartyHealRange, LadyHp) &&
				LadyOfCrownsPvE.CanUse(out act, skipAoeCheck: true))
			{
				return true;
			}

			if (HasGiantDominance &&
				AoeNeeded(PartyHealRange, StellarHp) &&
				StellarDetonationPvE.CanUse(out act, skipAoeCheck: true))
			{
				return true;
			}
		}

		if (!HoldAoe)
		{
			if (HasHoroscopeHelios &&
				CountInjuredWithHoroscope(HoroscopeHp) >= AoeInjuredCount &&
				HoroscopePvE_16558.CanUse(out act, skipAoeCheck: true))
			{
				return true;
			}

			if (AoeNeeded(PartyHealRange, OppositionHp) &&
				CelestialOppositionPvE.CanUse(out act, skipAoeCheck: true))
			{
				return true;
			}
		}

		if (!AoeNeeded(PartyHealRange, LadyHp))
		{
			var topUp = FindLowest(SingleHealRange, m => EffectiveHpRatio(m) < edThreshold);
			if (topUp != null && TryEssentialDignityOn(topUp, out act))
			{
				return true;
			}
		}

		if (NonTankTopUp is { } nonTank && TryEssentialDignityOn(nonTank, out act))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool TrySynastryPairing(IAction nextGCD, out IAction? act)
	{
		act = null;

		if (SignalSynastry ||
			HasSynastry ||
			nextGCD == null ||
			!nextGCD.IsTheSameTo(false, BeneficIiPvE))
		{
			return false;
		}

		var healTargetId = BeneficIiPvE.Target.Target?.GameObjectId;
		var threshold = SynastryHealValue;
		var bond =
			FindLowest(SingleHealRange, m => IsTankMember(m) && m.GameObjectId != healTargetId && m.GetHealthRatio() < threshold) ??
			FindLowest(SingleHealRange, m => m.GameObjectId != healTargetId && m.GetHealthRatio() < threshold);

		return bond != null && BeirutaAccretion.TryUseOn(SynastryPvE, bond, out act);
	}

	#endregion

	#region Utility Cards

	private const float UtilityCardTankHp = 0.7f;
	private const uint UtilityCardDumpGcds = 2;

	private bool UtilityCardsHeld => IsOpen || HasDivination || OpenerWeaveHold;

	private static bool HasCardStatus(IBattleChara member) =>
		member.HasStatus(false, StatusID.TheBole_3890, StatusID.TheSpire_3892, StatusID.TheEwer_3891, StatusID.TheArrow_3888);

	private bool TryArrowBeforeHelios(IAction nextGCD, out IAction? act)
	{
		act = null;

		if (!HasArrow ||
			IsOpen ||
			OpenerWeaveHold ||
			nextGCD == null ||
			!nextGCD.IsTheSameTo(false, HeliosConjunctionPvE, AspectedHeliosPvE, HeliosPvE) ||
			Player is not { } self ||
			self.HasStatus(true, StatusID.TheArrow_3888))
		{
			return false;
		}

		return BeirutaAccretion.TryUseOn(TheArrowPvE, self, out act);
	}

	private bool TryUtilityCards(out IAction? act)
	{
		act = null;

		if (!InCombat || UtilityCardsHeld)
		{
			return false;
		}

		if (HasBole || HasSpire)
		{
			var card = HasBole ? TheBolePvE : TheSpirePvE;

			var target =
				FindLowest(SingleHealRange, static m => IsTankMember(m) && !HasCardStatus(m) && (HasFreshBigMitigation(m) || m.GetHealthRatio() < UtilityCardTankHp)) ??
				(_raidwide.Coming ? FindLowest(SingleHealRange, static m => !IsTankMember(m) && !HasCardStatus(m)) : null);

			if (target == null && DrawReadySoon(UtilityCardDumpGcds) && MainTank is { } tank && !HasCardStatus(tank))
			{
				target = tank;
			}

			if (target != null && BeirutaAccretion.TryUseOn(card, target, out act))
			{
				return true;
			}
		}

		if (HasEwer)
		{
			var target =
				FindLowest(SingleHealRange, static m => IsTankMember(m) && m.GetHealthRatio() < 1f && !HasCardStatus(m)) ??
				FindLowest(SingleHealRange, static m => m.GetHealthRatio() < 1f && !HasCardStatus(m));

			if (target != null && BeirutaAccretion.TryUseOn(TheEwerPvE, target, out act))
			{
				return true;
			}
		}

		act = null;
		return false;
	}

	#endregion

	#region oGCD Logic

	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		UpdateMovementCooldownTracking();

		if (TryPriorityWeaves(out act) ||
			TryAccretionAbility(out act) ||
			TryHealAbility(out act) ||
			TrySynastryPairing(nextGCD, out act) ||
			TryArrowBeforeHelios(nextGCD, out act))
		{
			return true;
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.CelestialIntersectionPvE)]
	protected override bool DefenseAreaAbility(IAction nextGCD, out IAction? act)
	{
		if (TryRaidwideIntersection(out act))
		{
			return true;
		}

		return base.DefenseAreaAbility(nextGCD, out act);
	}

	[RotationDesc(ActionID.CelestialIntersectionPvE, ActionID.ExaltationPvE)]
	protected override bool DefenseSingleAbility(IAction nextGCD, out IAction? act)
	{
		var tank = FindLowest(SingleHealRange, static m => IsFreshMitigatingTank(m)) ?? MainTank;
		if (TryTankMitigation(tank, out act))
		{
			return true;
		}

		return base.DefenseSingleAbility(nextGCD, out act);
	}

	protected override bool GeneralAbility(IAction nextGCD, out IAction? act)
	{
		if (StatusHelper.PlayerHasStatus(true, StatusID.Suntouched) &&
			StatusHelper.PlayerWillStatusEndGCD(3, 0, true, StatusID.Suntouched) &&
			SunSignPvE.CanUse(out act, skipAoeCheck: true, skipTTKCheck: true))
		{
			return true;
		}

		if (TryUtilityCards(out act))
		{
			return true;
		}

		return base.GeneralAbility(nextGCD, out act);
	}

	[RotationDesc(
		ActionID.DivinationPvE,
		ActionID.LightspeedPvE,
		ActionID.TheBalancePvE,
		ActionID.TheSpearPvE,
		ActionID.LordOfCrownsPvE,
		ActionID.AstralDrawPvE,
		ActionID.UmbralDrawPvE,
		ActionID.OraclePvE,
		ActionID.EarthlyStarPvE,
		ActionID.SwiftcastPvE)]
	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		UpdateMovementCooldownTracking();

		if (TryPriorityWeaves(out act))
		{
			return true;
		}

		if (InCombat)
		{
			if (ShouldUseSwiftcastForMovement(nextGCD) && SwiftcastPvE.CanUse(out act))
			{
				return true;
			}

			if (ShouldUseLightspeedForMovement(nextGCD) &&
				LightspeedPvE.CanUse(out act, usedUp: LightspeedPvE.Cooldown.CurrentCharges > 1))
			{
				return true;
			}

			if (EarthlyStarMode == EarthlyStarUsage.OnCooldown &&
				IsBurst &&
				!OpenerWeaveHold &&
				!HasGiantDominance &&
				!HasEarthlyDominance &&
				EarthlyStarPvE.CanUse(out act))
			{
				return true;
			}

			if (LightspeedCapping && LightspeedPvE.CanUse(out act))
			{
				return true;
			}
		}

		return base.AttackAbility(nextGCD, out act);
	}

	#endregion

	#region Accretion Top Up

	private static bool MicrocosmosFillsAccretion(IBattleChara target) =>
		!target.IsJobCategory(JobRole.Healer) &&
		HasMacrocosmos &&
		target.HasStatus(false, MacrocosmosStatus) &&
		BeirutaAccretion.MicrocosmosSafe(PartyMembers);

	private bool TryAccretionAbility(out IAction? act)
	{
		act = null;

		if (!AccretionTopUp)
		{
			return false;
		}

		if (BeirutaAccretion.FindTarget(PartyMembers, requireSafeParty: false) is { } last &&
			MicrocosmosFillsAccretion(last))
		{
			return MicrocosmosPvE.CanUse(out act, skipAoeCheck: true);
		}

		var target = BeirutaAccretion.FindTarget(PartyMembers);
		return target != null && BeirutaAccretion.TryUseOn(EssentialDignityPvE, target, out act, usedUp: true);
	}

	protected override bool EmergencyGCD(IAction? nextGCD, out IAction? act)
	{
		var target = AccretionTopUp ? BeirutaAccretion.FindTarget(PartyMembers) : null;
		if (target != null &&
			!MicrocosmosFillsAccretion(target) &&
			!HasSwift &&
			!EssentialDignityReady &&
			BeirutaAccretion.TryUseOn(BeneficIiPvE, target, out act))
		{
			return true;
		}

		return base.EmergencyGCD(nextGCD, out act);
	}

	#endregion

	#region Neutral Sect / Horoscope

	private void TrackNeutralSect()
	{
		var up = HasNeutralSect;
		if (up && !_neutralSectWasUp)
		{
			_neutralSectStartedAt = DateTime.Now;
		}

		_neutralSectWasUp = up;
	}

	private bool NeutralSectHeliosDone =>
		BeirutaHealWindow.UsedSince(_neutralSectStartedAt, ActionID.HeliosConjunctionPvE, ActionID.AspectedHeliosPvE);

	private bool TryHeliosGCD(bool withHot, out IAction? act)
	{
		if (withHot)
		{
			if (HeliosConjunctionPvE.EnoughLevel &&
				HeliosConjunctionPvE.CanUse(out act, skipStatusProvideCheck: true, skipAoeCheck: true))
			{
				return true;
			}

			if (!HeliosConjunctionPvE.EnoughLevel &&
				AspectedHeliosPvE.CanUse(out act, skipStatusProvideCheck: true, skipAoeCheck: true))
			{
				return true;
			}
		}

		if (HeliosPvE.CanUse(out act, skipAoeCheck: true))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool TryHoroscopeUpgradeGCD(out IAction? act)
	{
		act = null;
		return AutoUpgradeHoroscopeValue &&
			HasHoroscope &&
			!HasHoroscopeHelios &&
			!AoeHealGcdPending &&
			TryHeliosGCD(!PartyHasHeliosHot, out act);
	}

	private bool TryNeutralSectHeliosGCD(out IAction? act)
	{
		act = null;
		return HasNeutralSect &&
			!NeutralSectHeliosDone &&
			!AccretionGroupHealBlocked &&
			CountWithoutNeutralSectShield(HeliosRange) >= BeirutaWard.UnshieldedPartyCount &&
			TryHeliosGCD(true, out act);
	}

	#endregion

	#region GCD Logic

	private IBattleChara? NonTankTopUp =>
		WardMode && BeirutaWard.NonTanksShielded(PartyMembers, SingleHealRange)
			? BeirutaHealModel.NonTankTopUpTarget(PartyMembers, SingleHealRange, EffectiveHpRatio, static m => IsHealBlocked(m), AoeInjuredCount)
			: null;
	private bool TryHealGCD(out IAction? act)
	{
		act = null;

		if (!CanRunHealEngine)
		{
			return false;
		}

		if (!EssentialDignityReady &&
			FindLowest(SingleHealRange, static m => BeirutaCritical.ForGcd(m, CriticalHp)) is { } critical &&
			BeirutaAccretion.TryUseOn(BeneficIiPvE.EnoughLevel ? BeneficIiPvE : BeneficPvE, critical, out act))
		{
			return true;
		}

		if (HasNeutralSect &&
			MainTank is { } tank &&
			tank.GetHealthRatio() < NeutralSectTankHp &&
			!tank.HasStatus(true, StatusID.NeutralSect_1921) &&
			BeirutaAccretion.TryUseOn(AspectedBeneficPvE, tank, out act))
		{
			return true;
		}

		if (HeliosGcdWanted && TryHeliosGCD(!PartyHasHeliosHot, out act))
		{
			return true;
		}

		if (NonTankTopUp is { } topUp &&
			!EssentialDignityReady &&
			BeirutaAccretion.TryUseOn(BeneficIiPvE.EnoughLevel ? BeneficIiPvE : BeneficPvE, topUp, out act))
		{
			return true;
		}

		act = null;
		return false;
	}

	private bool HeliosGcdWanted
	{
		get
		{
			if (!CanRunHealEngine ||
				(WardMode ? AccretionGroupHealBlocked : HoldAoe) ||
				AoeHealGcdPending)
			{
				return false;
			}

			var aoeNeeded = AoeNeeded(HeliosRange, PartyHasHeliosHot ? HeliosHp : ConjunctionHp);
			var aoeEmergency =
				AoeNeeded(HeliosRange, 0f) ||
				(AnyCritical(HeliosRange) && aoeNeeded);

			return aoeEmergency || (aoeNeeded && (WardMode || !AoeOgcdHealReady));
		}
	}


	[RotationDesc(ActionID.HeliosConjunctionPvE)]
	protected override bool DefenseAreaGCD(out IAction? act)
	{
		if (!ShouldHoldRaiseSwift && TryNeutralSectHeliosGCD(out act))
		{
			return true;
		}

		return base.DefenseAreaGCD(out act);
	}

	[RotationDesc(ActionID.AscendPvE)]
	protected override bool RaiseGCD(out IAction? act)
	{
		if (AscendPvE.CanUse(out act))
		{
			return true;
		}

		return base.RaiseGCD(out act);
	}

	protected override bool GeneralGCD(out IAction? act)
	{
		UpdateMovementCooldownTracking();

		if (ShouldHoldRaiseSwift)
		{
			return base.GeneralGCD(out act);
		}

		if (TryMacrocosmosSignal(out act) ||
			TryNeutralSectHeliosGCD(out act) ||
			TryHoroscopeUpgradeGCD(out act) ||

			TryHealGCD(out act) ||
			CanUseCurrentGravity(out act))
		{
			return true;
		}

		var expectedHPToLive12Seconds = GetExpectedHpToLive12Seconds();

		if (HasDivination &&
			InCombat &&
			StatusHelper.PlayerStatusTime(true, StatusID.Divination) <= 5f &&
			CurrentTargetCombustMissingOrEnding(DivinationCombustRefreshSeconds) &&
			CurrentTargetHasEnoughHpForCombust(expectedHPToLive12Seconds) &&
			CanUseCurrentCombust(out act, skipStatusProvideCheck: true))
		{
			return true;
		}

		if (CurrentTargetHasEnoughHpForCombust(expectedHPToLive12Seconds) && CanUseCurrentCombust(out act))
		{
			return true;
		}

		if (TryMovementGCD(expectedHPToLive12Seconds, out act) || CanUseCurrentMalefic(out act))
		{
			return true;
		}

		return base.GeneralGCD(out act);
	}

	#endregion

	#region Overrides

	protected override void UpdateInfo()
	{
		BeirutaWard.Track(this, WardMode, ref _lastWardMode);
		_raidwide.Track(InCombat, PartyMembers);
		TrackNeutralSect();
		base.UpdateInfo();
	}

	public override void OnTerritoryChanged()
	{
		if (WardMode)
		{
			BeirutaWard.SetWardMode(this, false);
		}

		base.OnTerritoryChanged();
	}

	public override void DisplayRotationStatus()
	{
		ImGui.Text($"Divination due in: {DivinationDueIn:F1}s");
		ImGui.Text($"Hold last Lightspeed: {HoldLastLightspeedForDivination}");
		ImGui.Text($"Macrocosmos signal: {MacrocosmosSignalActive}");
		ImGui.Text($"Hold AoE: {HoldAoe}");
		ImGui.Text($"Heal boost: {HealBoost:P0}");
	}

	#endregion
}
