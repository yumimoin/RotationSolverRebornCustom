using Dalamud.Interface.Utility.Raii;
using Dalamud.Utility;
using ECommons.DalamudServices;
using ECommons.ExcelServices;
using ECommons.GameFunctions;
using ECommons.GameHelpers;
using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game.Fate;
using RebornMaterial;
using RotationSolver.Integrations.IPC;
using RotationSolver.Updaters;
using System.Diagnostics;
using System.Text;

namespace RotationSolver.UI;

public partial class MainWindow
{
	private static long _debugTraceCheckTick = long.MinValue;
	private static bool _cachedTraceHasFile;
	private static bool _cachedTraceHasAnyData;

	private static void DrawDebug()
	{
		_allSearchable.DrawItems(Configs.Debug);

		{
			var tracePath = ActionTracer.CurrentFilePath;
			var now = Environment.TickCount64;
			if (_debugTraceCheckTick == long.MinValue || now - _debugTraceCheckTick >= 1000)
			{
				_debugTraceCheckTick = now;
				_cachedTraceHasFile = !string.IsNullOrEmpty(tracePath) && File.Exists(tracePath);
				_cachedTraceHasAnyData = _cachedTraceHasFile
					|| !string.IsNullOrEmpty(ActionTracer.LastFrameSummary)
					|| ActionTracer.HasAnyTraceFiles();
			}

			var hasFile = _cachedTraceHasFile;
			var hasAnyData = _cachedTraceHasAnyData;

			if (!hasFile)
			{
				ImGui.BeginDisabled();
			}
			if (ImGui.Button("打开技能追踪文件"))
			{
				try
				{
					_ = Process.Start("explorer.exe", $"\"{tracePath}\"");
				}
				catch (Exception ex)
				{
					PluginLog.Warning($"Failed to open trace file: {ex.Message}");
				}
			}
			if (!hasFile)
			{
				ImGui.EndDisabled();
			}
			if (ImGui.IsItemHovered())
			{
				ImGui.SetTooltip(hasFile
					? tracePath
					: "尚无追踪文件 — 启用追踪器并进入战斗以生成一个。");
			}

			ImGui.SameLine();

			if (!hasAnyData)
			{
				ImGui.BeginDisabled();
			}
			if (ImGui.Button("清除记录"))
			{
				ActionTracer.ClearTrace();
				_debugTraceCheckTick = long.MinValue;
			}
			if (!hasAnyData)
			{
				ImGui.EndDisabled();
			}
			if (ImGui.IsItemHovered())
			{
				ImGui.SetTooltip("删除 Traces 文件夹中的所有 actiontrace_*.log 文件并清除缓存的上一帧数据。");
			}
		}

		if (!Player.Available || !Service.Config.InDebug)
		{
			return;
		}

		_debugHeader?.Draw();

		if (ImGui.Button("重置技能配置"))
		{
			DataCenter.ResetActionConfigs = DataCenter.ResetActionConfigs != true;
		}
		ImGui.Text($"重置技能配置：{DataCenter.ResetActionConfigs}");
		if (ImGui.Button("添加测试警告"))
		{
			BasicWarningHelper.AddSystemWarning("这是一条测试警告。");
		}
	}

	private static readonly CollapsingHeaderGroup _debugHeader = BuildDebugHeaderGroup();

	private static CollapsingHeaderGroup BuildDebugHeaderGroup()
	{
		var group = new CollapsingHeaderGroup(new()
	{
		{() => DataCenter.CurrentRotation != null ? "已加载循环信息" : string.Empty, DrawDebugRotationStatus},
		{() => DataCenter.CurrentRotation != null ? "基础循环信息" : string.Empty, DrawDebugBaseStatus},
		{() => "玩家状态", DrawStatus },
		{() => "复活信息", DrawRaiseInfo },
		{() => "副本信息", DrawDutyInfo },
		{() => "队伍", DrawParty },
		{() => "目标数据", DrawTargetData },
		{() => "下一技能", DrawNextAction },
		{() => "上次技能", DrawLastAction },
		{() => "IPC 测试", DrawIPC },
		{() => "BMR 数据", DrawBMRData },
		{() => "新月岛属性弱点", DrawOccultWeaknesses },

		{() => "效果", () =>
			{
				ImGui.Text(Watcher.ShowStrSelf);
				ImGui.Separator();
				ImGui.Text(DataCenter.Role.ToString());
			} },
		{() => "Material 3 控件展示", M3Gallery.Draw },
	});

		group.SetHeaderIcon("已加载循环信息", FontAwesomeIcon.Sync);
		group.SetHeaderIcon("基础循环信息", FontAwesomeIcon.Cube);
		group.SetHeaderIcon("玩家状态", FontAwesomeIcon.User);
		group.SetHeaderIcon("复活信息", FontAwesomeIcon.Ankh);
		group.SetHeaderIcon("副本信息", FontAwesomeIcon.Dungeon);
		group.SetHeaderIcon("队伍", FontAwesomeIcon.Users);
		group.SetHeaderIcon("目标数据", FontAwesomeIcon.Crosshairs);
		group.SetHeaderIcon("下一技能", FontAwesomeIcon.StepForward);
		group.SetHeaderIcon("上次技能", FontAwesomeIcon.StepBackward);
		group.SetHeaderIcon("IPC 测试", FontAwesomeIcon.PlugCircleBolt);
		group.SetHeaderIcon("BMR 数据", FontAwesomeIcon.ChartLine);
		group.SetHeaderIcon("新月岛属性弱点", FontAwesomeIcon.Moon);
		group.SetHeaderIcon("效果", FontAwesomeIcon.Magic);
		group.SetHeaderIcon("Material 3 控件展示", FontAwesomeIcon.Palette);

		return group;
	}

	private static void DrawDebugRotationStatus()
	{
		DataCenter.CurrentRotation?.DisplayRotationStatus();
	}

