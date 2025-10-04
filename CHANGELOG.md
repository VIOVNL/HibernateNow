# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.0] - 2025-10-04

### Added
- Global hotkey support for triggering hibernation from anywhere
- Customizable hotkey combinations (modifiers + key)
- Configurable countdown timer (1-60 seconds)
- Cancel countdown with ESC or SPACE key
- Windows startup integration
- System tray support with context menu
- Auto-save settings on change
- Modern Avalonia UI with Fluent Design
- Rounded countdown window with transparency
- Real-time hotkey registration status
- Single-file executable (self-contained .NET)
- Custom hibernate icon

### Features
- **Hotkey Configuration**: Choose any combination of Ctrl, Alt, Shift + letter or F-key
- **Countdown Timer**: Visual countdown before hibernation with cancel option
- **Startup Management**: Automatically launch with Windows
- **Tray Integration**: Minimize to tray, runs in background
- **Settings Persistence**: All settings auto-save to JSON file
- **Registry Integration**: Appears in Windows Startup Apps settings

### Technical
- Built with .NET 9.0 and Avalonia UI 11.3.0
- MVVM architecture with CommunityToolkit.Mvvm
- Win32 API integration for global hotkeys
- Windows message hook for hotkey detection
- Single-file deployment (~92 MB)

---

## [Unreleased]

### Planned
- Multiple hotkey profiles
- Sleep/Shutdown/Restart options
- Customizable countdown sound
- Multi-language support
- Dark/Light theme toggle
- Scheduled hibernate timer

---

## Release Notes Format

### [Version] - YYYY-MM-DD

#### Added
- New features

#### Changed
- Changes to existing functionality

#### Deprecated
- Soon-to-be removed features

#### Removed
- Removed features

#### Fixed
- Bug fixes

#### Security
- Security improvements
