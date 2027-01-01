using ECommons.ExcelServices;
using ECommons.GameHelpers;
using RebornMaterial;

namespace RotationSolver.UI;

public partial class MainWindow
{
	private static readonly string[] _supporters =
	[
	"????",
	"3Some",
	"Akurosuki",
	"Alkeid",
	"Armerun",
	"catfourteen",
	"Chaos_co",
	"DeadCode",
	"Drama",
	"Endings",
	"Enyo",
	"everybodysdeath",
	"ExiledxSnake",
	"fishsticks",
	"Frozyn",
	"Gambit79",
	"Headrushed",
	"Jayhow",
	"kaen",
	"Kaspil",
	"Kuroiyaru",
	"kuromiromi",
	"Lemon",
	"LouBird",
	"Miracle Ace",
	"Mirai",
	"Miri",
	"否",
	"NoDice",
	"Plogons",
	"Preset",
	"prismagreen",
	"smf26",
	"Twoshoes",
	"Utterly Hopeless!",
	"Vaex_Darastrix",
	"wangel",
	"Xeltor",
	"KuwoBlack"
	];

	private static readonly string[] _baseUsageHints =
	[
		"右键点击任意技能、设置或开关，可查看/复制其宏聊天命令。",
		"使用 /rsr 作为 /rotation 的简短别名。",
		"使用 /rotation Auto、/rotation Manual 或 /rotation Off 快速切换模式。",
		"使用左上角的搜索框直接跳转到设置。",
		"点击搜索结果中的外链图标跳转到该菜单。",
		"右键点击设置标签可复制一条可直接使用的 /rotation Settings 命令。",
		"技能页：点击技能图标可配置、启用/禁用或设置热键。",
		"技能：切换“在冷却窗口显示”可将技能加入冷却覆盖层。",
		"技能：启用“拦截”可让 RSR 执行你排队的技能（仅 PvE）。",
		"界面 > 信息：启用服务器信息栏状态、弹出通知、更新日志弹窗以及这些提示。",
		"界面 > 自定义界面：更改强调色、文字大小、元素大小和内边距。",
		"界面 > 窗口：启用状态、控制、下一技能、被拦截技能和技能时间轴窗口。",
		"界面 > 窗口：让下一技能和被拦截技能窗口可点击穿透或固定位置。",
		"仅在副本中或有敌人时显示窗口：界面 > 窗口 > 仅在副本中或敌人附近显示 RSR 窗口。",
		"列表页：管理驱散、优先状态、击退、无敌和禁止咏唱列表。",
		"列表页：使用“重置并更新”快速恢复精选列表。",
		"状态列表：按 + 可按名称或 ID 搜索，支持模糊搜索。",
		"状态列表：右键点击图标可移除，弹窗中也可用 Delete 键。",
		"目标页：调整目标选择、视野锥形、接敌行为以及木桩和头目 处理。",
		"目标页：设置自动选目标延迟和位移技能的目标选择。",
		"通过聊天命令管理选怪列表：/rotation Settings TargetingTypes add|remove <Type>。",
		"自动 > 技能使用：允许/禁止 oGCD、设置 AOE 风格、打断和真北。",
		"自动 > 道具使用：配置爆发药、HP/MP 药水和不死鸟之尾。",
		"自动 > 技能拦截：选择你按下的哪些技能由 RSR 为你排队。",
		"自动 > 治疗：调整阈值和非治疗职业的治疗行为。",
		"治疗者：在 自动 > 复活 中自定义复活/即刻咏唱和优先级。",
		"地面 AOE：自动 > 治疗 中有智能放置有利地面技能的选项。",
		"基础 > 时机：调整提前行动和最小更新间隔，以平衡性能与穿插。",
		"基础 > 命令：将 /rotation Auto 和 Manual 设为切换命令，并设置 /rotation Cycle 的切换方式。",
		"自动 > 自动切换：倒计时、死亡、区域切换等情况下自动开关。",
		"教学模式会高亮下一技能；颜色在 界面 > 热键栏 中设置。",
		"职业页：在对应职业时可编辑 DNC 舞伴、SGE Kardia 坦克和 AST 卡牌优先级。",
		"关于 > 宏：列出可用的聊天/宏命令及实用语法。",
		"关于 > 链接：打开配置文件夹、GitHub、Ko-fi 和 Discord。",
		"额外 > 内部：安全地备份/恢复配置。",
		"额外 > 微调：可选调整，例如移除动画/冷却延迟。",
		"点击侧边栏左下角的方块图标可将诊断信息复制到剪贴板。",
		"时间轴窗口可显示最近的技能（界面 > 窗口）。",
		"输出伤害，别死。",
		"治疗：唯一有意义的 HP 是最后一点。",
		"友善待人。",
		"必要时可用「/statusoff <Name>」移除某些自身增益（例如 队伍冲刺）。",
		"RSR 在 传统模式 移动设置下效果最佳。"
	];
	private static readonly string[] _baseUsageHintsCN =
	[
		"右键点击任意动作、设置或开关，可查看/复制其宏聊天命令。",
		"使用 /rsr 作为 /rotation 的简短别名。",
		"使用 /rotation Auto、/rotation Manual 或 /rotation Off 快速切换模式。",
		"使用搜索框（左上角）直接跳转到设置。",
		"点击搜索结果中的外链图标，可跳转到该菜单。",
		"右键点击设置标签，可复制一条可直接使用的 /rotation Settings 命令。",
		"技能 标签页：点击动作图标可配置、启用/禁用或设置热键。",
		"技能：切换 '在冷却窗口中显示'，将某个动作加入冷却覆盖层。",
		"技能：启用 “拦截”，让 RSR 施放你排队的动作（仅 PvE）。",
		"界面 > 信息：启用 DTR 状态、通知、原始冷却显示以及这些提示。",
		"界面 > 窗口：启用 下一技能、控制、冷却和时间轴 窗口。",
		"下一技能窗口可设置为点击穿透或固定位置。",
		"仅在副本中或附近有敌人时显示窗口：界面 > 窗口 > 仅在副本中或敌人附近显示 RSR 窗口。",
		"列表 标签页：管理驱散、优先级状态、击退、无敌和禁止施法列表。",
		"列表 标签页：使用 “重置并更新” 快速恢复精选列表。",
		"状态列表：点击 '+' 可按名称或 ID 搜索；支持模糊搜索。",
		"状态列表：右键点击图标可移除；在弹出窗口中也可用 Delete 键。",
		"目标 标签页：调整目标选择、视野锥、接敌行为以及木桩和头目 处理。",
		"目标 标签页：设置 /rotation Cycle 行为和目标选择延迟。",
		"通过聊天命令管理选怪列表：/rotation Settings TargetingTypes add|remove <Type>。",
		"自动 > 动作使用与控制：允许/禁止 oGCD，设置 AoE 风格、打断和 真北。",
		"自动 > 物品使用与控制：配置爆发药、HP/MP 药水和凤凰尾。",
		"自动 > 治疗用与控制：调整阈值和非治疗职业的治疗行为。",
		"治疗职业：在 自动 > 治疗用与控制 中自定义 复活/即刻咏唱 和优先级。",
		"地面 AoE：自动 > 治疗用与控制 中有选项可智能放置有益地面技能。",
		"基础 > 计时器：调整 提前行动和最小更新间隔，以平衡性能与插入技能。",
		"基础 > 自动切换：根据倒计时、死亡、区域切换等自动开启/关闭。",
		"教学模式 会高亮目标；颜色在 界面 > 信息 中设置。",
		"职业 标签页：在对应职业时编辑 舞者舞伴、贤者心关目标和占星术士卡牌优先级。",
		"关于 > 宏 列出了可用的聊天/宏命令和实用语法。",
		"关于 > 链接：打开配置文件夹、GitHub、Ko-fi 和 Discord。",
		"额外 > 内部：安全地备份/恢复配置。",
		"额外：可选调整，例如移除动画/冷却延迟。",
		"点击侧边栏左下角的立方体图标，将诊断信息复制到剪贴板。",
		"时间线 窗口可显示最近动作（界面 > 窗口）。",
		"打出伤害，别死",
		"治疗：唯一重要的 HP 就是最后一点",
		"友善待人",
		"需要时可以用“/statusoff <Name>”移除某些自身增益（例如 速行）。",
		"RSR在 传统模式 移动设置下效果最佳。"
	];
	private int _hintIndex = 0;
	private float _lastHintSwitch = 0f;
	private static readonly Random _hintRng = new();
	private string? _cachedTipText = null;
	private int _cachedTipIndex = -1;