	private static void DrawOccultWeaknesses()
	{
		ImGui.TextWrapped("记录在新月岛遇到的敌人的属性弱点（雷、火、冰、风），" +
			"按 NameId 保存。在新月岛中会自动" +
			"收集这些数据。");

		if (ImGui.Button("打开弱点数据文件夹"))
		{
			try
			{
				var path = RotationSolver.Engine.Service.UserConfigDirectory.FullName;
				_ = Process.Start("explorer.exe", $"\"{path}\"");
			}
			catch (Exception ex)
			{
				PluginLog.Warning($"Failed to open weakness data folder: {ex.Message}");
			}
		}
		ImGui.SameLine();
		if (ImGui.Button("清除弱点数据"))
		{
			OtherConfiguration.ResetOccultWeaknessRecords();
		}
		ImGui.SameLine();
		if (ImGui.Button("复制为精选列表条目"))
		{
			var sb = new StringBuilder();
			void AppendEntries(Dictionary<uint, List<string>> records)
			{
				foreach (var kvp in records)
				{
					var statusesSb = new StringBuilder();
					for (var i = 0; i < kvp.Value.Count; i++)
					{
						if (i > 0)
						{
							_ = statusesSb.Append(", ");
						}
						_ = statusesSb.Append("StatusID.").Append(kvp.Value[i]);
					}
					_ = sb.AppendLine($"\t\t{{ {kvp.Key}, [{statusesSb}] }},");
				}
			}
			sb.AppendLine("// North Horn");
			AppendEntries(OtherConfiguration.NorthHornWeaknessRecords);
			sb.AppendLine("// South Horn");
			AppendEntries(OtherConfiguration.SouthHornWeaknessRecords);
			ImGui.SetClipboardText(sb.ToString());
		}
		if (ImGui.IsItemHovered())
		{
			ImGui.SetTooltip("复制每条记录的 NameId/弱点。");
		}

		using var table = ImRaii.Table("OccultWeaknessTable", 4,
			ImGuiTableFlags.BordersInner | ImGuiTableFlags.RowBg | ImGuiTableFlags.SizingStretchProp,
			new Vector2(0, 200 * Scale));
		if (table)
		{
			ImGui.TableSetupScrollFreeze(0, 1);
			ImGui.TableSetupColumn("区域");
			ImGui.TableSetupColumn("NameId");
			ImGui.TableSetupColumn("名称");
			ImGui.TableSetupColumn("弱点");
			ImGui.TableHeadersRow();

			void DrawRows(string zoneName, Dictionary<uint, List<string>> records)
			{
				foreach (var kvp in records)
				{
					ImGui.TableNextRow();
					_ = ImGui.TableNextColumn();
					ImGui.TextUnformatted(zoneName);
					_ = ImGui.TableNextColumn();
					ImGui.TextUnformatted(kvp.Key.ToString());
					_ = ImGui.TableNextColumn();
					var npcName = Service.GetSheet<Lumina.Excel.Sheets.BNpcName>().TryGetRow(kvp.Key, out var bnpcRow)
						? bnpcRow.Singular.ToString()
						: string.Empty;
					ImGui.TextUnformatted(npcName);
					_ = ImGui.TableNextColumn();
					ImGui.TextUnformatted(string.Join(", ", kvp.Value));
				}
			}

			DrawRows("北角", OtherConfiguration.NorthHornWeaknessRecords);
			DrawRows("南角", OtherConfiguration.SouthHornWeaknessRecords);
		}

		ImGui.Spacing();
		ImGui.Separator();
		ImGui.TextWrapped("范围内无弱点数据的敌对目标");

		var unknownNames = new List<string>();
		var seenNameIds = new HashSet<uint>();
		var hostiles = DataCenter.AllHostileTargets;
		if (hostiles != null)
		{
			for (var i = 0; i < hostiles.Count; i++)
			{
				var hostile = hostiles[i];
				if (hostile == null || hostile.NameId == 0)
				{
					continue;
				}

				if (!seenNameIds.Add(hostile.NameId))
				{
					continue;
				}

				var alreadyRecorded = DataCenter.IsInNorthHorn
					? OtherConfiguration.NorthHornWeaknessRecords.ContainsKey(hostile.NameId)
					: DataCenter.IsInSouthHorn && OtherConfiguration.SouthHornWeaknessRecords.ContainsKey(hostile.NameId);

				if (StatusHelper.HasKnownOccultWeakness(hostile.NameId) || alreadyRecorded)
				{
					continue;
				}

				var npcName = Service.GetSheet<Lumina.Excel.Sheets.BNpcName>().TryGetRow(hostile.NameId, out var bnpcRow)
					? bnpcRow.Singular.ToString()
					: string.Empty;

				unknownNames.Add(string.IsNullOrEmpty(npcName) ? $"NameId {hostile.NameId}" : npcName);
			}
		}

		if (unknownNames.Count == 0)
		{
			ImGui.TextUnformatted("无。");
		}
		else
		{
			ImGui.TextUnformatted(string.Join(", ", unknownNames));
		}
	}

	private static void DrawDebugBaseStatus()
	{
		DataCenter.CurrentRotation?.DisplayBaseStatus();
	}

