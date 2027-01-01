namespace RotationSolver.Engine.Data;

/// <summary>
/// Where to use tinctures.
/// </summary>
public enum TinctureUseType : byte
{
	/// <summary>
	/// Do not use tinctures.
	/// </summary>
	[Description("不使用宝石药/爆发药/药水")]
	Nowhere,

	/// <summary>
	/// Only use tinctures in high-end duties.
	/// </summary>
	[Description("在高难副本中使用宝石药/爆发药/药水")]
	InHighEndDuty,

	/// <summary>
	/// Use tinctures anywhere.
	/// </summary>
	[Description("在任何地方使用宝石药/爆发药/药水")]
	Anywhere,
}