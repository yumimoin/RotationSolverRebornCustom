using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.DutyState;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using ECommons;
using ECommons.DalamudServices;
using ECommons.ImGuiMethods;
using ECommons.Logging;
using Lumina.Excel.Sheets;
using RebornMaterial;
using RotationSolver.Commands;
using RotationSolver.Integrations.ActionTimeline;
using RotationSolver.Integrations.IPC;
using RotationSolver.UI;
using RotationSolver.UI.TeachingMode;
using RotationSolver.UI.TeachingMode.ElementSpecial;
using RotationSolver.UI.Windows;
using RotationSolver.Updaters;
using Player = ECommons.GameHelpers.Player;

namespace RotationSolver;

public sealed class RotationSolverPlugin : IAsyncDalamudPlugin
{
	private readonly WindowSystem windowSystem = null!;

	private static MainWindow? _mainWindow;
	private static FullControlWindow? _fullControlWindow;
	private static NextActionWindow? _nextActionWindow;
	private static InterceptedActionWindow? _interceptedActionWindow;
	private static ActionTimelineWindow? _actionTimelineWindow;
	private static OverlayWindow? _overlayWindow;
	private static StateControlWindow? _stateControlWindow;
	private static EasterEggWindow? _easterEggWindow;
	private static FirstStartTutorialWindow? _firstStartTutorialWindow;
	private static UpdateNotesWindow? _updateNotesWindow;

	private static readonly List<IDisposable> _dis = [];
	internal static string DisplayVersion { get; } = typeof(RotationSolverPlugin).Assembly
		.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "未知";
	public static string Name => "Rotation Solver Reborn";
	internal static readonly List<DrawingHighlightHotbarBase> _drawingElements = [];

	private static readonly Random _random = new();

	internal static IPCProvider IPCProvider { get; private set; } = null!;
	private static volatile bool _disposed;
	internal static bool Stopped => _disposed;

	private readonly IDalamudPluginInterface _pi;
	private readonly Dalamud.Plugin.Services.IFramework _framework;
	private bool _originalLoaded, _showWarning, _ready;

	private void OpenWarning()
	{
		if (_originalLoaded) _showWarning = true;
	}

	private void DrawWarning()
	{
		if (!_originalLoaded || !_showWarning) return;
		if (ImGui.Begin("Rotation Solver Reborn###RSRCustomWarning", ref _showWarning, ImGuiWindowFlags.AlwaysAutoResize))
		{
			ImGui.TextColored(new Vector4(1f, 0.35f, 0.2f, 1f), "检测到另一个 RSR 实例。");
			ImGui.TextUnformatted("首次检测时已关闭本插件循环。可手动重新开启，请避免两边同时执行技能。");
		}
		ImGui.End();
	}

	private void MonitorOriginal(Dalamud.Plugin.Services.IFramework framework)
	{
		if (!_ready || _disposed) return;
		// One loaded RotationSolver is this plugin. Only react to a second instance.
		var count = 0;
		foreach (var plugin in _pi.InstalledPlugins)
		{
			if (plugin.IsLoaded && string.Equals(plugin.InternalName, "RotationSolver", StringComparison.OrdinalIgnoreCase))
				count++;
		}
		var original = count > 1;
		if (_originalLoaded == original) return;
		_originalLoaded = _showWarning = original;
		if (original) RSCommands.SetStateCommandType(StateCommandType.Off);
	}

