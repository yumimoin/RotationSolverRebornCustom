using Dalamud.Interface.Colors;
using Dalamud.Interface.Utility.Raii;
using ECommons.DalamudServices;
using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game;
using RebornMaterial;
using RotationSolver.Updaters;

namespace RotationSolver.UI;

public partial class MainWindow
{
	private static IEnumerable<IGrouping<string, IAction>>? _cachedGroupedActionsSource;
	private static readonly Dictionary<string, IAction[]> _sortedActionGroupCache = [];

	private static IAction[] GetSortedActionGroup(string key, IGrouping<string, IAction> group, IEnumerable<IGrouping<string, IAction>> sourceRef)
	{
		if (!ReferenceEquals(_cachedGroupedActionsSource, sourceRef))
		{
			_cachedGroupedActionsSource = sourceRef;
			_sortedActionGroupCache.Clear();
		}

		if (_sortedActionGroupCache.TryGetValue(key, out var cached))
		{
			return cached;
		}

		List<IAction> source = [.. group];
		var byAdjusted = new Dictionary<uint, List<IAction>>();
		for (var i = 0; i < source.Count; i++)
		{
			var a = source[i];
			if (!byAdjusted.TryGetValue(a.AdjustedID, out var list))
			{
				list = [];
				byAdjusted[a.AdjustedID] = list;
			}
			list.Add(a);
		}

		var groups = new List<(uint AdjustedID, byte MinLevel, List<IAction> Items)>(byAdjusted.Count);
		foreach (var kv in byAdjusted)
		{
			var items = kv.Value;
			items.Sort((x, y) =>
			{
				var cmp = x.Level.CompareTo(y.Level);
				return cmp != 0 ? cmp : x.ID.CompareTo(y.ID);
			});
			var minLvl = items.Count > 0 ? items[0].Level : (byte)0;
			groups.Add((kv.Key, minLvl, items));
		}

		groups.Sort((g1, g2) =>
		{
			var cmp = g1.MinLevel.CompareTo(g2.MinLevel);
			return cmp != 0 ? cmp : g1.AdjustedID.CompareTo(g2.AdjustedID);
		});

		var sorted = new IAction[source.Count];
		var pos = 0;
		foreach ((_, _, var items) in groups)
		{
			items.CopyTo(sorted, pos);
			pos += items.Count;
		}

		_sortedActionGroupCache[key] = sorted;
		return sorted;
	}