	private static unsafe void DrawStatus()
	{
		if (Player.Object == null)
		{
			return;
		}
		ImGui.Text($"玩家同步等级：{DataCenter.PlayerSyncedLevel()}");
		ImGui.Text($"玩家未同步等级：{DataCenter.PlayerMaxLevel}");
		ImGui.Text($"合并状态：{DataCenter.MergedStatus}");
		ImGui.Text($"玩家拥有锁定技能：{ActionUpdater.PlayerHasLockActions()}");
		ImGui.Text($"身高：{Player.Character->ModelContainer.CalculateHeight()}");
		ImGui.Text($"技能自动面朝目标设置：{DataCenter.AutoFaceTargetOnActionSetting()}");
		ImGui.Text($"移动模式设置：{DataCenter.MoveModeSetting()}");
		Dalamud.Game.ClientState.Conditions.ConditionFlag[] conditions = [.. Svc.Condition.AsReadOnlySet()];
		ImGui.Text("内部条件：");
		foreach (var condition in conditions)
		{
			ImGui.Text($"    {condition}");
		}
		ImGui.Text($"在线状态：{Player.OnlineStatus.RowId}");
		ImGui.Text($"可被复活：{Player.Object.CanBeRaised()}");
		ImGui.Text($"当前 HP：{Player.Object.CurrentHp}");
		ImGui.Text($"有效 HP：{ObjectHelper.GetEffectiveHp(Player.Object)}");
		ImGui.Text($"有效 HP 百分比：{ObjectHelper.GetEffectiveHpPercent(Player.Object)}");
		ImGui.Text($"死亡：{Player.Object.IsDead}");
		ImGui.Text($"死亡宣告需要治疗：{Player.Object.DoomNeedHealing()}");
		ImGui.Text($"死亡时间：{DataCenter.DeadTimeRaw}");
		ImGui.Text($"存活时间：{DataCenter.AliveTimeRaw}");
		ImGui.Text($"移动中：{DataCenter.IsMoving}");
		ImGui.Text($"移动时间：{DataCenter.MovingRaw}");
		ImGui.Text($"停止移动：{DataCenter.StopMovingRaw}");
		ImGui.Text($"倒计时时间：{Service.CountDownTime}");
		ImGui.Text($"连击时间：{DataCenter.ComboTime}");
		ImGui.Text($"目标选择类型：{DataCenter.TargetingType}");
		ImGui.Spacing();
		ImGui.Text($"敌对目标咏唱指向坦克：{DataCenter.IsHostileCastingToTank}");
		ImGui.Text($"被攻击目标数：{DataCenter.AttackedTargets?.Count ?? 0}");
		if (DataCenter.AttackedTargets != null)
		{
			foreach ((var id, var time) in DataCenter.AttackedTargets)
			{
				ImGui.Text(id.ToString() ?? "未知 ID");
			}
		}


		ImGui.Text("咏唱特效：");
		List<VfxNewData> filteredVfx = [];
		foreach (var s in DataCenter.VfxDataQueue)
		{
			if (s.Path.StartsWith("vfx/lockon/eff/") && s.TimeDuration.TotalSeconds > 0 && s.TimeDuration.TotalSeconds < 6)
			{
				filteredVfx.Add(s);
			}
		}
		foreach (var vfx in filteredVfx)
		{
			ImGui.Text($"路径：{vfx.Path}");
		}

		var partyMembers = DataCenter.PartyMembers;
		if (partyMembers.Count != 0)
		{
			ImGui.Text("队伍成员：");
			foreach (var member in partyMembers)
			{
				ImGui.Text($"- {member.Name}");
			}
		}
		else
		{
			ImGui.Text("队伍成员：无");
		}

		List<IBattleChara> tankPartyMembers = [];
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member.IsJobCategory(JobRole.Tank))
			{
				tankPartyMembers.Add(member);
			}
		}
		if (tankPartyMembers.Count != 0)
		{
			ImGui.Text("坦克队伍成员：");
			foreach (var member in tankPartyMembers)
			{
				ImGui.Text($"- {member.Name}");
			}
		}
		else
		{
			ImGui.Text("坦克队伍成员：无");
		}

		var dispelTarget = DataCenter.DispelTarget;
		if (dispelTarget != null)
		{
			ImGui.Text("驱散目标：");
			ImGui.Text($"- {dispelTarget.Name}");
		}
		else
		{
			ImGui.Text("驱散目标：无");
		}

		ImGui.Text($"承受 DPS：{DataCenter.DPSTaken}");
		ImGui.Text($"当前循环：{DataCenter.CurrentRotation}");
		ImGui.Text($"职业：{DataCenter.Job}");
		ImGui.Text($"职业范围：{DataCenter.JobRange}");
		ImGui.Text($"职能：{DataCenter.Role}");
		ImGui.Text($"有宠物：{DataCenter.HasPet()}");
		ImGui.Text($"附近敌对目标数：{DataCenter.NumberOfHostilesInRange}");
		ImGui.Text($"最大范围敌对目标数：{DataCenter.NumberOfHostilesInMaxRange}");
		ImGui.Text($"有伙伴：{DataCenter.HasCompanion}");
		ImGui.Text($"MP: {DataCenter.CurrentMp}");
		ImGui.Text($"倒计时：{Service.CountDownTime}");

		ImGui.Spacing();
		ImGui.Text($"状态：");
		using var statusTable = ImRaii.Table("TargetStatusTable", 5,
			ImGuiTableFlags.BordersInner | ImGuiTableFlags.RowBg | ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.ScrollY,
			new Vector2(0, 200 * Scale));
		if (statusTable)
		{
			ImGui.TableSetupScrollFreeze(0, 1);
			ImGui.TableSetupColumn("名称");
			ImGui.TableSetupColumn("ID");
			ImGui.TableSetupColumn("来源");
			ImGui.TableSetupColumn("层数");
			ImGui.TableSetupColumn("时间");
			ImGui.TableHeadersRow();

			foreach (var status in Player.Object.StatusList)
			{
				if (Player.Object == null)
				{
					continue;
				}

				var source = status.SourceId == Player.Object.GameObjectId ? "你" : Svc.Objects.SearchById(status.SourceId) == null ? "无" : "其他";
				var stacks = Player.Object.StatusStack(true, (StatusID)status.StatusId);
				var stackDisplay = stacks == byte.MaxValue ? "无" : stacks.ToString();
				var timeDisplay = status.RemainingTime <= 0f ? "永久" : $"{status.RemainingTime:F1}s";

				ImGui.TableNextRow();
				_ = ImGui.TableNextColumn();
				ImGui.TextUnformatted(status.GameData.Value.Name.ToString());
				_ = ImGui.TableNextColumn();
				ImGui.TextUnformatted(status.StatusId.ToString());
				_ = ImGui.TableNextColumn();
				ImGui.TextUnformatted(source);
				_ = ImGui.TableNextColumn();
				ImGui.TextUnformatted(stackDisplay);
				_ = ImGui.TableNextColumn();
				ImGui.TextUnformatted(timeDisplay);
			}
		}
	}

	private static void DrawRaiseInfo()
	{
		ImGui.Text($"可复活：{DataCenter.CanRaise()}");
		ImGui.Text($"死亡目标：{DataCenter.DeathTarget}");

		var deadPartyMembersList = new List<IBattleChara>();
		foreach (var member in DataCenter.PartyMembers.GetDeath())
		{
			deadPartyMembersList.Add(member);
		}

		if (deadPartyMembersList.Count > 0)
		{
			ImGui.Text("阵亡队伍成员：");
			foreach (var member in deadPartyMembersList)
			{
				ImGui.Text($"- {member.Name}");
			}
		}
		else
		{
			ImGui.Text("阵亡队伍成员：无");
		}

		var deadAllianceMembersList = new List<IBattleChara>();
		foreach (var member in DataCenter.AllianceMembers.GetDeath())
		{
			deadAllianceMembersList.Add(member);
		}

		if (deadAllianceMembersList.Count > 0)
		{
			ImGui.Text("阵亡团队队员：");
			foreach (var member in deadAllianceMembersList)
			{
				ImGui.Text($"- {member.Name}");
			}
		}
		else
		{
			ImGui.Text("阵亡团队队员：无");
		}
	}

	private static unsafe void DrawDutyInfo()
	{
		ImGui.Spacing();
		ImGui.Text($"DC 状态：{DataCenter.State}");
		ImGui.Text($"你的战斗状态：{DataCenter.InCombat}");
		ImGui.Text($"战斗时间：{DataCenter.CombatTimeRaw}");
		ImGui.Text($"区域 ID：{DataCenter.TerritoryID}");
		ImGui.Text($"区域类型：{DataCenter.Territory?.ContentType}");
		ImGui.Text($"是否在大型任务中：{DataCenter.IsInAllianceRaid}");
		ImGui.Spacing();
		ImGui.Text($"是否 PvP：{DataCenter.IsPvP}");
		ImGui.Text($"在危命任务中：{DataCenter.IsInFate}");
		if ((IntPtr)FateManager.Instance() != IntPtr.Zero)
		{
			ImGui.Text($"危命 ID：{DataCenter.PlayerFateId}");
		}
		ImGui.Spacing();
		ImGui.Text($"IsInWindurst: {DataCenter.IsInWindurst}");
		ImGui.Spacing();
		ImGui.Text($"野外战斗中：{DataCenter.IsInFieldOperations}");
		ImGui.Text($"野外大型任务中：{DataCenter.IsInFieldRaid}");
		ImGui.Spacing();
		if (DataCenter.IsInBozjanFieldOp)
		{
			ImGui.Text($"在博兹雅野外战斗中：{DataCenter.IsInBozjanFieldOp}");
			ImGui.Text($"在博兹雅野外 CE 中：{DataCenter.IsInBozjanFieldOpCE}");
			ImGui.Text($"在英灵圣殿普通中：{DataCenter.IsInDelubrumNormal}");
			ImGui.Text($"在英灵圣殿零式中：{DataCenter.IsInDelubrumSavage}");
			ImGui.Text($"在博兹雅中：{DataCenter.IsInBozja}");
		}
		if (DataCenter.IsInOccultCrescentOp)
		{
			ImGui.Text($"北之角中：{DataCenter.IsInNorthHorn}");
			ImGui.Text($"南之角中：{DataCenter.IsInSouthHorn}");
			ImGui.Text($"是否在分叉塔血境中：{DataCenter.IsInForkedTowerBlood}");
			ImGui.Text($"自由人等级：{DutyRotation.FreelancerLevel}");
			ImGui.Text($"骑士等级：{DutyRotation.KnightLevel}");
			ImGui.Text($"武僧等级：{DutyRotation.MonkLevel}");
			ImGui.Text($"吟游诗人等级：{DutyRotation.BardLevel}");
			ImGui.Text($"药剂师等级：{DutyRotation.ChemistLevel}");
			ImGui.Text($"时魔法师等级：{DutyRotation.TimeMageLevel}");
			ImGui.Text($"炮击士等级：{DutyRotation.CannoneerLevel}");
			ImGui.Text($"预言师等级：{DutyRotation.OracleLevel}");
			ImGui.Text($"狂战士等级：{DutyRotation.BerserkerLevel}");
			ImGui.Text($"猎人等级：{DutyRotation.RangerLevel}");
			ImGui.Text($"盗贼等级：{DutyRotation.ThiefLevel}");
			ImGui.Text($"武士等级：{DutyRotation.SamuraiLevel}");
			ImGui.Text($"风水师等级：{DutyRotation.GeomancerLevel}");
			ImGui.Text($"魔法剑士等级：{DutyRotation.MysticKnightLevel}");
			ImGui.Text($"舞者等级：{DutyRotation.DancerLevel}");
			ImGui.Text($"忍者等级：{DutyRotation.NinjaLevel}");
			ImGui.Text($"白魔法师等级：{DutyRotation.WhiteMageLevel}");
			ImGui.Text($"黑魔法师等级：{DutyRotation.BlackMageLevel}");
			ImGui.Text($"龙骑士等级：{DutyRotation.DragoonLevel}");
			ImGui.Text($"召唤师等级：{DutyRotation.SummonerLevel}");
			ImGui.Text($"青魔法师等级：{DutyRotation.BlueMageLevel}");
			ImGui.Text($"赤魔法师等级：{DutyRotation.RedMageLevel}");
			ImGui.Text($"死灵法师等级：{DutyRotation.NecromancerLevel}");
		}
		ImGui.Text($"多变迷宫中：{DataCenter.InVariantDungeon}");
		ImGui.Text($"商人的轶闻 进阶：{DataCenter.TheMerchantsTaleAdvanced}");
		ImGui.Text($"商人的轶闻：{DataCenter.TheMerchantsTale}");
		ImGui.Text($"阿罗阿罗岛：{DataCenter.AloaloIsland}");
		ImGui.Text($"六根山：{DataCenter.MountRokkon}");
		ImGui.Text($"希拉狄哈水道：{DataCenter.SildihnSubterrane}");
		ImGui.Spacing();
		ImGui.Text($"是否有敌对目标咏唱击退：{DataCenter.AreHostilesCastingKnockback}");
		ImGui.Text($"敌对目标咏唱 AOE：{DataCenter.IsHostileCastingAOE}");
		ImGui.Text($"敌对目标咏唱指向坦克：{DataCenter.IsHostileCastingToTank}");
		ImGui.Text($"敌对目标咏唱停止技：{DataCenter.IsHostileCastingStop}");
		ImGui.Spacing();
		ImGui.Text($"咏唱多次伤害中：{DataCenter.IsCastingMultiHit()}");
		ImGui.Text($"咏唱范围特效中：{DataCenter.IsCastingAreaVfx()}");
		ImGui.Text($"咏唱坦克特效中：{DataCenter.IsCastingTankVfx()}");
		ImGui.Text($"坦克死刑目标：{DataCenter.TankbusterTargetIds.Count}");
		ImGui.Spacing();
		ImGui.Text($"在 M11 零式中：{DataCenter.IsInM11S}");
		ImGui.Text($"暴君咏唱特殊指示 2：{DataCenter.IsTyrantCastingSpecialIndicator2()}");
		ImGui.Text($"尸鬼咏唱特殊指示：{DataCenter.IsLichCastingSpecialIndicator()}");
	}

	private static void DrawParty()
	{
		ImGui.Text($"队伍成员数量：{DataCenter.PartyMembers.Count}");
		ImGui.Text($"团队队员数量：{DataCenter.AllianceMembers.Count}");
		ImGui.Text($"队伍平均 HP 百分比：{DataCenter.PartyMembersAverHP * 100}");
		ImGui.Text($"队伍最低平均 HP 百分比：{DataCenter.LowestPartyMembersAverHP * 100}");
		var doomedCount = 0;
		foreach (var member in DataCenter.PartyMembers)
		{
			if (member.DoomNeedHealing())
			{
				doomedCount++;
			}
		}
		ImGui.Text($"拥有需治疗死亡宣告状态的队员数量：{doomedCount}");


		if (Player.Object != null && Player.Object.IsJobs(Job.AST))
		{
			var spear = ActionTargetInfo.FindTargetByType(DataCenter.PartyMembers, TargetType.TheSpear, 0, SpecialActionType.None, TargetType.TheSpear, true);
			var balance = ActionTargetInfo.FindTargetByType(DataCenter.PartyMembers, TargetType.TheBalance, 0, SpecialActionType.None, TargetType.TheBalance, true);
			ImGui.Spacing();
			ImGui.Text("占星卡牌目标（预览）：");
			ImGui.Text($"- 长枪：{spear?.Name ?? "无"}");
			ImGui.Text($"- 均衡：{balance?.Name ?? "无"}");
			ImGui.Spacing();
		}

		foreach (var p in DataCenter.PartyMembers)
		{
			var text = $"名称：{p.Name}，生命值：{p.GetEffectiveHpPercent()}%";

			ImGui.Text(text);
		}

		foreach (var p in Svc.Party)
		{
			if (p.GameObject is not IBattleChara b)
			{
				continue;
			}

			var text = $"名称：{b.Name}，战斗中：{b.InCombat()}";
			if (b.TimeAlive() > 0)
			{
				text += $"，存活时间：{b.TimeAlive()}";
			}

			if (b.TimeDead() > 0)
			{
				text += $"，死亡时间：{b.TimeDead()}";
			}

			ImGui.Text(text);
		}
		ImGui.Spacing();
		ImGui.Text($"极限技：{CustomRotation.LimitBreakLevel}");
		ImGui.Spacing();
		ImGui.Text($"对象数据");
		ImGui.Text($"5 米内队员数量：{DataCenter.NumberOfPartyMembersInRangeOf(5)}");
		ImGui.Text($"所有目标数量：{DataCenter.AllTargets.Count}");
		ImGui.Text($"所有敌对目标数量：{DataCenter.AllHostileTargets.Count}");
		foreach (var item in DataCenter.AllHostileTargets)
		{
			ImGui.Text(item.Name.ToString());
		}
		ImGui.Spacing();
		ImGui.Text($"队伍构成：");
		var party = CustomRotation.PartyComposition;
		if (party.Count == 0)
		{
			ImGui.Text("没有队伍成员。");
		}
		else
		{
			for (var i = 0; i < party.Count; i++)
			{
				var classJob = party[i].Value;
				var jobName = classJob.Abbreviation.ToString() ?? classJob.Name.ToString() ?? $"职业 #{i}";
				ImGui.Text($"{i + 1}: {jobName}");
			}
		}
		ImGui.Spacing();
		var mitigationFraction = CustomRotation.GetCurrentMitigationPercent();
		ImGui.Text($"当前减伤比例：{mitigationFraction * 100f:F1}%");
		ImGui.Text($"当前减伤百分比（原始）：{mitigationFraction}");

		ImGui.Text($"是否有魔法伤害来袭：{CustomRotation.IsMagicalDamageIncoming}");
	}

	private static unsafe void DrawTargetData()
	{
		if (Svc.Targets.Target is not IBattleChara target)
		{
			return;
		}

		ImGui.Text($"身高：{target.Struct()->Height}");
		ImGui.Text($"种类：{target.GetObjectKind()}");
		ImGui.Text($"子类：{target.GetBattleNPCSubKind()}");

		var owner = Svc.Objects.SearchById(target.OwnerId);
		if (owner != null)
		{
			ImGui.Text($"所有者：{owner.Name}");
		}

		if (target is IBattleChara battleChara)
		{
			ImGui.Text($"咏唱中：{battleChara.IsCasting}");
			ImGui.Text($"咏唱 ID：{battleChara.CastInfo.ActionId}");
			ImGui.Text($"状态是否已满：{StatusHelper.IsStatusCapped(battleChara)}");
			ImGui.Text($"可看见：{battleChara.CanSee()}");
			ImGui.Text($"可被复活：{battleChara.CanBeRaised()}");
			ImGui.Text($"HP: {battleChara.CurrentHp} / {battleChara.MaxHp}");
			ImGui.Text($"HP 比例：{battleChara.GetHealthRatio()}");
			ImGui.Text($"受击半径：{battleChara.HitboxRadius}");
			ImGui.Text($"与玩家距离：{battleChara.DistanceToPlayer()}");
			ImGui.Spacing();
			ImGui.Text($"名牌图标 ID：{battleChara.GetNamePlateIcon()}");
			ImGui.Text($"事件类型：{battleChara.GetEventType()}");
			ImGui.Text($"目标角色条件：{battleChara.TargetCharaCondition()}");
			var npcName = string.Empty;
			var npcEnumName = string.Empty;
			if (battleChara.NameId != 0)
			{
				if (Service.GetSheet<Lumina.Excel.Sheets.BNpcName>().TryGetRow(battleChara.NameId, out var bnpcName))
				{
					npcName = bnpcName.Singular.ToString();
				}

				if (Enum.IsDefined(typeof(NPCName), battleChara.NameId))
				{
					npcEnumName = Enum.GetName(typeof(NPCName), battleChara.NameId) ?? string.Empty;
				}
			}
			var npcDisplay = !string.IsNullOrEmpty(npcName) && !string.IsNullOrEmpty(npcEnumName)
				? $"{npcName} ({npcEnumName})"
				: !string.IsNullOrEmpty(npcName) ? npcName : npcEnumName;
			ImGui.Text($"NPC 名称：{npcDisplay}");
			ImGui.Text($"名称 ID：{battleChara.NameId}");
			ImGui.Text($"数据 ID：{battleChara.BaseId}");
			ImGui.Spacing();
			ImGui.Text($"可攻击：{battleChara.IsAttackable()}");
			ImGui.Text($"是否他人玩家的怪物：{battleChara.IsOthersPlayersMob()}");
			ImGui.Text($"是否团队：{battleChara.IsAllianceMember()}");
			ImGui.Text($"敌方技能检查：{battleChara.IsEnemy()}");
			ImGui.Text($"特殊例外免疫：{battleChara.IsSpecialExceptionImmune()}");
			ImGui.Text($"特殊免疫：{battleChara.IsSpecialImmune()}");
			ImGui.Text($"最高优先命名敌对目标：{battleChara.IsTopPriorityNamedHostile()}");
			ImGui.Text($"最高优先敌对目标：{battleChara.IsTopPriorityHostile()}");
			ImGui.Spacing();
			ImGui.Text($"危命 ID：{battleChara.FateId().ToString() ?? string.Empty}");
			ImGui.Text($"事件类型：{battleChara.GetEventType().ToString() ?? string.Empty}");
			if (DataCenter.IsInBozja)
			{
				ImGui.Text($"是否博兹雅 CE 危命怪：{battleChara.IsBozjanCEMob()}");
			}
			ImGui.Spacing();
			if (DataCenter.IsInOccultCrescentOp)
			{
				ImGui.Text($"月面监视所 CE 怪物：{battleChara.IsOccultCEMob()}");
				ImGui.Text($"月面监视所危命怪物：{battleChara.IsOccultFateMob()}");
				ImGui.Text($"月面监视所不死目标：{battleChara.IsOCUndeadTarget()}");
				ImGui.Text($"月面监视所浊毒免疫目标：{battleChara.IsOCSlowgaImmuneTarget()}");
				ImGui.Text($"月面监视所死亡宣告免疫目标：{battleChara.IsOCDoomImmuneTarget()}");
				ImGui.Text($"月面监视所眩晕免疫目标：{battleChara.IsOCStunImmuneTarget()}");
				ImGui.Text($"月面监视所冰冻免疫目标：{battleChara.IsOCFreezeImmuneTarget()}");
				ImGui.Text($"月面监视所致盲免疫目标：{battleChara.IsOCBlindImmuneTarget()}");
				ImGui.Text($"月面监视所麻痹免疫目标：{battleChara.IsOCParalysisImmuneTarget()}");
				ImGui.Spacing();
			}
			ImGui.Text($"是否当前焦点目标：{battleChara.IsFocusTarget()}");
			ImGui.Text($"击杀时间：{battleChara.GetTTK()}");
			ImGui.Text($"下次 DoT 跳数：{battleChara.TimeToNextDotTick():F2} 秒");
			ImGui.Text($"Boss 击杀时间：{battleChara.IsBossFromTTK()}");
			ImGui.Text($"Boss 图标：{battleChara.IsBossFromIcon()}");
			ImGui.Text($"等级：{battleChara.GetObjectNPC()?.Rank.ToString() ?? string.Empty}");
			ImGui.Text($"有身位：{battleChara.HasPositional()}");
			ImGui.Text($"NPC 队伍成员：{battleChara.IsNpcPartyMember()}");
			ImGui.Text($"玩家角色陆行鸟：{battleChara.IsPlayerCharacterChocobo()}");
			ImGui.Text($"友好战斗 NPC：{battleChara.IsFriendlyBattleNPC()}");
			ImGui.Text($"濒死中：{battleChara.IsDying()}");
			ImGui.Text($"存活：{battleChara.IsAlive()}");
			ImGui.Text($"是否队伍成员：{battleChara.IsParty()}");
			ImGui.Text($"是否治疗者：{battleChara.IsJobCategory(JobRole.Healer)}");
			ImGui.Text($"是否 DPS：{battleChara.IsJobCategory(JobRole.AllDPS)}");
			ImGui.Text($"是否坦克：{battleChara.IsJobCategory(JobRole.Tank)}");
			ImGui.Text($"是否团队：{battleChara.IsAllianceMember()}");
			ImGui.Text($"可挑衅：{battleChara.CanProvoke()}");
			ImGui.Text($"状态标记：{battleChara.StatusFlags}");
			ImGui.Text($"视野中：{Svc.GameGui.WorldToScreen(battleChara.Position, out _)}");
			ImGui.Text($"敌人身位：{battleChara.FindEnemyPositional()}");
			ImGui.Text($"名牌种类：{battleChara.GetNameplateKind()}");
			ImGui.Text($"战斗 NPC 子类：{battleChara.GetBattleNPCSubKind()}");
			ImGui.Text($"是否最高优先敌对目标：{battleChara.IsTopPriorityHostile()}");
			ImGui.Text($"可选中：{battleChara.Struct()->Character.GameObject.TargetableStatus}");
			if (DataCenter.IsInMaskedCarnivale)
			{
				ImGui.Spacing();
				ImGui.Text($"属性抗性（火）：{MaskedCarnivaleHelper.GetAspectResistance(battleChara, Aspect.Fire)}");
				ImGui.Text($"属性抗性（冰）：{MaskedCarnivaleHelper.GetAspectResistance(battleChara, Aspect.Ice)}");
				ImGui.Text($"属性抗性（风）：{MaskedCarnivaleHelper.GetAspectResistance(battleChara, Aspect.Wind)}");
				ImGui.Text($"属性抗性（土）：{MaskedCarnivaleHelper.GetAspectResistance(battleChara, Aspect.Earth)}");
				ImGui.Text($"属性抗性（雷）：{MaskedCarnivaleHelper.GetAspectResistance(battleChara, Aspect.Lightning)}");
				ImGui.Text($"属性抗性（水）：{MaskedCarnivaleHelper.GetAspectResistance(battleChara, Aspect.Water)}");
				ImGui.Text($"属性抗性（斩击）：{MaskedCarnivaleHelper.GetAspectResistance(battleChara, Aspect.Slashing)}");
				ImGui.Text($"属性抗性（刺击）：{MaskedCarnivaleHelper.GetAspectResistance(battleChara, Aspect.Piercing)}");
				ImGui.Text($"属性抗性（打击）：{MaskedCarnivaleHelper.GetAspectResistance(battleChara, Aspect.Blunt)}");
				ImGui.Spacing();
				ImGui.Text($"可被迟缓：{MaskedCarnivaleHelper.IsVulnerableToSlow(battleChara)}");
				ImGui.Text($"可被石化：{MaskedCarnivaleHelper.IsVulnerableToPetrification(battleChara)}");
				ImGui.Text($"可被麻痹：{MaskedCarnivaleHelper.IsVulnerableToParalysis(battleChara)}");
				ImGui.Text($"可被打断：{MaskedCarnivaleHelper.IsVulnerableToInterruption(battleChara)}");
				ImGui.Text($"可被致盲：{MaskedCarnivaleHelper.IsVulnerableToBlind(battleChara)}");
				ImGui.Text($"可被眩晕：{MaskedCarnivaleHelper.IsVulnerableToStun(battleChara)}");
				ImGui.Text($"可被催眠：{MaskedCarnivaleHelper.IsVulnerableToSleep(battleChara)}");
				ImGui.Text($"可被束缚：{MaskedCarnivaleHelper.IsVulnerableToBind(battleChara)}");
				ImGui.Text($"可被减速：{MaskedCarnivaleHelper.IsVulnerableToHeavy(battleChara)}");
				ImGui.Text($"可被固定伤害/即死：{MaskedCarnivaleHelper.IsVulnerableToFlatOrDeath(battleChara)}");
			}
			ImGui.Spacing();
			ImGui.Text($"状态：");
			using var statusTable = ImRaii.Table("TargetStatusTable", 5,
				ImGuiTableFlags.BordersInner | ImGuiTableFlags.RowBg | ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.ScrollY,
				new Vector2(0, 200 * Scale));
			if (statusTable)
			{
				ImGui.TableSetupScrollFreeze(0, 1);
				ImGui.TableSetupColumn("名称");
				ImGui.TableSetupColumn("ID");
				ImGui.TableSetupColumn("来源");
				ImGui.TableSetupColumn("层数");
				ImGui.TableSetupColumn("时间");
				ImGui.TableHeadersRow();

				foreach (var status in battleChara.StatusList)
				{
					if (Player.Object == null)
					{
						continue;
					}

					var source = status.SourceId == Player.Object.GameObjectId ? "你" : Svc.Objects.SearchById(status.SourceId) == null ? "无" : "其他";
					var stacks = battleChara.StatusStack(true, (StatusID)status.StatusId);
					var stackDisplay = stacks == byte.MaxValue ? "无" : stacks.ToString();
					var timeDisplay = status.RemainingTime <= 0f ? "永久" : $"{status.RemainingTime:F1}s";

					ImGui.TableNextRow();
					_ = ImGui.TableNextColumn();
					ImGui.TextUnformatted(status.GameData.Value.Name.ToString());
					_ = ImGui.TableNextColumn();
					ImGui.TextUnformatted(status.StatusId.ToString());
					_ = ImGui.TableNextColumn();
					ImGui.TextUnformatted(source);
					_ = ImGui.TableNextColumn();
					ImGui.TextUnformatted(stackDisplay);
					_ = ImGui.TableNextColumn();
					ImGui.TextUnformatted(timeDisplay);
				}
			}
		}
	}

	private static void DrawNextAction()
	{
		ImGui.Text(DataCenter.CurrentRotation?.GetAttributes()?.Name);
		ImGui.Text(DataCenter.SpecialType.ToString());

		ImGui.Text(ActionUpdater.NextAction?.Name ?? "无");
		ImGui.Text($"GCD 总计：{DataCenter.DefaultGCDTotal}");
		ImGui.Text($"GCD 剩余：{DataCenter.DefaultGCDRemain}");
		ImGui.Text($"GCD 已过：{DataCenter.DefaultGCDElapsed}");
		ImGui.Text($"计算出的提前行动：{DataCenter.CalculatedActionAhead}");
		ImGui.Text($"动画锁定延迟：{DataCenter.AnimationLock}");
	}

	private static void DrawLastAction()
	{
		DrawAction(DataCenter.LastAction, nameof(DataCenter.LastAction));
		DrawAction(DataCenter.LastAbility, nameof(DataCenter.LastAbility));
		DrawAction(DataCenter.LastGCD, nameof(DataCenter.LastGCD));
		DrawAction(DataCenter.LastComboAction, nameof(DataCenter.LastComboAction));
		ImGui.Text($"上一技能为能力技：{IActionHelper.IsLastActionAbility()}");
		ImGui.Text($"上一技能为 GCD：{IActionHelper.IsLastActionGCD()}");
	}

	private static string _ipcTestText = "已发送数据";

	private static void DrawIPC()
	{
		ImGui.SetNextItemWidth(200 * Scale);
		ImGui.InputText("##IPCTextBox", ref _ipcTestText, 128);
		ImGui.SameLine();
		if (ImGui.Button("测试功能"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.Test(_ipcTestText);
		}

		if (ImGui.Button("测试 ChangeOperatingMode 为手动 IPC"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.ChangeOperatingMode(StateCommandType.Manual);
		}

		if (ImGui.Button("测试 ChangeOperatingMode 为关闭 IPC"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.ChangeOperatingMode(StateCommandType.Off);
		}

		if (ImGui.Button("测试 TriggerSpecialState 范围防御 IPC"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.TriggerSpecialState(SpecialCommandType.DefenseArea);
		}

		if (ImGui.Button("测试 TriggerSpecialState 防击退 IPC"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.TriggerSpecialState(SpecialCommandType.AntiKnockback);
		}

		if (ImGui.Button("测试 Setting IPC（将接敌设置改为所有目标）"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.OtherCommand(OtherCommandType.Settings, "HostileType AllTargetsCanAttack");
		}

		if (ImGui.Button("测试 OtherCommand DoAction IPC（赤魔法师的魔法屏障）"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.OtherCommand(OtherCommandType.DoActions, "Magick Barrier-5");
		}

		if (ImGui.Button("测试 ToggleAction IPC（赤魔法师的魔法屏障）"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.OtherCommand(OtherCommandType.ToggleActions, "Magick Barrier");
		}

		if (ImGui.Button("测试 ActionCommand IPC（赤魔法师的魔法屏障）"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.ActionCommand("Magick Barrier", 7);
		}
		if (ImGui.Button("测试 AutodutyChangeOperatingMode IPC（AutoDuty, HighHPPercent）"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.AutodutyChangeOperatingMode(StateCommandType.AutoDuty, TargetingType.HighHPPercent);
		}
		if (ImGui.Button("测试 ChangeOperatingModeWithOverrides IPC（自动，AllTargetsCanAttack，自由目标开，战斗后自动关闭关，NPC 治疗/复活开）"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.ChangeOperatingModeWithOverrides(StateCommandType.Auto, TargetHostileType.AllTargetsCanAttack, SettingOverride.ForceOn, SettingOverride.ForceOff, SettingOverride.ForceOn);
		}
		if (ImGui.Button("测试 AutodutyChangeOperatingModeWithOverrides IPC（AutoDuty，HighHPPercent，AllTargetsCanAttack，其余不变）"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.AutodutyChangeOperatingModeWithOverrides(StateCommandType.AutoDuty, TargetingType.HighHPPercent, TargetHostileType.AllTargetsCanAttack, SettingOverride.UseSetting, SettingOverride.UseSetting, SettingOverride.UseSetting);
		}
		ImGui.Text($"IPC overrides: {DataCenter.IpcOverrides?.ToString() ?? "无"} (Active: {DataCenter.ActiveIpcOverrides is not null})");
		ImGui.Text($"生效：敌对类型 {DataCenter.CurrentTargetToHostileType}，自由目标 {DataCenter.TargetFreelyEnabled}，战斗后自动关闭 {DataCenter.AutoOffAfterCombatEnabled}，友方 NPC 治疗复活 {DataCenter.FriendlyPartyNpcHealRaiseEnabled}");
		if (ImGui.Button("测试 Henchman IPC 支持"))
		{
			var ipcProvider = RotationSolverPlugin.IPCProvider;
			ipcProvider.ChangeOperatingMode(StateCommandType.Henched);
		}
	}

	private static void DrawBMRData()
	{
		ImGui.Text($"冷却规划器 IPC 已启用：{BMRPlan_IPCSubscriber.IsEnabled}");
		ImGui.Text($"BMR 规划技能数：{DataCenter.BMRPlannedActions.Count}");
		ImGui.Text($"BMR 强制取消咏唱：{DataCenter.BMRForceCancelCast}");
		ImGui.Text($"BMR 强制取消咏唱（AI）：{DataCenter.BMRForceCancelCastAI}");
		ImGui.Text($"BMR 移动中：{DataCenter.BMRIsMoving}");
	}

	private static void DrawAction(ActionID id, string type)
	{
		ImGui.Text($"{type}: {id}");
	}
}