	public RotationSolverPlugin(IDalamudPluginInterface pluginInterface, Dalamud.Plugin.Services.IFramework framework)
	{
		_pi = pluginInterface;
		_framework = framework;
		_pi.UiBuilder.Draw += DrawWarning;
		_pi.UiBuilder.OpenMainUi += OpenWarning;
		_pi.UiBuilder.OpenConfigUi += OpenWarning;
		_framework.Update += MonitorOriginal;
		ECommonsMain.Init(pluginInterface, this, ECommons.Module.DalamudReflector, ECommons.Module.ObjectFunctions);

		M3.ElementBaseline = 0.75f;
		M3.Initialize(pluginInterface, Service.Config);
		M3Tooltip.Handler = ImguiTooltips.ShowTooltip;

		M3Brand.Name = Name;
		M3Brand.Version = RotationSolverPlugin.DisplayVersion;
		M3Brand.FallbackIcon = FontAwesomeIcon.Fire;
		M3Brand.LogoCornerFraction = 0.047f;
		M3Brand.SetLogoResource(typeof(RotationSolverPlugin).Assembly, "RotationSolver.Images.Logo.png");

		_dis.Add(new Service());

		ActionTracer.Init();

		IPCProvider = new();

		_mainWindow = new();
		_fullControlWindow = new();
		_nextActionWindow = new();
		_interceptedActionWindow = new();
		_actionTimelineWindow = new();
		_overlayWindow = new();
		_stateControlWindow = new();
		_easterEggWindow = new();
		_firstStartTutorialWindow = new();
		_updateNotesWindow = new();

		windowSystem = new WindowSystem(Name);
		windowSystem.AddWindow(_mainWindow);
		windowSystem.AddWindow(_fullControlWindow);
		windowSystem.AddWindow(_nextActionWindow);
		windowSystem.AddWindow(_interceptedActionWindow);
		windowSystem.AddWindow(_actionTimelineWindow);
		windowSystem.AddWindow(_overlayWindow);
		windowSystem.AddWindow(_stateControlWindow);
		windowSystem.AddWindow(_easterEggWindow);
		windowSystem.AddWindow(_firstStartTutorialWindow);
		windowSystem.AddWindow(_updateNotesWindow);

		Svc.PluginInterface.UiBuilder.OpenConfigUi += OnOpenConfigUi;
		Svc.PluginInterface.UiBuilder.OpenMainUi += OnOpenConfigUi;
		Svc.PluginInterface.UiBuilder.Draw += OnDraw;
	}

	public async Task LoadAsync(CancellationToken cancellationToken)
	{
		_disposed = false;
		var textureWarmupTask = Svc.Framework.Run(() =>
		{
			_ = ThreadLoadImageHandler.TryGetIconTextureWrap(0, true, out _);
		}, cancellationToken);

		try
		{
			if (File.Exists(RotationSolver.Engine.Service.UserConfigFile.FullName))
			{
				var json = await File.ReadAllTextAsync(RotationSolver.Engine.Service.UserConfigFile.FullName, cancellationToken);
				var oldConfigs = JsonConvert.DeserializeObject<Configs>(json) ?? new Configs();

				var newConfigs = Configs.Migrate(oldConfigs);
				if (newConfigs.Version != Configs.CurrentVersion)
				{
					newConfigs = new Configs();
				}
				Service.Config = newConfigs;
			}
			else
			{
				Service.Config = new Configs();
			}
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed to load config: {ex.Message}");
			BackupUnreadableConfig();
			Service.Config = new Configs();
		}

		await OtherConfiguration.InitAsync(cancellationToken);

		try
		{
			await textureWarmupTask;
		}
		catch (OperationCanceledException)
		{
			PluginLog.Warning("Texture warmup was canceled; continuing plugin load.");
		}

		try
		{
			await Svc.Framework.Run(() =>
			{
				if (cancellationToken.IsCancellationRequested || _disposed)
				{
					return;
				}

				_ready = true;
				MonitorOriginal(_framework);
				MajorUpdater.Enable();
				AutoAttackUpdater.Enable();
				Watcher.Enable();
				ActionQueueManager.Enable();
				ActionManagerEx.Enable();
				BMRPlanUpdater.Enable();
				ActionContextMenu.Init();
				HotbarHighlightManager.Init();

				Svc.DutyState.DutyStarted += DutyState_DutyStarted;
				Svc.DutyState.DutyWiped += DutyState_DutyWiped;
				Svc.DutyState.DutyCompleted += DutyState_DutyCompleted;
				Svc.ClientState.TerritoryChanged += ClientState_TerritoryChanged;
				ClientState_TerritoryChanged(Svc.ClientState.TerritoryType);

				ChangeUITranslation();
			}, cancellationToken);
		}
		catch (OperationCanceledException)
		{
		}
	}

