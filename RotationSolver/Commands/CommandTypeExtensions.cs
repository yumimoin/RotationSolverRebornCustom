namespace RotationSolver.Commands
{
	public static class CommandTypeExtensions
	{
		public static string ToStateString(this StateCommandType stateType)
		{
			var mode = stateType switch
			{
				StateCommandType.Auto => $"自动（{DataCenter.TargetingType.GetDescription()}）",
				StateCommandType.TargetOnly => $"自选（{DataCenter.TargetingType.GetDescription()}）",
				StateCommandType.Manual => "手动",
				StateCommandType.Off => "关闭",
				StateCommandType.AutoDuty => $"AutoDuty（{DataCenter.TargetingType.GetDescription()}）",
				StateCommandType.Henched => "外部",
				StateCommandType.PvP => "PvP",
				_ => stateType.ToString(),
			};
			return $"当前模式：{mode}";
		}

		public static string ToSpecialString(this SpecialCommandType specialType)
		{
			return specialType switch
			{
				SpecialCommandType.EndSpecial => "结束特殊状态",
				SpecialCommandType.HealArea => "范围治疗",
				SpecialCommandType.HealSingle => "单体治疗",
				SpecialCommandType.DefenseArea => "范围减伤",
				SpecialCommandType.DefenseSingle => "单体减伤",
				SpecialCommandType.DispelStancePositional => "驱散／坦克姿态／身位",
				SpecialCommandType.RaiseShirk => "复活／退避",
				SpecialCommandType.MoveForward => "前进",
				SpecialCommandType.MoveBack => "后退",
				SpecialCommandType.AntiKnockback => "防击退",
				SpecialCommandType.Burst => "爆发",
				SpecialCommandType.Speed => "加速",
				SpecialCommandType.LimitBreak => "极限技",
				SpecialCommandType.NoCasting => "禁止咏唱",
				SpecialCommandType.Intercepting => "技能拦截",
				_ => specialType.ToString(),
			};
		}
	}
}