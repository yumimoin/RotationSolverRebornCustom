namespace RotationSolver.Configuration;

internal partial class Configs
{
	#region Duty Specific
	[ConditionBool, UI("不要对免疫的敌人使用固定伤害或即死技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockflatdamagedeathimmuneBLU = false;

	[ConditionBool, UI("不要对免疫的敌人使用迟缓技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockslowimmuneBLU = false;

	[ConditionBool, UI("不要对免疫的敌人使用石化技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockpetrificationimmuneBLU = false;

	[ConditionBool, UI("不要对免疫的敌人使用麻痹技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockparalysisimmuneBLU = false;

	[ConditionBool, UI("不要对免疫的敌人使用打断技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockinterruptimmuneBLU = false;

	[ConditionBool, UI("不要对免疫的敌人使用致盲技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockblindimmuneBLU = false;

	[ConditionBool, UI("不要对免疫的敌人使用眩晕技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockstunimmuneBLU = false;

	[ConditionBool, UI("不要对免疫的敌人使用催眠技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blocksleepimmuneBLU = false;

	[ConditionBool, UI("不要对免疫的敌人使用束缚技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockbindimmuneBLU = false;

	[ConditionBool, UI("不要对免疫的敌人使用减速技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockheavyimmuneBLU = false;

	[ConditionBool, UI("不要对免疫该属性的敌人使用该属性技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blockimmuneBLU = true;

	[ConditionBool, UI("仅使用敌人所弱属性的技能", Filter = DutySpecificTheMaskedCarnivale)]
	private static readonly bool _blocknonweakBLU = false;

	[ConditionBool, UI("仍允许无属性技能", Filter = DutySpecificTheMaskedCarnivale, Parent = nameof(BlocknonweakBlu))]
	private static readonly bool _allowunaspectedBLU = true;

	[ConditionBool, UI("O12S - 数据包过滤逻辑",
	Description = "若你拥有对应的数据包过滤（Packet Filter）状态，将 OmegaM/OmegaF 视为免疫（同样适用于普通难度）。",
	Filter = DutySpecificSavage)]
	private static readonly bool _o12sOmegaMF = true;

	[ConditionBool, UI("M8S - 狼群/石群逻辑",
	Description = "若你没有对应的状态，将风之狼/石之狼视为免疫。",
	Filter = DutySpecificSavage)]
	private static readonly bool _m8sWindStone = true;

	[ConditionBool, UI("M9S - 仅使用顺劈逻辑",
	Description = "当钉子、Boss 和链枷同时靠近时，可解决目标选择问题。",
	Filter = DutySpecificSavage)]
	private static readonly bool _m9sCleaveOnly = true;

	[ConditionBool, UI("M9S - 细胞目标选择逻辑",
	Description = "若你没有对应的状态，将 Cells 视为免疫。",
	Filter = DutySpecificSavage)]
	private static readonly bool _m9sCellTargeting = true;

	[ConditionBool, UI("M9S - 小怪目标选择逻辑",
	Description = "根据职能和与目标的距离优先选择 Doornail 或 Flail。",
	Filter = DutySpecificSavage)]
	private static readonly bool _m9sAdsTargeting = true;

	[ConditionBool, UI("M10S - 火蛇/水蛇目标选择逻辑",
	Description = "拥有火蛇增益时优先 Red Hot，拥有水蛇增益时优先 Deep Blue（同样适用于普通难度）。",
	Filter = DutySpecificSavage)]
	private static readonly bool _m10sBroTargeting = true;

	[ConditionBool, UI("俾斯麦歼殛战 - 鲸背逻辑",
	Description = "若你没有鲸背状态，将俾斯麦之壳/俾斯麦之冠视为免疫。",
	Filter = DutySpecificExtreme)]
	private static readonly bool _limitlessBlueTargeting = true;

	[ConditionBool, UI("灰烬漂流极神 - Pall 目标选择逻辑",
	Description = "若你没有对应的状态，将 Pall of Rage/Pall of Grief 视为免疫。",
	Filter = DutySpecificExtreme)]
	private static readonly bool _cinderDriftPallTargeting = true;

	[ConditionBool, UI("守护者还是毁灭者 - 暗影逻辑",
	Description = "若你没有对应的状态，将暗影视为免疫。",
	Filter = DutySpecificExtreme)]
	private static readonly bool _theUnmakingShadow = true;

	[ConditionBool, UI("亚历山大绝境战 - Jagd Doll 逻辑",
	Description = "Jagd Doll 小怪 HP 低于 25% 时将其视为免疫。",
	Filter = DutySpecificUltimate)]
	private static readonly bool _teaJagdDoll = true;

	[ConditionBool, UI("亚历山大绝境战 - 真心逻辑",
	Description = "将 True Heart 小怪视为免疫。",
	Filter = DutySpecificUltimate)]
	private static readonly bool _teaTrueHeart = true;

	[ConditionBool, UI("欧米茄绝境验证战 - 数据包过滤逻辑",
	Description = "若你拥有对应的数据包过滤状态，将 OmegaM/OmegaF 视为免疫。",
	Filter = DutySpecificUltimate)]
	private static readonly bool _topOmegaMF = true;

	[ConditionBool, UI("光暗未来绝境战 - 暗黑水晶逻辑",
	Description = "将黑暗水晶小怪视为免疫。",
	Filter = DutySpecificUltimate)]
	private static readonly bool _fruCrystalOfDarkness = true;

	[ConditionBool, UI("妖星乱舞绝境战 - 英雄/反派逻辑",
	Description = "若你没有对应的状态，将 Boss 视为免疫。",
	Filter = DutySpecificUltimate)]
	private static readonly bool _dmuBossImmune = true;

	[ConditionBool, UI("国境防线基姆利特暗区 - 巨人鲁布瑞卡图斯逻辑",
	Description = "当巨人鲁布瑞卡图斯咏唱导致其死亡的脚本化技能时，将其视为免疫。",
	Filter = DutySpecificDungeon)]
	private static readonly bool _colossusRubricatusImmune = true;

	[ConditionBool, UI("水妖幻园多恩美格禁园 - 说谎者里拉逻辑",
	Description = "若你没有 Unfooled 状态，将说谎者里拉视为免疫。",
	Filter = DutySpecificDungeon)]
	private static readonly bool _dohnMhegLyre = true;

	[ConditionBool, UI("永久幽界中央终端 - 狱卒逻辑",
	Description = "若你没有对应的增益，将第二个 Boss 战中的狱卒视为免疫。",
	Filter = DutySpecificDungeon)]
	private static readonly bool _jailerImmune = true;

	[ConditionBool, UI("分叉塔：血 - 死星逻辑",
	Description = "若你没有对应的状态，将 Triton/Nereid/Phobos 视为免疫。",
	Filter = DutySpecificFieldOps)]
	private static readonly bool _forkedtowerDeadStar = true;

	[ConditionBool, UI("分叉塔：魔法 - 第一个 Boss 英雄/反派逻辑",
	Description = "若你没有对应的状态，将分叉塔的第一个 Boss 视为免疫。",
	Filter = DutySpecificFieldOps)]
	private static readonly bool _forkedtowerFirstBossVillianHero = true;

	[ConditionBool, UI("北之角 CE - 微型法师目标选择逻辑",
	Description = "若你距离超过 5 码且它们咏唱进度不是最深，将 Tiny Mage CE 怪物视为免疫。",
	Filter = DutySpecificFieldOps)]
	private static readonly bool _northHornTinyMage = true;

	[ConditionBool, UI("月面监视所 - 追踪元素弱点",
	Description = "追踪敌人的元素弱点以便向开发者报告。参见 调试 > 月面监视所弱点。",
	Filter = DutySpecificFieldOps)]
	private static readonly bool _elementalWeaknessTracking = false;

	[ConditionBool, UI("朝圣交错路 - 显赫悲伤逻辑",
	Description = "若你没有光明复仇增益，将显赫悲伤视为免疫；若你没有黑暗复仇增益，将吞噬者视为免疫。",
	Filter = DutySpecificDeepDungeon)]
	private static readonly bool _eminent = true;

	[ConditionBool, UI("水晶塔 古代人迷宫 - 塔纳托斯逻辑",
	Description = "若你没有星灵调整增益，将塔纳托斯视为免疫。",
	Filter = DutySpecificAlliance)]
	private static readonly bool _thanatosImmune = true;

	[ConditionBool, UI("魔航船虚无方舟 - 伊尔明苏尔与锯齿逻辑",
	Description = "若你没有对应的增益，将伊尔明苏尔和锯齿视为免疫。",
	Filter = DutySpecificAlliance)]
	private static readonly bool _irminsulSawtoothImmune = true;

	[ConditionBool, UI("人偶军事基地 - 上位飞行单元逻辑",
	Description = "若你没有对应的增益，将每个上位飞行单元视为免疫。",
	Filter = DutySpecificAlliance)]
	private static readonly bool _superiorFlightUnitImmune = true;

	[ConditionBool, UI("典范之破塔 - 汉塞尔与格莱特逻辑",
	Description = "若你处于会被护盾机制反弹伤害的角度，将每个 Hansel/Gretel 视为免疫。",
	Filter = DutySpecificAlliance)]
	private static readonly bool _hanselorGretelShieldedImmune = true;

	[ConditionBool, UI("朱诺：第一巡行 - 方舟天使逻辑",
	Description = "若你没有对应的增益，将每个方舟天使视为免疫。",
	Filter = DutySpecificAlliance)]
	private static readonly bool _jeunoBossImmune = true;

	[ConditionBool, UI("森都：三行 - 复活的亚历山大逻辑",
	Description = "若 Alexander 和/或 Gordius Systems 拥有完美防御，将其视为免疫。",
	Filter = DutySpecificAlliance)]
	private static readonly bool _alexanderImmune = true;

	[ConditionBool, UI("暗黑之云 - 小怪阶段逻辑",
	Description = "若你没有对应的增益，将暗黑之云/Stygian 视为免疫。",
	Filter = DutySpecificChaoticAlliance)]
	private static readonly bool _codImmune = true;

	[ConditionBool, UI("希拉狄哈水道 - 龙族小怪逻辑",
	Description = "将特定龙兽视为免疫，使其按多变副本路径 12 所需顺序死亡。",
	Filter = DutySpecificVariantDungeon)]
	private static readonly bool _drakeImmune = true;

	[ConditionBool, UI("宝物库 - 限时怪物逻辑",
	Description = "在宝物库中优先限时怪物以解决额外战利品机制。",
	Filter = DutySpecificTreasureDungeon)]
	private static readonly bool _treasuredungeontimed = true;

	[ConditionBool, UI("宝物库 - 编号怪物逻辑",
	Description = "将带编号铭牌的怪物按从低到高设为最高优先级以解决额外战利品机制。",
	Filter = DutySpecificTreasureDungeon)]
	private static readonly bool _treasuredungeonnumbered = true;

	[ConditionBool, UI("不灭者的熔炉 - 尤弥尔逻辑",
	Description = "优先沙海鱼人棋子直到其获得麻痹尖刺，然后尤弥尔之壳，壳消失后优先尤弥尔棋子。尤弥尔拥有易伤下降时视为免疫，尤弥尔存活时带刺的海鱼人视为免疫。",
	Filter = DutySpecificCrucibleOfTheUnbroken)]
	private static readonly bool _crucibleYmir = true;

	[ConditionBool, UI("不灭者的熔炉 - 塞壬逻辑",
	Description = "优先爬行棋子，它们会束缚你。",
	Filter = DutySpecificCrucibleOfTheUnbroken)]
	private static readonly bool _crucibleSiren = true;
	#endregion

	#region PvP
	[JobConfig, UI("HP 低于此值时使用防卫",
		Filter = DutySpecificPvP)]
	[Range(0, 1, ConfigUnitType.Percent, 0.02f)]
	private readonly float _healthForGuard = 0.15f;

	[ConditionBool, UI("PvP 中忽略击杀时间", Filter = DutySpecificPvP)]
	private static readonly bool _ignorePvPTTK = true;

	[ConditionBool, UI("在碎晶战中优先 A 级碎晶", Filter = DutySpecificPvP, Order = 1)]
	private static readonly bool _prioAtomelith = false;

	[ConditionBool, UI("在碎晶战中优先 B 级碎晶", Filter = DutySpecificPvP, Order = 1)]
	private static readonly bool _prioBtomelith = false;

	[JobConfig, UI("PvP 中忽略无敌", Filter = DutySpecificPvP)]
	private static readonly bool _ignorePvPInvincibility = false;

	[ConditionBool, UI("PvP 中死亡时关闭",
		 Filter = DutySpecificPvP, Section = 1)]
	private static readonly bool _autoOffWhenDeadPvP = true;

	[ConditionBool, UI("PvP 比赛结束时关闭",
		 Filter = DutySpecificPvP, Section = 1)]
	private static readonly bool _autoOffPvPMatchEnd = true;

	[ConditionBool, UI("PvP 比赛开始时开启",
		 Filter = DutySpecificPvP, Section = 1)]
	private static readonly bool _autoOnPvPMatchStart = true;

	[ConditionBool, UI("在 PvP 中开启 RSR 时使用 PvP 状态",
		 Filter = DutySpecificPvP, Section = 1)]
	private static readonly bool _pvpStateControl = false;

	[ConditionBool, UI("防卫期间不要使用技能",
		 Filter = DutySpecificPvP)]
	private static readonly bool _pvpGuardControl = true;

	[ConditionBool, UI("目标获得防卫时取消咏唱",
		Description = "无视防卫的技能仍会继续咏唱。",
		Filter = DutySpecificPvP)]
	private static readonly bool _pvpGuardCancel = false;

	[ConditionBool, UI("对眩晕使用净化",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifyStun = true;

	[ConditionBool, UI("对沉默使用净化",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifySilence = true;

	[ConditionBool, UI("对深度冻结使用净化",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifyDeepFreeze = true;

	[ConditionBool, UI("对自然奇迹使用净化",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifyMiracleOfNature = true;

	[ConditionBool, UI("对减速使用净化",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifyHeavy = false;

	[ConditionBool, UI("对束缚使用净化",
		 Filter = DutySpecificPvP, Section = 2)]
	private static readonly bool _pvpPurifyBind = false;

	[ConditionBool, UI("HP 低于 50% 时为治疗保留 GCD（实验性）",
		Description = "HP 低于 50% 且 MP 超过 2000 时停止 GCD 循环，将 MP 留给治疗。",
		Filter = DutySpecificPvP)]
	private static readonly bool _pvpGCDLockControl = true;

	[ConditionBool, UI("无目标时疾跑，即使敌人附近（实验性）",
		 Filter = DutySpecificPvP)]
	private static readonly bool _pvpAllowSprintWithoutTarget = true;

	#endregion
}
