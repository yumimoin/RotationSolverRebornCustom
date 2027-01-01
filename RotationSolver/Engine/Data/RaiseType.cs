namespace RotationSolver.Engine.Data;

/// <summary>
/// Specifies who to raise.
/// </summary>
public enum RaiseType : byte
{
	/// <summary>
	/// Raise only party members.
	/// </summary>
	[Description("仅复活队伍成员。")]
	PartyOnly,

	/// <summary>
	/// Raise party members and alliance supports.
	/// </summary>
	[Description("复活队伍成员和团队中的辅助职业。")]
	PartyAndAllianceSupports,

	/// <summary>
	/// Raise party members and alliance healers.
	/// </summary>
	[Description("复活队伍成员和团队中的治疗者。")]
	PartyAndAllianceHealers,

	/// <summary>
	/// Raise All In Duty.
	/// </summary>
	[Description("在副本中复活所有人。")]
	All,

	/// <summary>
	/// Raise all.
	/// </summary>
	[Description("复活所有人。")]
	AllOutOfDuty,

	/// <summary>
	/// Raise all.
	/// </summary>
	[Description("仅复活队伍中的治疗者。")]
	PartyHealersOnly,
}