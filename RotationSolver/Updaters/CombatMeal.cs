using ECommons.DalamudServices;
using ECommons.GameHelpers;
using FFXIVClientStructs.FFXIV.Client.Game;
using ItemRow = Lumina.Excel.Sheets.Item;

namespace RotationSolver.Updaters;

internal static class CombatMeal
{
    private const uint HQ = 1_000_000;
    private static long _nextCheck;
    internal static bool UsedThisFrame { get; private set; }
    private static readonly InventoryType[] Bags = [InventoryType.Inventory1, InventoryType.Inventory2, InventoryType.Inventory3, InventoryType.Inventory4];

    private static bool IsMeal(uint id, out ItemRow row) =>
        Svc.Data.GetExcelSheet<ItemRow>().TryGetRow(id % HQ, out row)
        && id < 2 * HQ && row.ItemUICategory.RowId == 46 && row.ItemAction.RowId != 0
        && row.ItemAction.Value.Data[0] == 48 && (id < HQ || row.CanBeHq);

    private static unsafe int Count(uint id)
    {
        var inv = InventoryManager.Instance();
        return inv == null ? 0 : inv->GetInventoryItemCount(id % HQ, id >= HQ);
    }

    private static float Remaining()
    {
        foreach (var status in Player.Object!.StatusList)
            if (status.StatusId == 48) return Math.Abs(status.RemainingTime);
        return 0;
    }

    internal static unsafe void Update()
    {
        UsedThisFrame = false;
        var now = Environment.TickCount64;
        if (now < _nextCheck || !DataCenter.IsActivatedIPC() || DataCenter.IsTargetOnly || Service.Config.TeachingMode
            || DataCenter.IsPvP || !DataCenter.InCombat || Player.Object is not { } player || player.IsDead) return;
        var job = player.ClassJob.RowId;
        if (!Service.Config.CombatMealEnabledJobs.Contains(job)
            || !Service.Config.CombatMeals.TryGetValue(job, out var id)) return;

        _nextCheck = now + 250;
        if (Remaining() >= 300) { _nextCheck = now + 1000; return; }
        if (player.IsCasting || DataCenter.AnimationLock > 0 || DataCenter.DefaultGCDRemain is > 0 and < 1.1f) return;
        if (!IsMeal(id, out _) || Count(id) < 1) { _nextCheck = now + 5000; return; }
        var manager = ActionManager.Instance();
        if (manager == null || manager->GetActionStatus(ActionType.Item, id) != 0) return;
        _nextCheck = now + 3000;
        if (manager->UseAction(ActionType.Item, id, player.GameObjectId, 65535))
        {
            UsedThisFrame = true;
            _nextCheck = now + 30000;
        }
    }

    internal static unsafe void Draw()
    {
        if (Player.Object is not { } player) return;
        var job = player.ClassJob.RowId;
        var cfg = Service.Config;
        var enabled = cfg.CombatMealEnabledJobs.Contains(job);
        ImGui.PushID((int)job);
        if (ImGui.Checkbox($"战斗中自动补食 · {player.ClassJob.Value.Name}", ref enabled))
        {
            if (enabled) cfg.CombatMealEnabledJobs.Add(job);
            else cfg.CombatMealEnabledJobs.Remove(job);
            cfg.Save();
        }
        cfg.CombatMeals.TryGetValue(job, out var selected);
        var label = IsMeal(selected, out var meal) ? $"{meal.Name} {(selected >= HQ ? "HQ" : "NQ")} × {Count(selected)}" : "从背包选择食物";
        if (ImGui.BeginCombo("指定食物", label))
        {
            if (ImGui.Selectable("不使用", selected == 0))
            {
                cfg.CombatMeals.Remove(job);
                cfg.Save();
            }
            var inv = InventoryManager.Instance();
            var seen = new HashSet<uint>();
            foreach (var bag in Bags)
            {
                if (inv == null) break;
                var container = inv->GetInventoryContainer(bag);
                if (container == null || !container->IsLoaded) continue;
                for (var i = 0; i < container->Size; ++i)
                {
                    var slot = container->GetInventorySlot(i);
                    if (slot == null || slot->ItemId == 0) continue;
                    var hq = (slot->Flags & InventoryItem.ItemFlags.HighQuality) != 0;
                    var id = slot->ItemId + (hq ? HQ : 0);
                    if (!seen.Add(id) || !IsMeal(id, out var row)) continue;
                    if (ImGui.Selectable($"{row.Name} {(hq ? "HQ" : "NQ")} × {Count(id)}##{id}", selected == id))
                    {
                        cfg.CombatMeals[job] = id;
                        cfg.Save();
                    }
                }
            }
            ImGui.EndCombo();
        }
        var time = (int)Remaining();
        ImGui.TextUnformatted($"饱食剩余 {time / 60:D2}:{time % 60:D2}  ·  少于 5 分钟补食，缺货跳过");
        ImGui.Separator();
        ImGui.PopID();
    }
}
