using ECommons.DalamudServices;
using ECommons.EzIpcManager;
using ECommons.Reflection;
#pragma warning disable CS0169 // Field is never used
#pragma warning disable CS0649 // Field is never assigned to, and will always have its default value
#nullable disable

namespace RotationSolver.Integrations.IPC
{
	using System.ComponentModel;

	public static class Wrath_IPCSubscriber
	{
		public enum CancellationReason
		{
			[Description("Wrath 用户手动选择撤销你的租赁。")]
			WrathUserManuallyCancelled,
			[Description("检测到你的插件已被禁用，虽然你大概不会看到这条信息。")]
			LeaseePluginDisabled,
			[Description("Wrath 插件正在被禁用。")]
			WrathPluginDisabled,
			[Description("你的租赁已被 IPC 调用释放，理论上这是由你完成的。")]
			LeaseeReleased,
			[Description("IPC 服务已被远程禁用。请查看 /res/ipc_status.txt 的提交历史。https://github.com/PunishXIV/WrathCombo/commits/main/res/ipc_status.txt")]
			AllServicesSuspended,
		}

		public enum AutoRotationConfigOption
		{
			InCombatOnly = 0, // bool
			DPSRotationMode = 1, // enum
			HealerRotationMode = 2, // enum
			FATEPriority = 3, // bool
			QuestPriority = 4, // bool
			SingleTargetHPP = 5, // int
			AoETargetHPP = 6, // int
			SingleTargetRegenHPP = 7, // int
			ManageKardia = 8, // bool
			AutoRez = 9, // bool
			AutoRezDPSJobs = 10, // bool
			AutoCleanse = 11, // bool
			IncludeNPCs = 12, // bool
			OnlyAttackInCombat = 13, //bool
		}

		public enum DPSRotationMode
		{
			Manual = 0,
			Highest_Max = 1,
			Lowest_Max = 2,
			Highest_Current = 3,
			Lowest_Current = 4,
			Tank_Target = 5,
			Nearest = 6,
			Furthest = 7,
		}

		public enum HealerRotationMode
		{
			Manual = 0,
			Highest_Current = 1,
			Lowest_Current = 2
		}

		public enum SetResult
		{
			[Description("不应出现的默认值。")]
			IGNORED = -1,
			[Description("配置设置成功。")]
			Okay = 0,
			[Description("配置将异步生效。")]
			OkayWorking = 1,
			[Description("IPC 服务当前已禁用。")]
			IPCDisabled = 10,
			[Description("无效的租赁。")]
			InvalidLease = 11,
			[Description("租赁已被拉黑。")]
			BlacklistedLease = 12,
			[Description("你要设置的配置已经生效。")]
			Duplicate = 13,
			[Description("玩家对象不可用。")]
			PlayerNotAvailable = 14,
			[Description("你要设置的配置不可用。")]
			InvalidConfiguration = 15,
			[Description("你要设置的值无效。")]
			InvalidValue = 16,
		}

		private static Guid? _curLease;

		internal static bool IsEnabled => IPCSubscriber_Common.IsReady("WrathCombo");

		private static readonly EzIPCDisposalToken[] _disposalTokens = EzIPC.Init(typeof(Wrath_IPCSubscriber), "WrathCombo", SafeWrapper.IPCException);

		[EzIPC] private static readonly Func<string, string, string, Guid?> RegisterForLeaseWithCallback;
		[EzIPC] internal static readonly Func<bool> GetAutoRotationState;
		[EzIPC] private static readonly Func<Guid, bool, SetResult> SetAutoRotationState;
		[EzIPC] private static readonly Action<Guid> ReleaseControl;

		public static bool DoThing(Func<SetResult> action)
		{
			var result = action();
			var check = result.CheckResult();

			if (!check && result == SetResult.InvalidLease && _curLease.HasValue)
			{
				check = action().CheckResult();
			}

			return check;
		}