	private bool CheckErrors()
	{
		if (_crashPlugins.Count != 0)
		{
			return true;
		}

		if (!Service.Config.HideWarning && DataCenter.SystemWarnings != null && DataCenter.SystemWarnings.Count > 0)
		{
			return true;
		}

		if (DataCenter.DalamudStagingEnabled)
		{
			return true;
		}

		return Player.Available && (Player.Job == Job.CRP || Player.Job == Job.BSM || Player.Job == Job.ARM || Player.Job == Job.GSM ||
		Player.Job == Job.LTW || Player.Job == Job.WVR || Player.Job == Job.ALC || Player.Job == Job.CUL ||
		Player.Job == Job.MIN || Player.Job == Job.FSH || Player.Job == Job.BTN);
	}

	private static string GetDynamicHintText(int index)
	{
		if (_supporters != null && _supporters.Length > 0 && index % 5 == 0)
		{
			var supporterIndex = _hintRng.Next(_supporters.Length);
			var supporter = _supporters[supporterIndex];
			return $"特别感谢支持者：{supporter}！";
		}
		if (CNLanguageClient)
		{
			if (_baseUsageHintsCN != null && _baseUsageHintsCN.Length > 0 && index >= 0 && index < _baseUsageHintsCN.Length)
			{
				return _baseUsageHintsCN[index];
			}
		}
		else
		{
			if (_baseUsageHints != null && _baseUsageHints.Length > 0 && index >= 0 && index < _baseUsageHints.Length)
			{
				return _baseUsageHints[index];
			}
		}
		return "感谢使用 Rotation Solver Reborn！";
	}

