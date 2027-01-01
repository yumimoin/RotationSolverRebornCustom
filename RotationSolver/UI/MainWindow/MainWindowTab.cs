namespace RotationSolver.UI;

[AttributeUsage(AttributeTargets.Field)]
internal class TabSkipAttribute : Attribute
{
}

internal enum MainWindowTab : byte
{
	[TabSkip] About,
	[TabSkip] Rotation,

	[Description("实用信息和宏列表。")]
	Main,

	[Description("循环专属配置。")]
	Job,

	[Description("配置副本循环。")]
	DutyRotation,

	[Description("配置当前职业的技能和自定义条件。")]
	Actions,

	[Description("配置反应式技能和状态效果列表。")]
	List,

	[Description("配置基础设置。")]
	Basic,

	[Description("配置用户界面设置。")]
	UI,

	[Description("配置常规技能使用与控制设置。")]
	Auto,

	[Description("配置目标选择设置。")]
	Target,

	[Description("副本专属设置。")]
	Duty,

	[Description("配置可选实用功能。")]
	Extra,

	[Description("面向开发者和循环作者的调试选项（不使用时请禁用）。")]
	Debug,

	[Description("配置 AutoDuty 设置并查看相关信息。")]
	AutoDuty,
}

internal static class MainWindowTabExtensions
{
	public static FontAwesomeIcon Glyph(this MainWindowTab tab)
	{
		return tab switch
		{
			MainWindowTab.About => FontAwesomeIcon.InfoCircle,
			MainWindowTab.Main => FontAwesomeIcon.Home,
			MainWindowTab.Rotation => FontAwesomeIcon.Sync,
			MainWindowTab.Job => FontAwesomeIcon.UserShield,
			MainWindowTab.DutyRotation => FontAwesomeIcon.Dungeon,
			MainWindowTab.Actions => FontAwesomeIcon.Bolt,
			MainWindowTab.List => FontAwesomeIcon.ListUl,
			MainWindowTab.Basic => FontAwesomeIcon.SlidersH,
			MainWindowTab.UI => FontAwesomeIcon.Desktop,
			MainWindowTab.Auto => FontAwesomeIcon.Robot,
			MainWindowTab.Target => FontAwesomeIcon.Crosshairs,
			MainWindowTab.Duty => FontAwesomeIcon.Shield,
			MainWindowTab.Extra => FontAwesomeIcon.PuzzlePiece,
			MainWindowTab.Debug => FontAwesomeIcon.Bug,
			MainWindowTab.AutoDuty => FontAwesomeIcon.Route,
			_ => FontAwesomeIcon.Circle,
		};
	}

	public static string CNString(this MainWindowTab tab)
	{
		return tab switch
		{
			MainWindowTab.About => "关于",
			MainWindowTab.Rotation => "循环",
			MainWindowTab.Main => "主窗口",
			MainWindowTab.Job => "职业",
			MainWindowTab.Duty => "任务",
			MainWindowTab.Actions => "技能",
			MainWindowTab.List => "列表",
			MainWindowTab.Basic => "基础",
			MainWindowTab.UI => "界面",
			MainWindowTab.Auto => "自动",
			MainWindowTab.Target => "目标",
			MainWindowTab.Extra => "额外",
			MainWindowTab.Debug => "调试",
			_ => tab.ToString()
		};
	}
}