	private unsafe void DrawActions()
	{
		DrawPageIntro(UiString.ConfigWindow_Actions_Description.GetDescription());

		using var table = ImRaii.Table("Rotation Solver Actions", 2, ImGuiTableFlags.Resizable);

		if (table)
		{
			ImGui.TableSetupColumn("技能列", ImGuiTableColumnFlags.WidthFixed, ImGui.GetWindowWidth() / 2);
			ImGui.TableNextColumn();

			if (_actionsList != null)
			{
				_actionsList.ClearCollapsingHeader();

				var allGroupedActions = RotationUpdater.AllGroupedActions;
				if (DataCenter.CurrentRotation != null && allGroupedActions != null)
				{
					var size = 30 * Scale;
					var count = Math.Max(1, (int)MathF.Floor(ImGui.GetColumnWidth() / ((size * 1.1f) + ImGui.GetStyle().ItemSpacing.X)));
					foreach (var pair in allGroupedActions)
					{
						_actionsList.AddCollapsingHeader(() => pair.Key, () =>
						{
							var index = 0;
							var sorted = GetSortedActionGroup(pair.Key, pair, allGroupedActions);
							var hasReadyCheckTex = IconSet.GetTexture("ui/uld/readycheck_hr1.tex", out var readyCheckTexture)
								&& readyCheckTexture is { Handle.IsNull: false };

							foreach (var item in sorted)
							{
								if (!IconSet.GetTexture(item.IconID, out var icon) || icon is not { Handle.IsNull: false })
								{
									continue;
								}

								if (index++ % count != 0)
								{
									ImGui.SameLine();
								}

								ImGui.BeginGroup();
								var cursor = ImGui.GetCursorPos();
								if (ImGuiHelper.NoPaddingNoColorImageButton(icon, Vector2.One * size, item.Name + item.ID))
								{
									_activeAction = item;
								}
								ImGuiHelper.DrawActionOverlay(cursor, size, _activeAction == item ? 1 : 0);

								if (hasReadyCheckTex && readyCheckTexture != null)
								{
									Vector2 offset = new(1 / 12f, 1 / 6f);
									ImGui.SetCursorPos(cursor + (new Vector2(0.6f, 0.7f) * size));
									ImGui.Image(readyCheckTexture.Handle, Vector2.One * size * 0.5f,
										new Vector2(item.IsEnabled ? 0 : 0.5f, 0) + offset,
										new Vector2(item.IsEnabled ? 0.5f : 1, 1) - offset);
								}
								ImGui.EndGroup();

								var key = $"Action Macro Usage {item.Name} {item.ID}";
								var cmd = ToCommandStr(OtherCommandType.DoActions, $"{item}-{5}");
								ImGuiHelper.DrawHotKeysPopup(key, cmd);
								ImGuiHelper.ExecuteHotKeysPopup(key, item.Name, false);
							}
						});
					}
				}

				_actionsList.Draw();
			}

			ImGui.TableNextColumn();

			DrawConfigsOfAction();
			DrawActionDebug();
		}

		void DrawConfigsOfAction()
		{
			if (_activeAction == null)
			{
				return;
			}

			var isEnabled = _activeAction.IsEnabled;
			if (M3Widgets.RowSwitch($"{_activeAction.Name}##{_activeAction.Name} Enabled", ref isEnabled, out var enableHovered))
			{
				_activeAction.IsEnabled = isEnabled;
			}

			const string key = "Action Enable Popup";
			var cmd = ToCommandStr(OtherCommandType.ToggleActions, _activeAction.ToString()!);
			ImGuiHelper.DrawHotKeysPopup(key, cmd);
			ImGuiHelper.ReactPopupAt(enableHovered, key, false);

			if (_activeAction is IBaseAction a)
			{
				var isIntercepted = a.IsIntercepted;
				if (M3Widgets.RowSwitch($"{UiString.ConfigWindow_Actions_IsIntercepted.GetDescription()}##{a.Name}", ref isIntercepted))
				{
					a.IsIntercepted = isIntercepted;
				}

				var minHPFeatureSet = a.MinHPFeature;
				if (M3Widgets.RowSwitch($"{UiString.ConfigWindow_Actions_MinHPFeature.GetDescription()}##{a.Name}", ref minHPFeatureSet))
				{
					a.MinHPFeature = minHPFeatureSet;
				}

				if (a.Setting.SpecialType == SpecialActionType.FixedDistanceMoveForward
				|| a.Setting.SpecialType == SpecialActionType.FixedDistanceMoveBackward
				|| a.Setting.SpecialType == SpecialActionType.HostileMovingForward
				|| a.Setting.SpecialType == SpecialActionType.FriendlyMovingForward
				|| a.Setting.SpecialType == SpecialActionType.HostileFriendlyMovingForward
				|| a.Setting.SpecialType == SpecialActionType.HostileMovingAttack
				|| a.Setting.SpecialType == SpecialActionType.ObjectBasedMovement)
				{
					var skipPosSafety = a.SkipPositionSafetyCheck;
					if (M3Widgets.RowSwitch($"{UiString.ConfigWindow_Actions_SkipPositionSafetyCheck.GetDescription()}##{a.Name}", ref skipPosSafety))
					{
						a.SkipPositionSafetyCheck = skipPosSafety;
					}
				}

				var isRestrictedDOT = a.IsRestrictedDOT;
				if (M3Widgets.RowSwitch($"{UiString.ConfigWindow_Actions_IsRestrictedDOT.GetDescription()}##{a.Name}", ref isRestrictedDOT))
				{
					a.IsRestrictedDOT = isRestrictedDOT;
				}

				if (a.MinHPFeature == true)
				{
					var minHPPercentUi = Math.Clamp(a.MinHPPercent * 100f, 0f, 100f);
					if (M3Widgets.RowDragFloat($"{UiString.ConfigWindow_Actions_MinHPPercent.GetDescription()}##{a.Name}",
						ref minHPPercentUi, 0f, 100f, $"{minHPPercentUi:F1}{ConfigUnitType.Percent.ToSymbol()}"))
					{
						a.MinHPPercent = Math.Clamp(minHPPercentUi / 100f, 0f, 1f);
					}
				}

				DrawConfigsOfBaseAction(a);
			}
			else if (_activeAction is IBaseItem selectedItem)
			{
				var disabledMessage = selectedItem switch
				{
					HpPotionItem when !Service.Config.UseHpPotions => "HP 药水已在 自动 > 道具使用与控制 中禁用。",
					MpPotionItem when !Service.Config.UseMpPotions => "MP 药水已在 自动 > 道具使用与控制 中禁用。",
					PhoenixDownItem when !Service.Config.UsePhoenixDown => "不死鸟之尾已在 自动 > 道具使用与控制 中禁用。",
					MedicineItem when DataCenter.CurrentTinctureUseType == TinctureUseType.Nowhere => "药水使用已在 自动 > 道具使用与控制 中禁用。",
					_ => null,
				};

				if (disabledMessage != null)
				{
					_ = M3Widgets.Banner($"##item_disabled_{selectedItem.ID}", disabledMessage, M3Severity.Warning, FontAwesomeIcon.Flask);
				}

				if (M3SettingRow.NavigationRow($"##open_item_usage_{selectedItem.ID}",
					$"打开 {GetFilterMenuPath(Configs.AutoItemUsage)}", null, FontAwesomeIcon.Flask, FontAwesomeIcon.ChevronRight,
					M3.Scheme.Tertiary))
				{
					NavigateToFilter(Configs.AutoItemUsage);
				}
			}

			ImGui.Separator();

			static void DrawConfigsOfBaseAction(IBaseAction a)
			{
				var config = a.Config;

				ImGui.Separator();

				var ttk = config.TimeToKill;
				if (M3Widgets.RowDragFloat($"{UiString.ConfigWindow_Actions_TTK.GetDescription()}##{a}",
					ref ttk, 0, 120, $"%.1f{ConfigUnitType.Seconds.ToSymbol()}"))
				{
					config.TimeToKill = ttk;
				}
				ImguiTooltips.HoveredTooltip(ConfigUnitType.Seconds.GetDescription());

				if (a.Setting.StatusProvide != null || a.Setting.TargetStatusProvide != null)
				{
					var shouldStatus = config.ShouldCheckStatus;
					if (M3Widgets.RowSwitch($"{UiString.ConfigWindow_Actions_CheckStatus.GetDescription()}##{a}", ref shouldStatus))
					{
						config.ShouldCheckStatus = shouldStatus;
					}

					if (shouldStatus && !(Service.Config.UseDotTickTiming && a.Setting.Dot != null))
					{
						int StatusRefreshGcdCount = config.StatusRefreshGcdCount;
						if (M3Widgets.RowDragInt($"{UiString.ConfigWindow_Actions_GcdCount.GetDescription()}##{a}",
							ref StatusRefreshGcdCount, 1, 10))
						{
							config.StatusRefreshGcdCount = (byte)Math.Clamp(StatusRefreshGcdCount, 1, byte.MaxValue);
						}
					}
				}

				if (!a.TargetInfo.IsSingleTarget)
				{
					int aoeCount = config.AoeCount;
					if (M3Widgets.RowDragInt($"{UiString.ConfigWindow_Actions_AoeCount.GetDescription()}##{a}",
						ref aoeCount, 1, 10))
					{
						config.AoeCount = (byte)Math.Clamp(aoeCount, 1, byte.MaxValue);
					}
				}

				var ratio = config.AutoHealRatio;
				if (M3Widgets.RowDragFloat($"{UiString.ConfigWindow_Actions_HealRatio.GetDescription()}##{a}",
					ref ratio, 0, 1, $"{ratio * 100:F1}{ConfigUnitType.Percent.ToSymbol()}"))
				{
					config.AutoHealRatio = ratio;
				}
				ImguiTooltips.HoveredTooltip(ConfigUnitType.Percent.GetDescription());

			}
		}

		static void DrawActionDebug()
		{
			if (!Player.Available || !Service.Config.InDebug)
			{
				return;
			}

			if (_activeAction is IBaseAction action)
			{
				try
				{
					var target = action.Target.Target;
					ImGui.Text("可以使用：" + action.CanUse(out _));
					ImGui.Spacing();
					ImGui.Spacing();
					ImGui.Text("ID: " + action.Info.ID);
					ImGui.Text("咏唱类型：" + action.Info.CastType);
					ImGui.Text("GCD 单体治疗：" + action.Setting.GCDSingleHeal);
					ImGui.Text("最低 HP 百分比：" + action.MinHPPercent);
					ImGui.Text("调整后 ID：" + Service.GetAdjustedActionId(action.Info.ID));
					ImGui.Text($"任务已解锁：{action.Info.IsQuestUnlocked()}（{action.Action.UnlockLink.RowId}）");
					ImGui.Text("等级足够：" + action.EnoughLevel);
					if (!action.TargetInfo.IsSingleTarget)
					{
						ImGui.Text("AOE 数量：" + action.Config.AoeCount);
					}
					ImGui.Text("应检查状态：" + action.Config.ShouldCheckStatus);
					ImGui.Text("应检查目标状态：" + action.Config.ShouldCheckTargetStatus);
					ImGui.Text("状态来自自身：" + action.Setting.StatusFromSelf);
					ImGui.Text("是否为真实 GCD：" + action.Info.IsRealGCD);
					ImGui.Text("是否为 PvP 技能：" + action.Info.IsPvP);

					if (ActionManager.Instance() != null && action.AdjustedID != 0)
					{
						ImGui.Text("资源：" + (ActionStatus)ActionManager.Instance()->CheckActionResources(ActionType.Action, action.AdjustedID));
						ImGui.Text("状态：" + (ActionStatus)ActionManager.Instance()->GetActionStatus(ActionType.Action, action.AdjustedID));
					}
					ImGui.Text("咏唱时间：" + action.Info.CastTime);
					ImGui.Text("MP: " + action.Info.MPNeed);
					ImGui.Text("MP 足够：" + action.Info.HasEnoughMP());
					ImGui.Text("攻击类型：" + action.Info.AttackType);
					ImGui.Text("等级：" + action.Info.Level);
					ImGui.Text("射程：" + action.Info.Range);
					ImGui.Text("效果范围：" + action.Info.EffectRange);
					ImGui.Text("属性：" + string.Join(", ", action.Info.Aspects));
					ImGui.Text("有一层充能：" + action.Cooldown.HasOneCharge);
					ImGui.Text("单层冷却：" + action.Cooldown.RecastTimeOneChargeRaw);
					ImGui.Text("冷却已过：" + action.Cooldown.RecastTimeElapsed);
					ImGui.Text("单层冷却已过：" + action.Cooldown.RecastTimeElapsedOneCharge);
					ImGui.Text("单层冷却剩余：" + action.Cooldown.RecastTimeRemainOneCharge);
					ImGui.Text($"充能：{action.Cooldown.CurrentCharges} / {action.Cooldown.MaxCharges}");

					ImGui.Text("忽略咏唱检查：" + action.CanUse(out _, skipCastingCheck: true));
					action.CanUse(out _, skipCastingCheck: true, skipStatusProvideCheck: true, skipTargetStatusNeedCheck: true, skipAoeCheck: true);
					if (target == null)
					{
						ImGui.TextColored(ImGuiColors.DalamudRed, "未设置目标。");
					}
					else if (target != null)
					{
						ImGui.Text("目标名称：" + action.Target.Target?.Name ?? string.Empty);
						ImGui.Text("受影响目标数量：" + (action.Target.AffectedTargets?.Length ?? 0));

						if (IsMovingSpecialType(action.Setting.SpecialType))
						{
							var safetyResult = GetMovementSafetyStatus(action);
							var color = safetyResult.Status switch
							{
								MovementSafetyStatus.Safe => ImGuiColors.HealerGreen,
								MovementSafetyStatus.NotSafe => ImGuiColors.DalamudRed,
								MovementSafetyStatus.NotApplicable => ImGuiColors.DalamudGrey,
								_ => ImGuiColors.DalamudWhite
							};
							var statusText = safetyResult.Status switch
							{
								MovementSafetyStatus.Safe => "通过",
								MovementSafetyStatus.NotSafe => "未通过",
								MovementSafetyStatus.NotApplicable => "无",
								_ => "未知"
							};
							ImGui.TextColored(color, $"BMR 安全检查：{statusText}");
							if (!string.IsNullOrEmpty(safetyResult.Reason))
							{
								ImGui.Text($"原因：{safetyResult.Reason}");
							}
						}
					}
				}
				catch (Exception ex)
				{
					ImGui.TextColored(ImGuiColors.DalamudRed, "错误：" + ex.Message);
				}
			}
			else if (_activeAction is IBaseItem item)
			{
				try
				{
					if (ActionManager.Instance() != null)
					{
						ImGui.Text("状态：" + ((ActionStatus)ActionManager.Instance()->GetActionStatus(ActionType.Item, item.ID)).ToString());
						ImGui.Text("状态 HQ：" + ((ActionStatus)ActionManager.Instance()->GetActionStatus(ActionType.Item, item.ID + 1000000)).ToString());
						var remain = ActionManager.Instance()->GetRecastTime(ActionType.Item, item.ID) - ActionManager.Instance()->GetRecastTimeElapsed(ActionType.Item, item.ID);
						ImGui.Text("剩余：" + remain.ToString());
						ImGui.Text("ID: " + item.ID.ToString());
						ImGui.Text("A4: " + item.A4.ToString());
						ImGui.Text("调整后 ID：" + item.AdjustedID.ToString());
					}

					ImGui.Text("可以使用：" + item.CanUse(out _, true).ToString());

					if (item is HpPotionItem healPotionItem)
					{
						ImGui.Text("是否再生药水：" + healPotionItem.IsRegenPotion.ToString());
						ImGui.Text("最大 HP：" + healPotionItem.MaxHp.ToString());
					}
				}
				catch (Exception ex)
				{
					ImGui.TextColored(ImGuiColors.DalamudRed, "错误：" + ex.Message);
				}
			}
		}
	}

