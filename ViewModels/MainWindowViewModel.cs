using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Data.Converters;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HibernateNow.Models;
using HibernateNow.Services;

namespace HibernateNow.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly SettingsService _settingsService;
        private readonly StartupService _startupService;
        private bool _isLoading = true;

        private string _selectedModifier = "Control+Alt";
        
        public string SelectedModifier
        {
            get => _selectedModifier;
            set
            {
                if (SetProperty(ref _selectedModifier, value) && !_isLoading)
                {
                    _ = SaveAndApplySettingsAsync();
                }
            }
        }

        private string _selectedKey = "H";
        
        public string SelectedKey
        {
            get => _selectedKey;
            set
            {
                if (SetProperty(ref _selectedKey, value) && !_isLoading)
                {
                    _ = SaveAndApplySettingsAsync();
                }
            }
        }

        private int _delaySeconds = 5;
        
        public int DelaySeconds
        {
            get => _delaySeconds;
            set
            {
                if (SetProperty(ref _delaySeconds, value) && !_isLoading)
                {
                    _ = SaveAndApplySettingsAsync();
                }
            }
        }

        [ObservableProperty]
        private string _statusMessage = "Ready";

        [ObservableProperty]
        private bool _isHotkeyRegistered;

        private bool _startWithWindows;
        
        public bool StartWithWindows
        {
            get => _startWithWindows;
            set
            {
                if (SetProperty(ref _startWithWindows, value))
                {
                    // Immediately apply the change when toggled
                    _ = ApplyStartupSettingAsync(value);
                }
            }
        }

        public List<string> AvailableModifiers { get; } = new()
        {
            "Control",
            "Alt",
            "Shift",
            "Control+Alt",
            "Control+Shift",
            "Alt+Shift",
            "Control+Alt+Shift"
        };

        public List<string> AvailableKeys { get; } = new()
        {
            "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M",
            "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z",
            "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8", "F9", "F10", "F11", "F12"
        };

        public static IValueConverter BoolToColorConverter { get; } = 
            new FuncValueConverter<bool, Color>(isRegistered => 
                isRegistered ? Colors.LimeGreen : Colors.Orange);

        public event EventHandler<(string modifiers, string key)>? HotkeyChanged;
        public event EventHandler? HotkeyPressed;

        public MainWindowViewModel(SettingsService settingsService)
        {
            _settingsService = settingsService;
            _startupService = new StartupService();
            _ = LoadSettingsAsync();
        }

        private async Task LoadSettingsAsync()
        {
            _isLoading = true;
            
            var settings = await _settingsService.LoadSettingsAsync();
            SelectedModifier = settings.HotkeyModifiers;
            SelectedKey = settings.HotkeyKey;
            DelaySeconds = settings.DelaySeconds;
            
            // Load StartWithWindows from actual registry state, not just settings file
            // This ensures the toggle reflects the actual system state
            StartWithWindows = _startupService.IsStartupEnabled();
            
            // Update settings file if out of sync
            if (StartWithWindows != settings.StartWithWindows)
            {
                settings.StartWithWindows = StartWithWindows;
                await _settingsService.SaveSettingsAsync(settings);
            }
            
            _isLoading = false;
            StatusMessage = "Settings loaded. Changes auto-save.";
        }

        private async Task SaveAndApplySettingsAsync()
        {
            var settings = new AppSettings
            {
                HotkeyModifiers = SelectedModifier,
                HotkeyKey = SelectedKey,
                DelaySeconds = DelaySeconds,
                StartWithWindows = StartWithWindows
            };

            await _settingsService.SaveSettingsAsync(settings);
            
            // Re-register hotkey with new settings
            HotkeyChanged?.Invoke(this, (SelectedModifier, SelectedKey));
            
            StatusMessage = "✓ Settings saved automatically!";
            IsHotkeyRegistered = true;
        }

        private async Task ApplyStartupSettingAsync(bool enabled)
        {
            await Task.Run(() =>
            {
                var exePath = _startupService.GetCurrentExePath();
                
                StatusMessage = $"Applying startup setting... Path: {exePath}";
                
                var result = _startupService.SetStartupEnabled(enabled);
                
                if (result)
                {
                    var isEnabled = _startupService.IsStartupEnabled();
                    StatusMessage = enabled 
                        ? $"✓ Startup enabled! App will launch at login. Verified: {isEnabled}" 
                        : $"✓ Startup disabled! Removed from startup. Verified: {isEnabled}";
                        
                    // Update settings file
                    var settings = new AppSettings
                    {
                        HotkeyModifiers = SelectedModifier,
                        HotkeyKey = SelectedKey,
                        DelaySeconds = DelaySeconds,
                        StartWithWindows = enabled
                    };
                    _settingsService.SaveSettingsAsync(settings).Wait();
                }
                else
                {
                    StatusMessage = $"✗ Failed to modify startup: {_startupService.LastError}";
                    
                    // Revert the toggle if it failed
                    _startWithWindows = !enabled;
                    OnPropertyChanged(nameof(StartWithWindows));
                }
            });
        }

        public void TriggerHotkeyPressed()
        {
            StatusMessage = "Hotkey pressed! Opening countdown...";
            HotkeyPressed?.Invoke(this, EventArgs.Empty);
        }
    }
}
