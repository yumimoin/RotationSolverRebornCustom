namespace RotationSolver.Engine.Data;

/// <summary>
/// Specifies options for determining whether an action can be used.
/// </summary>
[Flags]
public enum CanUseOption : byte
{
	/// <summary>
	/// No options specified.
	/// </summary>
	None,

	/// <summary>
	/// Skip status provide check.
	/// </summary>
	[Description("跳过状态提供检查")]
	SkipStatusProvideCheck = 1 << 0,

	/// <summary>
	/// Skip combo check.
	/// </summary>
	[Description("跳过连击检查")]
	SkipComboCheck = 1 << 1,

	/// <summary>
	/// Skip casting and moving check.
	/// </summary>
	[Description("跳过咏唱和移动检查")]
	SkipCastingCheck = 1 << 2,

	/// <summary>
	/// Indicates that all stacks should be used up.
	/// </summary>
	[Description("用完所有层数")]
	UsedUp = 1 << 3,

	/// <summary>
	/// Indicates that the action is the last ability.
	/// </summary>
	[Description("在最后一个能力技上")]
	OnLastAbility = 1 << 4,

	/// <summary>
	/// Skip clipping check.
	/// </summary>
	[Description("跳过卡顿检查")]
	SkipClippingCheck = 1 << 5,

	/// <summary>
	/// Skip AoE check.
	/// </summary>
	[Description("跳过 AOE 检查")]
	SkipAoeCheck = 1 << 6,

	/// <summary>
	/// Overriding targettype.
	/// </summary>
	[Description("覆盖目标选择类型")]
	targetOverride = 1 << 7,
}