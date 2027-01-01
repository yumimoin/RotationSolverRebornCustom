namespace RotationSolver.Engine.Data;

/// <summary>
/// The type of description.
/// </summary>
public enum DescType : byte
{
	/// <summary>
	/// No description.
	/// </summary>
	None,

	/// <summary>
	/// Burst actions.
	/// </summary>
	[Description("爆发技能")]
	BurstActions,

	/// <summary>
	/// Area heal GCDs.
	/// </summary>
	[Description("范围治疗 GCD")]
	HealAreaGCD,

	/// <summary>
	/// Area heal oGCDs.
	/// </summary>
	[Description("范围治疗能力技")]
	HealAreaAbility,

	/// <summary>
	/// Single target heal GCDs.
	/// </summary>
	[Description("单体治疗 GCD")]
	HealSingleGCD,

	/// <summary>
	/// Single target heal oGCDs.
	/// </summary>
	[Description("单体治疗能力技")]
	HealSingleAbility,

	/// <summary>
	/// Area defensive GCDs (shields, mitigation, etc).
	/// </summary>
	[Description("范围防御 GCD")]
	DefenseAreaGCD,

	/// <summary>
	/// Area defensive oGCDs (shields, mitigation, etc).
	/// </summary>
	[Description("范围防御能力技")]
	DefenseAreaAbility,

	/// <summary>
	/// Single target defensive GCDs (shields, mitigation, etc).
	/// </summary>
	[Description("单体防御 GCD")]
	DefenseSingleGCD,

	/// <summary>
	/// Single target defensive oGCDs (shields, mitigation, etc).
	/// </summary>
	[Description("单体防御能力技")]
	DefenseSingleAbility,

	/// <summary>
	/// Move forward GCD.
	/// </summary>
	[Description("前进 GCD")]
	MoveForwardGCD,

	/// <summary>
	/// Move forward ability.
	/// </summary>
	[Description("前进能力技")]
	MoveForwardAbility,

	/// <summary>
	/// Move back ability.
	/// </summary>
	[Description("后退能力技")]
	MoveBackAbility,

	/// <summary>
	/// Speed ability.
	/// </summary>
	[Description("加速能力技")]
	SpeedAbility,
}