	private static void BackupUnreadableConfig()
	{
		try
		{
			var file = RotationSolver.Engine.Service.UserConfigFile;
			if (File.Exists(file.FullName) && file.DirectoryName != null)
			{
				File.Copy(file.FullName, Path.Combine(file.DirectoryName, "RotationSolverCustom_LoadFailed.json"), true);
			}
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed to back up the unreadable config: {ex.Message}");
		}
	}

	private static void DutyState_DutyCompleted(IDutyStateEventArgs e)
	{
		var delay = TimeSpan.FromSeconds(_random.Next(4, 6));
		_ = Svc.Framework.RunOnTick(() =>
		{
			if (_disposed)
			{
				return;
			}

			_ = Service.Config.DutyEnd.AddMacro();

			if (Service.Config.AutoOffWhenDutyCompleted)
			{
				RSCommands.CancelState();
			}
		}, delay);
	}

	private static void ClientState_TerritoryChanged(uint id)
	{
		DataCenter.ResetAllRecords();
		MacroUpdater.Clear();

		if (id == 0)
		{
			PluginLog.Information("Invalid territory id: 0");
			return;
		}

		if (!Service.GetSheet<TerritoryType>().TryGetRow(id, out var territory))
		{
			PluginLog.Warning($"Unknown territory id: {id}");
			return;
		}

		DataCenter.Territory = new TerritoryInfo(territory);

		try
		{
			DataCenter.CurrentRotation?.OnTerritoryChanged();
		}
		catch (Exception ex)
		{
			PluginLog.Warning($"Failed on Territory changed: {ex.Message}");
		}
	}

	private static void DutyState_DutyStarted(IDutyStateEventArgs e)
	{
		if (!Player.Available)
		{
			return;
		}

		if (!TargetFilter.PlayerJobCategory(JobRole.Tank) && !TargetFilter.PlayerJobCategory(JobRole.Healer))
		{
			return;
		}

		if (DataCenter.Territory?.IsHighEndDuty ?? false)
		{
			var warning = string.Format(UiString.HighEndWarning.GetDescription(), DataCenter.Territory.ContentFinderName);
			BasicWarningHelper.AddSystemWarning(warning);
		}
	}

	private static void DutyState_DutyWiped(IDutyStateEventArgs e)
	{
		if (!Player.Available)
		{
			return;
		}

		DataCenter.ResetAllRecords();
	}

	private void OnDraw()
	{
		if (_disposed || Svc.GameGui.GameUiHidden)
		{
			return;
		}

		M3Window.DefaultDensity = Service.Config.UiCompactLayout ? M3Density.Tight : M3Density.Compact;
		M3.BeginFrame();
		windowSystem.Draw();
	}

	internal static void ChangeUITranslation()
	{
		_mainWindow!.WindowName = Name + " "
			+ (RotationSolverPlugin.DisplayVersion) + "###rsrCustomConfigWindow";

		RSCommands.Disable();
		RSCommands.Enable();
	}

	private void OnOpenConfigUi()
	{
		OpenConfigWindow();
	}

	internal static void OpenConfigWindow()
	{
		if (_mainWindow is { IsOpen: true, IsMinimized: true })
		{
			_mainWindow.Restore();
			return;
		}

		_mainWindow?.Toggle();
	}

	internal static void ToggleStateControlWindow()
	{
		if (_stateControlWindow is { IsOpen: true, IsMinimized: true })
		{
			_stateControlWindow.Restore();
			return;
		}

		_stateControlWindow?.Toggle();
	}

	internal static void OpenStateControlWindow()
	{
		if (_stateControlWindow == null)
		{
			return;
		}

		_stateControlWindow.IsOpen = true;
		_stateControlWindow.Restore();
	}

	internal static void OpenTicTacToe()
	{
		_easterEggWindow?.IsOpen = true;
	}

	internal static void ShowConfigWindow(MainWindowTab? tab = null)
	{
		if (_mainWindow == null)
		{
			return;
		}

		_mainWindow.IsOpen = true;
		_mainWindow.Restore();
		if (tab.HasValue)
		{
			_mainWindow.SetActiveTab(tab.Value);
		}
	}

	internal static void OpenFirstStartTutorial()
	{
		if (_firstStartTutorialWindow?.IsOpen == true)
		{
			return;
		}

		_firstStartTutorialWindow?.Toggle();
	}

