using ECommons.Logging;
using FFXIVClientStructs.FFXIV.Client.Game;

namespace RotationSolver.Rotations.Melee.Samurai;

public sealed partial class SAM_Reborn
{
	private const long KaeshiGraceMs = 800;
	private const long RetryPeriodMs = 1000;
	private const long FallbackWindowMs = 300;
	private ActionID _pendingKaeshi;
	private long _readySince;
	private long _lastCheck;
	private long _nextWarning;
	private int _failedUses;
	private int _acceptedUses;

	private bool TryKaeshi(out IAction? act, out bool reserve)
	{
		act = null;
		var id = Service.GetAdjustedActionId(ActionID.TsubamegaeshiPvE);
		IBaseAction? kaeshi = id switch
		{
			ActionID.KaeshiSetsugekkaPvE => KaeshiSetsugekkaPvE,
			ActionID.TendoKaeshiSetsugekkaPvE => TendoKaeshiSetsugekkaPvE,
			ActionID.KaeshiGokenPvE => KaeshiGokenPvE,
			ActionID.TendoKaeshiGokenPvE => TendoKaeshiGokenPvE,
			_ => null,
		};
		reserve = kaeshi != null;
		if (kaeshi == null)
		{
			_pendingKaeshi = 0;
			return false;
		}

		// The transformed button is authoritative. Do not wait for a second
		// status snapshot, but keep normal action, target and cooldown checks.
		var aoe = id is ActionID.KaeshiGokenPvE or ActionID.TendoKaeshiGokenPvE;
		var usable = kaeshi.CanUse(out act, skipStatusNeed: true, skipComboCheck: id == ActionID.KaeshiGokenPvE, skipAoeCheck: aoe);
		if (IBaseAction.ActionPreview || !DataCenter.State || DataCenter.IsTargetOnly)
		{
			return usable;
		}

		var now = Environment.TickCount64;
		if (id != _pendingKaeshi || now - _lastCheck > KaeshiGraceMs || DataCenter.DefaultGCDRemain > 0)
		{
			_pendingKaeshi = id;
			_readySince = now;
			_failedUses = _acceptedUses = 0;
		}
		_lastCheck = now;
		if (now - _readySince < KaeshiGraceMs)
		{
			return usable;
		}

		// CanUse refreshes the target every frame. If the game repeatedly
		// rejected Use, give the regular rotation a short turn before retrying.
		// Use(true) can mean "queued". Only a changed button or a new GCD
		// proves progress; don't reset the timer on queue acceptance.
		var stalled = _failedUses + _acceptedUses >= 2;
		if (now >= _nextWarning)
		{
			_nextWarning = now + 5000;
			var reason = !kaeshi.Config.IsEnabled ? "Disabled"
				: !usable ? (kaeshi as BaseAction)?.LastRejection ?? "CanUse"
				: _acceptedUses > 0 ? "Use(true) without progress"
				: _failedUses > 0 ? "Use(false)" : "Awaiting execution";
			LogKaeshiDelay(id, reason, now - _readySince);
		}

		var yieldAfterFailure = stalled && (now - _readySince - KaeshiGraceMs) % RetryPeriodMs < FallbackWindowMs;
		reserve = usable && !yieldAfterFailure;
		return reserve;
	}

	private unsafe void LogKaeshiDelay(ActionID id, string reason, long elapsed)
	{
		var manager = ActionManager.Instance();
		var status = manager == null ? uint.MaxValue : manager->GetActionStatus(ActionType.Action, (uint)id);
		var queued = manager != null && manager->ActionQueued ? manager->QueuedActionId : 0;
		PluginLog.Warning($"[SAM/Kaeshi] {id} pending={elapsed}ms reason={reason} status={status} queued={queued} failedUses={_failedUses} acceptedUses={_acceptedUses}");
	}

	internal void RecordKaeshiUse(IAction action, bool used)
	{
		if (_pendingKaeshi == 0 || action.ID != (uint)_pendingKaeshi)
		{
			return;
		}

		if (!used)
		{
			_failedUses++;
		}
		else if (++_acceptedUses == 1 && (_failedUses > 0 || _lastCheck - _readySince >= KaeshiGraceMs))
		{
			PluginLog.Information($"[SAM/Kaeshi] {_pendingKaeshi} Use(true) after {_failedUses} rejected attempts");
		}
	}
}