		private static bool CheckResult(this SetResult result)
		{
			switch (result)
			{
				case SetResult.Okay:
				case SetResult.OkayWorking:
					return true;
				case SetResult.InvalidLease:
					_curLease = null;
					Register();
					return false;
				case SetResult.BlacklistedLease:
					_curLease = null;
					return false;
				case SetResult.IPCDisabled:
				case SetResult.Duplicate:
				case SetResult.PlayerNotAvailable:
				case SetResult.InvalidConfiguration:
				case SetResult.InvalidValue:
				case SetResult.IGNORED:
				default:
					return false;
			}
		}

		private const long DisableIntervalMs = 1000;
		private static long _lastDisableTick = long.MinValue;

		internal static void DisableAutoRotation()
		{
			var now = Environment.TickCount64;
			if (_lastDisableTick != long.MinValue && now - _lastDisableTick < DisableIntervalMs)
			{
				return;
			}

			_lastDisableTick = now;
			if (!IsEnabled)
			{
				return;
			}

			var autoRotationEnabled = true;
			if (GetAutoRotationState != null)
			{
				try
				{
					autoRotationEnabled = GetAutoRotationState();
				}
				catch (Exception ex)
				{
					Svc.Log.Debug($"Failed to check Wrath auto rotation state: {ex.Message}");
				}
			}

			if (!autoRotationEnabled)
			{
				return;
			}

			if (Register())
			{
				DoThing(() => _curLease.HasValue ? SetAutoRotationState(_curLease.Value, false) : SetResult.InvalidLease);
			}
		}

		internal static void Release()
		{
			_lastDisableTick = long.MinValue;
			var lease = _curLease;
			if (!lease.HasValue)
			{
				return;
			}

			try
			{
				ReleaseControl?.Invoke(lease.Value);
			}
			catch (Exception ex)
			{
				Svc.Log.Debug($"Failed to release Wrath control: {ex.Message}");
			}
			finally
			{
				_curLease = null;
			}
		}

		internal static void Dispose()
		{
			Release();
			IPCSubscriber_Common.DisposeAll(_disposalTokens);
		}

		public static void LeaseCancelled(CancellationReason reason, string info)
		{
			_curLease = null;
		}

		private static readonly TimeSpan RegisterRetryInterval = TimeSpan.FromSeconds(5);
		private static DateTime _lastRegisterAttempt = DateTime.MinValue;

		private static bool Register()
		{
			if (_curLease.HasValue)
			{
				return true;
			}

			var now = DateTime.Now;
			if (now - _lastRegisterAttempt < RegisterRetryInterval)
			{
				return false;
			}
			_lastRegisterAttempt = now;

			if (!IsEnabled)
			{
				return false;
			}

			var internalName = Svc.PluginInterface.InternalName ?? "RotationSolver";
			var displayName = Svc.PluginInterface.Manifest?.Name ?? "Rotation Solver";
			var callbackName = $"{typeof(Wrath_IPCSubscriber).FullName}.LeaseCancelled";

			_curLease = RegisterForLeaseWithCallback(internalName, displayName, callbackName);
			return _curLease.HasValue;
		}
	}

	internal class IPCSubscriber_Common
	{
		private static readonly Dictionary<string, (bool Ready, long CheckedAt)> _readyCache = [];
		private const long ReadyCacheMs = 5000;

		internal static bool IsReady(string pluginName)
		{
			var now = Environment.TickCount64;
			lock (_readyCache)
			{
				if (_readyCache.TryGetValue(pluginName, out var cached) && now - cached.CheckedAt < ReadyCacheMs)
				{
					return cached.Ready;
				}
			}

			var ready = DalamudReflector.TryGetDalamudPlugin(pluginName, out _, false, true);
			lock (_readyCache)
			{
				_readyCache[pluginName] = (ready, now);
			}
			return ready;
		}

		internal static void DisposeAll(EzIPCDisposalToken[] _disposalTokens)
		{
			foreach (var token in _disposalTokens)
			{
				try
				{
					token.Dispose();
				}
				catch (Exception ex)
				{
					Svc.Log.Error($"Error while unregistering IPC: {ex}");
				}
			}
		}
	}
}