namespace RotationSolver.Engine.Data;

/// <summary>
/// Hostile target.
/// </summary>
public enum TargetHostileType : byte
{
	/// <summary>
	/// All targets that are in range for any abilities (Tanks/Autoduty).
	/// </summary>
	[Description("范围内所有可被任何技能命中的目标（坦克/Autoduty）")]
	AllTargetsCanAttack,

	/// <summary>
	/// Previously engaged targets (Non-Tanks).
	/// </summary>
	[Description("此前已进入战斗的目标（非坦克）")]
	TargetsHaveTarget,

	/// <summary>
	/// All targets when solo in duty, or previously engaged.
	/// </summary>
	[Description("单人在副本中的所有目标（包括月面监视所），或此前已进入战斗的目标。")]
	AllTargetsWhenSoloInDuty,

	/// <summary>
	/// All targets when solo, or previously engaged.
	/// </summary>
	[Description("单人时的所有目标，或此前已进入战斗的目标。")]
	AllTargetsWhenSolo,

	/// <summary>
	/// Solo Deep Dungeons: out of combat pull the nearest single enemy; in combat only previously engaged.
	/// </summary>
	[Description("单人深层迷宫：若单人，非战斗时拉取最近的单体敌人；战斗时仅攻击此前已进入战斗的目标。")]
	SoloDeepDungeonSmart,
}
