namespace RotationSolver.Engine.Data;

/// <summary>
/// The type of targeting.
/// </summary>
public enum TargetingType
{
	/// <summary>
	/// Find the target whose hit box is biggest.
	/// </summary>
	[Description("大型")]
	Big,

	/// <summary>
	/// Find the target whose hit box is smallest.
	/// </summary>
	[Description("小型")]
	Small,

	/// <summary>
	/// Find the target whose HP is highest.
	/// </summary>
	[Description("高 HP")]
	HighHP,

	/// <summary>
	/// Find the target whose HP is lowest.
	/// </summary>
	[Description("低 HP")]
	LowHP,

	/// <summary>
	/// Find the target whose HP percentage is highest.
	/// </summary>
	[Description("高 HP%")]
	HighHPPercent,

	/// <summary>
	/// Find the target whose HP percentage is lowest.
	/// </summary>
	[Description("低 HP%")]
	LowHPPercent,

	/// <summary>
	/// Find the target whose max HP is highest.
	/// </summary>
	[Description("高最大 HP")]
	HighMaxHP,

	/// <summary>
	/// Find the target whose max HP is lowest.
	/// </summary>
	[Description("低最大 HP")]
	LowMaxHP,

	/// <summary>
	/// Find the target that is nearest.
	/// </summary>
	[Description("最近")]
	Nearest,

	/// <summary>
	/// Find the target that is farthest.
	/// </summary>
	[Description("最远")]
	Farthest,

	/// <summary>
	/// PVP: Find the nearest Healer.
	/// </summary>
	[Description("PvP 中优先攻击治疗者")]
	PvPHealers,

	/// <summary>
	/// PVP: Find the nearest Tank.
	/// </summary>
	[Description("PvP 中优先攻击坦克")]
	PvPTanks,

	/// <summary>
	/// PVP: Find the nearest DPS.
	/// </summary>
	[Description("PvP 中优先攻击 DPS")]
	PvPDPS
}