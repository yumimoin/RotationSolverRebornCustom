using static RotationSolver.Configuration.ConfigTypes;

namespace RotationSolver.Configuration;

internal partial class Configs
{
	[ConditionBool, UI("使用 BossModReborn 检查被拦截的位移技能（实验性）",
	Description = "在 RSR 使用被拦截的位移技能或会移动你的技能之前，向 BossModReborn 询问目的地是否安全。",
	Parent = nameof(InterceptAction3), Order = 1)]
	private static readonly bool _bmrSafetyCheckIntercept = false;

	[ConditionBool, UI("拦截你的技能按键（仅 PvE）",
	Description = "你按下的技能会被排队，RSR 会在循环中的合适时机使用它们。",
	Filter = AutoIntercept)]
	private static readonly bool _interceptAction3 = true;

	[ConditionBool, UI("拦截咏唱技",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptSpell3 = true;

	[ConditionBool, UI("拦截战技",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptWeaponskill3 = true;

	[ConditionBool, UI("拦截能力技",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptAbility3 = true;

	[ConditionBool, UI("拦截宏中的技能",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptMacro = false;

	[ConditionBool, UI("拦截冷却中的技能",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptCooldown = false;

	[ConditionBool, UI("同时将你的按键传递给游戏",
	Description = "游戏和 RSR 都会处理你的按键。这会导致卡顿。",
	Parent = nameof(InterceptAction3))]
	private static readonly bool _interceptPassing = true;

	[UI("RSR 持续尝试被拦截技能的时长",
	Parent = nameof(InterceptAction3), Order = 1)]
	[Range(1, 10, ConfigUnitType.Seconds)]
	public float InterceptActionTime { get; set; } = 5;

	[ConditionBool, UI("允许 BossModReborn 冷却规划器技能通过（实验性）",
		Description = "加载 BossModReborn 后，其冷却规划器中规划的技能在窗口激活时通过拦截系统。",
		Parent = nameof(InterceptAction3), Order = 1)]
	private static readonly bool _useBMRPlan = false;

	[UI("冷却规划器预读", Parent = nameof(UseBmrPlan),
		Description = "提前多少时间查找即将到来的冷却规划器技能。")]
	[Range(1, 60, ConfigUnitType.Seconds, 1f)]
	public float BMRPlanLookAheadSeconds { get; set; } = 5f;

	/// <markdown file="Auto" name="AoE usage" section="Action Usage and Control">
	/// - Full: Use all available AoE actions.
	/// - Cleave: Use only single-target AoE actions.
	/// - Off: Do not use any AoE actions.
	/// </markdown>
	[UI("范围攻击使用方式",
	Description = "全部：使用所有可用的 AOE 技能。\n顺劈：仅使用单体 AOE 技能。\n关闭：不使用任何 AOE 技能。",
	Filter = AutoActionUsage, Section = 1)]
	public AoEType AoEType { get; set; } = AoEType.Full;

	[ConditionBool, UI("不要对状态已满的敌人施加状态",
	Filter = AutoActionUsage, Section = 1)]
	private static readonly bool _statuscap2 = true;

	[ConditionBool, UI("根据 DoT 跳数和击杀时间计算 DoT 刷新时机（实验性）",
		Description = "开启：有威力数据的持续伤害会在不损失跳数的最后一个 GCD 刷新，若目标会在其伤害超过填充技能前死亡则跳过。\n关闭：持续伤害在结束前固定的 GCD 数刷新。",
		Filter = AutoActionUsage, Section = 1)]
	private static readonly bool _useDotTickTiming = false;

	[ConditionBool, UI("不要用 AOE 拉新敌人", Description = "绝不使用可能命中非敌对目标的 AOE 技能。",
		Filter = AutoActionUsage, Section = 1)]
	private static readonly bool _noNewHostiles = false;

	[ConditionBool, UI("区域切换时关闭",
	Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffBetweenArea = true;

	[ConditionBool, UI("过场动画时关闭",
	Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffCutScene = true;

	[ConditionBool, UI("切换职业时关闭",
	Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffSwitchClass = true;

	[ConditionBool, UI("死亡时关闭",
	Description = "仅 PvE。PvP 设置位于 副本 > PvP。",
	Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffWhenDead = true;

	[ConditionBool, UI("副本完成时关闭",
	Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffWhenDutyCompleted = true;

	[ConditionBool, UI("更新后显示更新日志",
	Filter = UiInformation)]
	private static readonly bool _changelogPopup = true;

	[ConditionBool, UI("在服务器信息栏显示 RSR 状态",
	Filter = UiInformation)]
	private static readonly bool _showInfoOnDtr = true;

	[UI("服务器信息栏样式", Parent = nameof(ShowInfoOnDtr))]
	public DTRType DTRType { get; set; } = DTRType.DTRNormal;

	[ConditionBool, UI("RSR 状态改变时显示 Toast",
	Filter = UiInformation)]
	private static readonly bool _showInfoOnToast = false;

	[UI("滑步咏唱",
		Description = "战斗中咏唱技能临近执行时预先锁定移动，进入滑步时间后解锁。上坐骑、强劲射击和蓄力冲击不锁定移动。优先于「咏唱时锁定移动」，仍可使用原有解锁键。",
		Filter = AutoActionUsage, Section = 5)]
	public bool CombatSlidecast { get; set; }

	[UI("滑步时间（毫秒）", Parent = nameof(CombatSlidecast),
		Description = "剩余咏唱时间不超过此值时允许移动。按住 Ctrl 并左键点击滑条可精确输入。0 表示锁到咏唱结束，设置过大可能打断咏唱。")]
	[Range(0, 1000, ConfigUnitType.None, 1)]
	public int SlidecastWindowMs
	{
		get;
		set => field = Math.Clamp(value, 0, 1000);
	} = 500;

	[ConditionBool, UI("咏唱时锁定移动",
	Description = "咏唱时以及使用下方勾选的技能时阻止角色移动。",
	Filter = Extra)]
	private static readonly bool _poslockCasting = false;

	[UI("", Action = ActionID.PassageOfArmsPvE, Parent = nameof(PoslockCasting))]
	public bool PosPassageOfArms { get; set; } = false;

	[UI("", Action = ActionID.FlamethrowerPvE, Parent = nameof(PoslockCasting))]
	public bool PosFlameThrower { get; set; } = false;

	[UI("", Action = ActionID.ImprovisationPvE, Parent = nameof(PoslockCasting))]
	public bool PosImprovisation { get; set; } = false;

	[UI("同时按住左右鼠标键时解锁移动", Parent = nameof(PoslockCasting))]
	public bool PosLockMouse { get; set; } = false;

	[ConditionBool, UI("不要打断武装戍卫",
	Description = "武装戍卫为 AOE 减伤而存在时，RSR 不会使用会结束它的技能。",
	Filter = Extra)]
	private static readonly bool _pldlockCasting = false;

	[ConditionBool, UI("不要打断命运之轮",
	Description = "命运之轮为 AOE 减伤而存在时，RSR 不会使用会结束它的技能。",
	Filter = Extra)]
	private static readonly bool _astlockCasting = false;

	[ConditionBool, UI("不要打断幻影连击",
	Description = "幻影连击引导期间，RSR 不会使用会结束它的技能。",
	Filter = Extra)]
	private static readonly bool _blulockCasting = true;

	[JobConfig, UI("药水使用",
	Description = "何时使用宝石药和爆发药。仅支持自动药水使用的循环遵循此项。",
	Filter = AutoItemUsage, Section = 0, PvPFilter = JobFilterType.NoJob)]
	private readonly TinctureUseType _TinctureType = TinctureUseType.InHighEndDuty;

	[ConditionBool, UI("使用防击退技能",
	Description = "敌人咏唱击退列表中的技能时使用亲疏自行和沉稳咏唱。",
	Filter = AutoActionUsage, Section = 2, Order = 1)]
	private static readonly bool _useKnockback = true;

	[ConditionBool, UI("使用 HP 药水",
	Description = "在 技能 > 道具 中单独启用各类药水。",
	Filter = AutoItemUsage, Section = 1, PvPFilter = JobFilterType.NoJob)]
	private static readonly bool _useHpPotions = false;

	[UI("HP 低于此值时使用 HP 药水", Parent = nameof(UseHpPotions), Order = 0)]
	[Range(0, 1, ConfigUnitType.Percent, 0.002f)]
	public float UseHpPotionsPercent { get; set; } = 0.5f;

	[ConditionBool, UI("非战斗时使用 HP 药水", Parent = nameof(UseHpPotions), Order = 1)]
	private static readonly bool _useHpPotionsOutOfCombat = false;

	[UI("敌人将在此时限内死亡时停止使用 HP 药水",
	Description = "战斗中，当敌人平均击杀时间低于此值时停止使用 HP 药水。设为 0 可禁用。",
	Parent = nameof(UseHpPotions), Order = 2)]
	[Range(0, 30, ConfigUnitType.Seconds, 0.02f)]
	public float UseHpPotionsTimeToKill { get; set; } = 0f;

	[ConditionBool, UI("仅在无治疗者或治疗者死亡时", Parent = nameof(UseHpPotions), Order = 3)]
	private static readonly bool _useHpPotionsOnlyWhenNoHealer = false;

	[ConditionBool, UI("使用 MP 药水",
	Description = "在 技能 > 道具 中单独启用各类药水。",
	Filter = AutoItemUsage, Section = 2, PvPFilter = JobFilterType.NoJob)]
	private static readonly bool _useMpPotions = false;

	[UI("MP 低于此值时使用 MP 药水", Parent = nameof(UseMpPotions), Order = 0)]
	[Range(0, 1, ConfigUnitType.Percent, 0.002f)]
	public float UseMpPotionsPercent { get; set; } = 0.5f;

	[ConditionBool, UI("非战斗时使用 MP 药水", Parent = nameof(UseMpPotions), Order = 1)]
	private static readonly bool _useMpPotionsOutOfCombat = false;

	[ConditionBool, UI("使用不死鸟之尾（实验性）",
	Filter = AutoItemUsage, Section = 3, PvPFilter = JobFilterType.NoJob)]
	private static readonly bool _usePhoenixDown = false;

	[ConditionBool, UI("仅在没有可复活者存活时",
	Parent = nameof(UsePhoenixDown))]
	private static readonly bool _usePhoenixDownHealerLogic = true;

	[ConditionBool, UI("对带标记的目标使用 AOE",
	Description = "AOE 技能可以命中带有攻击标记的目标。",
	Parent = nameof(ChooseAttackMark))]
	private static readonly bool _canAttackMarkAOE = true;

	[ConditionBool, UI("教学模式",
		Description = "在热键栏上高亮 RSR 接下来要使用的技能。",
		Filter = UiHotbars)]
	private static readonly bool _teachingMode = false;

	[ConditionBool, UI("战斗中选中循环建议的目标",
		Description = "将你的目标切换到建议技能的目标。适用于最佳目标可能与你当前选择不同的坦克和治疗者。",
		Parent = nameof(TeachingMode))]
	private static readonly bool _teachingModeAutoTarget = false;

	[ConditionBool, UI("在下一技能窗口显示目标提示",
		Description = "在下一技能图标下方显示建议目标名称：未选中时为橙色，已选中时为绿色。",
		Parent = nameof(TeachingMode))]
	private static readonly bool _teachingModeShowTargetHint = false;

	[ConditionBool, UI("在热键栏上显示按键",
		Description = "RSR 使用技能时在热键栏槽位播放按下效果。",
		Filter = UiHotbars)]
	private static readonly bool _keyboardNoise = true;

	[ConditionBool, UI("倒计时开始时开启自动模式",
		Filter = BasicAutoSwitch, Section = 1)]
	private static readonly bool _startOnCountdown = true;

	[ConditionBool, UI("改用手动模式",
			   Parent = nameof(StartOnCountdown))]
	private static readonly bool _countdownStartsManualMode = false;

	[ConditionBool, UI("倒计时结束前开始战斗时关闭",
		Filter = BasicAutoSwitch, Section = 1)]
	private static readonly bool _cancelStateOnCombatBeforeCountdown = false;

	[ConditionBool, UI("让 RSR 自动开启",
		Description = "以下设置所需。它们会在你没有任何输入的情况下开启 RSR 的自动循环。",
		Filter = BasicAutoSwitch, Section = 2)]
	private static readonly bool _AutoOnYes = false;

	[ConditionBool, UI("被攻击时开启手动模式",
			   Parent = nameof(AutoOnYes))]
	private static readonly bool _startOnAttackedBySomeone2 = false;

	[ConditionBool, UI("队伍进入战斗时开启自动模式",
			   Parent = nameof(AutoOnYes))]
	private static readonly bool _startOnPartyIsInCombat2 = false;

	[ConditionBool, UI("团队进入战斗时开启自动模式",
			   Parent = nameof(AutoOnYes))]
	private static readonly bool _startOnAllianceIsInCombat2 = false;

	[ConditionBool, UI("野外战斗中进入战斗时开启自动模式",
			   Description = "博兹雅、优雷卡和月面监视所的危命任务及关键战斗。",
			   Parent = nameof(AutoOnYes))]
	private static readonly bool _startOnFieldOpInCombat2 = false;

	[ConditionBool, UI("以非治疗职业使用治疗技能",
		Description = "允许坦克和 DPS 使用灵银愈合、浴血等技能治疗。",
		Filter = HealingActionCondition, Section = 4)]
	private static readonly bool _useHealWhenNotAHealer = true;

	[JobConfig, UI("打断敌人咏唱",
		Filter = AutoActionUsage, Section = 3,
		PvEFilter = JobFilterType.Interrupt,
		PvPFilter = JobFilterType.NoJob)]
	private static readonly bool _interruptibleMoreCheck = true;

	[ConditionBool, UI("挑衅任何不在禁止挑衅列表中的敌人",
		Description = "跳过 RSR 通常对敌人是否值得挑衅的检查。",
		Filter = AutoActionUsage, Section = 3,
		PvEFilter = JobFilterType.Tank)]
	private static readonly bool _provokeAnything = false;

	[ConditionBool, UI("目标死亡时停止咏唱",
		Filter = AutoActionUsage, Section = 3)]
	private static readonly bool _useStopCasting = false;

	[ConditionBool, UI("驱散所有可驱散减益",
		Description = "否则，敌人附近时 RSR 专注于可驱散减益列表中的减益。",
		Filter = AutoActionUsage, Section = 4,
		PvEFilter = JobFilterType.Dispel, PvPFilter = JobFilterType.NoJob)]
	private static readonly bool _dispelAll = false;

	[ConditionBool, UI("调试模式", Filter = Debug)]
	private static readonly bool _inDebug = false;

	[ConditionBool, UI("启用技能追踪器（仅在开发者要求时）", Filter = Debug)]
	private static readonly bool _enableActionTracer = false;

	[ConditionBool, UI("将追踪器输出镜像到 Dalamud 日志",
		Parent = nameof(EnableActionTracer))]
	private static readonly bool _traceMirrorToPluginLog = false;

	[ConditionBool, UI("使 /rotation Manual 成为切换命令",
		Filter = BasicCommands)]
	private static readonly bool _toggleManual = false;

	[ConditionBool, UI("使 /rotation Auto 成为切换命令",
		Description = "关闭时，再次使用 /rotation Auto 会循环到下一个目标类型。",
		Filter = BasicCommands)]
	private static readonly bool _toggleAuto = false;

	[ConditionBool, UI("显示状态窗口",
		Description = "用于切换自动／手动／关闭的小窗口，也可用 /rotation Control 显示或隐藏。",
		Filter = UiWindows)]
	private static readonly bool _showStateControlWindow = false;

	[ConditionBool, UI("仅在副本中或敌人附近显示 RSR 窗口",
		Description = "适用于控制、下一技能、被拦截技能和技能时间轴窗口，以及教学模式。25 码内的敌人视为附近。",
		Filter = UiWindows, Section = 1)]
	private static readonly bool _onlyShowWithHostileOrInDuty = false;

	[ConditionBool, UI("显示控制窗口",
		Filter = UiWindows)]
	private static readonly bool _showControlWindow = false;

	[ConditionBool, UI("锁定控制窗口",
		Parent = nameof(ShowControlWindow))]
	private static readonly bool _isControlWindowLock = false;

	[ConditionBool, UI("显示特殊命令按钮",
		Description = "控制窗口中的治疗、防御、移动和循环按钮。也可通过窗口右上角按钮显示或隐藏。",
		Parent = nameof(ShowControlWindow))]
	private static readonly bool _showControlWindowSpecials = true;

	[ConditionBool, UI("显示下一技能窗口", Filter = UiWindows)]
	private static readonly bool _showNextActionWindow = false;

	[ConditionBool, UI("显示被拦截技能窗口",
		Description = "显示你按下且 RSR 正等待使用的技能。",
		Filter = UiWindows)]
	private static readonly bool _showInterceptedActionWindow = false;

	[ConditionBool, UI("使信息窗口可点击穿透",
		Description = "适用于下一技能和被拦截技能窗口。",
		Filter = UiWindows, Section = 1)]
	private static readonly bool _isInfoWindowNoInputs = false;

	[ConditionBool, UI("固定信息窗口",
		Description = "适用于下一技能和被拦截技能窗口。",
		Filter = UiWindows, Section = 1)]
	private static readonly bool _isInfoWindowNoMove = false;

	[ConditionBool, UI("显示按键绑定（实验性）",
		Description = "显示下一个技能所在热键栏槽位的按键，仅检查可见热键栏。",
		Parent = nameof(ShowNextActionWindow))]
	private static readonly bool _showNextActionKeybind = false;

	[UI("窗口大小",
		Description = "缩放整个下一技能窗口，包括技能图标、公共冷却条、热键和目标提示。",
		Parent = nameof(ShowNextActionWindow))]
	[Range(0.5f, 3f, ConfigUnitType.Percent, 0.01f)]
	public float NextActionWindowScale { get; set; } = 1f;

	[ConditionBool, UI("使用游戏冷却叠加显示",
		Description = "像游戏热键栏一样在控制窗口的技能图标上绘制冷却。",
		Parent = nameof(ShowControlWindow))]
	private static readonly bool _useOriginalCooldown = false;

	[ConditionBool, UI("始终在技能图标上显示冷却",
		Description = "适用于控制窗口和下一技能窗口。",
		Filter = UiWindows, Section = 1)]
	private static readonly bool _showCooldownsAlways = false;

	[ConditionBool, UI("显示提示",
		Filter = UiInformation)]
	private static readonly bool _showTooltips = true;

	[ConditionBool, UI("在技能右键菜单中添加启用/禁用",
		Description = "在游戏的技能右键菜单中添加条目，用于在 RSR 中启用或禁用该技能。",
		Filter = UiHotbars)]
	private static readonly bool _showContext = true;

	[ConditionBool, UI("在设置窗口顶部显示提示",
		Description = "每 7 秒显示一条不同的提示。",
		Filter = UiInformation)]
	private static readonly bool _showHints = true;

	[ConditionBool, UI("在热键栏上染色禁用技能",
		Description = "你在 RSR 中禁用的技能会在游戏热键栏上染色显示。",
		Filter = UiHotbars)]
	private static readonly bool _reddenDisabledHotbarActions = false;

	[UI("染色", Parent = nameof(ReddenDisabledHotbarActions))]
	public Vector4 HotbarDisabledTintColor { get; set; } = new(1f, 0f, 0f, 0.40f);

	[UI("强调色",
		Description = "整套配色由这一种颜色生成。选择预设，或最后一个色块来自定义颜色。",
		Filter = UiCustomize)]
	public Vector4 UiAccentColor { get; set; } = new(0.690f, 0.125f, 0.122f, 1f);

	[UI("文字大小",
		Description = "在 Dalamud 自身字体大小的基础上缩放文字。",
		Filter = UiCustomize)]
	[Range(0.75f, 2f, ConfigUnitType.Multiplier, Step = 0.05f)]
	public float UiTextScale { get; set; } = 1f;

	[UI("控件大小",
		Description = "缩放按钮、开关、输入框及其他控件。",
		Filter = UiCustomize)]
	[Range(0.75f, 2f, ConfigUnitType.Multiplier, Step = 0.05f)]
	public float UiElementScale { get; set; } = 1f;

	[UI("间距",
		Description = "缩放元素周围及之间的空间，但不改变元素本身大小。",
		Filter = UiCustomize)]
	[Range(0.5f, 2f, ConfigUnitType.Multiplier, Step = 0.05f)]
	public float UiPaddingScale { get; set; } = 1f;

	[UI("动画时长",
		Description = "动画时长，例如折叠窗口或打开卡片。0% 表示关闭。",
		Filter = UiCustomize)]
	[Range(0f, 2f, ConfigUnitType.Percent, Step = 0.05f)]
	public float UiMotionScale { get; set; } = 1f;

	[UI("紧凑布局",
		Description = "更紧凑的内边距和更短的行高，让屏幕显示更多内容。",
		Filter = UiCustomize, Order = 1)]
	public bool UiCompactLayout { get; set; } = false;

	[ConditionBool, UI("内联描述",
		Description = "在设置名称下方显示描述。关闭后改为悬停显示描述。",
		Filter = UiCustomize, Order = 2)]
	private static readonly bool _uiInlineDescriptions = true;

	[UI("仅图标侧边栏",
		Description = "将侧边栏变为窄图标条。悬停图标可查看名称。",
		Filter = UiCustomize, Order = 3)]
	public bool UiIconSidebar { get; set; } = false;

	[ConditionBool, UI("命令排队技能时显示 Toast",
		Description = "确认 /rotation DoAction 命令添加到队列的每个技能。",
		Filter = BasicCommands, Section = 2)]
	private static readonly bool _showToastsAboutDoAction = false;

	[ConditionBool, UI("敌人咏唱凝视/停止技能时停止行动（实验性）",
		Description = "使用凝视/停止列表中的技能。",
		Filter = AutoActionUsage, Section = 3)]
	private static readonly bool _castingStop = false;

	[UI("在咏唱结束前此时长停止", Parent = nameof(CastingStop))]
	[Range(0, 15, ConfigUnitType.Seconds)]
	public float CastingStopTime { get; set; } = 2.5f;

	[ConditionBool, UI("整个咏唱期间停止", Parent = nameof(CastingStop))]
	private static readonly bool _castingStopCalculate = false;

	[ConditionBool, UI("自动治疗阈值", Filter = HealingActionCondition)]
	private static readonly bool _autoHeal = true;

	[ConditionBool, UI("目标高于阈值后停止单体 GCD 治疗（实验性）", Filter = HealingActionCondition, Description = "若其他治疗者的治疗在你咏唱期间使目标高于治疗阈值，则打断咏唱以免浪费 MP。")]
	private static readonly bool _stopHealingAfterThresholdExperimental2 = false;

	[ConditionBool, UI("使用 oGCD 能力技", Filter = AutoActionUsage)]
	private static readonly bool _useAbility = true;

	[ConditionBool, UI("使用副本技能", Filter = AutoActionUsage,
		Description = "允许副本循环使用副本技能，例如博兹雅失传技能、月面监视所幻梦技能和多变职业技能。手动使用或被拦截的副本技能不受影响。")]
	private static readonly bool _useDutyActions = true;

	[ConditionBool, UI("自动爆发",
		Description = "RSR 保持爆发状态开启，循环会在爆发技能就绪后立即使用。关闭此项可自行通过爆发特殊状态把控时机。",
		Filter = AutoActionUsage)]
	private static readonly bool _autoBurst = true;

	[ConditionBool, UI("使用 BossModReborn 检查位移技能（实验性）",
		Description = "在 RSR 自行使用位移技能或会移动你的技能之前，向 BossModReborn 询问目的地是否安全。",
		Filter = AutoActionUsage)]
	private static readonly bool _bmrSafetyCheckAuto = false;

	[ConditionBool, UI("使用防御技能", Filter = AutoActionUsage, Section = 2, Description = "如果你更想自己规划防御技能，例如在大型任务中，请关闭此项。")]
	private static readonly bool _useDefenseAbility = true;

	[ConditionBool, UI("使用单体防御技能", Parent = nameof(UseDefenseAbility))]
	private static readonly bool _useSTDefense = true;

	[ConditionBool, UI("使用 AOE 防御技能", Parent = nameof(UseDefenseAbility))]
	private static readonly bool _useAOEDefense = true;

	[ConditionBool, UI("使用 BossModReborn 时间轴进行主动减伤",
		Description = "加载 BossModReborn 后，RSR 使用其时间轴在全屏 AOE 和坦克死刑命中前使用防御技能。",
		Parent = nameof(UseDefenseAbility), Order = 2)]
	private static readonly bool _useBMRTimeline = false;

	[UI("范围减伤提前量", Description = "全屏 AOE 前多久使用范围减伤。", Parent = nameof(UseBmrTimeline))]
	[Range(1, 15, ConfigUnitType.Seconds, 0.5f)]
	public float BMRRaidwideMitWindow { get; set; } = 5f;

	[UI("坦克死刑减伤提前量", Description = "坦克死刑前多久使用单体减伤。", Parent = nameof(UseBmrTimeline),
		PvEFilter = JobFilterType.Tank)]
	[Range(1, 10, ConfigUnitType.Seconds, 0.5f)]
	public float BMRTankbusterMitWindow { get; set; } = 3f;

	[UI("防击退提前量", Description = "击退前多久使用防击退技能。", Parent = nameof(UseBmrTimeline))]
	[Range(1, 10, ConfigUnitType.Seconds, 0.5f)]
	public float BMRKnockbackWindow { get; set; } = 3f;

	[UI("如此多敌人以你为目标时使用坦克减伤", Parent = nameof(UseDefenseAbility), Order = 1,
		PvEFilter = JobFilterType.Tank)]
	[Range(1, 8, ConfigUnitType.None, 0.05f)]
	public int AutoDefenseNumber { get; set; } = 2;

	[JobConfig, Range(0, 1, ConfigUnitType.Percent, 0.02f)]
	[UI("HP 低于此值时使用坦克减伤", Parent = nameof(UseDefenseAbility),
		PvEFilter = JobFilterType.Tank)]
	private readonly float _healthForAutoDefense = 1;

	[ConditionBool, UI("使用坦克姿态", Parent = nameof(UseAbility),
		PvEFilter = JobFilterType.Tank)]
	private static readonly bool _autoTankStance = true;

	[ConditionBool, UI("队伍中有其他坦克时挑衅", Description = "当队伍中有多个坦克且敌人攻击非坦克队员时挑衅该敌人。",
		Parent = nameof(UseAbility), PvEFilter = JobFilterType.Tank)]
	private static readonly bool _autoProvokeForTank = true;

	[ConditionBool, UI("使用真北",
		Parent = nameof(UseAbility),
		PvEFilter = JobFilterType.Melee)]
	private static readonly bool _autoUseTrueNorth = true;

	[ConditionBool, UI("副本中非战斗时使用加速技能", Parent = nameof(UseAbility))]
	private static readonly bool _autoSpeedOutOfCombat = true;

	[ConditionBool, UI("副本外非战斗时使用加速技能", Parent = nameof(UseAbility))]
	private static readonly bool _autoSpeedOutOfCombatNoDuty = false;

	[ConditionBool, UI("队伍坦克疾跑时疾跑（仅非坦克）", Parent = nameof(UseAbility))]
	private static readonly bool _autoSprintWithTank = false;

	[ConditionBool, UI("使用有利的地面目标技能", Description = "放置庇护所、神圣领域、地星等地面目标治疗。RSR 按以下顺序尝试这些位置：\n1. 队伍坦克（该选项开启时）。\n2. 本区域有利 AOE 位置中离你最近且你靠近的已保存点。无保存点的讨伐战和满编大型任务使用竞技场中心。\n3. Boss。\n4. 你与正被 Boss 锁定的队员之间的某点。\n5. 你自己的位置。\n每个位置都会保持在技能范围和你的视野内。", Filter = HealingActionCondition, Section = 5)]
	private static readonly bool _useGroundBeneficialAbility = true;

	[JobConfig, UI("移动时使用它们", Parent = nameof(UseGroundBeneficialAbility))]
	private static readonly bool _useGroundBeneficialAbilityWhenMoving = false;

	[JobConfig, UI("始终将它们放在自己身上", Description = "跳过 RSR 通常的放置逻辑。", Parent = nameof(UseGroundBeneficialAbility))]
	private static readonly bool _useGroundBeneficialAbilityOnlySelf = false;

	[JobConfig, UI("有队伍坦克时将其放在坦克身上", Description = "跳过 RSR 通常的放置逻辑。", Parent = nameof(UseGroundBeneficialAbility))]
	private static readonly bool _useTargetTankForGroundHeal = false;

	[ConditionBool, UI("显示技能时间轴窗口",
		Description = "滚动显示已使用的技能：上方显示公共冷却技能及其咏唱和冷却，下方显示能力技及其动画锁。",
		Filter = UiWindows)]
	private static readonly bool _showActionTimelineWindow = false;

	[ConditionBool, UI("锁定时间轴",
		Description = "禁止移动或调整时间轴大小，悬停可再次解锁。",
		Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _isActionTimelineLock = false;

	[UI("时间轴大小",
		Description = "缩放整个时间轴，包括图标、轨道和每秒对应的长度。",
		Parent = nameof(ShowActionTimelineWindow))]
	[Range(0.5f, 3f, ConfigUnitType.Percent, 0.01f)]
	public float ActionTimelineWindowScale { get; set; } = 1f;

	[ConditionBool, UI("仅战斗中显示时间轴", Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _actionTimelineOnlyInCombat = true;

	[ConditionBool, UI("仅 RSR 激活时显示时间轴", Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _actionTimelineOnlyWhenActive = true;

	[ConditionBool, UI("在时间轴中显示 oGCD 技能", Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _actionTimelineShowOGCD = true;

	[ConditionBool, UI("在时间轴中显示自动攻击", Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _actionTimelineShowAutoAttack = false;

	[ConditionBool, UI("战斗后将时间轴保存到 JSON 文件", Parent = nameof(ShowActionTimelineWindow))]
	private static readonly bool _actionTimelineSaveToFile = false;

	[ConditionBool, UI("记录敌方 AOE 技能", Filter = ListCastingArea)]
	private static readonly bool _recordCastingArea = true;

	[ConditionBool, UI("战斗结束后关闭",
		Filter = BasicAutoSwitch)]
	private static readonly bool _autoOffAfterCombat = true;

	[ConditionBool, UI("统计 RSR 的技能点击次数",
		Description = "在关于页面显示 RSR 为你点击技能的次数。",
		Filter = UiInformation)]
	private static readonly bool _enableClickingCount = true;

	[ConditionBool, UI("隐藏所有警告",
		Filter = UiInformation)]
	private static readonly bool _hideWarning = false;

	[ConditionBool, UI("非治疗职业仅治疗自己",
		Filter = HealingActionCondition, Section = 4)]
	private static readonly bool _onlyHealSelfWhenNoHealer = false;

	[ConditionBool, UI("非治疗职业仅在没有存活治疗者时治疗",
	Description = "坦克和 DPS 仅在队伍没有治疗者或所有治疗者死亡时使用治疗技能。",
	Filter = HealingActionCondition, Section = 4)]
	private static readonly bool _onlyHealAsNonHealIfNoHealers = false;

	[ConditionBool, UI("在聊天中显示更改的设置",
		Description = "当 /rotation Settings 命令更改设置时，打印该设置及其新值。",
		Filter = BasicCommands, Section = 2)]
	private static readonly bool _ShowToggledSettingInChat = false;

	[ConditionBool, UI("记录敌方击退技能", Filter = ListKnockback)]
	private static readonly bool _recordKnockbackies = false;

	#region Float
	[UI("非战斗超过此时长后关闭",
		Parent = nameof(AutoOffAfterCombat))]
	[Range(0, 600, ConfigUnitType.Seconds)]
	public float AutoOffAfterCombatTime { get; set; } = 30;

	[UI("视野锥形角度", Parent = nameof(OnlyAttackInVisionCone))]
	[Range(0, 90, ConfigUnitType.Degree, 0.02f)]
	public float AngleOfVisionCone { get; set; } = 45;

	[UI("近战远程技能偏移",
		Description = "近战职业仅在目标距离超过近战范围此值时使用远程攻击。",
		Filter = AutoActionUsage, Order = 1,
		PvEFilter = JobFilterType.Melee, PvPFilter = JobFilterType.Melee)]
	[Range(0, 5, ConfigUnitType.Yalms, 0.02f)]
	public float MeleeRangedOffset { get; set; } = 1;

	[UI("队伍最低 HP 低于", Parent = nameof(HealWhenNothingTodo))]
	[Range(0, 1, ConfigUnitType.Percent, 0.002f)]
	public float HealWhenNothingTodoBelow { get; set; } = 0.8f;

	[UI("坦克 HP 低于此值时优先治疗坦克",
		Filter = HealingActionCondition, Section = 1)]
	[Range(0, 1, ConfigUnitType.Percent, 0.02f)]
	public float HealthTankRatio { get; set; } = 0.45f;

	[UI("治疗者 HP 低于此值时优先治疗治疗者",
		Filter = HealingActionCondition, Section = 1)]
	[Range(0, 1, ConfigUnitType.Percent, 0.02f)]
	public float HealthHealerRatio { get; set; } = 0.4f;

	[UI("自身 HP 低于此值时优先治疗自己",
		Filter = HealingActionCondition, Section = 1)]
	[Range(0, 1, ConfigUnitType.Percent, 0.02f)]
	public float HealthSelfRatio { get; set; } = 0.4f;

	[UI("驱散延迟范围",
		Description = "RSR 在驱散前随机等待此范围的时间。",
		Filter = AutoActionUsage, Section = 4, Order = 1,
		PvEFilter = JobFilterType.Dispel, PvPFilter = JobFilterType.NoJob)]
	[Range(0, 10, ConfigUnitType.Seconds, 0.002f)]
	public Vector2 EsunaDelay { get; set; } = new(0f, 0f);

	#region Raise
	[JobConfig, UI("复活优先于治疗或减伤",
		Filter = RaiseActionCondition)]
	private static readonly bool _raisePlayerFirst = false;

	[JobConfig, UI("使用即刻咏唱或连续咏唱复活", Description = "若关闭，RSR 永远不会使用即刻咏唱或连续咏唱复活。",
		Filter = RaiseActionCondition)]
	private static readonly bool _raisePlayerBySwift = true;

	[JobConfig, UI("硬读复活",
		Filter = RaiseActionCondition)]
	private readonly HardCastRaiseType _HardCastRaiseType = HardCastRaiseType.HardCastNormal;

	[JobConfig, UI("复活谁",
		Filter = RaiseActionCondition)]
	private readonly RaiseType _RaiseType = RaiseType.PartyOnly;

	[JobConfig, UI("复活带有死亡之息的玩家",
		Filter = RaiseActionCondition)]
	private static readonly bool _raiseBrinkOfDeath = true;

	[JobConfig, UI("从队伍列表底部向上复活非治疗职业",
		Description = "用于轻锐小队中的第二个治疗者。",
		Filter = RaiseActionCondition)]
	private static readonly bool _h2 = false;

	[JobConfig, UI("没有坦克或治疗死亡时优先复活赤魔法师和召唤师",
		Filter = RaiseActionCondition)]
	private static readonly bool _offRaiserRaise = false;

	[UI("复活延迟范围",
		Description = "RSR 在复活前随机等待此范围的时间。",
		Filter = RaiseActionCondition, Section = 1)]
	[Range(0, 10, ConfigUnitType.Seconds, 0.002f)]
	public Vector2 RaiseDelay2 { get; set; } = new(3f, 3f);

	[Range(0, 10000, ConfigUnitType.None, 100)]
	[UI("MP 低于此值时不要复活",
		Filter = RaiseActionCondition, Section = 1)]
	public int LessMPNoRaise { get; set; } = 2400;
	#endregion

	[UI("AOE 治疗 HP 差异", Description = "RSR 仍使用 AOE 治疗而非单体治疗时队伍 HP 的最大标准差。较低的值要求队伍 HP 更接近。仅当你想微调 AOE 治疗行为时调整。",
		Filter = HealingActionCondition, Section = 1)]
	[Range(0, 0.5f, ConfigUnitType.Percent, 0.02f)]
	public float HealthDifference { get; set; } = 0.25f;

	[ConditionBool, UI("非战斗时治疗队伍成员",
		Filter = HealingActionCondition, Section = 2)]
	private static readonly bool _healOutOfCombat = false;

	[ConditionBool, UI("治疗单人副本 NPC（实验性）", Description = "仅在需要时启用。",
		Filter = HealingActionCondition, Section = 3, Order = 1)]
	private static readonly bool _friendlyBattleNPCHeal = false;

	[ConditionBool, UI("治疗并复活队伍 NPC",
		Filter = HealingActionCondition, Section = 3)]
	private static readonly bool _friendlyPartyNPCHealRaise3 = true;

	[ConditionBool, UI("将你的陆行鸟视为队伍成员",
		Filter = HealingActionCondition, Section = 3, Order = 1)]
	private static readonly bool _chocoboPartyMember = false;

	[ConditionBool, UI("在大型任务中将焦点目标视为队伍成员（实验性）", Description = "包含混沌大型任务。",
		Filter = HealingActionCondition, Section = 3, Order = 1)]
	private static readonly bool _focusTargetIsParty = false;

	[ConditionBool, UI("无其他事可做时使用 GCD 治疗",
		Filter = HealingActionCondition, Section = 2)]
	private static readonly bool _healWhenNothingTodo = true;

	[ConditionBool, UI("将坦克死刑减伤给予 HP 较低的坦克",
		Filter = HealingActionCondition, Section = 1)]
	private static readonly bool _priolowtank = false;

	[UI("特殊状态持续时间",
		Description = "/rotation Special 命令开启范围治疗或爆发等特殊状态时持续多久。",
		Filter = BasicCommands, Section = 1)]
	[Range(1, 20, ConfigUnitType.Seconds, 1f)]
	public float SpecialDuration { get; set; } = 3;

	[UI("停止咏唱延迟范围", Parent = nameof(UseStopCasting))]
	[Range(0, 3, ConfigUnitType.Seconds, 0.002f)]
	public Vector2 StopCastingDelay { get; set; } = new(0.5f, 1);

	[UI("空档期治疗延迟范围", Parent = nameof(HealWhenNothingTodo))]
	[Range(0, 5, ConfigUnitType.Seconds, 0.05f)]
	public Vector2 HealWhenNothingTodoDelay { get; set; } = new(0.5f, 1);

	[UI("倒计时提前量",
		Description = "倒计时结束前多久 RSR 开始咏唱或攻击。",
		Filter = BasicTimer, Section = 1, PvPFilter = JobFilterType.NoJob)]
	[Range(0, 0.7f, ConfigUnitType.Seconds, 0.002f)]
	public float CountDownAhead { get; set; } = 0.4f;

	[UI("点击间隔",
		Description = "RSR 在使用技能之间随机等待此范围的时间。它也会拉开模拟热键栏按键的间隔。",
		Filter = BasicTimer, Section = 1)]
	[Range(0.00f, 0.25f, ConfigUnitType.Seconds, 0.002f)]
	public Vector2 ClickingDelay { get; set; } = new(0.1f, 0.2f);

	[UI("非战斗延迟范围",
		Description = "战斗结束后 RSR 等待多久才使用非战斗技能，例如加速增益。",
		Filter = BasicTimer, Section = 1)]
	[Range(0, 10, ConfigUnitType.Seconds, 0.002f)]
	public Vector2 NotInCombatDelay { get; set; } = new(2, 3);

	[UI("下一技能图标大小",
		Description = "缩放控制窗口中的下一技能图标，以及拦截技能窗口的图标。100% 时，公共冷却技能图标为 40 像素，能力技图标为 30 像素。",
		Parent = nameof(ShowControlWindow), Order = 1)]
	[Range(0, 10, ConfigUnitType.Percent, 0.02f)]
	public float ControlWindowNextSizeRatio { get; set; } = 1.5f;

	[UI("特殊命令按钮大小",
		Description = "同时缩放控制窗口特殊按钮（群体治疗、前进、驱散等）的图标、标签和内边距。100% 时，公共冷却技能图标为 40 像素，能力技图标为 30 像素。",
		Parent = nameof(ShowControlWindow), Order = 1)]
	[Range(0.5f, 3f, ConfigUnitType.Percent, 0.01f)]
	public float ControlWindowSpecialsScale { get; set; } = 1f;

	[UI("GCD 条高度", Parent = nameof(ShowNextActionWindow))]
	[Range(2, 30, ConfigUnitType.Pixels)]
	public float ControlProgressHeight { get; set; } = 8;

	[UI("敌人将在此时限内死亡时停止治疗",
		Description = "战斗中，当敌人平均击杀时间低于此值时停止自动治疗。",
		Filter = HealingActionCondition, Section = 1)]
	[Range(0, 30, ConfigUnitType.Seconds, 0.02f)]
	public float AutoHealTimeToKill { get; set; } = 8f;

	[UI("最小更新间隔",
		Description = "RSR 更新之间的最小时间。提高它可能改善帧率，但会损害循环性能。",
		Filter = BasicTimer, Order = 1)]
	[JobConfig, Range(0, 0.3f, ConfigUnitType.Seconds, 0.002f)]
	private readonly float _minUpdatingTime = 0.00f;

	[JobConfig, Range(0.05f, 0.4f, ConfigUnitType.Percent)]
	[UI("提前行动", Filter = BasicTimer,
	Description = "RSR 开始排队下一个 GCD 时剩余多少 GCD 时间。这控制 RSR 在单个 GCD 窗口内尝试塞入多少 oGCD：数值越低塞入越多，但可能卡 GCD。")]
	private readonly float _action6head = 0.25f;

	[ConditionBool, UI("移除瞬发技能由延迟引起的动画锁定（请阅读提示！）",
	Description = "不要与 XivAlexander、启用的 BMR 调整或 NoClippy 同时使用 - 若检测到它们，此选项应会自动禁用，但请务必再次检查！",
	Filter = Extra, Section = 1)]
	private static readonly bool _removeAnimationLockDelay = false;

	[UI("最大模拟动画锁定延迟（毫秒）（请阅读提示！）",
	Description = "配置使用动画锁定移除时的最大模拟延迟（毫秒） - 此值必需且不能降为零。设为 20ms 可在自动循环时启用三插。消除三插的最低设置为 26ms。20ms 的最低值已被 FFLogs 接受，不应影响你的日志。",
	Parent = nameof(RemoveAnimationLockDelay))]
	[Range(20, 50, ConfigUnitType.None, 1f)]
	public int AnimationLockDelayMax2 { get; set; } = 26;

	[UI("延迟平滑系数", Parent = nameof(RemoveAnimationLockDelay))]
	[Range(0.3f, 0.95f, ConfigUnitType.None, 0.01f)]
	public float AnimLockDelaySmoothing { get; set; } = 0.3f;

	[ConditionBool, UI("移除帧率引起的冷却延迟",
	Description = "动态调整冷却和动画锁，确保排队的技能无论帧率限制如何都能立即执行。",
	Filter = Extra, Section = 1)]
	private static readonly bool _removeCooldownDelay = false;

	[UI("最大冷却调整（毫秒）", Parent = nameof(RemoveCooldownDelay))]
	[Range(10, 150, ConfigUnitType.None, 1f)]
	public int CooldownAdjustMaxMs { get; set; } = 100;

	[UI("高亮颜色", Parent = nameof(TeachingMode))]
	public Vector4 TeachingModeColor { get; set; } = new(0f, 1f, 0f, 1f);

	[UI("锁定时背景", Parent = nameof(ShowControlWindow), Order = 1)]
	public Vector4 ControlWindowLockBg { get; set; } = new(0, 0, 0, 0.55f);

	[UI("解锁时背景", Parent = nameof(ShowControlWindow), Order = 1)]
	public Vector4 ControlWindowUnlockBg { get; set; } = new(0, 0, 0, 0.75f);

	[UI("信息窗口背景",
		Description = "适用于下一技能、被拦截技能和技能时间轴窗口。",
		Filter = UiWindows, Section = 1, Order = 1)]
	public Vector4 InfoWindowBg { get; set; } = new(0, 0, 0, 0.4f);
	#endregion

	#region Target
	[JobConfig, UI("接敌设置", Description = "RSR 攻击哪些敌人。", Filter = TargetConfig, PvPFilter = JobFilterType.NoJob)]
	private readonly TargetHostileType _hostileType = TargetHostileType.AllTargetsWhenSoloInDuty;

	[ConditionBool, UI("没有目标时选中最附近的敌人",
		Description = "战斗中，当没有选中目标且附近没有有效技能目标时。手动模式同样生效。",
		Filter = TargetConfig, Order = 1)]
	private static readonly bool _targetFreely = false;

	[ConditionBool, UI("延迟自动选目标",
		Filter = TargetConfig, Order = 1)]
	private static readonly bool _targetDelayEnable = false;

	[UI("自动选目标延迟范围", Description = "RSR 锁定新产生仇恨或新目标前等待多久。不要设置过低，否则可能把新刷出的副本怪物从坦克身上拉走。",
		Parent = nameof(TargetDelayEnable))]
	[Range(0, 3, ConfigUnitType.Seconds)]
	public Vector2 TargetDelay { get; set; } = new(0f, 0f);

	[ConditionBool, UI("所有技能硬目标", Description = "关闭时，RSR 仅使用游戏对友方的软目标选择来进行治疗、护盾等。",
		Filter = TargetConfig, Order = 1)]
	private static readonly bool _switchTargetFriendly2 = false;

	[ConditionBool, UI("优先带攻击标记的目标",
	Filter = TargetConfig, Section = 1)]
	private static readonly bool _chooseAttackMark = true;

	[ConditionBool, UI("永不攻击带停止标记的目标",
	Filter = TargetConfig, Section = 1)]
	private static readonly bool _filterStopMark2 = false;

	[ConditionBool, UI("优先敌人部位",
	Description = "例如泰坦之心。",
	Filter = TargetConfig, Section = 1)]
	private static readonly bool _prioEnemyParts = true;

	[ConditionBool, UI("优先危命目标",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool _targetFatePriority = true;

	[ConditionBool, UI("危命任务中仅攻击危命敌人",
	Description = "在危命任务中只选中其敌人。危命任务外忽略危命敌人。",
	Filter = TargetConfig, Section = 1)]
	private static readonly bool _ignoreNonFateInFate = true;

	[ConditionBool, UI("在危命任务中优先孤独目标",
		Description = "孤独目标出现时忽略其他所有危命目标。",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool forlornPriority = true;

	[ConditionBool, UI("优先狩猎、古武和理符目标",
		Description = "古武目标选择已知存在问题。",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool _targetHuntingRelicLevePriority = true;

	[ConditionBool, UI("优先任务目标",
		Description = "覆盖接敌设置。",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool _targetQuestPriority = true;

	[ConditionBool, UI("不要选中其他玩家的任务敌人",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool targetQuestThings3 = true;

	[ConditionBool, UI("小型目标类型优先低 HP 目标",
		Description = "存在多个小型目标时，选择 HP 最低而非最高的。",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool _smallHP = false;

	[ConditionBool, UI("大型目标类型优先低 HP 目标",
		Description = "存在多个大型目标时，选择 HP 最低而非最高的。",
		Filter = TargetConfig, Section = 1)]
	private static readonly bool _bigHP = false;

	[ConditionBool, UI("仅攻击屏幕上的目标",
		Filter = TargetConfig, Section = 2)]
	private static readonly bool _onlyAttackInView = false;

	[ConditionBool, UI("仅攻击视野锥形内的目标",
		Filter = TargetConfig, Section = 2)]
	private static readonly bool _onlyAttackInVisionCone = false;

	[ConditionBool, UI("忽略木桩",
		Filter = TargetConfig, Section = 2)]
	private static readonly bool _disableTargetDummys = false;

	[ConditionBool, UI("将 1 HP 目标视为无敌",
	Description = "用于少数没有状态标识但实际无敌的目标。",
	Filter = TargetConfig, Section = 2)]
	private static readonly bool _filterOneHPInvincible = true;

	[UI("Boss 击杀时间",
		Description = "击杀时间长于此值的目标视为 Boss。",
		Filter = TargetConfig, Section = 3)]
	[Range(10, 1800, ConfigUnitType.Seconds, 0.02f)]
	public float BossTimeToKill { get; set; } = 90;

	[UI("濒死击杀时间",
		Description = "击杀时间短于此值的目标视为濒死。",
		Filter = TargetConfig, Section = 3)]
	[Range(0, 60, ConfigUnitType.Seconds, 0.02f)]
	public float DyingTimeToKill { get; set; } = 10;

	[UI("濒死 HP",
		Description = "HP 低于此值的目标视为濒死。",
		Filter = TargetConfig, Section = 3)]
	[Range(0, 0.1f, ConfigUnitType.Percent, 0.01f)]
	public float IsDyingConfig { get; set; } = 0.02f;

	[ConditionBool, UI("将木桩视为 Boss",
		Filter = TargetConfig, Section = 3)]
	private static readonly bool _dummyBoss = true;

	[UI("位移目标角度",
		Description = "位移技能选择目标时的锥形宽度：角色前方，或以屏幕中心为瞄准点时从角色向上展开。",
		Filter = TargetConfig, Section = 4)]
	[Range(0, 90, ConfigUnitType.Degree, 0.02f)]
	public float MoveTargetAngle { get; set; } = 24;

	[UI("仅在距离小于此值时使用伤害位移技能",
		Description = "造成伤害的位移技能仅对距离小于此值的目标使用。",
		Filter = TargetConfig, Section = 4)]
	[Range(0, 30, ConfigUnitType.Yalms, 1f)]
	public float DistanceForMoving2 { get; set; } = 3f;

	[ConditionBool, UI("将位移技能瞄准屏幕中心",
	Description = "关闭时，位移技能瞄准角色面向的方向。",
	Filter = TargetConfig, Section = 4)]
	private static readonly bool _moveTowardsScreenCenter = false;

	[ConditionBool, UI("使用地面目标位移技能时移动到最远距离",
		Filter = TargetConfig, Section = 4)]
	private static readonly bool _moveAreaActionFarthest = false;

	[UI("/rotation Cycle 的切换方式", Filter = BasicCommands, Order = 1)]
	public CycleType CycleType { get; set; } = CycleType.CycleNormal;
	#endregion
}
