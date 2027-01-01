using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Dalamud.Utility;
using ECommons.ExcelServices;
using ECommons.GameHelpers;
using ECommons.Logging;
using RebornMaterial;
using RotationSolver.Commands;
using RotationSolver.UI.SearchableConfigs;

namespace RotationSolver.UI.Windows;

internal sealed class FirstStartTutorialWindow : Window
{
	private const ImGuiWindowFlags BaseFlags = ImGuiWindowFlags.NoTitleBar
		| ImGuiWindowFlags.NoCollapse
		| ImGuiWindowFlags.NoScrollbar
		| ImGuiWindowFlags.NoScrollWithMouse
		| ImGuiWindowFlags.NoSavedSettings;

	private const string DiscordUrl = "https://discord.gg/r9V4RHYt6v";

	private const float StepperLabelBreakpoint = 720f;

	private const float PageTransitionDuration = 0.18f;

	private static readonly Vector2 PreferredSize = new(900f, 720f);

	private enum Chapter : byte
	{
		GettingStarted,
		Configure,
		WrapUp,
	}

	private readonly record struct PageLink(string Label, MainWindowTab Tab, Action? Then = null);

	private sealed record Step(
		string Title,
		FontAwesomeIcon Icon,
		Chapter Chapter,
		string Summary,
		Action Draw,
		PageLink[]? Pages = null);

	private readonly record struct Tile(FontAwesomeIcon Icon, string Title, string Text, Vector4 Accent);

	private readonly record struct StarterMacro(string Title, string Description, FontAwesomeIcon Icon, string Text);

	private readonly record struct CommandHelp(string Command, string Description);

	private static readonly StarterMacro[] StarterMacros =
	[
		new("自动，完整范围攻击",
			"开启自动模式并允许全部范围技能，适合日常副本和清理小怪。",
			FontAwesomeIcon.Play,
			"/rotation Settings AoEType Full\r\n/rotation Auto"),
		new("手动，仅顺劈",
			"只攻击选中的目标，范围攻击仅限顺劈。适合不想误拉附近小怪的首领战。",
			FontAwesomeIcon.HandPointer,
			"/rotation Settings AoEType Cleave\r\n/rotation Manual"),
		new("停止",
			"关闭 RSR。建议将这个宏放在方便按到的位置。",
			FontAwesomeIcon.Stop,
			"/rotation Off"),
	];

	private static readonly CommandHelp[] Commands =
	[
		new("/rotation", "打开设置窗口。所有 /rotation 命令也可写为 /rsr。"),
		new("/rotation Auto", "开启自动模式。再次执行可切换到下一条敌对目标选择规则。"),
		new("/rotation Manual", "开启手动模式：RSR 攻击你选中的目标。"),
		new("/rotation TargetOnly", "RSR 只选择目标，所有技能都由你手动施放。"),
		new("/rotation Off", "关闭 RSR。"),
		new("/rotation Control", "显示自动／手动／关闭状态窗口。"),
		new("/rotation Changelog", "打开更新说明。"),
	];

	private readonly Step[] _steps;
	private readonly bool[] _seen;

	private readonly M3HeroHeader _hero = new()
	{
		Height = 200f,
		MaxImageHeight = 200f,
		ImageFocus = new Vector2(0.5f, 0.25f),
		ImageBlend = 0.14f,
	};

	private int _stepIndex;
	private double _stepShownAt;
	private bool _scrollToTop;
	private bool _revealStep;
	private bool _checkedFirstStart;

	private const bool PracticeToggleDefault = true;
	private const float PracticeSliderDefault = 30f;
	private static bool _practiceToggle = PracticeToggleDefault;
	private static float _practiceSlider = PracticeSliderDefault;

	private M3Style.Scope _theme;

	public FirstStartTutorialWindow()
		: base("Rotation Solver Reborn Tutorial###rsrFirstStartTutorial", BaseFlags)
	{
		SizeConstraints = new WindowSizeConstraints()
		{
			MinimumSize = new Vector2(560f, 540f),
			MaximumSize = new Vector2(1600f, 1400f),
		};
		RespectCloseHotkey = true;

		_steps =
		[
			new("欢迎", FontAwesomeIcon.Rocket, Chapter.GettingStarted,
				"Rotation Solver Reborn（RSR）逐帧读取战斗信息，为当前职业计算下一步最佳技能，并显示或自动施放。本教程约需五分钟，介绍基本用法，请仔细阅读。",
				DrawWelcome),

			new("界面自定义", FontAwesomeIcon.Palette, Chapter.GettingStarted,
				"所有 RSR 窗口都基于同一种主题色。选择喜欢的颜色，调整文字和控件大小；教程界面会即时更新。",
				DrawAppearance,
				[new("打开界面设置", MainWindowTab.UI)]),

			new("开启 RSR", FontAwesomeIcon.PowerOff, Chapter.GettingStarted,
				"RSR 始终处于几种模式之一。在激活自动循环之前它不会做任何事，并且可以在战斗结束后自行关闭。",
				DrawModes),

			new("设置窗口", FontAwesomeIcon.Cog, Chapter.GettingStarted,
				"在聊天栏输入 /rotation（或 /rsr）打开设置。下面介绍窗口布局。",
				DrawSettingsTour,
				[new("打开设置", MainWindowTab.Main)]),

			new("职业循环", FontAwesomeIcon.UserShield, Chapter.Configure,
				"每个战斗职业都有一到多个循环可选。名为 Reborn 或 Evolved（从 Evercold 开始）的循环是默认循环，其他循环由他人设计且未经测试，效果可能参差不齐。",
				DrawRotationStep,
				[new("打开循环页面", MainWindowTab.Rotation)]),

			new("技能", FontAwesomeIcon.Bolt, Chapter.Configure,
				"按类型列出当前循环可用的全部技能。你可以禁用任意技能，或修改其使用条件。",
				DrawActionsStep,
				[new("打开技能页面", MainWindowTab.Actions)]),

			new("自动", FontAwesomeIcon.Robot, Chapter.Configure,
				"所有职业共享的设置，例如 AOE 的使用宽严程度、RSR 何时自动开启和关闭，以及治疗阈值。",
				DrawAutoStep,
				[new("打开自动设置", MainWindowTab.Auto)]),

			new("目标选择", FontAwesomeIcon.Crosshairs, Chapter.Configure,
				"设置自动模式下 RSR 会攻击哪些敌人，以及选择目标的优先顺序。",
				DrawTargetStep,
				[new("打开目标页面", MainWindowTab.Target)]),

			new("悬浮窗口", FontAwesomeIcon.Desktop, Chapter.Configure,
				"可选窗口用于显示 RSR 当前行为；教学模式会在热键栏上高亮下一个技能。",
				DrawOverlaysStep,
				[new("打开界面设置", MainWindowTab.UI)]),

			new("列表与副本", FontAwesomeIcon.ListUl, Chapter.Configure,
				"告诉每个职业如何应对特定状态和技能的列表，以及针对特定内容类型的开关。",
				DrawListsStep,
				[new("打开列表页面", MainWindowTab.List), new("打开副本页面", MainWindowTab.Duty)]),

			new("细节调整", FontAwesomeIcon.Stopwatch, Chapter.Configure,
				"时机、事件和备份。默认值适合大多数玩家，熟悉后再来调整即可。",
				DrawAdvancedStep,
				[new("打开基础页面", MainWindowTab.Basic), new("打开额外页面", MainWindowTab.Extra)]),

			new("宏", FontAwesomeIcon.Terminal, Chapter.WrapUp,
				"RSR 的模式和设置都有聊天命令，因此可以做成宏放在热键栏上。这里先介绍三个。",
				DrawMacrosStep,
				[new("打开完整命令列表", MainWindowTab.Main, MainWindow.OpenMacroList)]),

			new("准备就绪", FontAwesomeIcon.FlagCheckered, Chapter.WrapUp,
				"以上就是基本用法。RSR 会保持关闭，直到你主动开启。",
				DrawFinishStep),
		];

		_seen = new bool[_steps.Length];
	}

	public void OpenIfFirstStart()
	{
		if (_checkedFirstStart)
		{
			return;
		}

		_checkedFirstStart = true;

		if (!Service.Config.TutorialDone)
		{
			IsOpen = true;
		}
	}

