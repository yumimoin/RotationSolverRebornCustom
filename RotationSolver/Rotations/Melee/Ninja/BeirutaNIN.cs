namespace RotationSolver.Rotations.Melee.Ninja;

[Rotation("BeirutaNIN", CombatType.PvE, GameVersion = "7.57", RotationType = RotationType.Reborn, Description =
	"适用于大多数战斗的自动忍者；多变/月面监视所的 GCD 可能打断结印。请从侧身起手，否则真北可能干扰穿插。要延迟爆发，请在神通力就绪前至少 5 秒关闭 AutoBurst；延迟期间只使用填充技并避免结印溢出。分叉雷兽需要你手动按，缩地需要宏：/ac Shukuchi <gtoff>。将鼠标悬停在每个设置上可查看详情。")]
[SourceCode(Path = "main/Rotations/Melee/Ninja/BeirutaNIN.cs")]
[ExtraRotation]

public sealed class BeirutaNIN : NinjaRotation
{
	#region Config

	#region Prepull

	[Range(3f, 5f, ConfigUnitType.Seconds, 0.1f)]
	[RotationConfig(CombatType.PvE, Name = "[拉怪前] 倒计时水遁于", Tooltip =
		"排队水遁时倒计时剩余秒数。若信任队伍的倒计时用 5；3-4 可防 5 秒诱饵倒计时。")]
	public float CountdownSuitonQueueTime { get; set; } = 4f;

	#endregion

	#region Opener

	[RotationConfig(CombatType.PvE, Name = "[起手] 起手", Tooltip =
		"标准第 4 个 GCD 是最高个人伤害。其他选项以个人伤害换取队伍伤害。")]
	[Range(0, 2, ConfigUnitType.None, 1)]
	public BurstTimingOption BurstTiming { get; set; } = BurstTimingOption.StandardFourthGcd;

	public enum BurstTimingOption : byte
	{
		[Description("标准第 4 个 GCD")] StandardFourthGcd,
		[Description("标准第 3 个 GCD")] StandardThirdGcd,
		[Description("对齐第 4 个 GCD")] AlignmentFourthGcd,
		[Description("UMAD")] Umad,
	}

	private int RaidBuffOpenTiming => BurstTiming switch
	{
		BurstTimingOption.StandardFourthGcd => 4,
		BurstTimingOption.StandardThirdGcd => 4,
		BurstTimingOption.AlignmentFourthGcd => 6,
		BurstTimingOption.Umad => 0,
		_ => 4,
	};

	private int BurstBuffOpenTiming => BurstTiming switch
	{
		BurstTimingOption.StandardFourthGcd => 8,
		BurstTimingOption.StandardThirdGcd => 5,
		BurstTimingOption.AlignmentFourthGcd => 8,
		BurstTimingOption.Umad => 3,
		_ => 9,
	};

	#endregion

	#region Burst

	[Range(15f, 21f, ConfigUnitType.Seconds, 1f)]
	[RotationConfig(CombatType.PvE, Name = "[爆发] 提前准备水遁/风遁", Tooltip =
		"在库奈的灾祸/背刺前多少秒准备水遁或风遁。在水遁结束前靠近以使用库奈的灾祸。")]
	public float BurstPrepThreshold { get; set; } = 21f;