	private static IAction? _activeAction;

	private static readonly CollapsingHeaderGroup _actionsList = new([]);

	static bool IsMovingSpecialType(SpecialActionType specialType)
	{
		return specialType == SpecialActionType.FixedDistanceMoveForward
			|| specialType == SpecialActionType.FixedDistanceMoveBackward
			|| specialType == SpecialActionType.HostileMovingForward
			|| specialType == SpecialActionType.FriendlyMovingForward
			|| specialType == SpecialActionType.HostileFriendlyMovingForward
			|| specialType == SpecialActionType.HostileMovingAttack
			|| specialType == SpecialActionType.ObjectBasedMovement;
	}

	enum MovementSafetyStatus
	{
		Safe,
		NotSafe,
		NotApplicable
	}

	struct MovementSafetyResult
	{
		public MovementSafetyStatus Status;
		public string Reason;
	}

	static MovementSafetyResult GetMovementSafetyStatus(IBaseAction action)
	{
		if (Player.Object == null)
		{
			return new MovementSafetyResult { Status = MovementSafetyStatus.NotApplicable, Reason = "玩家不可用" };
		}

		var playerPos = Player.Object.Position;
		var specialType = action.Setting.SpecialType;

		try
		{
			switch (specialType)
			{
				case SpecialActionType.FixedDistanceMoveForward:
				case SpecialActionType.FixedDistanceMoveBackward:
					{
						var isSafe = DataCenter.IsFixedDashSafe(action.Setting.FixedMoveDistance, specialType == SpecialActionType.FixedDistanceMoveBackward);
						return new MovementSafetyResult
						{
							Status = isSafe ? MovementSafetyStatus.Safe : MovementSafetyStatus.NotSafe,
							Reason = isSafe ? string.Empty : "终点不安全（IsFixedDashSafe）"
						};
					}

				case SpecialActionType.HostileMovingForward:
				case SpecialActionType.FriendlyMovingForward:
				case SpecialActionType.HostileFriendlyMovingForward:
				case SpecialActionType.HostileMovingAttack:
					{
						var target = action.Target.Target;
						if (target == null)
						{
							return new MovementSafetyResult { Status = MovementSafetyStatus.NotApplicable, Reason = "无目标" };
						}

						var directionToTarget = target.Position - playerPos;
						var distanceToTarget = directionToTarget.Length();

						if (distanceToTarget < 0.001f)
						{
							return new MovementSafetyResult { Status = MovementSafetyStatus.Safe, Reason = "已到达目标" };
						}

						var normalizedDirection = directionToTarget / distanceToTarget;
						var distanceToHitbox = Math.Max(0, distanceToTarget - target.HitboxRadius);
						var destination = playerPos + (normalizedDirection * distanceToHitbox);

						var isSafe = DataCenter.IsDashSafe(playerPos, destination);
						return new MovementSafetyResult
						{
							Status = isSafe ? MovementSafetyStatus.Safe : MovementSafetyStatus.NotSafe,
							Reason = isSafe ? string.Empty : "前往目标的路径不安全（IsDashSafe）"
						};
					}

				case SpecialActionType.ObjectBasedMovement:
					{
						if (action.Setting.ObjectBasedMovementObjectOID == 0)
						{
							return new MovementSafetyResult { Status = MovementSafetyStatus.NotApplicable, Reason = "未配置对象 OID" };
						}

						Vector3? objectPosition = null;
						var playerId = Player.Object.GameObjectId;
						foreach (var obj in Svc.Objects)
						{
							if (obj != null && obj.BaseId == action.Setting.ObjectBasedMovementObjectOID && obj.OwnerId == playerId)
							{
								objectPosition = obj.Position;
								break;
							}
						}

						if (!objectPosition.HasValue)
						{
							return new MovementSafetyResult { Status = MovementSafetyStatus.NotApplicable, Reason = "未找到对象" };
						}

						var isSafe = DataCenter.IsDashSafe(playerPos, objectPosition.Value);
						return new MovementSafetyResult
						{
							Status = isSafe ? MovementSafetyStatus.Safe : MovementSafetyStatus.NotSafe,
							Reason = isSafe ? string.Empty : "对象位置不安全（IsDashSafe）"
						};
					}

				default:
					return new MovementSafetyResult { Status = MovementSafetyStatus.NotSafe, Reason = "未知移动类型" };
			}
		}
		catch (Exception ex)
		{
			return new MovementSafetyResult { Status = MovementSafetyStatus.NotSafe, Reason = $"错误：{ex.Message}" };
		}
	}
}