	public override bool DrawConditions()
	{
		return DataCenter.PlayerAvailable();
	}

	public override void OnOpen()
	{
		Array.Clear(_seen);
		ShowStep(0);
		base.OnOpen();
	}

	public override void OnClose()
	{
		Service.Config.TutorialDone = true;
		Service.Config.Save();

		_hero.Reset();
		base.OnClose();
	}

	public override void PreDraw()
	{
		_theme = M3Style.Push(M3Window.DefaultDensity);

		var viewport = ImGui.GetMainViewport();
		ImGui.SetNextWindowSize(Vector2.Min(PreferredSize * M3.Scale, viewport.Size * 0.9f), ImGuiCond.FirstUseEver);
		ImGui.SetNextWindowPos(viewport.Pos + (viewport.Size * 0.5f), ImGuiCond.Appearing, new Vector2(0.5f, 0.5f));
		base.PreDraw();
	}

	public override void PostDraw()
	{
		base.PostDraw();
		_theme.Dispose();
		_theme = default;
	}

	public override void Draw()
	{
		var scale = M3.Scale;
		var style = ImGui.GetStyle();

		DrawHeader();

		var origin = ImGui.GetCursorScreenPos();
		var available = ImGui.GetContentRegionAvail();
		var footerHeight = style.ItemSpacing.Y + M3.Space2 + M3Widgets.ButtonHeight;
		var bodyHeight = MathF.Max(80f * scale, available.Y - footerHeight);
		var compact = ImGui.GetWindowWidth() < StepperLabelBreakpoint * scale;
		var stepperWidth = compact ? 52f * scale : MathF.Min(220f * scale, available.X * 0.34f);
		var gap = style.ItemSpacing.X;

		DrawStepper(stepperWidth, bodyHeight, compact);

		var dividerX = origin.X + stepperWidth + (gap * 0.5f);
		ImGui.GetWindowDrawList().AddLine(new Vector2(dividerX, origin.Y), new Vector2(dividerX, origin.Y + bodyHeight),
			M3.U32(M3.Scheme.OutlineVariant, 0.45f), 1f * scale);

		ImGui.SameLine(0f, gap);
		var pageMin = ImGui.GetCursorScreenPos();
		DrawPage(bodyHeight);

		DrawFooter();

		M3Snackbar.Draw(pageMin, new Vector2(origin.X + available.X, origin.Y + bodyHeight));
	}

	private void ShowStep(int index)
	{
		_stepIndex = Math.Clamp(index, 0, _steps.Length - 1);
		_seen[_stepIndex] = true;
		_stepShownAt = ImGui.GetTime();
		_scrollToTop = true;
		_revealStep = true;
	}

	private bool Reached(int index)
	{
		return index == _stepIndex || _seen[index];
	}

	private static string ChapterName(Chapter chapter)
	{
		return chapter switch
		{
			Chapter.GettingStarted => "入门",
			Chapter.Configure => "配置",
			_ => "完成",
		};
	}

	#region Frame

	private void DrawHeader()
	{
		var (min, max) = _hero.Draw(UpdateNotesWindow.GetBanner());
		DrawCloseButton(max.X, min.Y);

		ImGui.SetCursorScreenPos(new Vector2(ImGui.GetWindowPos().X + ImGui.GetStyle().WindowPadding.X, max.Y + (4f * M3.Scale)));
		DrawIdentity();
		ImGui.Dummy(new Vector2(0f, M3.Space1));
	}

	private static void DrawIdentity()
	{
		const string title = "欢迎使用 Rotation Solver Reborn";
		const string subtitle = "首次使用教程";

		var s = M3.Scheme;
		var scale = M3.Scale;
		var origin = ImGui.GetCursorScreenPos();
		var width = MathF.Max(1f, ImGui.GetContentRegionAvail().X);

		float titleHeight;
		float subtitleHeight;
		using (ImRaii.PushFont(M3.HeadlineSmall))
		{
			titleHeight = ImGui.GetTextLineHeight();
		}

		using (ImRaii.PushFont(M3.TitleMedium))
		{
			subtitleHeight = ImGui.GetTextLineHeight();
		}

		var textHeight = titleHeight + (2f * scale) + subtitleHeight;
		var height = MathF.Max(40f * scale, textHeight);
		ImGui.Dummy(new Vector2(width, height));
		var drawList = ImGui.GetWindowDrawList();

		var logoMin = origin + new Vector2(2f * scale, 0f);
		M3Brand.DrawLogo(drawList, logoMin, height);

		var textX = logoMin.X + height + (14f * scale);
		var textWidth = MathF.Max(24f * scale, origin.X + width - textX);
		var textY = origin.Y + ((height - textHeight) * 0.5f);
		using (ImRaii.PushFont(M3.HeadlineSmall))
		{
			drawList.AddText(new Vector2(textX, textY), M3.U32(s.OnSurface), M3Navigation.Truncate(title, textWidth));
		}

		using (ImRaii.PushFont(M3.TitleMedium))
		{
			drawList.AddText(new Vector2(textX, textY + titleHeight + (2f * scale)), M3.U32(s.Primary), M3Navigation.Truncate(subtitle, textWidth));
		}
	}

	private void DrawCloseButton(float right, float top)
	{
		var inset = 14f * M3.Scale;
		_ = M3Widgets.WindowActions("##tutorial_actions", new Vector2(right - inset, top + inset), [], out var closed,
			closeTooltip: "关闭教程");
		if (closed)
		{
			IsOpen = false;
		}
	}

	private void DrawStepper(float width, float height, bool compact)
	{
		using var child = ImRaii.Child("##tutorial_stepper", new Vector2(width, height), false, ImGuiWindowFlags.NoScrollbar);
		if (!child)
		{
			return;
		}

		var s = M3.Scheme;
		var scale = M3.Scale;
		var rowWidth = MathF.Max(1f, ImGui.GetContentRegionAvail().X);
		var rowHeight = M3.FitText(38f, 7f);
		var drawList = ImGui.GetWindowDrawList();

		float numberHeight;
		using (ImRaii.PushFont(M3.LabelSmall))
		{
			numberHeight = ImGui.GetTextLineHeight();
		}

		var diameter = MathF.Min(MathF.Max(24f * scale, numberHeight + (8f * scale)), rowHeight - (6f * scale));
		var radius = diameter * 0.5f;
		var connectorGap = 3f * scale;

		using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, Vector2.Zero);
		for (var i = 0; i < _steps.Length; i++)
		{
			var step = _steps[i];
			var current = i == _stepIndex;
			var done = _seen[i] && !current;

			if (current && _revealStep)
			{
				ImGui.SetScrollHereY(0.5f);
				_revealStep = false;
			}

			if (ImGui.InvisibleButton($"##tutorial_step_{i}", new Vector2(rowWidth, rowHeight)) && !current)
			{
				ShowStep(i);
			}

			var hovered = ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenBlockedByActiveItem);
			var held = ImGui.IsItemActive();
			var min = ImGui.GetItemRectMin();
			var max = ImGui.GetItemRectMax();
			var rounding = rowHeight * 0.5f;
			var selection = M3Motion.Approach($"##tutorial_step_selection_{i}", current ? 1f : 0f, M3Motion.EmphasisedDuration);

			if (selection > 0.01f)
			{
				drawList.AddRectFilled(min, max, M3.U32(s.SecondaryContainer, 0.95f * selection), rounding);
			}

			if (hovered || held)
			{
				drawList.AddRectFilled(min, max, M3.U32(s.OnSurface, held ? M3.StatePressed : M3.StateHover), rounding);
				ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
			}

			var center = new Vector2(
				compact ? min.X + (rowWidth * 0.5f) : min.X + (10f * scale) + radius,
				min.Y + (rowHeight * 0.5f));

			if (i > 0)
			{
				DrawConnector(drawList, center.X, min.Y, center.Y - radius - connectorGap, Reached(i));
			}

			if (i < _steps.Length - 1)
			{
				DrawConnector(drawList, center.X, center.Y + radius + connectorGap, max.Y, Reached(i + 1));
			}