	internal static void ShowFirstStartTutorialIfNeeded()
	{
		_firstStartTutorialWindow?.OpenIfFirstStart();
	}

	internal static void OpenChangelog()
	{
		_updateNotesWindow?.IsOpen = true;
	}

	internal static void ShowChangelogIfUpdated()
	{
		_updateNotesWindow?.OpenIfUpdated();
	}

	internal static void UpdateDisplayWindow()
	{
		var isValid = MajorUpdater.IsValid && DataCenter.CurrentRotation != null;

		isValid &= !Service.Config.OnlyShowWithHostileOrInDuty
				|| Svc.Condition[ConditionFlag.BoundByDuty]
				|| AnyHostileTargetWithinDistance(25);

		_fullControlWindow!.IsOpen = isValid && Service.Config.ShowControlWindow;
		_nextActionWindow!.IsOpen = isValid && Service.Config.ShowNextActionWindow;
		_interceptedActionWindow!.IsOpen = isValid && Service.Config.ShowInterceptedActionWindow;
		UpdateActionTimeline(isValid);
		_overlayWindow!.IsOpen = isValid && Service.Config.TeachingMode;
	}

	private static void UpdateActionTimeline(bool isValid)
	{
		var config = Service.Config;
		if (!config.ShowActionTimelineWindow)
		{
			_actionTimelineWindow!.IsOpen = false;
			ActionTimelineManager.DisposeInstance();
			return;
		}

		ActionTimelineManager.Instance.Update();

		_actionTimelineWindow!.IsOpen = isValid
			&& (!config.ActionTimelineOnlyWhenActive || DataCenter.IsActivated())
			&& (!config.ActionTimelineOnlyInCombat || DataCenter.InCombat);
	}

	private static bool AnyHostileTargetWithinDistance(float distance)
	{
		foreach (var target in DataCenter.AllHostileTargets)
		{
			if (target.DistanceToPlayer() < distance)
			{
				return true;
			}
		}
		return false;
	}

	public async ValueTask DisposeAsync()
	{
		_framework.Update -= MonitorOriginal;
		_pi.UiBuilder.Draw -= DrawWarning;
		_pi.UiBuilder.OpenMainUi -= OpenWarning;
		_pi.UiBuilder.OpenConfigUi -= OpenWarning;
		_ready = false;
		await StopRuntimeAsync();
	}

	private async ValueTask StopRuntimeAsync()
	{
		_disposed = true;
		MajorUpdater.Dispose();

		ActionTracer.Shutdown();

		Service.Config.Save();

		var saveLists = OtherConfiguration.Save();

		RSCommands.Disable();
		Watcher.Disable();
		ActionQueueManager.Disable();
		ActionManagerEx.DisposeInstance();
		BMRPlanUpdater.Disable();
		ActionContextMenu.Dispose();
		IPCProvider?.Dispose();
		ActionUpdater.Dispose();
		Svc.PluginInterface.UiBuilder.OpenConfigUi -= OnOpenConfigUi;
		Svc.PluginInterface.UiBuilder.OpenMainUi -= OnOpenConfigUi;
		Svc.PluginInterface.UiBuilder.Draw -= OnDraw;

		Svc.DutyState.DutyStarted -= DutyState_DutyStarted;
		Svc.DutyState.DutyWiped -= DutyState_DutyWiped;
		Svc.DutyState.DutyCompleted -= DutyState_DutyCompleted;
		Svc.ClientState.TerritoryChanged -= ClientState_TerritoryChanged;

		foreach (var item in _dis)
		{
			item.Dispose();
		}
		_dis.Clear();

		HotbarDisabledColor.ResetOnUnload();
		HotbarHighlightManager.Dispose();
		ActionTimelineManager.DisposeInstance();
		M3.Dispose();

		BMRInfo_IPCSubscriber.Dispose();
		BMRTimeline_IPCSubscriber.Dispose();
		BMRPlan_IPCSubscriber.Dispose();
		BMRCrucible_IPCSubscriber.Dispose();
		Wrath_IPCSubscriber.Dispose();

		await saveLists;

		ECommonsMain.Dispose();
	}
}