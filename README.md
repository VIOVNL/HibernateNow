<div align="center">

# 🌙 HibernateNow

**A sleek, modern Windows utility for quick system hibernation with customizable global hotkeys**

![License](https://img.shields.io/badge/license-MIT-blue.svg)
![Platform](https://img.shields.io/badge/platform-Windows-0078D6?logo=windows)
![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=.net)
![Version](https://img.shields.io/badge/version-1.0.0-green)

[Download Latest Release](../../releases/latest) • [Report Bug](../../issues) • [Request Feature](../../issues)

</div>

---

## 📸 Screenshots

### Main Application Window
![Main Window](docs/screenshots/main-window.png)
*Clean, intuitive interface with real-time hotkey configuration*

### Countdown Window
![Countdown Window](docs/screenshots/countdown-window.png)
*Sleek rounded countdown with cancel options*

### System Tray Integration
![System Tray](docs/screenshots/system-tray.png)
*Minimizes to tray for background operation*

---

## ✨ Features

### 🎯 Core Functionality
- **Global Hotkey Support** - Trigger hibernation from anywhere in Windows
- **Customizable Shortcuts** - Choose your own modifier keys (Ctrl, Alt, Shift) and key combinations
- **Countdown Timer** - Configurable delay (1-60 seconds) before hibernation
- **Cancel Anytime** - Press ESC or SPACE to abort hibernation during countdown

### 🚀 System Integration
- **Windows Startup** - Optional auto-start with Windows login
- **System Tray** - Runs quietly in the background, accessible from tray icon
- **Auto-Save Settings** - All changes save instantly, no manual save required
- **Registry Management** - Appears in Windows Startup Apps settings

### 💎 User Experience
- **Modern UI** - Built with Avalonia UI and Fluent Design principles
- **Rounded Windows** - Sleek countdown window with smooth corners and transparency
- **Status Indicators** - Real-time feedback on hotkey registration and settings
- **Minimal Resource Usage** - Lightweight and efficient background operation

---

## 🎮 Usage

### Quick Start
1. **Launch the app** - Run `HibernateNow.exe`
2. **Configure your hotkey** - Select modifier keys and a key (default: Ctrl+Alt+H)
3. **Set delay time** - Choose countdown duration (default: 5 seconds)
4. **Toggle startup** - Enable "Launch at Windows startup" if desired
5. **Press your hotkey** - Trigger hibernation from anywhere!

### Cancelling Hibernation
When the countdown window appears, you can cancel by:
- Pressing **ESC** or **SPACE** key
- Clicking the **Cancel** button
- Closing the countdown window

### Settings
All settings are **automatically saved** when changed:
- **Hotkey Modifiers**: Control, Alt, Shift, or combinations
- **Hotkey Key**: Any letter (A-Z) or function key (F1-F12)
- **Delay Seconds**: 1-60 seconds countdown before hibernation
- **Launch at Startup**: Toggle Windows startup integration

---

## 💻 System Requirements

| Requirement | Details |
|------------|---------|
| **OS** | Windows 10/11 (64-bit) |
| **RAM** | 50 MB |
| **Storage** | 100 MB |
| **Permissions** | Administrator rights (for hibernation) |
| **.NET Runtime** | Not required (self-contained) |

---

## 📥 Installation

### Option 1: Portable (Recommended)
1. Download `HibernateNow.exe` from the [latest release](../../releases/latest)
2. Place it in any folder (e.g., `C:\Tools\HibernateNow\`)
3. Run the executable - no installation needed!
4. (Optional) Enable "Launch at Windows startup" in settings

### Option 2: Build from Source
```bash
# Clone the repository
git clone https://github.com/VIOVNL/HibernateNow.git
cd HibernateNow/HibernateNow

# Build and publish
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true

# Find the executable in
cd bin/Release/net9.0/win-x64/publish/
```

---

## 🛠️ Technical Details

### Architecture
```
HibernateNow/
├── Models/              # Data models (AppSettings)
├── ViewModels/          # MVVM ViewModels with MVVM Toolkit
├── Views/               # Avalonia XAML views
├── Services/            # Business logic services
│   ├── HibernateService.cs      # System hibernation
│   ├── HotkeyService.cs         # Global hotkey registration
│   ├── SettingsService.cs       # Settings persistence
│   ├── StartupService.cs        # Windows startup management
│   └── WindowsMessageHook.cs    # Win32 message interception
└── Assets/              # Icons and resources
```

### Technology Stack
- **Framework**: .NET 9.0
- **UI Framework**: Avalonia UI 11.3.0
- **MVVM**: CommunityToolkit.Mvvm 8.2.1
- **Architecture**: MVVM pattern
- **Platform**: Windows x64

### Key Components

#### Global Hotkey System
- Uses Win32 `RegisterHotKey` API
- Window message hook for `WM_HOTKEY` messages
- Thread-safe hotkey event handling

#### Startup Integration
- Registry: `HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Run`
- StartupApproved registry for Windows 10/11 visibility
- Automatic path detection for single-file published apps

#### Settings Persistence
- JSON-based configuration
- Location: `%LOCALAPPDATA%\HibernateNow\settings.json`
- Auto-save on every change

---

## ⚙️ Configuration

### Settings File Location
```
%LOCALAPPDATA%\HibernateNow\settings.json
```

### Settings Schema
```json
{
  "HotkeyModifiers": "Control+Alt",
  "HotkeyKey": "H",
  "DelaySeconds": 5,
  "StartWithWindows": false
}
```

### Registry Entries
**Startup (if enabled):**
```
HKEY_CURRENT_USER\SOFTWARE\Microsoft\Windows\CurrentVersion\Run
Name: HibernateNow
Value: "C:\Path\To\HibernateNow.exe"
```

---

## 🔧 Troubleshooting

### Hotkey Not Working
- **Check if another app is using the same hotkey**
- Try a different key combination
- Ensure the app is running (check system tray)
- Restart the application

### Cannot Hibernate
- **Run as Administrator** - Right-click exe → Run as administrator
- Check if hibernation is enabled: `powercfg /hibernate on`
- Verify your user has permission to hibernate

### Startup Not Working
- Check Task Manager → Startup tab for "HibernateNow"
- Verify registry entry exists
- Try toggling the startup setting off and on again

### Window Not Appearing
- Check system tray for the app icon
- Double-click tray icon to show window
- Right-click tray icon → "Show Window"

---

## 🤝 Contributing

Contributions are welcome! Here's how you can help:

1. **Fork the repository**
2. **Create a feature branch** (`git checkout -b feature/AmazingFeature`)
3. **Commit your changes** (`git commit -m 'Add some AmazingFeature'`)
4. **Push to the branch** (`git push origin feature/AmazingFeature`)
5. **Open a Pull Request**

### Development Setup
```bash
# Prerequisites
- .NET 9.0 SDK
- Visual Studio 2022 or VS Code
- Windows 10/11

# Clone and restore
git clone https://github.com/yourusername/HibernateNow.git
cd HibernateNow/HibernateNow
dotnet restore

# Run in development
dotnet run
```

---

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 🙏 Acknowledgments

- **Avalonia UI** - Cross-platform UI framework
- **CommunityToolkit.Mvvm** - MVVM helpers and source generators
- **Fluent Design System** - UI design inspiration
- **Microsoft** - Windows API documentation

---

## 📊 Project Stats

- **Lines of Code**: ~2,000
- **Build Size**: 92 MB (self-contained, single-file)
- **Dependencies**: 0 (self-contained .NET runtime)
- **Supported Languages**: English

---

## 🗺️ Roadmap

### Planned Features
- [ ] Multiple hotkey profiles
- [ ] Sleep/Shutdown/Restart options
- [ ] Customizable countdown sound
- [ ] Multi-monitor support improvements
- [ ] Localization (multiple languages)
- [ ] Dark/Light theme toggle
- [ ] Timed hibernate scheduler
- [ ] System activity detection

---

## 💬 Support

- **Issues**: [GitHub Issues](../../issues)
- **Discussions**: [GitHub Discussions](../../discussions)
- **Email**: hi@viov.nl

---

<div align="center">

**Made with ❤️ and .NET**

⭐ Star this repo if you find it useful!

[⬆ Back to Top](#-hibernatenow)

</div>
