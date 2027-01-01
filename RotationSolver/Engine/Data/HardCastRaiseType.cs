namespace RotationSolver.Engine.Data;

/// <summary>
/// Hostile target.
/// </summary>
public enum HardCastRaiseType : byte
{
	/// <summary>
	///
	/// </summary>
	[Description("不要硬读复活")]
	NoHardCast,

	/// <summary>
	///
	/// </summary>
	[Description("即刻咏唱冷却中时复活")]
	HardCastNormal,

	/// <summary>
	///
	/// </summary>
	[Description("即刻咏唱冷却中且其他治疗者死亡时复活")]
	HardCastOnlyHealer,

	/// <summary>
	///
	/// </summary>
	[Description("即刻咏唱冷却中且冷却时间高于复活咏唱时间时复活")]
	HardCastSwiftCooldown,

	/// <summary>
	/// 
	/// </summary>
	[Description("即刻咏唱冷却中且冷却时间高于复活咏唱时间且其他治疗者死亡时复活")]
	HardCastOnlyHealerSwiftCooldown,
}