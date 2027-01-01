using Dalamud.Interface.Utility.Raii;
using RebornMaterial;
using RotationSolver.Integrations.IPC;
using RotationSolver.Rotations.Limited.Beastmaster;

namespace RotationSolver.UI;

public partial class MainWindow
{
	private static readonly Dictionary<int, bool> _kinshipBoardExpanded = [];
	private static readonly Dictionary<uint, uint> _kinshipBoardTerritories = [];

	private static readonly Dictionary<BeastmasterKinType, (string Name, ActionID Action)> _kinshipDisplay = new()
	{
		[BeastmasterKinType.Beastkin] = ("兽族", ActionID.BeastskinPvE),
		[BeastmasterKinType.Vilekin] = ("虫族", ActionID.VileskinPvE),
		[BeastmasterKinType.Cloudkin] = ("云族", ActionID.CloudSkimPvE),
		[BeastmasterKinType.Seedkin] = ("草木族", ActionID.SeedsowerPvE),
		[BeastmasterKinType.Wavekin] = ("鱼族", ActionID.QuellingWavePvE),
		[BeastmasterKinType.Scalekin] = ("爬虫族", ActionID.ScaleskinPvE),
		[BeastmasterKinType.Soulkin] = ("魂族", ActionID.SoulCrushPvE),
		[BeastmasterKinType.Ashkin] = ("不死族", ActionID.ScouringAshPvE),
	};

	private static void DrawBeastmasterPreferredKinships()
	{
		M3Widgets.Divider(6f);
		M3Text.Draw("首选亲族", M3TextStyle.Title);
		M3Text.Draw("每种不灭者熔炉对手分别适合带哪种召唤兽亲族，数据来自 BossModReborn 的模块。组建队伍时带上这些亲族类型的召唤兽。",
			M3TextStyle.Muted, wrap: true);
		ImGui.Spacing();

		if (!BMRCrucible_IPCSubscriber.IsEnabled)
		{
			M3Text.Draw("加载 BossModReborn 以查看。", M3TextStyle.Faint, wrap: true);
			return;
		}

		var opponents = DataCenter.BMRCrucibleOpponents;
		if (opponents.Count == 0)
		{
			M3Text.Draw("BossModReborn 未发送亲族列表。请更新 BossModReborn 以查看。", M3TextStyle.Faint, wrap: true);
			return;
		}

		var activeModule = DataCenter.BMRActiveModuleType;
		BMRCrucibleOpponent? current = null;
		if (activeModule != null)
		{
			foreach (var opponent in opponents)
			{
				if (opponent.ModuleType == activeModule)
				{
					current = opponent;
					break;
				}
			}
		}

		if (current != null)
		{
			M3Text.Draw($"当前对手：{current.Opponent}", M3TextStyle.Accent);
			DrawKinshipTable("bst_kinship_current", [current], current, false);
			ImGui.Spacing();
		}

		List<BMRCrucibleOpponent> sorted = [.. opponents];
		sorted.Sort(static (a, b) => a.BoardOrder != b.BoardOrder ? a.BoardOrder.CompareTo(b.BoardOrder) : a.SortOrder.CompareTo(b.SortOrder));

		var start = 0;
		while (start < sorted.Count)
		{
			var end = start;
			while (end < sorted.Count && sorted[end].BoardOrder == sorted[start].BoardOrder)
			{
				end++;
			}

			var board = sorted.GetRange(start, end - start);
			var first = board[0];
			var isCurrentBoard = (current != null && current.BoardOrder == first.BoardOrder) || IsInKinshipBoard(first.GroupID);
			if (!_kinshipBoardExpanded.TryGetValue(first.BoardOrder, out var expanded))
			{
				expanded = isCurrentBoard;
			}

			var needed = 0;
			foreach (var opponent in board)
			{
				if (opponent.Kinships.Count > 0)
				{
					needed++;
				}
			}

			using (var card = M3ExpandableCard.Begin($"bst_kinship_board_{first.BoardOrder}", first.Board, ref expanded, FontAwesomeIcon.ChessBoard,
				M3.AccentFor(first.BoardOrder), isCurrentBoard ? "你在此处" : null, M3.Scheme.Primary, $"{needed}/{board.Count} 需要亲族"))
			{
				if (card.Expanded)
				{
					DrawKinshipTable($"bst_kinship_table_{first.BoardOrder}", board, current, true);
				}
			}

			_kinshipBoardExpanded[first.BoardOrder] = expanded;
			start = end;
		}
	}

	private static void DrawKinshipTable(string id, List<BMRCrucibleOpponent> opponents, BMRCrucibleOpponent? current, bool showOpponent)
	{
		var columns = showOpponent ? 3 : 2;
		using var table = ImRaii.Table(id, columns, ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerH);
		if (!table)
		{
			return;
		}

		if (showOpponent)
		{
			ImGui.TableSetupColumn("对手", ImGuiTableColumnFlags.WidthStretch, 1.2f);
		}

		ImGui.TableSetupColumn("亲族", ImGuiTableColumnFlags.WidthStretch, 0.8f);
		ImGui.TableSetupColumn("原因", ImGuiTableColumnFlags.WidthStretch, 2.2f);
		ImGui.TableHeadersRow();

		var iconSize = ImGui.GetTextLineHeight();
		var highlight = M3.U32(M3.Alpha(M3.Scheme.Primary, 0.14f));

		foreach (var opponent in opponents)
		{
			var isCurrent = showOpponent && current != null && opponent.ModuleType == current.ModuleType;
			var rows = Math.Max(1, opponent.Kinships.Count);
			for (var i = 0; i < rows; i++)
			{
				ImGui.TableNextRow();
				if (isCurrent)
				{
					ImGui.TableSetBgColor(ImGuiTableBgTarget.RowBg1, highlight);
				}

				if (showOpponent)
				{
					_ = ImGui.TableNextColumn();
					if (i == 0)
					{
						M3Text.Draw(opponent.Opponent, isCurrent ? M3TextStyle.Accent : M3TextStyle.Body);
					}
				}

				if (opponent.Kinships.Count == 0)
				{
					_ = ImGui.TableNextColumn();
					M3Text.Draw("任意", M3TextStyle.Faint);
					_ = ImGui.TableNextColumn();
					M3Text.Draw("没有机制需要特定亲族。", M3TextStyle.Faint, wrap: true);
					continue;
				}

				var kinship = opponent.Kinships[i];
				var kinType = (BeastmasterKinType)kinship.Kinship;
				var name = _kinshipDisplay.TryGetValue(kinType, out var display) ? display.Name : kinType.ToString();

				_ = ImGui.TableNextColumn();
				if (display.Action != ActionID.None && display.Action.GetTexture(out var texture) && texture is { Handle.IsNull: false })
				{
					ImGui.Image(texture.Handle, new Vector2(iconSize));
					ImguiTooltips.HoveredTooltip(display.Action.ToString().Replace("PvE", string.Empty));
					ImGui.SameLine();
				}

				M3Text.Draw(name);

				_ = ImGui.TableNextColumn();
				M3Text.Draw(kinship.Reason, M3TextStyle.Muted, wrap: true);
			}
		}
	}

	private static bool IsInKinshipBoard(uint contentFinderId)
	{
		if (!_kinshipBoardTerritories.TryGetValue(contentFinderId, out var territory))
		{
			territory = Service.GetSheet<Lumina.Excel.Sheets.ContentFinderCondition>().GetRowOrDefault(contentFinderId)?.TerritoryType.RowId ?? 0;
			_kinshipBoardTerritories[contentFinderId] = territory;
		}

		return territory != 0 && territory == DataCenter.TerritoryID;
	}
}
