using Dalamud.Interface.Colors;
using Dalamud.Interface.Windowing;
using RebornMaterial;

namespace RotationSolver.UI.Windows;

internal class InterceptedActionWindow : Window
{
	private const ImGuiWindowFlags BaseFlags = FullControlWindow.BaseFlags
		| ImGuiWindowFlags.AlwaysAutoResize
		| ImGuiWindowFlags.NoCollapse
		| ImGuiWindowFlags.NoTitleBar
		| ImGuiWindowFlags.NoResize;

	public InterceptedActionWindow()
		: base(nameof(InterceptedActionWindow), BaseFlags)
	{
	}

	private M3.FontScope _font;

	public override void PreDraw()
	{
		_font = M3.PushBody();
		ImGui.PushStyleColor(ImGuiCol.WindowBg, Service.Config.InfoWindowBg);

		Flags = BaseFlags;
		if (Service.Config.IsInfoWindowNoInputs)
		{
			Flags |= ImGuiWindowFlags.NoInputs;
		}
		if (Service.Config.IsInfoWindowNoMove)
		{
			Flags |= ImGuiWindowFlags.NoMove;
		}
		ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0);
		base.PreDraw();
	}

	public override void PostDraw()
	{
		ImGui.PopStyleColor();
		ImGui.PopStyleVar();
		_font.Dispose();
		_font = default;
		base.PostDraw();
	}

	public override unsafe void Draw()
	{
		var gcdWidth = FullControlWindow.NextGcdSize;
		var abilityWidth = FullControlWindow.NextAbilitySize;
		var totalWidth = gcdWidth + abilityWidth + ImGui.GetStyle().ItemSpacing.X;

		var title = "技能拦截系统";
		ImGui.SetCursorPosX(ImGui.GetCursorPosX() + (totalWidth / 2) - (ImGui.CalcTextSize(title).X / 2));
		ImGui.TextColored(ImGuiColors.DalamudYellow, title);

		ImGui.Spacing();

		var cur = DataCenter.CurrentInterceptedAction;

		if (cur == null)
		{
			ImGui.TextColored(ImGuiColors.DalamudGrey, "没有排队中的被拦截技能。");
			return;
		}

		ImGui.TextColored(ImGuiColors.DalamudWhite, "当前被拦截的技能");
		FullControlWindow.DrawIAction(cur, gcdWidth, 1);
	}
}