			var circleMin = center - new Vector2(radius, radius);
			var circleMax = center + new Vector2(radius, radius);
			if (current)
			{
				drawList.AddCircleFilled(center, radius, M3.U32(s.Primary), 32);
				DrawStepNumber(drawList, center, i + 1, s.OnPrimary);
			}
			else if (done)
			{
				drawList.AddCircleFilled(center, radius, M3.U32(s.PrimaryContainer), 32);
				M3Draw.IconCentered(drawList, FontAwesomeIcon.Check, circleMin, circleMax, s.OnPrimaryContainer);
			}
			else
			{
				drawList.AddCircleFilled(center, radius, M3.U32(s.SurfaceContainerHighest), 32);
				drawList.AddCircle(center, radius - (0.75f * scale), M3.U32(s.Outline, 0.8f), 32, 1.5f * scale);
				DrawStepNumber(drawList, center, i + 1, s.OnSurfaceVariant);
			}

			if (!compact)
			{
				var textX = center.X + radius + (12f * scale);
				var label = M3Navigation.Truncate(step.Title, MathF.Max(8f * scale, max.X - textX - (10f * scale)));
				var labelSize = ImGui.CalcTextSize(label);
				var color = current ? s.OnSecondaryContainer
					: done ? M3.Alpha(s.OnSurface, 0.9f)
					: M3.Alpha(s.OnSurfaceVariant, 0.85f);
				drawList.AddText(new Vector2(textX, center.Y - (labelSize.Y * 0.5f)), M3.U32(color), label);
			}
			else if (hovered)
			{
				ImguiTooltips.ShowTooltip($"{i + 1}. {step.Title}");
			}
		}
	}

	private static void DrawConnector(ImDrawListPtr drawList, float x, float top, float bottom, bool reached)
	{
		if (bottom - top < 0.5f)
		{
			return;
		}

		var s = M3.Scheme;
		var color = reached ? M3.Alpha(s.Primary, 0.7f) : M3.Alpha(s.OutlineVariant, 0.9f);
		drawList.AddLine(new Vector2(x, top), new Vector2(x, bottom), M3.U32(color), 2f * M3.Scale);
	}

	private static void DrawStepNumber(ImDrawListPtr drawList, Vector2 center, int number, Vector4 color)
	{
		using var font = ImRaii.PushFont(M3.LabelSmall);
		var text = number.ToString();
		drawList.AddText(center - (ImGui.CalcTextSize(text) * 0.5f), M3.U32(color), text);
	}

	private void DrawPage(float height)
	{
		var scale = M3.Scale;

		var padding = ImRaii.PushStyle(ImGuiStyleVar.WindowPadding, new Vector2(M3.Space1, 0f));
		using var child = ImRaii.Child("##tutorial_page", new Vector2(0f, height), false, ImGuiWindowFlags.AlwaysUseWindowPadding);
		padding.Dispose();

		if (!child)
		{
			return;
		}

		if (_scrollToTop)
		{
			ImGui.SetScrollY(0f);
			_scrollToTop = false;
		}

		var duration = M3Motion.Scaled(PageTransitionDuration);
		var progress = duration <= 0f ? 1f : Math.Clamp((float)(ImGui.GetTime() - _stepShownAt) / duration, 0f, 1f);
		progress = progress * progress * (3f - (2f * progress));
		using var fade = ImRaii.PushStyle(ImGuiStyleVar.Alpha, 0.2f + (0.8f * progress));
		ImGui.Dummy(new Vector2(0f, M3.Space1 + ((1f - progress) * 10f * scale)));

		var step = _steps[_stepIndex];
		DrawStepHeader(step);

		using (ImRaii.PushId($"tutorial_step_{_stepIndex}"))
		{
			step.Draw();
		}

		ImGui.Dummy(new Vector2(0f, M3.Space3));
	}

	private static void DrawStepHeader(Step step)
	{
		var s = M3.Scheme;
		var scale = M3.Scale;
		var width = MathF.Max(1f, ImGui.GetContentRegionAvail().X);
		var origin = ImGui.GetCursorScreenPos();
		var diameter = 48f * scale;
		var textX = origin.X + diameter + (16f * scale);
		var textWidth = MathF.Max(32f * scale, origin.X + width - textX);
		var overline = $"{ChapterName(step.Chapter)}".ToUpperInvariant();

		float overlineHeight;
		float titleHeight;
		using (ImRaii.PushFont(M3.LabelSmall))
		{
			overlineHeight = ImGui.GetTextLineHeight();
		}

		using (ImRaii.PushFont(M3.HeadlineSmall))
		{
			titleHeight = ImGui.CalcTextSize(step.Title, false, textWidth).Y;
		}

		var textHeight = overlineHeight + (4f * scale) + titleHeight;
		var height = MathF.Max(diameter, textHeight);
		var drawList = ImGui.GetWindowDrawList();

		var circleMin = new Vector2(origin.X, origin.Y + ((height - diameter) * 0.5f));
		var circleMax = circleMin + new Vector2(diameter, diameter);
		drawList.AddCircleFilled((circleMin + circleMax) * 0.5f, diameter * 0.5f, M3.U32(s.PrimaryContainer), 48);
		M3Draw.IconCentered(drawList, step.Icon, circleMin, circleMax, s.OnPrimaryContainer);

		var textTop = origin.Y + ((height - textHeight) * 0.5f);
		using (ImRaii.PushFont(M3.LabelSmall))
		{
			drawList.AddText(new Vector2(textX, textTop), M3.U32(s.Primary), M3Navigation.Truncate(overline, textWidth));
		}

		using (ImRaii.PushFont(M3.HeadlineSmall))
		{
			_ = M3Draw.WrappedText(step.Title, new Vector2(textX, textTop + overlineHeight + (4f * scale)), textWidth, s.OnSurface);
		}

		ImGui.SetCursorScreenPos(new Vector2(origin.X, origin.Y + height));
		ImGui.Dummy(new Vector2(width, M3.Space1));

		using (ImRaii.PushColor(ImGuiCol.Text, M3.Alpha(s.OnSurfaceVariant, 0.95f)))
		{
			ImGui.TextWrapped(step.Summary);
		}

		if (step.Pages is { Length: > 0 } pages)
		{
			ImGui.Dummy(new Vector2(0f, M3.Space1));
			var right = ImGui.GetCursorScreenPos().X + ImGui.GetContentRegionAvail().X;
			for (var i = 0; i < pages.Length; i++)
			{
				var page = pages[i];
				if (i > 0)
				{
					FlowSameLine(M3Widgets.ButtonWidth(FontAwesomeIcon.ExternalLinkAlt, page.Label), M3.Space2, right);
				}

				if (M3Widgets.Button($"##tutorial_open_page_{i}", page.Label, M3ButtonStyle.Tonal, FontAwesomeIcon.ExternalLinkAlt,
					tooltip: "打开设置窗口中的对应页面，教程会保持打开。"))
				{
					RotationSolverPlugin.ShowConfigWindow(page.Tab);
					page.Then?.Invoke();
				}
			}
		}

		ImGui.Dummy(new Vector2(0f, M3.Space3));
	}

	private void DrawFooter()
	{
		const string skipLabel = "跳过教程";
		const string backLabel = "上一步";

		var s = M3.Scheme;
		var scale = M3.Scale;
		var last = _stepIndex == _steps.Length - 1;
		var origin = ImGui.GetCursorScreenPos();
		var width = MathF.Max(1f, ImGui.GetContentRegionAvail().X);
		var right = origin.X + width;
		var gap = M3.Space2;
		var y = origin.Y + M3.Space2;

		ImGui.GetWindowDrawList().AddLine(origin, new Vector2(right, origin.Y), M3.U32(s.OutlineVariant, 0.5f), 1f * scale);

		var nextWidth = MathF.Max(M3Widgets.ButtonWidth(FontAwesomeIcon.ArrowRight, "下一步"), M3Widgets.ButtonWidth(FontAwesomeIcon.Check, "完成"));
		var backWidth = M3Widgets.ButtonWidth(FontAwesomeIcon.ArrowLeft, backLabel);

		ImGui.SetCursorScreenPos(new Vector2(right - nextWidth, y));
		if (M3Widgets.Button("##tutorial_next", last ? "完成" : "下一步", M3ButtonStyle.Filled,
			last ? FontAwesomeIcon.Check : FontAwesomeIcon.ArrowRight, nextWidth))
		{
			if (last)
			{
				IsOpen = false;
			}
			else
			{
				ShowStep(_stepIndex + 1);
			}
		}

		ImGui.SetCursorScreenPos(new Vector2(right - nextWidth - gap - backWidth, y));
		if (M3Widgets.Button("##tutorial_back", backLabel, M3ButtonStyle.Outlined, FontAwesomeIcon.ArrowLeft, backWidth, _stepIndex > 0))
		{
			ShowStep(_stepIndex - 1);
		}

		var progressLeft = origin.X;
		if (!last)
		{
			ImGui.SetCursorScreenPos(new Vector2(origin.X, y));
			if (M3Widgets.Button("##tutorial_skip", skipLabel, M3ButtonStyle.Text,
				tooltip: "关闭教程。之后可随时从“关于”页面重新打开。"))
			{
				IsOpen = false;
			}

			progressLeft += M3Widgets.ButtonWidth(FontAwesomeIcon.None, skipLabel);
		}

		progressLeft += gap * 2f;
		var progressRight = right - nextWidth - gap - backWidth - (gap * 2f);
		if (progressRight - progressLeft >= 96f * scale)
		{
			DrawProgress(progressLeft, progressRight, y, M3Widgets.ButtonHeight);
		}

		ImGui.SetCursorScreenPos(new Vector2(origin.X, y + M3Widgets.ButtonHeight));
		ImGui.Dummy(new Vector2(width, 0f));
	}

	private void DrawProgress(float left, float right, float top, float height)
	{
		var s = M3.Scheme;
		var scale = M3.Scale;
		var label = $"第 {_stepIndex + 1} 步，共 {_steps.Length} 步";
		var width = MathF.Min(right - left, 320f * scale);
		left += ((right - left) - width) * 0.5f;

		using var font = ImRaii.PushFont(M3.LabelSmall);
		var labelSize = ImGui.CalcTextSize(label);
		var barHeight = 4f * scale;
		var labelGap = 6f * scale;
		var blockTop = top + ((height - (labelSize.Y + labelGap + barHeight)) * 0.5f);

		ImGui.GetWindowDrawList().AddText(new Vector2(left + ((width - labelSize.X) * 0.5f), blockTop), M3.U32(s.OnSurfaceVariant, 0.9f), label);

		var fraction = M3Motion.Approach("##tutorial_progress", (_stepIndex + 1) / (float)_steps.Length, M3Motion.EmphasisedDuration);
		ImGui.SetCursorScreenPos(new Vector2(left, blockTop + labelSize.Y + labelGap));
		M3Widgets.LinearProgress(new Vector2(width, barHeight), fraction);
	}

	#endregion

	#region Steps

	private static void DrawWelcome()
	{
		var s = M3.Scheme;

		M3Widgets.SectionLabel("工作原理");
		DrawTiles(
		[
			new(FontAwesomeIcon.Eye, "读取战况",
				"每秒多次检查职业量谱、增益、技能冷却、队伍生命值和附近敌人。", s.Primary),
			new(FontAwesomeIcon.Lightbulb, "选择下一个技能",
				"职业循环决定下一步行动：公共冷却技能、穿插能力技、治疗、减伤、打断等。", s.Tertiary),
			new(FontAwesomeIcon.MousePointer, "自动执行",
				"开启后，RSR 会自动施放技能。教学模式还会在热键栏上高亮该技能，方便学习。", s.Secondary),
		]);

		Gap(12f);
		_ = M3Widgets.Banner("##tutorial_warning", UiString.ConfigWindow_About_Warning.GetDescription(),
			M3Severity.Warning, FontAwesomeIcon.ExclamationTriangle);
		Gap(12f);

		DrawInfoCard("tutorial_welcome_tour", "教程内容", FontAwesomeIcon.Map,
			"开启和关闭 RSR，以及自动、手动和仅选目标模式的区别。",
			"熟悉设置窗口的各个区域。",
			"检查职业循环，以及初次使用时值得调整的设置。",
			"悬浮窗口、教学模式和热键栏宏。");

		DrawNote("教程中的设置可直接修改并立即生效。通过左侧列表跳转步骤，也可随时关闭教程；之后可从“关于”页面重新打开。");
	}

	private static void DrawAppearance()
	{
		using (M3Card.Begin("tutorial_accent", "主题色", FontAwesomeIcon.Palette,
			subtitle: "界面的其他颜色都由此生成，包括背景、按钮、高亮和悬浮窗口。"))
		{
			DrawAccentPicker();
		}

		using (M3Card.Begin("tutorial_text", "文字与布局密度", FontAwesomeIcon.Font))
		{
			DrawTextScaleRow();
			DrawElementScaleRow();
			DrawSwitch("tutorial_inline_descriptions", "内联描述",
				"在设置名称下方显示描述。关闭后改为悬停显示描述。",
				Service.Config.UiInlineDescriptions);
			DrawSwitch("tutorial_hints", "在设置窗口中显示使用提示",
				"在每个设置页面上方轮播使用提示。",
				Service.Config.ShowHints);
		}

		if (M3Widgets.Button("##tutorial_appearance_reset", "恢复默认值", M3ButtonStyle.Text, FontAwesomeIcon.UndoAlt,
			tooltip: "将强调色、文字大小和控件大小恢复为初始值。"))
		{
			Service.Config.UiAccentColor = M3.DefaultSeed;
			Service.Config.UiTextScale = 1f;
			Service.Config.UiElementScale = 1f;
		}

		Gap(8f);
		DrawNote("这些在界面页也都能设置：自定义界面下的颜色、尺寸和描述，以及信息下的提示。");
	}

	private static void DrawModes()
	{
		var s = M3.Scheme;

		var (state, accent) = CurrentState();
		_ = M3Widgets.Pill("##tutorial_state", $"当前：{state}", accent, tooltip: "随运行状态即时更新。");
		Gap(12f);

		DrawTiles(
		[
			new(FontAwesomeIcon.Robot, "自动",
				"自动模式启用循环算法，允许 RSR 根据下一步技能选择目标。再次执行 /rotation Auto 可切换目标选择规则。", s.Primary),
			new(FontAwesomeIcon.HandPointer, "手动",
				"手动会激活自动循环算法，但不允许 RSR 选择目标，并将敌对目标列表锁定为仅当前选中的目标。手动模式下仍可进行队伍治疗，因为 RSR 对此使用软目标选择。", s.Tertiary),
			new(FontAwesomeIcon.Crosshairs, "仅选目标",
				"RSR 会像自动模式一样选择目标，但绝不使用技能。每个按键都由你自己按下。", s.Secondary),
			new(FontAwesomeIcon.PowerOff, "关闭",
				"不选择目标，也不施放技能。不使用时请关闭 RSR。", s.OnSurfaceVariant),
		], 170f);

		Gap(12f);
		using (M3Card.Begin("tutorial_modes_switching", "控制 RSR 运行状态的方式", FontAwesomeIcon.ToggleOn))
		{
			DrawBullets(
				"聊天命令或宏：/rotation Auto、/rotation Manual、/rotation TargetOnly 和 /rotation Off。所有 /rotation 命令也可写为 /rsr。",
				"状态窗口：/rotation Control 打开自动／手动／关闭切换窗口，可常驻屏幕。",
				"服务器信息栏：屏幕顶部的 RSR 条目显示当前状态，点击可循环切换状态。",
				"控制窗口（在“界面”页面开启）可在战斗中显示运行状态、循环状态和特殊命令。");

			Gap(4f);
			if (M3Widgets.Button("##tutorial_open_state_window", "打开状态窗口", M3ButtonStyle.Tonal, FontAwesomeIcon.ToggleOn))
			{
				RotationSolverPlugin.OpenStateControlWindow();
			}
		}

		DrawNote("RSR 可以在倒计时开始时自动开启，在脱战、死亡或副本结束时自动关闭。相关设置位于“自动”步骤。");
	}

	private static void DrawSettingsTour()
	{
		var s = M3.Scheme;

		DrawTiles(
		[
			new(FontAwesomeIcon.Bars, "页面列表",
				"左侧可滚动列表列出了所有设置页面。", s.Primary),
			new(FontAwesomeIcon.Search, "搜索",
				"页面列表上方的搜索框可按名称查找设置，每条结果都可跳转到对应页面。", s.Primary),
			new(FontAwesomeIcon.Sync, "循环卡片",
				"显示当前职业的深层迷宫像素图标及已加载循环。左键配置循环，右键切换循环。", s.Tertiary),
			new(FontAwesomeIcon.Lightbulb, "提示与警告",
				"每个页面顶部会显示冲突插件等问题提示，并轮播使用技巧。", s.Tertiary),
			new(FontAwesomeIcon.Terminal, "右键获取宏命令",
				"右键点击设置、开关或技能，即可查看并复制对应聊天命令。", s.Secondary),
			new(FontAwesomeIcon.Cube, "复制诊断信息",
				"页面列表底部的按钮可复制诊断报告用于求助。当启用了已知会导致 RSR 崩溃的插件时，按钮会闪烁红色。", s.Secondary),
		]);

		Gap(12f);
		DrawInfoCard("tutorial_setting_shortcuts", "设置快捷操作", FontAwesomeIcon.MousePointer,
			"右键点击任何设置可查看其聊天命令，你可以立即执行或复制进宏。例如在自动页右键点击“Turn off after combat ends”会得到 /rotation Settings AutoOffAfterCombat True。",
			"按住 Ctrl 点击滑条，输入精确数值后按 Enter。例如，将上述设置的滑条改为 45，RSR 就会在脱战 45 秒后关闭。");

		DrawPracticeSettings();

		_ = M3Widgets.Banner("##tutorial_reset_warning",
			"设置窗口右上角的骷髅按钮会重置全部 RSR 设置。执行前会要求确认，但无法撤销，建议先在“额外”页面备份。",
			M3Severity.Error, FontAwesomeIcon.Skull);
	}

	private static void DrawRotationStep()
	{
		DrawCurrentRotation();

		DrawInfoCard("tutorial_rotation_tuning", "在哪里调整", FontAwesomeIcon.SlidersH,
			"点击循环卡片或以职业命名的页面，可查看循环说明、运行状态和专属选项。不同循环提供的设置不同。",
			"舞者、贤者和占星术士的舞伴、心关和卡牌优先级列表也在该页面。",
			"每个职业的循环选择会分别保存，PvE 和 PvP 互相独立。",
			"如果只是某个职业表现不佳，请先检查其专属选项，再调整影响所有职业的通用设置。");
	}

	private static void DrawCurrentRotation()
	{
		const string pickerId = "##tutorial_rotation_picker";

		var s = M3.Scheme;
		var scale = M3.Scale;
		var rotation = DataCenter.CurrentRotation;

		if (rotation == null)
		{
			var nonCombat = Player.Job is Job.CRP or Job.BSM or Job.ARM or Job.GSM
				or Job.LTW or Job.WVR or Job.ALC or Job.CUL
				or Job.MIN or Job.FSH or Job.BTN;

			_ = nonCombat
				? M3Widgets.Banner("##tutorial_no_rotation", "当前为生产或采集职业。RSR 仅支持战斗职业，请切换后查看对应循环。",
					M3Severity.Info, FontAwesomeIcon.Hammer)
				: M3Widgets.Banner("##tutorial_no_rotation", UiString.ConfigWindow_NoRotation.GetDescription(),
					M3Severity.Error, FontAwesomeIcon.ExclamationTriangle);
			Gap(12f);
			return;
		}

		var attributes = rotation.GetAttributes();
		var name = attributes?.Name ?? rotation.Name;
		var accent = rotation.IsExtra() ? s.Tertiary : s.Primary;
		var subtitle = $"{Player.Job} - {(DataCenter.IsPvP ? "PvP" : "PvE")}";
		if (!string.IsNullOrEmpty(attributes?.GameVersion))
		{
			subtitle += $" - 版本 {attributes.GameVersion}";
		}

		using var card = M3Card.Begin("tutorial_rotation_current", null, accent: accent, style: M3CardStyle.Elevated);

		const string switchLabel = "切换循环";
		var width = MathF.Max(64f * scale, ImGui.GetContentRegionAvail().X - M3Card.RightInset);
		var origin = ImGui.GetCursorScreenPos();
		var iconSize = 48f * scale;
		var buttonWidth = M3Widgets.ButtonWidth(FontAwesomeIcon.Sync, switchLabel);
		var textX = origin.X + iconSize + (14f * scale);
		var textWidth = MathF.Max(24f * scale, origin.X + width - buttonWidth - (12f * scale) - textX);

		float titleHeight;
		using (ImRaii.PushFont(M3.TitleMedium))
		{
			titleHeight = ImGui.GetTextLineHeight();
		}

		var subtitleHeight = ImGui.GetTextLineHeight();
		var textHeight = titleHeight + (2f * scale) + subtitleHeight;
		var height = MathF.Max(MathF.Max(iconSize, textHeight), M3Widgets.ButtonHeight);
		var drawList = ImGui.GetWindowDrawList();

		var iconMin = new Vector2(origin.X, origin.Y + ((height - iconSize) * 0.5f));
		var iconMax = iconMin + new Vector2(iconSize, iconSize);
		if (!M3ActionIcon.Image(drawList, IconSet.GetJobPixelArtIcon(), iconMin, iconMax, M3.ShapeSmall))
		{
			M3ActionIcon.EmptySlot(drawList, iconMin, iconMax, M3.ShapeSmall);
		}

		var textTop = origin.Y + ((height - textHeight) * 0.5f);
		using (ImRaii.PushFont(M3.TitleMedium))
		{
			drawList.AddText(new Vector2(textX, textTop), M3.U32(accent), M3Navigation.Truncate(name, textWidth));
		}

		drawList.AddText(new Vector2(textX, textTop + titleHeight + (2f * scale)), M3.U32(s.OnSurfaceVariant, 0.9f),
			M3Navigation.Truncate(subtitle, textWidth));

		ImGui.SetCursorScreenPos(new Vector2(origin.X + width - buttonWidth, origin.Y + ((height - M3Widgets.ButtonHeight) * 0.5f)));
		if (M3Widgets.Button("##tutorial_switch_rotation", switchLabel, M3ButtonStyle.Tonal, FontAwesomeIcon.Sync,
			tooltip: "为当前职业选择另一套循环。"))
		{
			ImGui.OpenPopup(pickerId);
		}

		MainWindow.DrawRotationPicker(pickerId, rotation);

		ImGui.SetCursorScreenPos(new Vector2(origin.X, origin.Y + height));
		ImGui.Dummy(new Vector2(width, M3.Space1));

		var description = FirstParagraph(rotation.Description ?? attributes?.Description);
		if (description.Length > 0)
		{
			using var color = ImRaii.PushColor(ImGuiCol.Text, M3.Alpha(s.OnSurfaceVariant, 0.95f));
			ImGui.TextWrapped(description);
		}
	}

	private static void DrawActionsStep()
	{
		var s = M3.Scheme;

		DrawTiles(
		[
			new(FontAwesomeIcon.MousePointer, "选择技能",
				"点击技能图标，在旁边打开其设置。图标上的勾或叉表示是否启用。", s.Primary),
			new(FontAwesomeIcon.PowerOff, "启用或禁用",
				"RSR 不会使用被禁用的技能，但你仍可手动施放。", s.Tertiary),
			new(FontAwesomeIcon.SlidersH, "调整使用条件",
				"不同技能可设置预计击杀时间、治疗生命值阈值、范围技能最少目标数，以及是否显示在冷却窗口中。", s.Secondary),
		]);

		Gap(12f);
		DrawInfoCard("tutorial_actions_more", "其他说明", FontAwesomeIcon.InfoCircle,
			"拦截（PvE 默认开启）：你自己按下一个技能，RSR 会将其排队，在下一个时机使用，而不是和你抢 GCD。这项在自动页的“技能拦截”下设置。",
			"右键点击技能可获得启用或禁用该技能的命令，便于使用宏切换。",
			"技能列表会随当前职业和循环更新。");
	}

	private static void DrawAutoStep()
	{
		DrawAoECard();

		using (M3Card.Begin("tutorial_auto_switch", "自动启停", FontAwesomeIcon.PowerOff,
			subtitle: "设置 RSR 何时自动开启和关闭。"))
		{
			DrawSwitch("tutorial_start_on_countdown", "倒计时开始时开启自动模式",
				"开怪倒计时开始后立即启用，让循环能安排战前技能。",
				Service.Config.StartOnCountdown);
			DrawSwitch("tutorial_off_after_combat", "脱战后关闭",
				$"非战斗满 {Service.Config.AutoOffAfterCombatTime:0} 秒后自动关闭。延迟在自动页设置。",
				Service.Config.AutoOffAfterCombat);
			DrawSwitch("tutorial_off_when_dead", "死亡时关闭",
				"你倒下时停止 RSR。",
				Service.Config.AutoOffWhenDead);
			DrawSwitch("tutorial_off_when_duty_completed", "副本完成时关闭",
				"副本完成画面出现时停止 RSR。",
				Service.Config.AutoOffWhenDutyCompleted);
		}

		DrawInfoCard("tutorial_auto_more", "“自动”页面的其他设置", FontAwesomeIcon.InfoCircle,
			"技能使用：允许或禁用能力技、打断、爆发药和真北，并设置技能拦截。",
			"治疗：单体和群体治疗的生命值阈值，以及坦克和输出职业是否使用自身治疗技能。",
			"复活：选择复活对象，以及是否为复活使用即刻咏唱。");
	}

	private static void DrawAoECard()
	{
		ReadOnlySpan<M3Segment> segments =
		[
			new("关闭", FontAwesomeIcon.Crosshairs, "仅使用单体技能。"),
			new("仅顺劈", FontAwesomeIcon.CodeBranch, "仅允许单个目标就值得使用的范围技能，例如顺劈。"),
			new("完整", FontAwesomeIcon.Bullseye, "允许全部范围技能。"),
		];

		using var card = M3Card.Begin("tutorial_auto_aoe", "范围攻击使用方式", FontAwesomeIcon.Bullseye,
			subtitle: "控制 RSR 使用范围技能的程度。也可通过宏修改，例如 /rotation Settings AoEType Cleave。");

		var current = Service.Config.AoEType switch
		{
			ConfigTypes.AoEType.Off => 0,
			ConfigTypes.AoEType.Cleave => 1,
			_ => 2,
		};

		var available = MathF.Max(64f * M3.Scale, ImGui.GetContentRegionAvail().X - M3Card.RightInset);
		var width = MathF.Min(available, MathF.Max(M3Widgets.SegmentedWidth(segments), 360f * M3.Scale));
		var picked = M3Widgets.SegmentedButtons("##tutorial_aoe", segments, current, width);
		if (picked >= 0)
		{
			current = picked;
			Service.Config.AoEType = picked switch
			{
				0 => ConfigTypes.AoEType.Off,
				1 => ConfigTypes.AoEType.Cleave,
				_ => ConfigTypes.AoEType.Full,
			};
		}

		Gap(4f);
		using var color = ImRaii.PushColor(ImGuiCol.Text, M3.Alpha(M3.Scheme.OnSurfaceVariant, 0.95f));
		ImGui.TextWrapped(current switch
		{
			0 => "关闭：仅使用单体技能。在不能误拉附近敌人的场合最稳妥。",
			1 => "顺劈：仅当命中单一目标已足够时才使用 AOE 技能（如顺劈）。需要群体的技能会被跳过。",
			_ => "完整：只要范围内敌人数足够，就允许全部范围技能。通常适合副本和小怪群。",
		});
	}

	private static void DrawTargetStep()
	{
		using (M3Card.Begin("tutorial_targeting_rules", "敌对目标选择", FontAwesomeIcon.Crosshairs,
			subtitle: "自动模式使用高亮规则选择目标，每次执行 /rotation Auto 都会切换到下一条规则。也可点击规则将其设为当前规则。"))
		{
			DrawTargetingRules();
		}

		DrawInfoCard("tutorial_target_more", "“目标”页面的其他设置", FontAwesomeIcon.InfoCircle,
			"搜索敌人的距离，以及是否主动攻击尚未攻击你的敌人。",
			"木人、危命任务敌人、任务目标和目标标记的处理方式。",
			"调整敌对目标选择规则的顺序，或添加、删除规则。",
			"如果 RSR 拉到了不想攻击的敌人，请先收紧这里的接敌设置，再调整循环。");
	}

	private static void DrawTargetingRules()
	{
		var s = M3.Scheme;
		var types = Service.Config.TargetingTypes;
		if (types.Count == 0)
		{
			using var color = ImRaii.PushColor(ImGuiCol.Text, M3.Alpha(s.OnSurfaceVariant, 0.95f));
			ImGui.TextWrapped("列表为空。首次需要选择规则时，RSR 会填入默认规则。");
			return;
		}

		var active = Service.Config.TargetingIndex % types.Count;
		var right = ImGui.GetCursorScreenPos().X + ImGui.GetContentRegionAvail().X - M3Card.RightInset;
		for (var i = 0; i < types.Count; i++)
		{
			var label = $"{i + 1}. {types[i]}";
			if (i > 0)
			{
				FlowSameLine(M3Widgets.PillSize(label).X, M3.Space2, right);
			}

			var isActive = i == active;
			if (M3Widgets.Pill($"##tutorial_targeting_{i}", label, isActive ? s.Primary : s.OnSurfaceVariant,
				tooltip: isActive ? "当前使用的规则。" : "将此规则设为当前规则。", interactive: true) && !isActive)
			{
				RSCommands.SetTargetingIndex(i);
			}
		}
	}

	private static void DrawOverlaysStep()
	{
		using (M3Card.Begin("tutorial_overlay_windows", "窗口", FontAwesomeIcon.WindowRestore,
			subtitle: "加载循环后，开启对应开关即可显示窗口。"))
		{
			DrawSwitch("tutorial_control_window", "控制窗口",
				"显示自动循环状态、循环实时信息和可一键执行的特殊命令。",
				Service.Config.ShowControlWindow);
			DrawSwitch("tutorial_next_action_window", "下一技能",
				"显示 RSR 即将使用的技能与公共冷却进度条，也可显示对应热键。",
				Service.Config.ShowNextActionWindow);
			DrawSwitch("tutorial_timeline_window", "技能时间轴",
				"滚动显示技能施放记录：公共冷却技能及其读条、能力技及其动画锁。",
				Service.Config.ShowActionTimelineWindow);
			DrawSwitch("tutorial_windows_hostile_only", "仅在副本中或附近有敌人时显示",
				"没有战斗目标时隐藏上述窗口。",
				Service.Config.OnlyShowWithHostileOrInDuty);
		}

		using (M3Card.Begin("tutorial_overlay_teaching", "教学模式", FontAwesomeIcon.GraduationCap))
		{
			DrawSwitch("tutorial_teaching_mode", "在热键栏上高亮下一个技能",
				"高亮 RSR 推荐的下一技能。可配合仅选目标模式，由 RSR 选择目标、你手动按键，练习循环。",
				Service.Config.TeachingMode);
		}

		DrawNote("这些窗口的大小、颜色和锁定选项均在“界面”页面，也可设置服务器信息栏和浮动提示。");
	}

	private static void DrawListsStep()
	{
		DrawInfoCard("tutorial_lists", "列表", FontAwesomeIcon.ListUl,
			"状态，例如驱散哪些减益、哪些增益使敌人无敌或优先，以及何时不要开始咏唱。",
			"技能列表：已知的全屏攻击、坦克死刑和击退，RSR 会据此准备减伤。",
			"区域列表：特定区域的设置。",
			"列表已预填并随插件更新。使用 + 按钮添加你自己的条目。");

		DrawInfoCard("tutorial_duty", "副本", FontAwesomeIcon.Shield,
			"每种内容类型一个分区，包括绝境、零式、深层迷宫、PvP 和假面狂欢，每个分区都有战斗专属开关。大多数保持默认即可。",
			"在新月岛、多变迷宫、博兹雅等特定任务中，页面列表会增加对应的专用技能页面。",
			"AutoDuty 页面用于设置和查看 RSR 与 AutoDuty 联动的状态。");
	}

	private static void DrawAdvancedStep()
	{
		DrawInfoCard("tutorial_basic", "基础", FontAwesomeIcon.Stopwatch,
			"提前行动：RSR 在 GCD 中提前多久排队下一个技能。默认值适合几乎所有人。",
			"最小更新间隔：RSR 重新评估战斗的频率。如果出现掉帧可稍微调高；调低则响应更灵敏。",
			"命令：/rotation 命令的行为方式，例如让 /rotation Auto 变成简单的开关。");

		DrawInfoCard("tutorial_extra", "额外", FontAwesomeIcon.PuzzlePiece,
			"事件：在副本开始、结束或使用特定技能时执行自定义宏。",
			"内部：备份和恢复 RSR 设置。",
			"微调：移动与引导锁定，以及面向尚未使用 Boss Mod Reborn 的玩家的动画锁定和冷却延迟调整。");

		DrawInfoCard("tutorial_debug", "调试", FontAwesomeIcon.Bug,
			"用于编写循环和报告问题的实时数据，日常使用无需关注。");
	}

	private static void DrawMacrosStep()
	{
		for (var i = 0; i < StarterMacros.Length; i++)
		{
			DrawMacro(i, StarterMacros[i]);
		}

		M3Widgets.SectionLabel("常用命令");
		for (var i = 0; i < Commands.Length; i++)
		{
			var command = Commands[i];
			if (M3SettingRow.NavigationRow($"##tutorial_command_{i}", command.Command, command.Description,
				FontAwesomeIcon.Terminal, FontAwesomeIcon.Copy))
			{
				CopyToClipboard(command.Command, $"已复制 {command.Command}");
			}
		}

		Gap(8f);
		DrawNote("打开用户宏（/macros），粘贴到空槽位，再将图标拖到热键栏。在设置窗口中右键点击项目，可复制修改该项目的命令。");
	}

	private static void DrawFinishStep()
	{
		_ = M3Widgets.Banner("##tutorial_try_it",
			"可以先对木人练习：选中木人，执行 /rotation Manual 并观察。结束后执行 /rotation Off。",
			M3Severity.Success, FontAwesomeIcon.Dumbbell);

		Gap(12f);
		M3Widgets.SectionLabel("接下来");

		if (M3SettingRow.NavigationRow("##tutorial_finish_settings", "打开设置",
			"所有设置，包括本向导跳过的那些。", FontAwesomeIcon.Cog, FontAwesomeIcon.ChevronRight))
		{
			RotationSolverPlugin.ShowConfigWindow(MainWindowTab.Main);
		}

		if (M3SettingRow.NavigationRow("##tutorial_finish_state", "打开状态窗口",
			"可常驻屏幕的自动／手动／关闭切换窗口。", FontAwesomeIcon.ToggleOn, FontAwesomeIcon.ChevronRight))
		{
			RotationSolverPlugin.OpenStateControlWindow();
		}

		if (M3SettingRow.NavigationRow("##tutorial_finish_changelog", "查看更新内容",
			"当前版本的更新说明。", FontAwesomeIcon.Newspaper, FontAwesomeIcon.ChevronRight))
		{
			RotationSolverPlugin.OpenChangelog();
		}

		if (M3SettingRow.NavigationRow("##tutorial_finish_discord", "在 Discord 获取帮助",
			"提问、提交问题报告和循环反馈。", FontAwesomeIcon.Comments, FontAwesomeIcon.ExternalLinkAlt))
		{
			OpenLink(DiscordUrl);
		}

		Gap(8f);
		DrawNote("之后可随时从“关于”页面重新打开教程。点击“完成”关闭。");
	}

	#endregion

	#region Building blocks

	private static void Gap(float dp)
	{
		ImGui.Dummy(new Vector2(0f, dp * M3.Scale));
	}

	private static void FlowSameLine(float width, float gap, float right)
	{
		if (ImGui.GetItemRectMax().X + gap + width <= right)
		{
			ImGui.SameLine(0f, gap);
		}
	}

	private static void DrawTiles(ReadOnlySpan<Tile> tiles, float minWidth = 200f)
	{
		if (tiles.IsEmpty)
		{
			return;
		}

		var scale = M3.Scale;
		var width = MathF.Max(1f, ImGui.GetContentRegionAvail().X);
		var gap = M3.Space2;

		var columns = Math.Clamp((int)((width + gap) / ((minWidth * scale) + gap)), 1, tiles.Length);
		var rows = (tiles.Length + columns - 1) / columns;
		columns = (tiles.Length + rows - 1) / rows;

		var tileWidth = (width - (gap * (columns - 1))) / columns;
		var padding = 14f * scale;
		var textWidth = MathF.Max(16f * scale, tileWidth - (padding * 2f));
		var origin = ImGui.GetCursorScreenPos();
		var y = origin.Y;

		for (var row = 0; row < rows; row++)
		{
			var first = row * columns;
			var count = Math.Min(columns, tiles.Length - first);

			var height = 0f;
			for (var c = 0; c < count; c++)
			{
				height = MathF.Max(height, TileHeight(tiles[first + c], textWidth, padding));
			}

			for (var c = 0; c < count; c++)
			{
				DrawTile(tiles[first + c], new Vector2(origin.X + ((tileWidth + gap) * c), y), new Vector2(tileWidth, height), padding, textWidth);
			}

			y += height + gap;
		}

		ImGui.SetCursorScreenPos(new Vector2(origin.X, y - gap));
		ImGui.Dummy(new Vector2(width, 0f));
	}

	private static float TileIconDiameter => 36f * M3.Scale;

	private static float TileHeight(in Tile tile, float textWidth, float padding)
	{
		var scale = M3.Scale;
		float titleHeight;
		using (ImRaii.PushFont(M3.TitleMedium))
		{
			titleHeight = ImGui.CalcTextSize(tile.Title, false, textWidth).Y;
		}

		var bodyHeight = ImGui.CalcTextSize(tile.Text, false, textWidth).Y;
		return padding + TileIconDiameter + (10f * scale) + titleHeight + (4f * scale) + bodyHeight + padding;
	}

	private static void DrawTile(in Tile tile, Vector2 min, Vector2 size, float padding, float textWidth)
	{
		var s = M3.Scheme;
		var scale = M3.Scale;
		var max = min + size;
		var drawList = ImGui.GetWindowDrawList();

		drawList.AddRectFilled(min, max, M3.U32(s.SurfaceContainerLow, 0.92f), M3.ShapeMedium);
		drawList.AddRect(min, max, M3.U32(s.OutlineVariant, 0.55f), M3.ShapeMedium, ImDrawFlags.None, 1f * scale);

		var diameter = TileIconDiameter;
		var iconMin = min + new Vector2(padding, padding);
		var iconMax = iconMin + new Vector2(diameter, diameter);
		drawList.AddCircleFilled((iconMin + iconMax) * 0.5f, diameter * 0.5f, M3.U32(tile.Accent, 0.16f), 32);
		M3Draw.IconCentered(drawList, tile.Icon, iconMin, iconMax, tile.Accent);

		float titleBottom;
		using (ImRaii.PushFont(M3.TitleMedium))
		{
			titleBottom = M3Draw.WrappedText(tile.Title, new Vector2(min.X + padding, iconMax.Y + (10f * scale)), textWidth, s.OnSurface);
		}

		_ = M3Draw.WrappedText(tile.Text, new Vector2(min.X + padding, titleBottom + (4f * scale)), textWidth, M3.Alpha(s.OnSurfaceVariant, 0.92f));
	}

	private static void DrawInfoCard(string id, string title, FontAwesomeIcon icon, params ReadOnlySpan<string> bullets)
	{
		using var card = M3Card.Begin(id, title, icon);
		DrawBullets(bullets);
	}

	private static void DrawBullets(params ReadOnlySpan<string> items)
	{
		using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, new Vector2(8f, 6f) * M3.Scale);
		foreach (var item in items)
		{
			M3Text.Bullet(item);
		}
	}

	private static void DrawNote(string text)
	{
		_ = M3Widgets.Banner($"##tutorial_note_{text.GetHashCode()}", text, M3Severity.Info, FontAwesomeIcon.Lightbulb);
		Gap(8f);
	}

	private static void DrawSwitch(string id, string label, string supporting, ConditionBoolean setting)
	{
		var value = setting.Value;
		if (M3Widgets.RowSwitch($"{label}###{id}", ref value, supporting))
		{
			setting.Value = value;
		}
	}

	private static void DrawAccentPicker()
	{
		var scale = M3.Scale;
		var seed = Service.Config.UiAccentColor;

		ImGui.Dummy(new Vector2(0f, 4f * scale));
		ImGui.SetCursorPosX(ImGui.GetCursorPosX() + (6f * scale));
		if (M3Widgets.ColorChoices("##tutorial_accent", ref seed, AccentColorSearch.Presets, custom: true,
			maxWidth: ImGui.GetContentRegionAvail().X - M3Card.RightInset))
		{
			Service.Config.UiAccentColor = seed;
		}

		ImGui.Dummy(new Vector2(0f, 4f * scale));
	}

	private static void DrawTextScaleRow()
	{
		var value = Service.Config.UiTextScale;
		if (DrawScaleRow("##tutorial_text_scale", "文字大小",
			"在 Dalamud 自身字体大小的基础上缩放文字。",
			ref value, 0.75f, 2f))
		{
			Service.Config.UiTextScale = MathF.Round(value, 2);
		}
	}

	private static void DrawElementScaleRow()
	{
		var value = Service.Config.UiElementScale;
		if (DrawScaleRow("##tutorial_element_scale", "控件大小",
			"缩放按钮、开关、输入框及其他控件。",
			ref value, 0.75f, 2f))
		{
			Service.Config.UiElementScale = MathF.Round(value, 2);
		}
	}

	private static bool DrawScaleRow(string id, string label, string supporting, ref float value, float min, float max)
	{
		var trackWidth = 160f * M3.Scale;
		var controlSize = new Vector2(trackWidth + M3Widgets.SliderValueGutter($"{max:F2}x"), M3Widgets.ButtonHeight);

		var row = M3SettingRow.Begin(label, supporting, controlSize);
		var changed = M3Widgets.Slider(id, ref value, min, max, $"{value:F2}x", trackWidth, step: 0.05f);
		M3SettingRow.End(row);
		return changed;
	}

	private static void DrawPracticeSettings()
	{
		using var card = M3Card.Begin("tutorial_practice", "在这里试试", FontAwesomeIcon.Flask,
			subtitle: "这些练习设置的操作与真实设置相同，但不会改变 RSR 行为。");

		var toggle = M3SettingRow.Begin("练习开关", "右键点击此行查看对应聊天命令。", M3Widgets.SwitchSize());
		_ = M3Widgets.Switch("##tutorial_practice_toggle", ref _practiceToggle);
		DrawPracticePopup(toggle, "PracticeToggle", PracticeToggleDefault.ToString(), () => _practiceToggle = PracticeToggleDefault);
		M3SettingRow.End(toggle);

		var trackWidth = 160f * M3.Scale;
		var slider = M3SettingRow.Begin("练习滑条", "按住 Ctrl 点击滑条，输入数值后按 Enter。",
			new Vector2(trackWidth + M3Widgets.SliderValueGutter("600.00 s"), M3Widgets.ButtonHeight));
		_ = M3Widgets.Slider("##tutorial_practice_slider", ref _practiceSlider, 0f, 600f, $"{_practiceSlider:F2} s", trackWidth);
		DrawPracticePopup(slider, "PracticeSlider", PracticeSliderDefault.ToString(), () => _practiceSlider = PracticeSliderDefault);
		M3SettingRow.End(slider);
	}

	private static void DrawPracticePopup(in M3RowInfo row, string name, string defaultValue, Action reset)
	{
		var key = $"tutorial_practice_popup_{name}";
		var command = $"{Service.COMMAND} {OtherCommandType.Settings} {name} {defaultValue}";
		void Copy() => CopyToClipboard(command, $"已复制 {command}（练习命令，在聊天中不会执行任何操作）。");

		ImGuiHelper.DrawHotKeysPopup(key, string.Empty,
			("重置为默认值。", reset, []),
			($"Execute \"{command}\"", reset, []),
			($"Copy \"{command}\"", Copy, []));

		ImGuiHelper.ReactPopupAt(row.Hovered, key, false);
	}

	private static void DrawMacro(int index, StarterMacro macro)
	{
		var s = M3.Scheme;
		var scale = M3.Scale;

		using var card = M3Card.Begin($"tutorial_macro_{index}", macro.Title, macro.Icon, style: M3CardStyle.Outlined, subtitle: macro.Description);

		var width = MathF.Max(64f * scale, ImGui.GetContentRegionAvail().X - M3Card.RightInset);
		var copyWidth = M3Widgets.CopyButtonWidth();
		var padding = new Vector2(12f, 10f) * scale;
		var lines = macro.Text.Split("\r\n");
		var lineHeight = ImGui.GetTextLineHeight();
		var lineGap = 2f * scale;
		var textHeight = (lines.Length * lineHeight) + ((lines.Length - 1) * lineGap);
		var height = MathF.Max(textHeight, M3Widgets.ButtonHeight) + (padding.Y * 2f);

		var origin = ImGui.GetCursorScreenPos();
		ImGui.Dummy(new Vector2(width, height));
		var max = origin + new Vector2(width, height);
		var drawList = ImGui.GetWindowDrawList();

		drawList.AddRectFilled(origin, max, M3.U32(s.SurfaceContainerHighest, 0.7f), M3.ShapeSmall);

		var textWidth = MathF.Max(16f * scale, width - (padding.X * 3f) - copyWidth);
		var y = origin.Y + ((height - textHeight) * 0.5f);
		foreach (var line in lines)
		{
			drawList.AddText(new Vector2(origin.X + padding.X, y), M3.U32(s.OnSurface, 0.95f), M3Navigation.Truncate(line, textWidth));
			y += lineHeight + lineGap;
		}

		ImGui.SetCursorScreenPos(new Vector2(max.X - padding.X - copyWidth, origin.Y + ((height - M3Widgets.ButtonHeight) * 0.5f)));
		_ = M3Widgets.CopyButton($"##tutorial_copy_macro_{index}", macro.Text, width: copyWidth,
			snackbar: "宏已复制。请在用户宏（/macros）中创建新宏并粘贴。");

		ImGui.SetCursorScreenPos(new Vector2(origin.X, max.Y));
		ImGui.Dummy(new Vector2(width, 0f));
	}

	private static (string Label, Vector4 Accent) CurrentState()
	{
		var s = M3.Scheme;
		if (!DataCenter.State)
		{
			return ("关闭", s.OnSurfaceVariant);
		}

		if (DataCenter.IsManual)
		{
			return ("手动", s.Tertiary);
		}

		if (DataCenter.IsTargetOnly)
		{
			return ($"仅目标，{DataCenter.TargetingType}", s.Secondary);
		}

		if (DataCenter.IsAutoDuty)
		{
			return ("AutoDuty", s.Primary);
		}

		if (DataCenter.IsHenched)
		{
			return ("Henchman 托管", s.Primary);
		}

		return DataCenter.IsPvPStateEnabled
			? ("PvP", s.Primary)
			: ($"自动，{DataCenter.TargetingType}", s.Primary);
	}

	private static string FirstParagraph(string? text, int maxLength = 280)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return string.Empty;
		}

		text = text.Trim();
		var end = text.IndexOf('\n');
		if (end > 0)
		{
			text = text[..end].TrimEnd();
		}

		return text.Length <= maxLength
			? text
			: string.Concat(text.AsSpan(0, maxLength).TrimEnd(), "…");
	}

	private static void CopyToClipboard(string text, string confirmation)
	{
		try
		{
			ImGui.SetClipboardText(text);
			M3Snackbar.Show(confirmation);
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed to copy to the clipboard: {ex.Message}");
		}
	}

	private static void OpenLink(string url)
	{
		try
		{
			Util.OpenLink(url);
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed to open {url}: {ex.Message}");
		}
	}

	#endregion
}
