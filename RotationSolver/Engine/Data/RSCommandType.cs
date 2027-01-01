namespace RotationSolver.Engine.Data;

/// <summary>
/// Special State.
/// </summary>
public enum SpecialCommandType : byte
{
	/// <summary>
	/// To end this special duration before the set time.
	/// </summary>
	[Description("在设定时间之前结束此特殊状态。")]
	EndSpecial,

	/// <summary>
	/// Open a window to use AoE heal.
	/// </summary>
	[Description("开启使用范围治疗的窗口。")]
	HealArea,

	/// <summary>
	/// Open a window to use single heal.
	/// </summary>
	[Description("开启使用单体治疗的窗口。")]
	HealSingle,

	/// <summary>
	/// Open a window to use AoE defense.
	/// </summary>
	[Description("开启使用范围防御的窗口。")]
	DefenseArea,

	/// <summary>
	/// Open a window to use single defense.
	/// </summary>
	[Description("开启使用单体防御的窗口。")]
	DefenseSingle,

	/// <summary>
	/// Open a window to use Esuna, tank stance actions or True North.
	/// </summary>
	[Description("开启使用净化、坦克姿态或背对的窗口。")]
	DispelStancePositional,

	/// <summary>
	/// Open a window to use Raise or Shirk.
	/// </summary>
	[Description("开启使用复活或退避的窗口。")]
	RaiseShirk,

	/// <summary>
	/// Open a window to move forward.
	/// </summary>
	[Description("开启前进窗口。")]
	MoveForward,

	/// <summary>
	/// Open a window to move back.
	/// </summary>
	[Description("开启后退窗口。")]
	MoveBack,

	/// <summary>
	/// Open a window to use knockback immunity actions.
	/// </summary>
	[Description("开启使用防击退技能的窗口。")]
	AntiKnockback,

	/// <summary>
	/// Open a window to burst.
	/// </summary>
	[Description("开启爆发窗口。")]
	Burst,

	/// <summary>
	/// Open a window to speed up.
	/// </summary>
	[Description("开启加速窗口。")]
	Speed,

	/// <summary>
	/// Open a window to use limit break.
	/// </summary>
	[Description("开启使用极限技的窗口。")]
	LimitBreak,

	/// <summary>
	/// Open a window to do not use the casting action.
	/// </summary>
	[Description("开启不使用咏唱技能的窗口。")]
	NoCasting,

	/// <summary>
	/// Intercepting action.
	/// </summary>
	[Description("RSR 正在拦截技能时的指示。")]
	Intercepting,
}

/// <summary>
/// The state of the plugin.
/// </summary>
public enum StateCommandType : byte
{
	/// <summary>
	/// Stop the addon. Always remember to turn it off when it is not in use!
	/// </summary>
	[Description("停止插件。不用时请务必将其关闭！")]
	Off,

	/// <summary>
	/// Start the addon in Auto mode. When out of combat or when combat starts, switches the target according to the set condition.
	/// </summary>
	[Description("以自动模式启动插件。非战斗或战斗开始时，根据设定的条件切换目标。\r\n可选：在命令末尾附加目标类型。例如：/rotation Auto Big")]
	Auto,

	/// <summary>
	/// Start the addon in Target-Only mode. RSR will auto-select targets per normal logic but will not perform any actions.
	/// </summary>
	[Description("以仅目标模式启动。RSR 将按常规逻辑自动选择目标，但不会执行任何技能。")]
	TargetOnly,

	/// <summary>
	/// Start the addon in Manual mode. You need to choose the target manually. This will bypass any engage settings that you have set up and will start attacking immediately once something is targeted.
	/// </summary>
	[Description("以手动模式启动插件。你需要手动选择目标。这将绕过你设置的所有接敌设置，一旦选中目标就会立即开始攻击。")]
	Manual,

	/// <summary>
	/// 
	/// </summary>
	[Description("此模式由 Autoduty 插件管理")]
	AutoDuty,

	/// <summary>
	/// 
	/// </summary>
	[Description("此模式由 Henchman 插件或任何其他仅要求 RSR 执行循环而不进行目标选择的插件管理。")]
	Henched,

	/// <summary>
	/// 
	/// </summary>
	[Description("用于 PvP 特定活动的可选模式。")]
	PvP,
}

/// <summary>
/// CN DTR strings.
/// </summary>
public static class StateCommandTypeExtensions
{
	/// <summary>
	///
	/// </summary>
	public static string CNString(this StateCommandType stateCommandType)
	{
		return stateCommandType switch
		{
			StateCommandType.Off => "关闭",
			StateCommandType.Auto => "自动目标",
			StateCommandType.Manual => "手动目标",
			_ => stateCommandType.ToString(),
		};
	}
}

/// <summary>
/// Some Other Commands.
/// </summary>
public enum OtherCommandType : byte
{
	/// <summary>
	/// Open the settings.
	/// </summary>
	[Description("打开设置。")]
	Settings,

	/// <summary>
	/// Open the rotations.
	/// </summary>
	[Description("打开循环。")]
	Rotations,

	/// <summary>
	/// Open the rotations.
	/// </summary>
	[Description("打开副本循环。")]
	DutyRotations,

	/// <summary>
	/// Perform the actions.
	/// </summary>
	[Description("在给定秒数内使用技能，例如「治疗 II-5」。末尾加上宏目标如 <t>、<f>、<mo> 或 <2>，或目标类型如 <LowHP> 或 <Big>，以选择作用对象。")]
	DoActions,

	/// <summary>
	/// Toggle the actions.
	/// </summary>
	[Description("切换技能开关。")]
	ToggleActions,

	/// <summary>
	/// Do the next action.
	/// </summary>
	[Description("执行下一个技能。")]
	NextAction,

	/// <summary>
	/// Cycles between states following the /rotation Cycle behavior setting in Basic > Commands.
	/// </summary>
	[Description("按照 基础 > 命令 中的 /rotation Cycle 的切换方式设置在状态之间循环。")]
	Cycle,

	/// <summary>
	/// Open the autorotation state window with the Auto, Manual and Off buttons.
	/// </summary>
	[Description("打开带有自动、手动和关闭按钮的运行状态窗口。")]
	Control,

	/// <summary>
	/// Open the update notes.
	/// </summary>
	[Description("打开更新说明。")]
	Changelog,
}