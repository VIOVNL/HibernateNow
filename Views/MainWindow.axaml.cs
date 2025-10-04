using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using Avalonia.Threading;
using HibernateNow.Services;
using HibernateNow.ViewModels;

namespace HibernateNow.Views
{
    public partial class MainWindow : Window
    {
        private readonly HotkeyService _hotkeyService;
        private readonly HibernateService _hibernateService;
        private readonly WindowsMessageHook _messageHook;
        private IntPtr _windowHandle;
        private CountdownWindow? _countdownWindow;
        private CancellationTokenSource? _countdownCts;
        private TrayIcon? _trayIcon;
        private bool _isExiting = false;
        private bool _isInitialized = false;

        public MainWindow()
        {
            InitializeComponent();
            _hotkeyService = new HotkeyService();
            _hibernateService = new HibernateService();
            _messageHook = new WindowsMessageHook();

            Opened += MainWindow_Opened;
            Closing += MainWindow_Closing;
        }

        private void MainWindow_Opened(object? sender, EventArgs e)
        {
            // Only initialize once
            if (_isInitialized)
                return;
                
            _isInitialized = true;
            
            // Setup tray icon programmatically
            var iconUri = new Uri("avares://HibernateNow/Assets/hibernate.ico");
            var assets = AssetLoader.Open(iconUri);
            
            _trayIcon = new TrayIcon
            {
                ToolTipText = "HibernateNow - Double-click to show",
                Icon = new WindowIcon(assets)
            };
            
            var menu = new NativeMenu();
            var showItem = new NativeMenuItem { Header = "Show Window" };
            showItem.Click += TrayIcon_Show;
            menu.Items.Add(showItem);
            menu.Items.Add(new NativeMenuItemSeparator());
            var exitItem = new NativeMenuItem { Header = "Exit" };
            exitItem.Click += TrayIcon_Exit;
            menu.Items.Add(exitItem);
            
            _trayIcon.Menu = menu;
            _trayIcon.Clicked += (s, e) => Dispatcher.UIThread.Post(() => ShowWindowFromTray());
            _trayIcon.IsVisible = true;
            
            if (DataContext is MainWindowViewModel viewModel)
            {
                // Get the native window handle
                if (TryGetPlatformHandle() is IPlatformHandle platformHandle)
                {
                    _windowHandle = platformHandle.Handle;
                    
                    // Install the Windows message hook to receive WM_HOTKEY messages
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        _messageHook.InstallHook(_windowHandle);
                        _messageHook.HotkeyMessageReceived += (s, wParam) =>
                        {
                            _hotkeyService.OnHotkeyMessage(wParam);
                        };
                    }
                    
                    // Register the initial hotkey
                    var registered = _hotkeyService.RegisterHotkey(
                        _windowHandle,
                        viewModel.SelectedModifier,
                        viewModel.SelectedKey
                    );

                    if (registered)
                    {
                        viewModel.IsHotkeyRegistered = true;
                        viewModel.StatusMessage = $"Hotkey registered: {viewModel.SelectedModifier}+{viewModel.SelectedKey}";
                    }
                    else
                    {
                        viewModel.StatusMessage = "Failed to register hotkey. Try a different combination.";
                    }

                    // Subscribe to hotkey changes
                    viewModel.HotkeyChanged += ViewModel_HotkeyChanged;
                }

                // Subscribe to hotkey press event
                _hotkeyService.HotkeyPressed += async (s, e) =>
                {
                    await Dispatcher.UIThread.InvokeAsync(async () =>
                    {
                        viewModel.TriggerHotkeyPressed();
                        await ShowCountdownWindowAsync();
                    });
                };
            }
        }

        private void TrayIcon_Show(object? sender, EventArgs e)
        {
            Dispatcher.UIThread.Post(() => ShowWindowFromTray());
        }

        private void TrayIcon_Exit(object? sender, EventArgs e)
        {
            Dispatcher.UIThread.Post(() =>
            {
                _isExiting = true;
                Close();
            });
        }