	[RotationConfig(CombatType.PvE, Name = "[爆发] 延后穿插库奈的灾祸/背刺", Tooltip =
		"在 GCD 后半段穿插它们。若经常被漏掉请关闭此项。")]
	public bool RequireLateWeaveForBurstBuff { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "[爆发] 使用药水")]
	private static bool PotionUsageEnabled { get; set; } = true;

	[RotationConfig(CombatType.PvE, Name = "    > 药水时机（分钟）", Parent = nameof(PotionUsageEnabled), Tooltip =
		"0-6-11 对齐毒森药水；0-5-10 对齐库奈的灾祸。")]
	private static NINPotionPreset PotionUsagePreset { get; set; } = NINPotionPreset.Standard0611;

	#endregion

	#region Movement

	[RotationConfig(CombatType.PvE, Name = "[移动] 远离目标时使用雷遁/火遁", Tooltip =
		"从 60 秒窗口中移出一个雷遁/火遁，在你够不到目标时保持输出。")]
	public bool UseRaitonDisengageFallback { get; set; } = true;

	[Range(0, 20, ConfigUnitType.Yalms, 1)]
	[RotationConfig(CombatType.PvE, Name = "    > 仅超过此距离时", Parent = nameof(UseRaitonDisengageFallback))]
	public float RaitonFallbackMinDistance { get; set; } = 3.0f;

	#endregion

	#endregion

	#region State

	private enum NINPotionPreset
	{
		[Description("0-6-11（毒森）")] Standard0611,
		[Description("0-5-10（库奈的灾祸）")] Standard0510,
	}

	private delegate bool ActionExecutor(out IAction? act);

	private sealed class StepDef
	{
		public Func<bool> When;
		public ActionExecutor Use;
		public StepDef(Func<bool> when, ActionExecutor use) { When = when; Use = use; }
	}

	private sealed class NinjutsuExecutionDef
	{
		public IBaseAction QueuedAction;
		public Func<bool> CurrentCheck;
		public ActionExecutor FinalCast;
		public StepDef[] Steps;
		public NinjutsuExecutionDef(IBaseAction queuedAction, Func<bool> currentCheck, ActionExecutor finalCast, params StepDef[] steps)
		{
			QueuedAction = queuedAction;
			CurrentCheck = currentCheck;
			FinalCast = finalCast;
			Steps = steps;
		}
	}

	private const int AoeThreshold = 3;

	private IBaseAction? _lastNinActionAim;
	private IBaseAction? _ninActionAim;

	private bool ShouldUseDisengageNinjutsuFallback =>
		UseRaitonDisengageFallback &&
		CurrentTarget != null &&
		CurrentTarget.DistanceToPlayer() > RaitonFallbackMinDistance;

	private bool ShouldSpendDamageMudraNow =>
		TenPvE.CanUse(out _, usedUp: true) &&
		TenPvE.Cooldown.WillHaveXChargesGCD(2, 2);

	private static bool IsCurrentNinjutsu(ActionID id) => AdjustId(ActionID.NinjutsuPvE) == id;
	private static bool NoActiveNinjutsu => IsCurrentNinjutsu(ActionID.NinjutsuPvE);
	private static bool RabbitMediumCurrent => IsCurrentNinjutsu(ActionID.RabbitMediumPvE);

	private bool HasMeisui => StatusHelper.PlayerHasStatus(true, StatusID.Meisui);

	private bool KassatsuExpiringSoon =>
		HasKassatsu &&
		StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.Kassatsu);

	private float BurstActionRecastRemain =>
		KunaisBanePvE.EnoughLevel
			? KunaisBanePvE.Cooldown.RecastTimeRemain
			: TrickAttackPvE.Cooldown.RecastTimeRemain;

	private bool BurstActionIsCoolingDown =>
		KunaisBanePvE.EnoughLevel
			? KunaisBanePvE.Cooldown.IsCoolingDown
			: TrickAttackPvE.Cooldown.IsCoolingDown;

	private bool ShouldQueueBurstPrepSuitonOrHuton =>
		IsBurst &&
		!IsShadowWalking &&
		!HasTenChiJin &&
		!HasKassatsu &&
		 (
		!BurstActionIsCoolingDown ||
		BurstActionRecastRemain < BurstPrepThreshold
		);

	private bool InBurstPhase =>
		InCombat &&
		BurstActionRecastRemain > 45f;

	private bool KeepKassatsuinBurst =>
		!StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.Kassatsu) &&
		HasKassatsu &&
		!InBurstPhase &&
		!IsExecutingMudra;
	#endregion

	#region Tiny Helpers

	private bool Q(IBaseAction a) => _ninActionAim == a;
	private static bool C(ActionID a) => IsCurrentNinjutsu(a);

	private bool S(out IAction? a, IBaseAction x) => x.CanUse(out a);
	private bool SA(out IAction? a, IBaseAction x) => x.CanUse(out a, skipAoeCheck: true);
	private bool SU(out IAction? a, IBaseAction x) => x.CanUse(out a, usedUp: true);

	private bool EnoughAndEnabled(IBaseAction a) => a.EnoughLevel && a.IsEnabled;

	private bool ReadyChiAoe(IBaseAction a) => EnoughAndEnabled(a) && ChiPvE.Info.IsQuestUnlocked();
	private bool ReadyTen(IBaseAction a) => EnoughAndEnabled(a) && TenPvE.Info.IsQuestUnlocked();

	private bool HasRaijuLessThan3 =>
		!StatusHelper.PlayerHasStatus(true, StatusID.RaijuReady) ||
		StatusHelper.PlayerStatusStack(true, StatusID.RaijuReady) < 3;

	private bool HasRaijuExactly3 =>
		StatusHelper.PlayerHasStatus(true, StatusID.RaijuReady) &&
		StatusHelper.PlayerStatusStack(true, StatusID.RaijuReady) == 3;

	private bool CanQueueSuiton =>
		SuitonPvE.EnoughLevel &&
		JinPvE.Info.IsQuestUnlocked() &&
		SuitonPvE.IsEnabled &&
		((TrickAttackPvE.IsEnabled && !KunaisBanePvE.EnoughLevel) ||
		 (KunaisBanePvE.IsEnabled && KunaisBanePvE.EnoughLevel));

	private bool CanQueueHuton =>
		HutonPvE.EnoughLevel &&
		JinPvE.Info.IsQuestUnlocked() &&
		HutonPvE.IsEnabled;

	private bool CanQueueKaton => ReadyChiAoe(KatonPvE);

	private bool CanQueueRaiton =>
		ReadyChiAoe(RaitonPvE) &&
		HasRaijuLessThan3;

	private bool CanQueueFuma =>
		ReadyTen(FumaShurikenPvE) &&
		(!RaitonPvE.EnoughLevel || HasRaijuExactly3);

	private bool CanQueueDoton =>
		!HasDoton &&
		!IsMoving &&
		!IsLastGCD(true, DotonPvE) &&
		DotonPvE.EnoughLevel &&
		(!TenChiJinPvE.EnoughLevel || !TenChiJinPvE.Cooldown.WillHaveOneCharge(6)) &&
		JinPvE.CanUse(out _) &&
		DotonPvE.IsEnabled &&
		JinPvE.Info.IsQuestUnlocked();

	private new static bool EnoughWeaveTime =>
	WeaponRemain > DataCenter.CalculatedActionAhead && WeaponRemain < WeaponTotal;

	private new static float LateWeaveWindow => WeaponTotal * 0.4f;

	private new static bool CanLateWeave =>
	WeaponRemain <= LateWeaveWindow && EnoughWeaveTime;

	#endregion

	#region Ninjutsu Table

	private NinjutsuExecutionDef SuitonDef => new(
		SuitonPvE,
		() => C(ActionID.SuitonPvE),
		(out IAction? a) => S(out a, SuitonPvE),
		new StepDef(() => C(ActionID.RaitonPvE), (out IAction? a) => SU(out a, JinPvE_18807)),
		new StepDef(() => C(ActionID.FumaShurikenPvE), (out IAction? a) => SU(out a, ChiPvE_18806)),
		new StepDef(() => NoActiveNinjutsu, (out IAction? a) => SU(out a, TenPvE))
	);

	private NinjutsuExecutionDef DotonDef => new(
		DotonPvE,
		() => C(ActionID.DotonPvE),
		(out IAction? a) => SA(out a, DotonPvE),
		new StepDef(() => C(ActionID.HyotonPvE), (out IAction? a) => SU(out a, ChiPvE_18806)),
		new StepDef(() => C(ActionID.FumaShurikenPvE), (out IAction? a) => SU(out a, JinPvE_18807)),
		new StepDef(() => NoActiveNinjutsu, (out IAction? a) => SU(out a, TenPvE))
	);

	private NinjutsuExecutionDef HutonDef => new(
		HutonPvE,
		() => C(ActionID.HutonPvE),
		(out IAction? a) => SA(out a, HutonPvE),
		new StepDef(() => C(ActionID.HyotonPvE), (out IAction? a) => SU(out a, TenPvE_18805)),
		new StepDef(() => C(ActionID.FumaShurikenPvE), (out IAction? a) => SU(out a, JinPvE_18807)),
		new StepDef(() => NoActiveNinjutsu, (out IAction? a) => SU(out a, ChiPvE))
	);

	private NinjutsuExecutionDef HyotonDef => new(
		HyotonPvE,
		() => C(ActionID.HyotonPvE),
		(out IAction? a) => S(out a, HyotonPvE),
		new StepDef(() => C(ActionID.FumaShurikenPvE), (out IAction? a) => SU(out a, JinPvE_18807)),
		new StepDef(() => NoActiveNinjutsu, (out IAction? a) => SU(out a, ChiPvE))
	);

	private NinjutsuExecutionDef RaitonDef => new(
		RaitonPvE,
		() => C(ActionID.RaitonPvE),
		(out IAction? a) => S(out a, RaitonPvE),
		new StepDef(() => C(ActionID.FumaShurikenPvE), (out IAction? a) => SU(out a, ChiPvE_18806)),
		new StepDef(() => NoActiveNinjutsu, (out IAction? a) => SU(out a, TenPvE))
	);

	private NinjutsuExecutionDef KatonDef => new(
		KatonPvE,
		() => C(ActionID.KatonPvE),
		(out IAction? a) => SA(out a, KatonPvE),
		new StepDef(() => C(ActionID.FumaShurikenPvE), (out IAction? a) => SU(out a, TenPvE_18805)),
		new StepDef(() => NoActiveNinjutsu, (out IAction? a) => SU(out a, ChiPvE))
	);

	private NinjutsuExecutionDef FumaDef => new(
		FumaShurikenPvE,
		() => C(ActionID.FumaShurikenPvE),
		(out IAction? a) => S(out a, FumaShurikenPvE),
		new StepDef(() => NoActiveNinjutsu, (out IAction? a) => SU(out a, TenPvE))
	);

	#endregion

	#region Generic Executors / Choosers

	private bool ExecuteStandardQueuedNinjutsu(NinjutsuExecutionDef d, out IAction? act)
	{
		act = null;
		if (KeepKassatsuinBurst || !Q(d.QueuedAction))
		{
			return false;
		}

		if (RabbitMediumCurrent)
		{ ClearNinjutsu(); return false; }
		if (d.CurrentCheck())
		{
			return d.FinalCast(out act);
		}

		foreach (var s in d.Steps)
		{
			if (s.When())
			{
				return s.Use(out act);
			}
		}

		return false;
	}

	private bool TryUseAoeOrSingleTarget(
		bool aoe,
		ActionExecutor aoe1,
		ActionExecutor aoe2,
		ActionExecutor st1,
		ActionExecutor st2,
		out IAction? act)
	{
		act = null;
		if (aoe)
		{
			if (aoe1(out act))
			{
				return true;
			}

			if (aoe2(out act))
			{
				return true;
			}
		}
		else
		{
			if (st1(out act))
			{
				return true;
			}

			if (st2(out act))
			{
				return true;
			}
		}
		return false;
	}

	private void QueueStandardDamageNinjutsu(bool dotonAoe, bool katonAoe)
	{
		if (dotonAoe)
		{
			if (CanQueueDoton)
			{ SetNinjutsu(DotonPvE); return; }
			if (katonAoe && CanQueueKaton)
			{ SetNinjutsu(KatonPvE); return; }
		}
		else if (katonAoe && CanQueueKaton)
		{
			SetNinjutsu(KatonPvE);
			return;
		}

		if (!dotonAoe && !katonAoe && !ShouldQueueBurstPrepSuitonOrHuton)
		{
			if (CanQueueRaiton)
			{
				SetNinjutsu(RaitonPvE);
			}

			if (CanQueueFuma)
			{
				SetNinjutsu(FumaShurikenPvE);
			}
		}
	}

	private bool TryQueueBurstPrepSuitonOrHuton(bool hutonAoe)
	{
		if (!ShouldQueueBurstPrepSuitonOrHuton || TenPvE.Cooldown.CurrentCharges <= 0)
		{
			return false;
		}

		if (hutonAoe && CanQueueHuton)
		{
			SetNinjutsu(HutonPvE);
			return true;
		}

		if (CanQueueSuiton)
		{
			SetNinjutsu(SuitonPvE);
			return true;
		}

		return false;
	}

	private bool TryQueueDisengageFallbackNinjutsu(bool katonAoe)
	{
		if (!ShouldUseDisengageNinjutsuFallback ||
			!IsBurst ||
			CombatElapsedLess(BurstBuffOpenTiming) ||
			HasKassatsu ||
			HasTenChiJin ||
			ShouldQueueBurstPrepSuitonOrHuton)
		{
			return false;
		}

		if (katonAoe && CanQueueKaton)
		{
			SetNinjutsu(KatonPvE);
			return true;
		}

		if (CanQueueRaiton)
		{
			SetNinjutsu(RaitonPvE);
			return true;
		}

		return false;
	}

	private bool TryUseNinkiSpender(out IAction? act) =>
		TryUseAoeOrSingleTarget(
			ShouldUseAoeNinkiSpender(),
			(out IAction? a) => DeathfrogMediumPvE.CanUse(out a, skipAoeCheck: true),
			(out IAction? a) => HellfrogMediumPvE.CanUse(out a, skipAoeCheck: true),
			(out IAction? a) => ZeshoMeppoPvE.CanUse(out a),
			(out IAction? a) => BhavacakraPvE.CanUse(out a),
			out act);

	#endregion

	#region Display

	public override void DisplayRotationStatus()
	{
		ImGui.Text($"上一忍术技能已从队列清除：{_lastNinActionAim}");
		ImGui.Text($"当前忍术技能：{_ninActionAim}");
		ImGui.Text($"忍术 ID：{AdjustId(ActionID.NinjutsuPvE)}");
		ImGui.Text($"爆发准备阈值：{BurstPrepThreshold}");
		ImGui.Text($"应排队爆发准备水遁/风遁：{ShouldQueueBurstPrepSuitonOrHuton}");
		ImGui.Text($"爆发阶段中：{InBurstPhase}");
		ImGui.Text($"爆发技能冷却剩余：{BurstActionRecastRemain}");
		ImGui.Text($"神通力充能：{KassatsuPvE.Cooldown.CurrentCharges}");
		ImGui.Text($"神通力冷却剩余：{KassatsuPvE.Cooldown.RecastTimeRemain}");
		ImGui.Text($"天充能：{TenPvE.Cooldown.CurrentCharges}");
		ImGui.Text($"天冷却剩余：{TenPvE.Cooldown.RecastTimeRemain}");

		ImGui.Text($"自身 AOE 3+（死亡绽放）：{IsSelfAoe3Plus(DeathBlossomPvE)}");
		ImGui.Text($"自身 AOE 3+（土遁）：{IsSelfAoe3Plus(DotonPvE)}");
		ImGui.Text($"目标 AOE 3+（火遁）：{IsTargetAoe3Plus(KatonPvE)}");
		ImGui.Text($"目标 AOE 3+（劫火）：{IsTargetAoe3Plus(GokaMekkyakuPvE)}");
		ImGui.Text($"目标 AOE 3+（地狱之蛙）：{IsTargetAoe3Plus(HellfrogMediumPvE)}");
		ImGui.Text($"目标 AOE 3+（风遁/水遁准备）：{IsTargetAoe3Plus(HutonPvE)}");

		ImGui.Text($"当前忍术目标：{_ninActionAim}");
		ImGui.Text($"上一忍术目标：{_lastNinActionAim}");
		ImGui.Text($"有神通力：{HasKassatsu}");
		ImGui.Text($"爆发阶段中：{InBurstPhase}");
		ImGui.Text($"可排队伤害忍术：{_ninActionAim == null && TenPvE.CanUse(out _, usedUp: true) && TenPvE.Cooldown.WillHaveXChargesGCD(2, 2)}");
		ImGui.Text($"现在应使用伤害忍术：{ShouldSpendDamageMudraNow}");
		ImGui.Text($"应使用脱离回退：{ShouldUseDisengageNinjutsuFallback}");
		ImGui.Text($"应排队爆发准备水遁或风遁：{ShouldQueueBurstPrepSuitonOrHuton}");
		ImGui.Text($"天充能：{TenPvE.Cooldown.CurrentCharges}");
		ImGui.Text($"天冷却剩余：{TenPvE.Cooldown.RecastTimeRemain}");
	}

	#endregion

	#region AoE Counting

	private int GetSelfAoeCount(IBaseAction action)
	{
		float radius = action.Info.EffectRange > 0 ? action.Info.EffectRange : action.Info.Range;
		return NumberOfHostilesInRangeOf(radius);
	}

	private bool IsSelfAoe3Plus(IBaseAction action) => GetSelfAoeCount(action) >= AoeThreshold;

	private int GetTargetAoeCount(IBaseAction action)
	{
		var maxAoeCount = 0;
		if (AllHostileTargets == null)
		{
			return 0;
		}

		foreach (var centerTarget in AllHostileTargets)
		{
			if (centerTarget == null || !centerTarget.CanSee() || centerTarget.DistanceToPlayer() > action.Info.Range)
			{
				continue;
			}

			var currentAoeCount = 0;

			foreach (var otherTarget in AllHostileTargets)
			{
				if (otherTarget == null)
				{
					continue;
				}

				if (Vector3.Distance(centerTarget.Position, otherTarget.Position) <
					(action.Info.EffectRange + otherTarget.HitboxRadius))
				{
					currentAoeCount++;
				}
			}

			maxAoeCount = Math.Max(maxAoeCount, currentAoeCount);
		}

		return maxAoeCount;
	}

	private bool IsTargetAoe3Plus(IBaseAction action) => GetTargetAoeCount(action) >= AoeThreshold;
	private int NinkiSpenderAoeThreshold => HasMeisui ? 3 : 2;

	private bool IsTargetAoeAtLeast(IBaseAction action, int threshold) =>
		GetTargetAoeCount(action) >= threshold;

	private bool ShouldUseAoeNinkiSpender() =>
		IsTargetAoeAtLeast(HellfrogMediumPvE, NinkiSpenderAoeThreshold);

	private bool IsSelfAoe3PlusForTcj() =>
		IsSelfAoe3Plus(DeathBlossomPvE) ||
		IsSelfAoe3Plus(HakkeMujinsatsuPvE) ||
		IsSelfAoe3Plus(DotonPvE);

	#endregion

	#region Shared Rotation Helpers

	private bool ShouldClearQueuedNinjutsu()
	{
		if (_ninActionAim == null)
		{
			return false;
		}

		// Clear after successful execution of normal queued ninjutsu.
		if (IsLastAction(false, FumaShurikenPvE, KatonPvE, RaitonPvE, HyotonPvE, DotonPvE, SuitonPvE))
		{
			return true;
		}

		// Prep queues invalidated by ShadowWalking.
		if (IsShadowWalking && (_ninActionAim == SuitonPvE || _ninActionAim == HutonPvE))
		{
			return true;
		}

		// Kassatsu queues invalidated after use or if Kassatsu dropped.
		if (_ninActionAim == GokaMekkyakuPvE && IsLastGCD(false, GokaMekkyakuPvE))
		{
			return true;
		}

		if (_ninActionAim == HyoshoRanryuPvE && IsLastGCD(false, HyoshoRanryuPvE))
		{
			return true;
		}

		if ((_ninActionAim == GokaMekkyakuPvE || _ninActionAim == HyoshoRanryuPvE) && !HasKassatsu)
		{
			return true;
		}

		// Do not clear mid-mudra.
		if (IsExecutingMudra)
		{
			return false;
		}

		// Clear stale burst-prep queues if prep is no longer valid.
		if (_ninActionAim == SuitonPvE && !ShouldQueueBurstPrepSuitonOrHuton)
		{
			return true;
		}

		if (_ninActionAim == HutonPvE && !ShouldQueueBurstPrepSuitonOrHuton)
		{
			return true;
		}

		var katonAoe = IsTargetAoe3Plus(KatonPvE);
		var dotonAoe = IsSelfAoe3Plus(DotonPvE);

		var disengageFallbackStillValid =
			ShouldUseDisengageNinjutsuFallback &&
			IsBurst &&
			!CombatElapsedLess(BurstBuffOpenTiming) &&
			!HasKassatsu &&
			!HasTenChiJin &&
			!ShouldQueueBurstPrepSuitonOrHuton;

		var standardDamageStillValid =
			InBurstPhase ||
			ShouldSpendDamageMudraNow ||
			disengageFallbackStillValid;

		// ST queues should not remain if AoE became correct, or if no valid queue reason remains.
		if ((_ninActionAim == RaitonPvE || _ninActionAim == FumaShurikenPvE) &&
			(!standardDamageStillValid || dotonAoe || katonAoe))
		{
			return true;
		}

		// Katon should not remain if target-AoE is no longer correct, or if no valid queue reason remains.
		if (_ninActionAim == KatonPvE &&
			(!standardDamageStillValid || !katonAoe))
		{
			return true;
		}

		// Doton should not remain if self-AoE is no longer correct, or if no valid queue reason remains.
		if (_ninActionAim == DotonPvE &&
			(!standardDamageStillValid || !dotonAoe))
		{
			return true;
		}

		return false;
	}

	private void RefreshNinjutsuChoice()
	{
		if (InCombat && HasHostilesInMaxRange)
		{
			_ = ChoiceNinjutsu(out _);
		}

		if (!InCombat)
		{
			ClearNinjutsu();
		}
	}

	private bool TryUseRaidBuff(out IAction? act)
	{
		act = null;
		if (!IsBurst || CombatElapsedLess(RaidBuffOpenTiming))
		{
			return false;
		}

		return !DokumoriPvE.EnoughLevel ? MugPvE.CanUse(out act) : DokumoriPvE.CanUse(out act);
	}

	private bool TryUseBurstBuff(out IAction? act)
	{
		act = null;

		if (CombatElapsedLess(BurstBuffOpenTiming))
		{
			return false;
		}

		if (RequireLateWeaveForBurstBuff && !CanLateWeave)
		{
			return false;
		}

		if (!KunaisBanePvE.EnoughLevel)
		{
			if (TrickAttackPvE.CanUse(out act, skipStatusProvideCheck: IsShadowWalking))
			{
				return true;
			}
		}
		else
		{
			if (KunaisBanePvE.CanUse(out act, skipAoeCheck: true, skipStatusProvideCheck: IsShadowWalking))
			{
				return true;
			}
		}

		if (TrickAttackPvE.Cooldown.IsCoolingDown &&
			!TrickAttackPvE.Cooldown.WillHaveOneCharge(19) &&
			TenChiJinPvE.Cooldown.IsCoolingDown &&
			TrickAttackPvE.Cooldown.IsCoolingDown &&
			MeisuiPvE.CanUse(out act))
		{
			return true;
		}

		return false;
	}

	private bool ShouldUsePotionNow()
	{
		if (!PotionUsageEnabled || !InCombat || !IsShadowWalking)
		{
			return false;
		}

		return PotionUsagePreset switch
		{
			NINPotionPreset.Standard0611 => DokumoriPvE.EnoughLevel
				? !DokumoriPvE.Cooldown.IsCoolingDown || DokumoriPvE.Cooldown.WillHaveOneCharge(5)
				: !MugPvE.Cooldown.IsCoolingDown || MugPvE.Cooldown.WillHaveOneCharge(5),

			NINPotionPreset.Standard0510 => KunaisBanePvE.EnoughLevel
				? !KunaisBanePvE.Cooldown.IsCoolingDown || KunaisBanePvE.Cooldown.WillHaveOneCharge(5)
				: !MugPvE.Cooldown.IsCoolingDown || MugPvE.Cooldown.WillHaveOneCharge(5),

			_ => false,
		};
	}

	#endregion

	#region Countdown / Movement

	protected override IAction? CountDownAction(float remainTime)
	{
		_ = IsLastAction(false, HutonPvE);

		if (remainTime > 6)
		{
			ClearNinjutsu();
		}

		if (DoSuiton(out var act))
		{
			return act == SuitonPvE && remainTime > CountDownAhead ? null : act;
		}

		if (remainTime < CountdownSuitonQueueTime)
		{
			SetNinjutsu(SuitonPvE);
		}
		else if (remainTime < 6)
		{
			if (_ninActionAim == null &&
				TenPvE.Cooldown.IsCoolingDown &&
				HidePvE.CanUse(out act))
			{
				return act;
			}
		}

		return base.CountDownAction(remainTime);
	}

	[RotationDesc(ActionID.ForkedRaijuPvE)]
	protected override bool MoveForwardGCD(out IAction? act)
	{
		if (ForkedRaijuPvE.CanUse(out act))
		{
			return true;
		}

		return base.MoveForwardGCD(out act);
	}

	#endregion

	#region oGCD

	protected override bool EmergencyAbility(IAction nextGCD, out IAction? act)
	{
		if (ShouldClearQueuedNinjutsu())
		{
			ClearNinjutsu();
		}

		RefreshNinjutsuChoice();
		if (!InCombat)
		{
			ClearNinjutsu();
		}

		if (RabbitMediumPvE.CanUse(out act))
		{
			return true;
		}

		if (!NoNinjutsu || !InCombat)
		{
			return base.EmergencyAbility(nextGCD, out act);
		}

		if (NoNinjutsu &&
			!nextGCD.IsTheSameTo(false, ActionID.TenPvE, ActionID.ChiPvE, ActionID.JinPvE) &&
			IsShadowWalking &&
			KassatsuPvE.CanUse(out act))
		{
			return true;
		}

		if ((!TenChiJinPvE.Cooldown.IsCoolingDown ||
			 StatusHelper.PlayerWillStatusEndGCD(2, 0, true, StatusID.ShadowWalker)) &&
			TrickAttackPvE.Cooldown.IsCoolingDown &&
			MeisuiPvE.CanUse(out act))
		{
			return true;
		}

		if (TenriJindoPvE.CanUse(out act))
		{
			return true;
		}

		if (CanLateWeave && ShouldUsePotionNow() && UseBurstMedicine(out act))
		{
			return true;
		}

		if (TryUseRaidBuff(out act))
		{
			return true;
		}

		if (TryUseBurstBuff(out act))
		{
			return true;
		}

		if (IsBurst && !CombatElapsedLess(RaidBuffOpenTiming) && (InBurstPhase || HasBuffs))
		{
			return !DokumoriPvE.EnoughLevel ? MugPvE.CanUse(out act) : DokumoriPvE.CanUse(out act);
		}

		return base.EmergencyAbility(nextGCD, out act);
	}

	protected override bool AttackAbility(IAction nextGCD, out IAction? act)
	{
		if (!NoNinjutsu || !InCombat)
		{
			return base.AttackAbility(nextGCD, out act);
		}

		var lateRaidWindow = CanLateWeave && !CombatElapsedLess(RaidBuffOpenTiming);
		var canSpendNinkiNormally =
			(!InMug || InTrickAttack) &&
			(!BunshinPvE.Cooldown.WillHaveOneCharge(10) || HasPhantomKamaitachi || MugPvE.Cooldown.WillHaveOneCharge(2));

		if (InBurstPhase &&
			!StatusHelper.PlayerHasStatus(true, StatusID.ShadowWalker) &&
			!TenPvE.Cooldown.ElapsedAfter(30) &&
			TenChiJinPvE.CanUse(out act))
		{
			return true;
		}

		if (lateRaidWindow && BunshinPvE.CanUse(out act))
		{
			return true;
		}

		if (TryUseRaidBuff(out act))
		{
			return true;
		}

		if (InBurstPhase)
		{
			if (DreamWithinADreamPvE.CanUse(out act))
			{
				return true;
			}

			if (!DreamWithinADreamPvE.Info.EnoughLevelAndQuest() && AssassinatePvE.CanUse(out act))
			{
				return true;
			}
		}

		if (canSpendNinkiNormally)
		{
			if (TryUseNinkiSpender(out act))
			{
				return true;
			}

			if (TenriJindoPvE.CanUse(out act))
			{
				return true;
			}
		}

		if (Ninki >= 90 && TryUseNinkiSpender(out act))
		{
			return true;
		}

		if (MergedStatus.HasFlag(AutoStatus.MoveForward) && MoveForwardAbility(nextGCD, out act))
		{
			return true;
		}

		return base.AttackAbility(nextGCD, out act);
	}

	#endregion

	#region Queue Management

	private void SetNinjutsu(IBaseAction act)
	{
		if (act == null || AdjustId(ActionID.NinjutsuPvE) == ActionID.RabbitMediumPvE)
		{
			return;
		}

		if (_ninActionAim != null &&
			IsLastAction(false, TenPvE, JinPvE, ChiPvE, FumaShurikenPvE_18873, FumaShurikenPvE_18874, FumaShurikenPvE_18875))
		{
			return;
		}

		if (_ninActionAim != act)
		{
			_ninActionAim = act;
		}
	}

	private void ClearNinjutsu()
	{
		if (_ninActionAim == null)
		{
			return;
		}

		_lastNinActionAim = _ninActionAim;
		_ninActionAim = null;
	}

	private bool ChoiceNinjutsu(out IAction? act)
	{
		act = null;

		var dotonAoe = IsSelfAoe3Plus(DotonPvE);
		var katonAoe = IsTargetAoe3Plus(KatonPvE);
		var gokaAoe = IsTargetAoe3Plus(GokaMekkyakuPvE);
		var hutonAoe = IsTargetAoe3Plus(HutonPvE);
		var canQueueDamageMudra =
			_ninActionAim == null &&
			ShouldSpendDamageMudraNow;

		if (HasKassatsu)
		{
			// Expiry protection: force the Kassatsu ninjutsu immediately.
			if (KassatsuExpiringSoon)
			{
				if (gokaAoe &&
					GokaMekkyakuPvE.EnoughLevel &&
					!IsLastAction(false, GokaMekkyakuPvE) &&
					GokaMekkyakuPvE.IsEnabled &&
					ChiPvE.Info.IsQuestUnlocked())
				{
					SetNinjutsu(GokaMekkyakuPvE);
				}
				else if (!gokaAoe &&
						 HyoshoRanryuPvE.EnoughLevel &&
						 !IsLastAction(false, HyoshoRanryuPvE) &&
						 HyoshoRanryuPvE.IsEnabled &&
						 JinPvE.Info.IsQuestUnlocked())
				{
					SetNinjutsu(HyoshoRanryuPvE);
				}
				else if (katonAoe &&
						 !HyoshoRanryuPvE.EnoughLevel &&
						 ReadyChiAoe(KatonPvE))
				{
					SetNinjutsu(KatonPvE);
				}
				else if (!katonAoe &&
						 !HyoshoRanryuPvE.EnoughLevel &&
						 ReadyChiAoe(RaitonPvE))
				{
					SetNinjutsu(RaitonPvE);
				}

				return false;
			}

			if (gokaAoe &&
				GokaMekkyakuPvE.EnoughLevel &&
				!IsLastAction(false, GokaMekkyakuPvE) &&
				GokaMekkyakuPvE.IsEnabled &&
				ChiPvE.Info.IsQuestUnlocked())
			{
				SetNinjutsu(GokaMekkyakuPvE);
			}
			else if (!gokaAoe &&
					 HyoshoRanryuPvE.EnoughLevel &&
					 !IsLastAction(false, HyoshoRanryuPvE) &&
					 HyoshoRanryuPvE.IsEnabled &&
					 JinPvE.Info.IsQuestUnlocked())
			{
				SetNinjutsu(HyoshoRanryuPvE);
			}
			else if (katonAoe &&
					 !HyoshoRanryuPvE.EnoughLevel &&
					 ReadyChiAoe(KatonPvE))
			{
				SetNinjutsu(KatonPvE);
			}
			else if (!katonAoe &&
					 !HyoshoRanryuPvE.EnoughLevel &&
					 ReadyChiAoe(RaitonPvE))
			{
				SetNinjutsu(RaitonPvE);
			}

			return false;
		}

		if (_ninActionAim != null)
		{
			return false;
		}

		// Burst prep has top priority when inside configured burst timing window.
		if (TryQueueBurstPrepSuitonOrHuton(hutonAoe))
		{
			return false;
		}

		// Disengaged fallback sits below burst prep.
		if (TryQueueDisengageFallbackNinjutsu(katonAoe))
		{
			return false;
		}

		if (InBurstPhase || canQueueDamageMudra)
		{
			QueueStandardDamageNinjutsu(dotonAoe, katonAoe);
		}

		return false;
	}

	#endregion

	#region Ninjutsu Execution

	private bool DoRabbitMedium(out IAction? act)
	{
		act = null;
		if (AdjustId(NinjutsuPvE.ID) != RabbitMediumPvE.ID)
		{
			return false;
		}

		if (RabbitMediumPvE.CanUse(out act))
		{
			return true;
		}

		ClearNinjutsu();
		return false;
	}

	private bool DoTenChiJin(out IAction? act)
	{
		act = null;
		if (!HasTenChiJin)
		{
			return false;
		}

		var tenId = AdjustId(TenPvE.ID);
		var chiId = AdjustId(ChiPvE.ID);
		var jinId = AdjustId(JinPvE.ID);

		if (tenId == FumaShurikenPvE_18873.ID &&
			!IsLastAction(false, FumaShurikenPvE_18875, FumaShurikenPvE_18873))
		{
			if (IsSelfAoe3PlusForTcj())
			{
				if (FumaShurikenPvE_18875.CanUse(out act))
				{
					return true;
				}
			}

			if (FumaShurikenPvE_18873.CanUse(out act))
			{
				return true;
			}
		}
		else if (tenId == KatonPvE_18876.ID && !IsLastAction(false, KatonPvE_18876))
		{
			if (KatonPvE_18876.CanUse(out act, skipAoeCheck: true))
			{
				return true;
			}
		}
		else if (chiId == RaitonPvE_18877.ID && !IsLastAction(false, RaitonPvE_18877))
		{
			if (RaitonPvE_18877.CanUse(out act, skipAoeCheck: true))
			{
				return true;
			}
		}
		else if (jinId == SuitonPvE_18881.ID && !IsLastAction(false, SuitonPvE_18881))
		{
			if (SuitonPvE_18881.CanUse(out act, skipAoeCheck: true, skipStatusProvideCheck: true))
			{
				return true;
			}
		}
		else if (chiId == DotonPvE_18880.ID && !IsLastAction(false, DotonPvE_18880) && !HasDoton)
		{
			if (DotonPvE_18880.CanUse(out act, skipAoeCheck: true, skipStatusProvideCheck: true))
			{
				return true;
			}
		}

		return false;
	}

	private bool DoHyoshoRanryu(out IAction? act)
	{
		act = null;

		if (!KassatsuExpiringSoon &&
			(!TrickAttackPvE.Cooldown.IsCoolingDown ||
			 TrickAttackPvE.Cooldown.WillHaveOneCharge(StatusHelper.PlayerStatusTime(true, StatusID.Kassatsu))) &&
			!IsExecutingMudra)
		{
			return false;
		}

		if (!Q(HyoshoRanryuPvE))
		{
			return false;
		}

		if (RabbitMediumCurrent)
		{ ClearNinjutsu(); return false; }
		if (C(ActionID.HyoshoRanryuPvE))
		{
			return HyoshoRanryuPvE.CanUse(out act, skipAoeCheck: true);
		}

		if (C(ActionID.FumaShurikenPvE))
		{
			return JinPvE_18807.CanUse(out act, usedUp: true);
		}

		if (NoActiveNinjutsu)
		{
			return ChiPvE_18806.CanUse(out act, usedUp: true);
		}

		return false;
	}

	private bool DoGokaMekkyaku(out IAction? act)
	{
		act = null;

		if (!KassatsuExpiringSoon &&
			(!TrickAttackPvE.Cooldown.IsCoolingDown ||
			 TrickAttackPvE.Cooldown.WillHaveOneCharge(StatusHelper.PlayerStatusTime(true, StatusID.Kassatsu))) &&
			!IsExecutingMudra)
		{
			return false;
		}

		if (!Q(GokaMekkyakuPvE))
		{
			return false;
		}

		if (RabbitMediumCurrent)
		{ ClearNinjutsu(); return false; }
		if (C(ActionID.GokaMekkyakuPvE))
		{
			return GokaMekkyakuPvE.CanUse(out act, skipAoeCheck: true);
		}

		if (C(ActionID.FumaShurikenPvE))
		{
			return TenPvE_18805.CanUse(out act, usedUp: true);
		}

		if (NoActiveNinjutsu)
		{
			return ChiPvE_18806.CanUse(out act, usedUp: true);
		}

		return false;
	}

	private bool DoSuiton(out IAction? act) => ExecuteStandardQueuedNinjutsu(SuitonDef, out act);
	private bool DoDoton(out IAction? act) => ExecuteStandardQueuedNinjutsu(DotonDef, out act);
	private bool DoHuton(out IAction? act) => ExecuteStandardQueuedNinjutsu(HutonDef, out act);
	private bool DoHyoton(out IAction? act) => ExecuteStandardQueuedNinjutsu(HyotonDef, out act);
	private bool DoRaiton(out IAction? act) => ExecuteStandardQueuedNinjutsu(RaitonDef, out act);
	private bool DoKaton(out IAction? act) => ExecuteStandardQueuedNinjutsu(KatonDef, out act);
	private bool DoFumaShuriken(out IAction? act) => ExecuteStandardQueuedNinjutsu(FumaDef, out act);

	#endregion

	#region GCD

	protected override bool GeneralGCD(out IAction? act)
	{
		var noMudra = !IsExecutingMudra;
		var noNin = NoNinjutsu;
		var notTcj = Player != null && !StatusHelper.PlayerHasStatus(true, StatusID.TenChiJin);

		if (noMudra &&
			(InTrickAttack || InMug) &&
			noNin &&
			!HasRaijuReady &&
			notTcj &&
			PhantomKamaitachiPvE.CanUse(out act))
		{
			return true;
		}

		if (noMudra && FleetingRaijuPvE.CanUse(out act))
		{
			return true;
		}

		if (DoTenChiJin(out act))
		{
			return true;
		}

		if (DoRabbitMedium(out act))
		{
			return true;
		}

		if (_ninActionAim != null && GCDTime() == 0f)
		{
			if (DoGokaMekkyaku(out act))
			{
				return true;
			}

			if (DoHuton(out act))
			{
				return true;
			}

			if (DoDoton(out act))
			{
				return true;
			}

			if (DoKaton(out act))
			{
				return true;
			}

			if (DoHyoshoRanryu(out act))
			{
				return true;
			}

			if (DoSuiton(out act))
			{
				return true;
			}

			if (DoHyoton(out act))
			{
				return true;
			}

			if (DoRaiton(out act))
			{
				return true;
			}

			if (DoFumaShuriken(out act))
			{
				return true;
			}
		}

		if (IsExecutingMudra)
		{
			return base.GeneralGCD(out act);
		}

		if (IsSelfAoe3Plus(HakkeMujinsatsuPvE) && HakkeMujinsatsuPvE.CanUse(out act))
		{
			return true;
		}

		if (IsSelfAoe3Plus(DeathBlossomPvE) && DeathBlossomPvE.CanUse(out act))
		{
			return true;
		}

		if (AeolianEdgePvE.EnoughLevel)
		{
			if (!ArmorCrushPvE.EnoughLevel)
			{
				if (AeolianEdgePvE.CanUse(out act))
				{
					return true;
				}
			}
			else
			{
				if (InBurstPhase &&
					Kazematoi > 0 &&
					AeolianEdgePvE.CanUse(out act) &&
					AeolianEdgePvE.Target.Target != null &&
					CanHitPositional(EnemyPositional.Rear, AeolianEdgePvE.Target.Target))
				{
					return true;
				}

				if (InBurstPhase &&
					Kazematoi > 0 &&
					AeolianEdgePvE.CanUse(out act))
				{
					return true;
				}

				if (Kazematoi < 2 &&
					ArmorCrushPvE.CanUse(out act) &&
					ArmorCrushPvE.Target.Target != null &&
					CanHitPositional(EnemyPositional.Flank, ArmorCrushPvE.Target.Target))
				{
					return true;
				}

				if (Kazematoi == 0 && ArmorCrushPvE.CanUse(out act))
				{
					return true;
				}

				if (Kazematoi > 0 &&
					AeolianEdgePvE.CanUse(out act) &&
					AeolianEdgePvE.Target.Target != null &&
					CanHitPositional(EnemyPositional.Rear, AeolianEdgePvE.Target.Target))
				{
					return true;
				}

				if (Kazematoi < 4 &&
					ArmorCrushPvE.CanUse(out act) &&
					ArmorCrushPvE.Target.Target != null &&
					CanHitPositional(EnemyPositional.Flank, ArmorCrushPvE.Target.Target))
				{
					return true;
				}

				if (Kazematoi > 0 && AeolianEdgePvE.CanUse(out act))
				{
					return true;
				}

				if (Kazematoi < 4 && ArmorCrushPvE.CanUse(out act))
				{
					return true;
				}
			}
		}

		if (GustSlashPvE.CanUse(out act))
		{
			return true;
		}

		if (SpinningEdgePvE.CanUse(out act))
		{
			return true;
		}

		if (noMudra &&
			noNin &&
			notTcj &&
			PhantomKamaitachiPvE.CanUse(out act))
		{
			return true;
		}

		if (noMudra &&
			noNin &&
			IsBurst &&
			_ninActionAim == null &&
			!HasKassatsu)
		{
			_ = ChoiceNinjutsu(out _);
		}

		if (noMudra && ThrowingDaggerPvE.CanUse(out act))
		{
			return true;
		}

		if (StateEnabled && IsHidden)
		{
			StatusHelper.StatusOff(StatusID.Hidden);
		}

		if (!InCombat &&
			_ninActionAim == null &&
			TenPvE.Cooldown.IsCoolingDown &&
			HidePvE.CanUse(out act))
		{
			return true;
		}

		return base.GeneralGCD(out act);
	}

	#endregion
}