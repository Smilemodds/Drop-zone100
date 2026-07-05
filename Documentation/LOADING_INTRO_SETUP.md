# DROP ZONE Loading & Intro System Setup Guide

**Studio:** SMILEY STUDIOS  
**Game:** DROP ZONE  
**Version:** 1.0.0

## Overview

This guide covers the complete setup for DROP ZONE's loading screen and intro cinematic system. The flow is:

```
Splash Screen (2s) → Loading Screen (3-5s) → Intro (30-45s) → Main Menu
```

## Scene Structure

### 1. Splash Scene (`Splash.unity`)
- SMILEY STUDIOS logo fade-in/out
- Duration: 2 seconds
- Transitions to: Loading Scene

### 2. Loading Scene (`Loading.unity`)
- Stylish progress ring animation
- Dynamic phase text
- Preloads next scene asynchronously
- Duration: 3-5 seconds
- Transitions to: Intro Scene

### 3. Intro Scene (`Intro.unity`)
- Cinematic narrative sequence
- Background imagery
- Text overlays with fade effects
- Skip button available
- Duration: 30-45 seconds
- Transitions to: Main Menu

### 4. Main Menu Scene (`MainMenu.unity`)
- Play button
- Settings menu
- Credits
- Exit button
- Transitions to: Gameplay or other menus

## Quick Setup (20 minutes)

### Step 1: Create Scene Hierarchy

1. Create 4 new scenes in `Assets/Scenes/`:
   - `Splash.unity`
   - `Loading.unity`
   - `Intro.unity`
   - `MainMenu.unity`

2. Add scenes to **Build Settings** → Scenes in Build:
   - Index 0: Splash
   - Index 1: Loading
   - Index 2: Intro
   - Index 3: MainMenu
   - Index 4+: Gameplay scenes

### Step 2: Setup Splash Scene

1. Create Canvas (Screen Space - Overlay)
2. Add Image component → assign SMILEY STUDIOS logo
3. Add `SplashScreenController` script to Canvas
4. Assign:
   - **splashImage**: Canvas Image
   - **displayDuration**: 2
   - **fadeDuration**: 0.5
   - **nextScene**: "Loading"

### Step 3: Setup Loading Scene

1. Create Canvas (Screen Space - Overlay)
2. Set Canvas background color to dark sepia: `#0F0B09`
3. Create UI hierarchy:
   ```
   Canvas
   ├── Background (Image)
   ├── Center Panel (Panel)
   │   ├── GameIcon (Image) → assign DROP ZONE icon (Image 2)
   │   ├── ProgressRing (Image) → set to Radial360 Fill
   │   ├── StudioText (TextMeshPro) → "SMILEY STUDIOS Presents"
   │   ├── GameTitle (TextMeshPro) → "DROP ZONE"
   │   ├── PhaseText (TextMeshPro) → loading phases
   │   └── PercentText (TextMeshPro) → progress %
   ```
4. Add `LoadingScreenController` script to Canvas
5. Assign all UI references
6. Set **targetScene**: "Intro"

### Step 4: Setup Intro Scene

1. Create Canvas (Screen Space - Overlay)
2. Add `CanvasGroup` component to Canvas
3. Create UI elements:
   ```
   Canvas
   ├── BackgroundImage (Image) → orange/red sunset
   ├── IntroText (TextMeshPro) → centered, large
   │   └── Add CanvasGroup component
   └── SkipButton (Button) → "Skip" (optional)
   ```
4. Add `IntroController` script to Canvas
5. Assign:
   - **introCanvasGroup**: Canvas CanvasGroup
   - **introText**: IntroText TextMeshPro
   - **backgroundImage**: BackgroundImage
   - **skipButton**: SkipButton
   - **nextScene**: "MainMenu"

### Step 5: Setup Main Menu Scene

1. Create Canvas (Screen Space - Overlay)
2. Create UI hierarchy:
   ```
   Canvas
   ├── TitlePanel
   │   ├── StudioText (TextMeshPro) → "SMILEY STUDIOS"
   │   ├── GameTitle (TextMeshPro) → "DROP ZONE"
   │   └── VersionText (TextMeshPro) → "v1.0.0 - ALPHA"
   ├── MainMenuPanel
   │   ├── PlayButton (Button) → "PLAY"
   │   ├── SettingsButton (Button) → "SETTINGS"
   │   ├── CreditsButton (Button) → "CREDITS"
   │   └── ExitButton (Button) → "EXIT"
   ├── SettingsPanel (inactive)
   │   ├── VolumeSlider (Slider)
   │   └── BackButton (Button)
   └── CreditsPanel (inactive)
       └── CreditsText (TextMeshPro)
   ```
3. Add `MainMenuController` script to Canvas
4. Assign all button and panel references
5. Set **gameplayScene**: Your gameplay scene name

## Color Palette (DROP ZONE Branding)

- **Primary Orange**: `#DF4F0F` (0.87, 0.31, 0.06)
- **Accent Golden**: `#FFD36A` (1.0, 0.84, 0.42)
- **Dark Sepia**: `#0F0B09` (0.06, 0.04, 0.04)
- **Text White**: `#FFFFFF`

