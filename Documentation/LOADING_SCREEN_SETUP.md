# DROP ZONE Loading Screen Setup Guide

**Studio:** SMILEY STUDIOS  
**Game:** DROP ZONE  
**Version:** 1.0.0

## Overview
This guide walks you through setting up the stylish DROP ZONE loading screen with the iconic soldier silhouette and orange sunset aesthetic.

## Features
- **Circular progress ring** with smooth animation
- **Dynamic phase text** that rotates through loading stages
- **Icon scaling & glow effects** on completion
- **Configurable branding** via ScriptableObject
- **Mobile-optimized** animations and shader
- **Full async scene loading** with shader warmup

## Quick Setup (5 minutes)

### Step 1: Import Files
1. Copy the following to your Unity project:
   - `Assets/Scripts/UI/LoadingController.cs`
   - `Assets/Scripts/UI/LoadingScreenConfig.cs`
   - `Assets/UI/Materials/ProgressRingShader.shader`
   - `Assets/Prefabs/UI/LoadingScreen.prefab` (create this next)

### Step 2: Create Loading Scene
1. Create a new scene: `Scenes/Loading.unity`
2. Create a Canvas (Screen Space - Overlay)
3. Set canvas background to dark sepia: `#0F0B09`

### Step 3: Build UI Hierarchy
Under the Canvas, create this structure:

```
Canvas
├── Background (Image) → stretch to fill
├── Center Panel (Panel)
│   ├── GameIcon (Image) → assign your DROP ZONE icon sprite
│   ├── ProgressRing (Image) → set to Radial360 Fill
│   ├── StudioText (TextMeshPro) → "SMILEY STUDIOS Presents"
│   ├── GameTitle (TextMeshPro) → "DROP ZONE"
│   ├── PhaseText (TextMeshPro) → starts with loading phase
│   └── PercentText (TextMeshPro) → progress percentage
└── Footer (TextMeshPro) → version/region info
```

### Step 4: Configure Components
1. Add `LoadingController` script to Canvas
2. Assign UI elements to the public fields:
   - **gameIcon** → your DROP ZONE icon Image
   - **circularProgressRing** → the Radial360 Fill Image
   - **percentText**, **phaseText**, **studioText**, **gameTitle** → TextMeshPro references
3. Set **targetScene** = your gameplay scene name (e.g., "GameScene")

### Step 5: Configure Loading Screen Asset
1. Create a new `LoadingScreenConfig` (Right-click > Create > DROP ZONE > Loading Screen Config)
2. Adjust colors, timings, and tips as needed
3. Reference this config in `LoadingController` if you want to use it (optional; hardcoded defaults work fine)

### Step 6: Setup Game Scene
1. Ensure your main gameplay scene has a name matching **targetScene** in LoadingController
2. Test loading: Load the Loading scene, it should async-load your game scene

## Visual Customization

### Colors (in LoadingController or LoadingScreenConfig)
- **Primary (Orange)**: `#DF4F0F` (0.87, 0.31, 0.06)
- **Accent (Golden)**: `#FFD36A` (1.0, 0.84, 0.42)
- **Background (Dark Sepia)**: `#0F0B09` (0.06, 0.04, 0.04)

### Icon Setup
- Use the supplied image (Image 1: soldier silhouette at sunset)
- Recommended size: 1024×1024 PNG
- Export variants: 512, 256, 128 for different devices
- Use compression: ASTC (iOS/Android)

### Progress Ring
- Use a radial gradient sprite or apply the `ProgressRingShader` for dynamic glow
- Alternative: UI Image with Radial360 Fill method (simpler, no custom shader needed)

## Animation Timeline

1. **Intro (0–0.8s)**
   - Icon fades in + subtle scale-up
   - Studio text slides in

2. **Progress Phase (0.8s–completion)**
   - Ring animates clockwise
   - Phase text rotates every 3.5 seconds
   - Percentage updates smoothly

3. **Completion (final 0.5s)**
   - Ring flashes golden glow
   - Icon scales up slightly
   - Transitions to gameplay

## Performance Notes

- **Shader Warmup**: Uncomment `Shader.WarmupAllShaders()` in `WarmupShaders()` if shaders are compiling on first frame. Note: may add latency on first load.
- **Addressables**: For remote asset loading, replace `SceneManager.LoadSceneAsync()` with `Addressables.LoadSceneAsync()`.
- **Low-End Devices**: Disable shader effects (use simple UI images instead).
- **Memory**: Test on target devices; low-end phones may need smaller icon/texture variants.

## Audio (Optional)

To add sound:
1. Create an AudioSource on the Canvas GameObject
2. Assign intro sting + ambient loop + completion sound
3. Play in `Start()` and `PlayCompletionSequence()`

Example:
```csharp
AudioSource audioSource = GetComponent<AudioSource>();
audioSource.PlayOneShot(introStingSFX, 0.8f);
```

## Troubleshooting

| Issue | Solution |
|-------|----------|
| Loading screen freezes | Ensure `SceneManager.LoadSceneAsync()` target scene exists |
| Progress ring doesn't animate | Check that `circularProgressRing.fillAmount` is being set |
| Icon not visible | Assign Image 1 sprite to `gameIcon` field |
| Text looks pixelated | Ensure TextMeshPro font has proper resolution |
| Long load times | Pre-warm shaders or use Addressables for streaming |

## Advanced: Using Addressables for Remote Assets

If you want to download game assets on demand:

```csharp
// Replace SceneManager.LoadSceneAsync with:
var sceneHandle = Addressables.LoadSceneAsync(targetScene, LoadSceneMode.Single, false);
while (!sceneHandle.IsDone)
{
    targetProgress = sceneHandle.PercentComplete;
    yield return null;
}
sceneHandle.Result.ActivateScene();
```

## Deployment Checklist

- [ ] Loading scene is added to Build Settings
- [ ] Game scene is added to Build Settings (after Loading)
- [ ] Icon sprite is assigned to gameIcon Image
- [ ] Progress ring is configured (Image with Radial360 Fill)
- [ ] All TextMeshPro fields are bound
- [ ] Target scene name matches in LoadingController
- [ ] Tested on target devices (mobile phones, tablets)
- [ ] Audio (if used) is assigned and tested
- [ ] Branding text is correct (SMILEY STUDIOS, DROP ZONE)

## Next Steps

1. **Customize Tips**: Edit `loadingTips` array in `LoadingScreenConfig` with your game tips
2. **Add Particles**: Create a subtle dust/ember particle system for atmosphere
3. **Integrate Analytics**: Log load times per device/region
4. **A/B Test**: Try different animations and measure perceived load time

---

**Questions?** Refer to Unity's SceneManager documentation or the inline code comments in `LoadingController.cs`.
