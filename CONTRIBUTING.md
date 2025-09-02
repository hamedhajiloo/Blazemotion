# Contributing to Blazemotion

Thank you for your interest in contributing to Blazemotion! We welcome all types of contributions, from bug reports and feature requests to code contributions and documentation improvements.

## Table of Contents

- [Code of Conduct](#code-of-conduct)
- [Getting Started](#getting-started)
- [Development Setup](#development-setup)
- [Contributing Guidelines](#contributing-guidelines)
- [Pull Request Process](#pull-request-process)
- [Coding Standards](#coding-standards)
- [Testing](#testing)
- [Documentation](#documentation)
- [Release Process](#release-process)

## Code of Conduct

This project adheres to the [Code of Conduct](CODE_OF_CONDUCT.md). By participating, you are expected to uphold this code. Please report unacceptable behavior to the project maintainers.

## Getting Started

### Prerequisites

- **.NET 9 SDK** or later
- **Git** for version control
- **Node.js** (for documentation generation)
- **FFmpeg** (for rendering tests)
- **IDE**: Visual Studio, VS Code, or JetBrains Rider

### Development Setup

1. **Fork and clone the repository:**
   ```bash
   git clone https://github.com/YOUR-USERNAME/blazemotion.git
   cd blazemotion
   ```

2. **Install dependencies:**
   ```bash
   dotnet restore
   ```

3. **Build the project:**
   ```bash
   dotnet build
   ```

4. **Run tests:**
   ```bash
   dotnet test
   ```

5. **Run the demo application:**
   ```bash
   dotnet run --project samples/Blazemotion.Demo
   ```

## Contributing Guidelines

### Types of Contributions

We welcome the following types of contributions:

- **🐛 Bug fixes** - Help us squash bugs!
- **✨ New features** - Add exciting functionality
- **📚 Documentation** - Improve guides and API docs
- **🧪 Tests** - Increase test coverage
- **🎨 Examples** - Create inspiring demos
- **🔧 Performance** - Optimize and improve speed
- **🌐 Accessibility** - Make Blazemotion more inclusive

### Before You Start

1. **Check existing issues** - Search for related issues or discussions
2. **Create an issue** - Describe your proposal for significant changes
3. **Discuss first** - Use GitHub Discussions for questions and ideas
4. **Start small** - Begin with smaller contributions to get familiar

### Project Structure

```
Blazemotion/
├── src/
│   ├── Blazemotion/              # Main library
│   │   ├── Components/           # Blazor components
│   │   ├── Timeline/             # Animation and timing
│   │   ├── Rendering/            # Video rendering
│   │   └── Internals/            # Internal utilities
│   └── Blazemotion.Cli/          # Command-line tool
├── tests/
│   └── Blazemotion.Tests/        # Unit and integration tests
├── samples/
│   └── Blazemotion.Demo/         # Demo application
├── docs/                         # Documentation
└── .github/                      # GitHub workflows and templates
```

## Pull Request Process

### 1. Create a Feature Branch

```bash
git checkout -b feature/your-feature-name
# or
git checkout -b fix/your-bug-fix
```

### 2. Make Your Changes

- Follow the [coding standards](#coding-standards)
- Add tests for new functionality
- Update documentation as needed
- Ensure all tests pass

### 3. Commit Your Changes

We use [Conventional Commits](https://conventionalcommits.org/) for clear commit messages:

```bash
git commit -m "feat: add spring animation presets"
git commit -m "fix: resolve timeline scrubbing issue"
git commit -m "docs: update interpolation examples"
```

**Commit Types:**
- `feat:` - New features
- `fix:` - Bug fixes
- `docs:` - Documentation changes
- `test:` - Adding or fixing tests
- `refactor:` - Code refactoring
- `perf:` - Performance improvements
- `style:` - Formatting changes
- `chore:` - Maintenance tasks

### 4. Push and Create PR

```bash
git push origin feature/your-feature-name
```

Create a pull request with:
- **Clear title** following conventional commit format
- **Detailed description** of changes
- **Screenshots/GIFs** for UI changes
- **Reference to related issues**

### 5. Review Process

- Automated checks must pass (build, tests, linting)
- At least one maintainer review required
- Address any requested changes
- Keep the PR up to date with main branch

## Coding Standards

### C# Guidelines

We follow the [.NET Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions) with these additions:

```csharp
// ✅ Good
public sealed class VideoConfig
{
    /// <summary>
    /// The width of the video in pixels.
    /// </summary>
    public int Width { get; init; }
    
    /// <summary>
    /// Creates a new video configuration.
    /// </summary>
    /// <param name="width">The width in pixels.</param>
    public VideoConfig(int width)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width));
            
        Width = width;
    }
}

// ❌ Avoid
public class VideoConfig
{
    public int width;
    
    public VideoConfig(int w)
    {
        width = w;
    }
}
```

### Code Style Rules

- **Nullable reference types** enabled
- **XML documentation** for public APIs
- **PascalCase** for public members
- **camelCase** for private fields with `_` prefix
- **Immutable classes** preferred where possible
- **Exception handling** with meaningful messages

### EditorConfig

The project includes an `.editorconfig` file that enforces:
- 4-space indentation
- CRLF line endings
- Trim trailing whitespace
- Consistent formatting

### Analyzer Rules

We use the following analyzers:
- **Microsoft.CodeAnalysis.NetAnalyzers**
- **Microsoft.CodeAnalysis.Analyzers**
- Treat warnings as errors in CI

## Testing

### Test Structure

```
tests/
├── Blazemotion.Tests/
│   ├── Components/          # Component tests
│   ├── Timeline/            # Animation tests  
│   ├── Rendering/           # Rendering tests
│   └── Integration/         # End-to-end tests
```

### Unit Tests

Use xUnit with descriptive test names:

```csharp
[Fact]
public void Interpolate_WithLinearEasing_ReturnsExpectedValue()
{
    // Arrange
    var input = 15.0;
    var inputRange = new[] { 0.0, 30.0 };
    var outputRange = new[] { 0.0, 100.0 };

    // Act
    var result = Interpolate.Value(input, inputRange, outputRange, Easing.Linear);

    // Assert
    Assert.Equal(50.0, result, precision: 3);
}
```

### Component Tests

Use bUnit for Blazor component testing:

```csharp
[Fact]
public void Player_WithValidComposition_RendersCorrectly()
{
    // Arrange
    using var ctx = new TestContext();
    ctx.Services.AddBlazemotionCore();

    // Act
    var component = ctx.RenderComponent<Player>(parameters => parameters
        .Add(p => p.Width, 1920)
        .Add(p => p.Height, 1080));

    // Assert
    var viewport = component.Find(".blazemotion-player-viewport");
    Assert.Contains("1920px", viewport.GetAttribute("style"));
}
```

### Test Guidelines

- **Test all public APIs**
- **Use descriptive test names**
- **Follow AAA pattern** (Arrange, Act, Assert)
- **Mock external dependencies**
- **Test edge cases and error conditions**
- **Golden tests** for visual regressions

## Documentation

### XML Documentation

All public APIs must have XML documentation:

```csharp
/// <summary>
/// Interpolates a value between input and output ranges.
/// </summary>
/// <param name="input">The input value to interpolate.</param>
/// <param name="inputRange">The input range array.</param>
/// <param name="outputRange">The output range array.</param>
/// <param name="easing">The easing function to apply.</param>
/// <returns>The interpolated value.</returns>
public static double Value(double input, double[] inputRange, double[] outputRange, Func<double, double>? easing = null)
```

### README Updates

For significant features, update the README with:
- Usage examples
- API reference
- Migration notes (if applicable)

### Changelog

We maintain a [CHANGELOG.md](CHANGELOG.md) following [Keep a Changelog](https://keepachangelog.com/) format. Update it for:
- New features
- Breaking changes  
- Important bug fixes
- Deprecations

## Performance Guidelines

### Memory Management

```csharp
// ✅ Good - Use object pooling for frequent allocations
public sealed class FrameRenderer : IDisposable
{
    private readonly ObjectPool<Canvas> _canvasPool;
    
    public void Dispose()
    {
        // Clean up resources
    }
}

// ❌ Avoid - Creating new objects in hot paths
public void RenderFrame(int frame)
{
    var canvas = new Canvas(); // Don't do this in loops
}
```

### Async Guidelines

```csharp
// ✅ Good - Use ConfigureAwait(false) in libraries
public async Task<byte[]> RenderFrameAsync(int frame)
{
    var result = await ProcessFrameAsync(frame).ConfigureAwait(false);
    return result;
}

// ✅ Good - Use ValueTask for frequently called methods
public ValueTask<bool> IsFrameReadyAsync(int frame)
{
    if (_cache.ContainsKey(frame))
        return ValueTask.FromResult(true);
        
    return IsFrameReadySlowAsync(frame);
}
```

## Security Guidelines

### Input Validation

```csharp
// ✅ Good - Validate all inputs
public void SetFrame(int frame)
{
    if (frame < 0)
        throw new ArgumentOutOfRangeException(nameof(frame), "Frame must be non-negative.");
        
    _currentFrame = frame;
}
```

### File Operations

```csharp
// ✅ Good - Sanitize file paths
public async Task LoadAssetAsync(string path)
{
    if (string.IsNullOrWhiteSpace(path))
        throw new ArgumentException("Path cannot be null or empty.", nameof(path));
        
    var fullPath = Path.GetFullPath(path);
    if (!IsPathAllowed(fullPath))
        throw new UnauthorizedAccessException("Path not allowed.");
}
```

## Release Process

### Versioning

We use [Semantic Versioning](https://semver.org/):
- **MAJOR**: Breaking changes
- **MINOR**: New features (backward compatible)  
- **PATCH**: Bug fixes (backward compatible)

### Release Checklist

1. **Update version** in `Directory.Build.props`
2. **Update CHANGELOG.md** with release notes
3. **Create release tag** (`v1.2.3`)
4. **GitHub Actions** automatically builds and publishes
5. **Update documentation** if needed
6. **Announce release** in discussions

## Getting Help

### Resources

- **📖 Documentation**: [blazemotion.github.io](https://blazemotion.github.io/blazemotion)
- **💬 Discussions**: [GitHub Discussions](https://github.com/blazemotion/blazemotion/discussions)
- **🐛 Issues**: [GitHub Issues](https://github.com/blazemotion/blazemotion/issues)
- **📧 Email**: [maintainers@blazemotion.dev](mailto:maintainers@blazemotion.dev)

### Questions?

- Check existing documentation first
- Search GitHub issues and discussions
- Create a new discussion for questions
- Tag maintainers for urgent issues

## Recognition

Contributors are recognized in:
- **README.md** contributors section
- **CHANGELOG.md** release notes
- **GitHub Releases** changelog
- **Annual contributors report**

Thank you for contributing to Blazemotion! 🎬✨