## Customization

### Change Intro Text

Edit `IntroController.introSteps` in Inspector:

```
Intro Step 0: "YEAR 2084" (3s)
Intro Step 1: "THE WORLD IS DIVIDED" (3s)
Intro Step 2: "RESOURCES ARE SCARCE" (3s)
Intro Step 3: "ONLY THE STRONGEST SURVIVE" (3s)
Intro Step 4: "WELCOME TO THE DROP ZONE" (4s)
```

### Change Loading Phases

Edit `LoadingScreenController.loadingPhases` array:

```csharp
private string[] loadingPhases = new string[]
{
    "Custom Phase 1",
    "Custom Phase 2",
    "Custom Phase 3",
};
```

### Adjust Timing

**Splash Screen:**
- `displayDuration`: How long to show logo (default 2s)
- `fadeDuration`: Fade speed (default 0.5s)

**Loading Screen:**
- `progressSmoothSpeed`: Ring animation speed (default 3)
- `phaseChangeInterval`: Text rotation speed (default 3s)

**Intro:**
- `fadeDuration`: Text fade speed (default 1s)
- Each `IntroStep.duration`: How long text shows

## UI Asset Requirements

- **SMILEY STUDIOS Logo**: 512x512 PNG (for splash)
- **DROP ZONE Icon**: 1024x1024 PNG (for loading, use Image 2)
- **Background Image**: 1080x1920 PNG (for intro, optional)
- **Progress Ring**: Radial gradient sprite, 512x512

## Scene Flow Diagram

```
┌──────────────┐
│   Splash     │ (2s)
│   Fade In    │
└──────┬───────┘
       │
       ▼
┌──────────────┐
│  Loading     │ (3-5s)
│  Progress    │
└──────┬───────┘
       │
       ▼
┌──────────────┐
│   Intro      │ (30-45s)
│  Cinematic   │ [Skip available]
└──────┬───────┘
       │
       ▼
┌──────────────┐
│  Main Menu   │
│  [Play]      │
│  [Settings]  │
│  [Credits]   │
│  [Exit]      │
└──────┬───────┘
       │
       ├─► Play → GameScene
       ├─► Settings → Settings Panel
       ├─► Credits → Credits Panel
       └─► Exit → Quit Game
```

## Audio Setup (Optional)

### Audio Files Needed

1. **SplashSting** (0.5s)
   - Short studio logo sound
   - Play in `SplashScreenController.Start()`

2. **IntroMusic** (45s)
   - Cinematic background music
   - Play in `IntroController.Start()`

3. **MenuMusic** (looping)
   - Main menu background
   - Play in `MainMenuController.Start()`

### Implementation

```csharp
// In SplashScreenController
public AudioClip splashSting;

void Start()
{
    AudioSource.PlayClipAtPoint(splashSting, Vector3.zero);
    StartCoroutine(PlaySplashSequence());
}
```

## Testing Checklist

- [ ] Splash scene displays for 2 seconds
- [ ] Loading scene shows progress animation
- [ ] Intro text fades in/out smoothly
- [ ] Skip button works in intro
- [ ] Main menu buttons respond
- [ ] Play button loads gameplay
- [ ] Volume slider affects audio
- [ ] Exit button closes game
- [ ] All scenes transition smoothly
- [ ] Tested on mobile device (not just editor)

## Deployment Checklist

- [ ] All 4 scenes added to Build Settings
- [ ] Scene indices correct (0-3)
- [ ] All UI references assigned
- [ ] Branding colors applied
- [ ] Audio files imported (optional)
- [ ] TextMeshPro fonts included
- [ ] BUILD test on PC
- [ ] DEPLOY to mobile

## Troubleshooting

| Issue | Cause | Solution |
|-------|-------|----------|
| Scenes won't load | Not in Build Settings | Add all scenes to Build Settings |
| Progress ring frozen | fillAmount not updating | Check circularProgressRing assignment |
| Text won't show | TextMeshPro not installed | Import TextMeshPro essentials |
| Skip button not working | Callback not assigned | Reassign skipButton in inspector |
| Audio not playing | Audio files missing | Add audio clips to scripts |

## Performance Notes

- **Splash:** ~1MB (just a logo image)
- **Loading:** ~5-10MB (preloads game assets asynchronously)
- **Intro:** ~10-20MB (background image + text)
- **Menu:** ~5MB (UI assets)

**Total First-Load Time:** ~10-15 seconds on 4G

## Next Steps

1. ✅ Create all 4 scenes
2. ✅ Add scripts to each scene
3. ✅ Assign UI references
4. ✅ Import audio (optional)
5. ✅ Test scene flow
6. ✅ Build and deploy
7. 📊 Add analytics tracking
8. 🎨 Add particle effects
9. 🎬 Add video intro (advanced)
10. 📱 Optimize for low-end devices

---

**Made by SMILEY STUDIOS for DROP ZONE**
