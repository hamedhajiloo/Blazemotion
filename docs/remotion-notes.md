# Remotion to Blazemotion Concept Mapping

This document maps core concepts from React's Remotion library to our Blazor implementation.

## Core Concepts Mapping

### 1. Composition
**Remotion (React):**
```jsx
import { Composition } from "remotion";

<Composition
  id="MyVideo"
  component={MyVideoComponent}
  durationInFrames={150}
  fps={30}
  width={1920}
  height={1080}
  defaultProps={{ title: "Hello World" }}
/>
```

**Blazemotion (Blazor):**
```razor
<Composition Name="MyVideo" 
             Component="typeof(MyVideoComponent)"
             DurationInFrames="150" 
             Fps="30" 
             Width="1920" 
             Height="1080"
             DefaultProps="@(new { Title = "Hello World" })">
    <MyVideoComponent />
</Composition>
```

### 2. Frame Context and Hooks
**Remotion (React):**
```jsx
import { useCurrentFrame, useVideoConfig } from "remotion";

const MyComponent = () => {
  const frame = useCurrentFrame();
  const { fps, durationInFrames, width, height } = useVideoConfig();
  
  const opacity = interpolate(frame, [0, 30], [0, 1], {
    extrapolateLeft: "clamp",
    extrapolateRight: "clamp",
  });
  
  return <div style={{ opacity }}>Frame: {frame}</div>;
};
```

**Blazemotion (Blazor):**
```razor
@inject IFrameContext FrameContext

@{
    var frame = FrameContext.CurrentFrame;
    var config = FrameContext.VideoConfig;
    
    var opacity = Interpolate.Value(frame, new[] { 0.0, 30.0 }, new[] { 0.0, 1.0 }, 
        Easing.Linear, Clamp.Both);
}

<div style="opacity: @opacity">Frame: @frame</div>
```

### 3. Sequence
**Remotion (React):**
```jsx
import { Sequence } from "remotion";

<Sequence from={30} durationInFrames={60}>
  <MyComponent />
</Sequence>
```

**Blazemotion (Blazor):**
```razor
<Sequence From="30" DurationInFrames="60">
    <MyComponent />
</Sequence>
```

### 4. Interpolation
**Remotion (React):**
```jsx
import { interpolate } from "remotion";

const scale = interpolate(frame, [0, 30, 60], [1, 1.5, 1], {
  easing: Easing.bezier(0.25, 0.1, 0.25, 1),
});
```

**Blazemotion (Blazor):**
```csharp
var scale = Interpolate.Value(frame, 
    new[] { 0.0, 30.0, 60.0 }, 
    new[] { 1.0, 1.5, 1.0 }, 
    Easing.CubicBezier(0.25, 0.1, 0.25, 1));
```

### 5. Assets
**Remotion (React):**
```jsx
import { Video, Audio, Img } from "remotion";

<Video src="video.mp4" startFrom={30} endAt={90} />
<Audio src="audio.mp3" volume={0.5} />
<Img src="image.jpg" />
```

**Blazemotion (Blazor):**
```razor
<VideoAsset Src="video.mp4" StartFrom="30" EndAt="90" />
<AudioAsset Src="audio.mp3" Volume="0.5" />
<ImageAsset Src="image.jpg" />
```

### 6. Player
**Remotion (React):**
```jsx
import { Player } from "@remotion/player";

<Player
  component={MyComposition}
  durationInFrames={150}
  compositionWidth={1920}
  compositionHeight={1080}
  fps={30}
  controls
  loop
/>
```

**Blazemotion (Blazor):**
```razor
<Player CompositionName="MyComposition"
        DurationInFrames="150"
        Width="1920"
        Height="1080"
        Fps="30"
        ShowControls="true"
        Loop="true" />
```

## Key Differences and Adaptations

### 1. Component Architecture
- **Remotion**: Uses React functional components with hooks
- **Blazemotion**: Uses Blazor components with dependency injection and cascading parameters

### 2. State Management
- **Remotion**: Relies on React's state and effect system
- **Blazemotion**: Uses Blazor's component lifecycle and `StateHasChanged()`

### 3. Frame Updates
- **Remotion**: Uses React's rendering cycle
- **Blazemotion**: Uses `Timer` or `requestAnimationFrame` via IJSRuntime for smooth playback

### 4. Type Safety
- **Remotion**: TypeScript for compile-time safety
- **Blazemotion**: C# with nullable reference types and strong typing

### 5. Dependency Injection
- **Remotion**: Uses React context and providers
- **Blazemotion**: Uses .NET's built-in DI container

## Limitations in Blazor Context

### 1. Browser APIs
- Some WebCodecs APIs may not be available in all browsers
- Canvas operations might be slower than direct React manipulation
- Audio processing capabilities are more limited

### 2. Rendering Performance
- Blazor's SignalR updates might introduce latency in Server-side scenarios
- WASM has some performance overhead compared to native JavaScript

### 3. FFmpeg Integration
- Server-side rendering requires FFmpeg installation
- Cross-platform deployment considerations
- Binary licensing and distribution

## Implementation Strategy

### Phase 1: Core Framework
1. `IFrameContext` service and cascading parameters
2. Basic `Composition` and `Sequence` components
3. `Interpolate` and `Easing` utilities
4. Simple Canvas-based preview player

### Phase 2: Asset Management
1. `VideoAsset`, `AudioAsset`, `ImageAsset` components
2. Preloading and caching mechanisms
3. Resource management and cleanup

### Phase 3: Advanced Rendering
1. Server-side FFmpeg integration
2. WebCodecs browser rendering
3. Export formats (MP4, WebM, GIF, PNG sequence)

### Phase 4: Developer Experience
1. CLI tool for rendering
2. Visual Studio integration
3. Debugging and profiling tools

### Phase 5: Performance & Polish
1. Optimization for large compositions
2. Memory management
3. Production deployment guides