	private bool DrawNotices()
	{
		var drewAnything = false;
		var hasErrors = CheckErrors();

		if (hasErrors)
		{
			if (DataCenter.DalamudStagingEnabled)
			{
				_ = M3Widgets.Banner("##staging_banner",
					"当前使用的是 Dalamud 测试分支。为获得最佳兼容性，请使用 XIVLauncher，并在对应游戏版本的正式分支可用时切回。",
					M3Severity.Warning, FontAwesomeIcon.Flask);
				ImGui.Dummy(new Vector2(0f, M3.Space2));
				drewAnything = true;
			}

			if (Player.Available && Player.Job is Job.CRP or Job.BSM or Job.ARM or Job.GSM
				or Job.LTW or Job.WVR or Job.ALC or Job.CUL
				or Job.MIN or Job.FSH or Job.BTN)
			{
				_ = M3Widgets.Banner("##unsupported_job_banner",
					$"当前职业不受支持：{Player.Job}。Rotation Solver 仅支持战斗职业。",
					M3Severity.Error, FontAwesomeIcon.Hammer);
				ImGui.Dummy(new Vector2(0f, M3.Space2));
				drewAnything = true;
			}

			if (!Service.Config.HideWarning && DataCenter.SystemWarnings is { Count: > 0 })
			{
				List<string> warningsToRemove = [];
				var index = 0;

				foreach (var warning in DataCenter.SystemWarnings.Keys)
				{
					var id = $"##system_warning_{index++}";
					if (M3Widgets.Banner(id, warning, M3Severity.Warning, FontAwesomeIcon.ExclamationTriangle,
						out var bannerHovered, "详情",
						"点击“详情”打开插件兼容性页面。右键点击横幅可关闭提示。"))
					{
						SetActiveTab(MainWindowTab.About);
						_aboutHeaders.OpenHeaderByTitle(UiString.ConfigWindow_About_Compatibility.GetDescription());
					}

					if (bannerHovered && ImGui.IsMouseReleased(ImGuiMouseButton.Right))
					{
						warningsToRemove.Add(warning);
					}

					ImGui.Dummy(new Vector2(0f, M3.Space2));
					drewAnything = true;
				}

				foreach (var warning in warningsToRemove)
				{
					_ = DataCenter.SystemWarnings.Remove(warning);
				}
			}
		}

		if (!Service.Config.ShowHints)
		{
			return drewAnything;
		}

		var hints = CNLanguageClient ? _baseUsageHintsCN : _baseUsageHints;
		if (hints == null || hints.Length == 0)
		{
			return drewAnything;
		}

		const float HintSwitchIntervalSeconds = 8f;
		var now = (float)ImGui.GetTime();
		if (!hasErrors)
		{
			if (now - _lastHintSwitch >= HintSwitchIntervalSeconds)
			{
				_lastHintSwitch = now;
				_hintIndex++;
				if (_hintIndex >= hints.Length)
				{
					_hintIndex = 0;
				}

				_cachedTipIndex = -1;
				_cachedTipText = null;
			}
		}
		else
		{
			_lastHintSwitch = now;
		}

		if (_cachedTipIndex != _hintIndex || string.IsNullOrEmpty(_cachedTipText))
		{
			_cachedTipText = GetDynamicHintText(_hintIndex);
			_cachedTipIndex = _hintIndex;
		}

		if (M3Widgets.Banner("##usage_tip", _cachedTipText ?? string.Empty, M3Severity.Info, FontAwesomeIcon.Lightbulb,
			CNLanguageClient ? "复制" : "复制"))
		{
			try
			{
				ImGui.SetClipboardText(_cachedTipText ?? string.Empty);
			}
			catch
			{

			}
		}

		ImGui.Dummy(new Vector2(0f, M3.Space2));
		return true;
	}
}
