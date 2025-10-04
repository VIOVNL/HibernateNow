# Contributing to HibernateNow

First off, thank you for considering contributing to HibernateNow! 🎉

## Code of Conduct

By participating in this project, you are expected to uphold our Code of Conduct:
- Be respectful and inclusive
- Welcome newcomers
- Focus on what is best for the community

## How Can I Contribute?

### Reporting Bugs

Before creating bug reports, please check existing issues. When creating a bug report, include:

- **Clear title and description**
- **Steps to reproduce**
- **Expected behavior**
- **Actual behavior**
- **Screenshots** (if applicable)
- **System information**:
  - Windows version
  - .NET version (if building from source)
  - HibernateNow version

### Suggesting Enhancements

Enhancement suggestions are tracked as GitHub issues. When creating an enhancement suggestion, include:

- **Clear title and description**
- **Why this enhancement would be useful**
- **Possible implementation** (if you have ideas)

### Pull Requests

1. Fork the repo and create your branch from `main`
2. If you've added code, ensure it follows the existing code style
3. Test your changes thoroughly
4. Update documentation if needed
5. Write a clear commit message

## Development Setup

### Prerequisites
- .NET 9.0 SDK
- Visual Studio 2022 or VS Code with C# extension
- Windows 10/11

### Building
```bash
dotnet restore
dotnet build
```

### Running
```bash
dotnet run
```

### Publishing
```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

## Code Style

- Follow C# naming conventions
- Use meaningful variable and method names
- Add XML documentation comments for public APIs
- Keep methods small and focused
- Use async/await for async operations

## Project Structure

```
HibernateNow/
├── Models/          # Data models
├── ViewModels/      # MVVM ViewModels
├── Views/           # XAML views
├── Services/        # Business logic
└── Assets/          # Resources
```

## Questions?

Feel free to open an issue or discussion if you have questions!

Thank you for contributing! 🙏