        private void ShowWindowFromTray()
        {
            // Simply show and restore the hidden window
            if (!IsVisible)
            {
                Show();
            }
            WindowState = WindowState.Normal;
            ShowInTaskbar = true;
            Activate();
            Topmost = true;
            Topmost = false;
        }

        private async Task ShowCountdownWindowAsync()
        {
            if (_countdownWindow != null)
            {
                // Cancel existing countdown
                _countdownCts?.Cancel();
                _countdownWindow.Close();
            }

            var mainViewModel = DataContext as MainWindowViewModel;
            if (mainViewModel == null) return;

            _countdownCts = new CancellationTokenSource();
            
            await Dispatcher.UIThread.InvokeAsync(() =>
            {
                var countdownViewModel = new CountdownViewModel
                {
                    RemainingSeconds = mainViewModel.DelaySeconds
                };

                _countdownWindow = new CountdownWindow
                {
                    DataContext = countdownViewModel
                };

                countdownViewModel.CancelRequested += (s, e) =>
                {
                    _countdownCts?.Cancel();
                    _countdownWindow?.Close();
                    _countdownWindow = null;
                    mainViewModel.StatusMessage = "Countdown cancelled";
                };

                _countdownWindow.Closed += (s, e) =>
                {
                    _countdownWindow = null;
                };

                _countdownWindow.Show();

                // Start countdown
                Task.Run(async () =>
                {
                    try
                    {
                        for (int i = mainViewModel.DelaySeconds; i > 0; i--)
                        {
                            if (_countdownCts.Token.IsCancellationRequested)
                            {
                                return;
                            }

                            await Dispatcher.UIThread.InvokeAsync(() =>
                            {
                                countdownViewModel.RemainingSeconds = i;
                            });

                            await Task.Delay(1000, _countdownCts.Token);
                        }

                        // Countdown completed - hibernate
                        await Dispatcher.UIThread.InvokeAsync(() =>
                        {
                            _countdownWindow?.Close();
                            _countdownWindow = null;
                            mainViewModel.StatusMessage = "Hibernating now...";
                        });

                        _hibernateService.HibernateNow();
                    }
                    catch (TaskCanceledException)
                    {
                        // Countdown was cancelled
                        await Dispatcher.UIThread.InvokeAsync(() =>
                        {
                            mainViewModel.StatusMessage = "Countdown cancelled";
                        });
                    }
                });
            });
        }

        private void ViewModel_HotkeyChanged(object? sender, (string modifiers, string key) e)
        {
            if (_windowHandle != IntPtr.Zero)
            {
                var registered = _hotkeyService.RegisterHotkey(_windowHandle, e.modifiers, e.key);
                
                if (DataContext is MainWindowViewModel viewModel)
                {
                    if (registered)
                    {
                        viewModel.IsHotkeyRegistered = true;
                        viewModel.StatusMessage = $"Hotkey updated: {e.modifiers}+{e.key}";
                    }
                    else
                    {
                        viewModel.IsHotkeyRegistered = false;
                        viewModel.StatusMessage = "Failed to register hotkey. Try a different combination.";
                    }
                }
            }
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!_isExiting)
            {
                // Hide to tray instead of closing
                e.Cancel = true;
                Hide();
                ShowInTaskbar = false;
                return;
            }
            
            // Actually exiting - cleanup resources
            _countdownCts?.Cancel();
            _countdownWindow?.Close();
            
            // Uninstall the message hook
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                _messageHook.UninstallHook();
            }
            
            _hotkeyService.Dispose();
            
            if (_trayIcon != null)
            {
                _trayIcon.IsVisible = false;
                _trayIcon.Dispose();
            }
            
            if (DataContext is MainWindowViewModel viewModel)
            {
                viewModel.HotkeyChanged -= ViewModel_HotkeyChanged;
            }
        }
    }
}