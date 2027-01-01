namespace RotationSolver.Engine.Attributes;

/// <summary>
/// The range of the configs.
/// </summary>
/// <param name="minValue">min value</param>
/// <param name="maxValue">max value</param>
/// <param name="unitType">the unit type</param>
/// <param name="speed">the speed.</param>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class RangeAttribute(float minValue, float maxValue, ConfigUnitType unitType, float speed = 0.005f) : Attribute
{
	/// <summary>
	/// Min Value
	/// </summary>
	public float MinValue => minValue;

	/// <summary>
	/// Max Value
	/// </summary>
	public float MaxValue => maxValue;

	/// <summary>
	/// Speed
	/// </summary>
	public float Speed => speed;

	public float Step { get; set; }

	/// <summary>
	/// The unit type.
	/// </summary>
	public ConfigUnitType UnitType => unitType;
}

/// <summary>
/// The config unit type.
/// </summary>
public enum ConfigUnitType : byte
{
	/// <summary>
	/// None unit type.
	/// </summary>
	None,

	/// <summary>
	/// 
	/// </summary>
	[Description("时间单位，以秒为单位。")]
	Seconds,

	/// <summary>
	/// 
	/// </summary>
	[Description("角度单位，以度为单位。")]
	Degree,

	/// <summary>
	/// 
	/// </summary>
	[Description("距离单位，以码为单位。")]
	Yalms,

	/// <summary>
	/// 
	/// </summary>
	[Description("比例单位，以百分比表示。")]
	Percent,

	/// <summary>
	/// 
	/// </summary>
	[Description("显示单位，以像素为单位。")]
	Pixels,

	[Description("缩放单位，作为倍数。")]
	Multiplier,
}