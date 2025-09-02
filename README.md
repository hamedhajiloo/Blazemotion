# 🎬 Blazemotion

[![Build Status](https://github.com/blazemotion/blazemotion/actions/workflows/build-and-test.yml/badge.svg)](https://github.com/blazemotion/blazemotion/actions/workflows/build-and-test.yml)
[![NuGet Version](https://img.shields.io/nuget/v/Blazemotion.svg)](https://www.nuget.org/packages/Blazemotion/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Blazemotion.svg)](https://www.nuget.org/packages/Blazemotion/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

Create stunning videos programmatically using Blazor components. Inspired by [React Remotion](https://remotion.dev), built for .NET developers.

## ✨ Features

- 🎯 **Declarative**: Define video compositions using familiar Blazor components and Razor syntax
- ⚡ **Performant**: Leverage C# and .NET performance for complex animations and data processing  
- 🔧 **Flexible**: Render on server with FFmpeg or in browser with WebCodecs API
- 🎨 **Rich Animation**: Built-in easing functions, springs, and interpolation utilities
- 🖼️ **Asset Support**: Seamless integration of images, videos, and audio
- 🎮 **Interactive Preview**: Real-time player with timeline scrubbing and playback controls
- 📱 **Cross-Platform**: Works on Windows, macOS, and Linux
- 🛠️ **CLI Tools**: Command-line interface for automated rendering workflows

## 🚀 Quick Start

### Installation

```bash
dotnet add package Blazemotion
```

### Basic Usage

1. **Add Blazemotion services** to your `Program.cs`:

```csharp
using Blazemotion;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddBlazemotionCore();
```

2. **Create your first composition**:

```razor
@using Blazemotion.Components
@using Blazemotion.Timeline

<Composition Name="HelloWorld" 
             Width="1920" 
             Height="1080" 
             Fps="30" 
             DurationInFrames="150">
    
    <Sequence From="0" DurationInFrames="60">
        <div style="@GetFadeInStyle()">
            <h1>Hello Blazemotion!</h1>
        </div>
    </Sequence>
    
    <Sequence From="40" DurationInFrames="60">
        <div style="@GetSlideInStyle()">
            <p>Create videos with Blazor</p>
        </div>
    </Sequence>
    
</Composition>

@code {
    [CascadingParameter(Name = "FrameContext")]
    public IFrameContext? FrameContext { get; set; }

    string GetFadeInStyle()
    {
        if (FrameContext == null) return "opacity: 0;";
        
        var localFrame = Math.Max(0, FrameContext.CurrentFrame);
        var opacity = Interpolate.Value(localFrame, 0, 30, 0.0, 1.0, Easing.EaseInOutCubic);
        
        return $"opacity: {opacity:F3};";
    }
    
    string GetSlideInStyle()
    {
        if (FrameContext == null) return "opacity: 0; transform: translateY(50px);";
        
        var localFrame = Math.Max(0, FrameContext.CurrentFrame - 40);
        var opacity = Interpolate.Value(localFrame, 0, 20, 0.0, 1.0);
        var translateY = Interpolate.Value(localFrame, 0, 20, 50, 0);
        
        return $"opacity: {opacity:F3}; transform: translateY({translateY:F1}px);";
    }
}
```

3. **Preview your composition**:

```razor
<Player CompositionName="HelloWorld" 
        Width="1920" 
        Height="1080" 
        Fps="30" 
        DurationInFrames="150"
        ShowControls="true">
    <CompositionContent>
        <HelloWorldComposition />
    </CompositionContent>
</Player>
```

## 🎬 Core Concepts

### Compositions

A **Composition** is the root container for your video. It defines the dimensions, frame rate, and duration:

```razor
<Composition Name="MyVideo" 
             Width="1920" 
             Height="1080" 
             Fps="30" 
             DurationInFrames="300"
             Background="#000000">
    <!-- Your content here -->
</Composition>
```

### Sequences

**Sequences** control the timing of when elements appear and disappear:

```razor
<!-- Show from frame 0 to 59 -->
<Sequence From="0" DurationInFrames="60">
    <div>This appears first</div>
</Sequence>

<!-- Show from frame 30 to 89 (overlapping) -->
<Sequence From="30" DurationInFrames="60">
    <div>This appears second</div>
</Sequence>
```

### Animation & Interpolation

Use the `Interpolate` utility to animate properties over time:

```csharp
// Fade in over 30 frames
var opacity = Interpolate.Value(
    frame, 
    inputRange: new[] { 0.0, 30.0 }, 
    outputRange: new[] { 0.0, 1.0 }, 
    easing: Easing.EaseInOutCubic
);

// Scale with spring physics
var springConfig = Spring.Presets.Bouncy;
var scale = Spring.Calculate(timeInSeconds, springConfig);

// Color transitions
var color = Interpolate.Color(
    frame, 0, 60, 
    "#ff0000", "#00ff00", 
    Easing.EaseInOutQuad
);
```

### Assets

Integrate media assets seamlessly:

```razor
<!-- Images -->
<ImageAsset Src="logo.png" Width="200" Height="100" />

<!-- Videos -->
<VideoAsset Src="background.mp4" 
           StartFrom="30" 
           EndAt="90" 
           Volume="0.5" />

<!-- Audio -->
<AudioAsset Src="music.mp3" 
           Volume="0.8" 
           StartFrom="0" />
```

## 🎮 Player Controls

The built-in player provides comprehensive preview functionality:

- ▶️ **Play/Pause**: Standard playback controls
- 🎚️ **Timeline Scrubber**: Jump to any frame instantly  
- ⏮️⏭️ **Frame Stepping**: Precise frame-by-frame navigation
- ⚡ **Speed Control**: Adjust playback rate (0.25x to 2x)
- 🔄 **Loop**: Continuous playback
- 📏 **Resolution Scaling**: Performance optimization for preview
- 📊 **Frame Counter**: Current frame and timecode display

## 🛠️ CLI Tools

Install the CLI tool for command-line rendering:

```bash
dotnet tool install -g Blazemotion.Cli
```

### Available Commands

**List compositions:**
```bash
blazemotion list --format table
```

**Render video:**
```bash
blazemotion render \
  --composition "MyVideo" \
  --out "output.mp4" \
  --fps 30 \
  --codec libx264 \
  --bitrate 8M
```

**Capture screenshot:**
```bash
blazemotion screenshot \
  --composition "MyVideo" \
  --frame 45 \
  --out "thumbnail.png"
```

**Export PNG sequence:**
```bash
blazemotion render \
  --composition "MyVideo" \
  --out "frames/frame_%04d.png" \
  --format png-sequence
```

### CLI Options

| Option | Description | Default |
|--------|-------------|---------|
| `--composition` | Name of composition to render | *(required)* |
| `--out` | Output file path | *(required)* |
| `--fps` | Frames per second | `30` |
| `--width` | Override composition width | *(composition default)* |
| `--height` | Override composition height | *(composition default)* |
| `--start` | Start frame | `0` |
| `--end` | End frame | *(composition duration)* |
| `--codec` | Video codec | `libx264` |
| `--bitrate` | Video bitrate | `8M` |
| `--audio` | Include audio | `true` |
| `--props` | JSON props for composition | `{}` |
| `--parallel` | Parallel processes | *(CPU cores)* |
| `--verbose` | Verbose logging | `false` |

## 🎨 Animation Examples

### Fade Animations

```csharp
// Simple fade in
var opacity = Interpolate.Value(frame, 0, 30, 0.0, 1.0);

// Fade in with easing
var opacity = Interpolate.Value(frame, 0, 30, 0.0, 1.0, Easing.EaseInOutCubic);

// Cross-fade between elements
var opacity1 = Interpolate.Value(frame, 0, 30, 1.0, 0.0);
var opacity2 = Interpolate.Value(frame, 30, 60, 0.0, 1.0);
```

### Transform Animations

```csharp
// Scale animation
var scale = Interpolate.Value(frame, 0, 30, 0.0, 1.0, Easing.EaseOutBack);
var style = $"transform: scale({scale});";

// Slide in from left
var x = Interpolate.Value(frame, 0, 30, -100, 0, Easing.EaseOutQuad);
var style = $"transform: translateX({x}px);";

// Rotation
var rotation = Interpolate.Value(frame, 0, 60, 0, 360);
var style = $"transform: rotate({rotation}deg);";
```

### Spring Animations

```csharp
// Bouncy entrance
var springConfig = new Spring.SpringConfig
{
    Damping = 0.7,
    Stiffness = 180,
    From = 0,
    To = 1
};

var time = (double)frame / fps;
var value = Spring.Calculate(time, springConfig);
```

### Color Animations

```csharp
// Color transitions
var color = Interpolate.Color(frame, 0, 60, "#ff0000", "#00ff00");

// Multi-stop gradients
var colors = new[] { "#ff0000", "#ffff00", "#00ff00", "#0000ff" };
var frames = new[] { 0.0, 20.0, 40.0, 60.0 };
// Implementation for multi-color interpolation
```

## 🖼️ Asset Management

### Image Assets

```razor
<ImageAsset Src="logo.png" 
           Width="200" 
           Height="100"
           ObjectFit="cover"
           Alt="Company Logo" />
```

### Video Assets

```razor
<VideoAsset Src="background.mp4" 
           StartFrom="30" 
           EndAt="90" 
           Volume="0.5"
           PlaybackRate="1.0"
           Loop="false" />
```

### Audio Assets

```razor
<AudioAsset Src="soundtrack.mp3" 
           Volume="0.8" 
           StartFrom="0"
           Loop="true" />
```

## 🎯 Advanced Features

### Custom Easing Functions

```csharp
// Create custom cubic bezier easing
var customEasing = Easing.CubicBezier(0.25, 0.1, 0.25, 1.0);
var value = Interpolate.Value(frame, 0, 30, 0, 100, customEasing);

// Custom mathematical easing
double CustomBounce(double t) 
{
    return Math.Abs(Math.Sin(t * Math.PI * 6)) * (1 - t);
}
```

### Dynamic Props

```razor
<Composition Name="DataViz" 
             Width="1920" 
             Height="1080" 
             Fps="30" 
             DurationInFrames="300"
             DefaultProps="@(new { Data = chartData, Title = "Sales Report" })">
    <DataVisualization />
</Composition>

@code {
    object[] chartData = { /* your data */ };
}
```

### Conditional Rendering

```razor
<Sequence From="0" DurationInFrames="@GetDynamicDuration()">
    @if (ShouldShowElement())
    {
        <ElementComponent />
    }
</Sequence>

@code {
    int GetDynamicDuration() => someCondition ? 60 : 120;
    bool ShouldShowElement() => FrameContext?.CurrentFrame > 30;
}
```

## 🚀 Rendering Options

### Server-Side Rendering (Recommended)

Requires FFmpeg installation:

```bash
# Ubuntu/Debian
sudo apt update && sudo apt install ffmpeg

# macOS
brew install ffmpeg

# Windows
# Download from https://ffmpeg.org/download.html
```

**Advantages:**
- High performance and quality
- Support for all codecs and formats
- Hardware acceleration available
- Suitable for production workflows

### Browser-Side Rendering

Uses WebCodecs API when available:

**Advantages:**
- No server dependencies
- Real-time preview
- Client-side processing

**Limitations:**
- Browser codec support varies
- Performance depends on client hardware
- Limited format options

## 📦 Project Structure

```
my-blazemotion-project/
├── Components/
│   ├── Compositions/
│   │   ├── IntroComposition.razor
│   │   ├── OutroComposition.razor
│   │   └── DataVisualization.razor
│   └── Shared/
│       └── AnimatedLogo.razor
├── Assets/
│   ├── images/
│   ├── videos/
│   └── audio/
├── wwwroot/
└── Program.cs
```

## 🔧 Configuration

### Service Configuration

```csharp
builder.Services.AddBlazemotionCore(options =>
{
    options.VideoDefaults.Width = 1920;
    options.VideoDefaults.Height = 1080;
    options.VideoDefaults.Fps = 30;
    options.Rendering.EnableServerRendering = true;
    options.Rendering.FfmpegPath = "/usr/local/bin/ffmpeg";
    options.EnablePerformanceLogging = true;
});
```

### Rendering Configuration

```csharp
services.Configure<BlazomotionRenderingOptions>(options =>
{
    options.DefaultOutputFormat = "mp4";
    options.DefaultVideoCodec = "libx264";
    options.DefaultAudioCodec = "aac";
    options.DefaultBitrate = "8M";
    options.MaxConcurrentJobs = Environment.ProcessorCount;
});
```

## 🧪 Testing

### Unit Testing

```csharp
[Test]
public void InterpolateValue_WithLinearEasing_ReturnsExpectedValue()
{
    var result = Interpolate.Value(15, 0, 30, 0, 100, Easing.Linear);
    Assert.AreEqual(50.0, result, 0.001);
}

[Test]  
public void Composition_WithValidParameters_CreatesCorrectVideoConfig()
{
    var config = new VideoConfig(1920, 1080, 30, 150);
    Assert.AreEqual(TimeSpan.FromSeconds(5), config.Duration);
}
```

### Component Testing with bUnit

```csharp
[Test]
public void Player_RendersWithCorrectDimensions()
{
    using var ctx = new TestContext();
    ctx.Services.AddBlazemotionCore();
    
    var component = ctx.RenderComponent<Player>(parameters => parameters
        .Add(p => p.Width, 1920)
        .Add(p => p.Height, 1080));
    
    var viewport = component.Find(".blazemotion-player-viewport");
    Assert.Contains("width: 1920px", viewport.GetAttribute("style"));
}
```

## 🤝 Contributing

We welcome contributions! Please see our [Contributing Guide](CONTRIBUTING.md) for details.

### Development Setup

1. **Prerequisites:**
   - .NET 9 SDK
   - Node.js (for documentation)
   - FFmpeg (for rendering tests)

2. **Clone and build:**
   ```bash
   git clone https://github.com/blazemotion/blazemotion.git
   cd blazemotion
   dotnet restore
   dotnet build
   ```

3. **Run tests:**
   ```bash
   dotnet test
   ```

4. **Run demo:**
   ```bash
   dotnet run --project samples/Blazemotion.Demo
   ```

## 📚 Documentation

- [**API Documentation**](https://blazemotion.github.io/blazemotion/api/)
- [**Getting Started Guide**](https://blazemotion.github.io/blazemotion/guides/getting-started)
- [**Animation Cookbook**](https://blazemotion.github.io/blazemotion/guides/animations)
- [**CLI Reference**](https://blazemotion.github.io/blazemotion/cli/)
- [**Examples**](https://blazemotion.github.io/blazemotion/examples/)

## 🛣️ Roadmap

### Version 0.2.0
- [ ] Advanced video effects and filters
- [ ] 3D transformations and perspective
- [ ] Particle systems
- [ ] Audio waveform visualization

### Version 0.3.0  
- [ ] Timeline editor UI
- [ ] Template system
- [ ] Export presets
- [ ] Performance profiler

### Version 1.0.0
- [ ] Stable API
- [ ] Production deployment guides
- [ ] Enterprise features
- [ ] Cloud rendering service

## 🔗 Ecosystem

- **[Blazemotion Templates](https://github.com/blazemotion/templates)** - Project templates and starter kits
- **[Blazemotion Extensions](https://github.com/blazemotion/extensions)** - Community extensions and plugins
- **[Blazemotion Examples](https://github.com/blazemotion/examples)** - Comprehensive example gallery

## 🆚 Comparison

| Feature | Blazemotion | React Remotion | After Effects |
|---------|-------------|----------------|---------------|
| **Language** | C# / Razor | JavaScript / JSX | Visual Scripting |
| **Performance** | High (Native .NET) | Good (V8) | High (Native) |
| **Learning Curve** | Low (for .NET devs) | Low (for React devs) | High |
| **Programmatic** | ✅ Full | ✅ Full | ❌ Limited |
| **Version Control** | ✅ Git-friendly | ✅ Git-friendly | ❌ Binary files |
| **Automation** | ✅ CLI + APIs | ✅ CLI + APIs | ❌ Limited |
| **Cost** | 🆓 Free | 🆓 Free | 💰 Subscription |

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Inspired by [Remotion](https://remotion.dev) and the amazing React video community
- Built with [Blazor](https://blazor.net) and the .NET ecosystem
- Thanks to all [contributors](https://github.com/blazemotion/blazemotion/graphs/contributors)

## 📞 Support

- 🐛 **Bug Reports**: [GitHub Issues](https://github.com/blazemotion/blazemotion/issues)
- 💬 **Discussions**: [GitHub Discussions](https://github.com/blazemotion/blazemotion/discussions)  
- 📖 **Documentation**: [blazemotion.github.io](https://blazemotion.github.io/blazemotion)
- 🐦 **Twitter**: [@BlazomotionDev](https://twitter.com/BlazomotionDev)

---

**Made with ❤️ by the Blazemotion community**
