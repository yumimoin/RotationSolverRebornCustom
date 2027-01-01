namespace RotationSolver.Engine.Data;

/// <summary>
/// Hostile target.
/// </summary>
public enum CycleType : byte
{
	/// <summary>
	/// Cycle between first Auto, Manual, and Off
	/// </summary>
	[Description("在首选自动、手动和关闭之间循环")]
	CycleNormal,

	/// <summary>
	/// Cycle between each Auto, Manual, and Off
	/// </summary>
	[Description("在自动、手动和关闭之间循环")]
	CycleAllAuto,

	/// <summary>
	/// Cycle between Auto and Off
	/// </summary>
	[Description("在自动和关闭之间循环")]
	CycleAuto,

	/// <summary>
	/// Cycle between Manual and Off
	/// </summary>
	[Description("在手动和关闭之间循环")]
	CycleManual,

	/// <summary>
	/// Cycle between Manual and Auto
	/// </summary>
	[Description("在手动和自动之间循环")]
	CycleManualAuto,
}