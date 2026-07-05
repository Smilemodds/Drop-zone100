using UnityEngine;

/// <summary>
/// Configuration for DROP ZONE loading screen
/// Centralized branding and visual settings
/// </summary>
[CreateAssetMenu(fileName = "LoadingScreenConfig", menuName = "DROP ZONE/Loading Screen Config")]
public class LoadingScreenConfig : ScriptableObject
{
    [Header("Branding")]
    public string studioName = "SMILEY STUDIOS";
    public string gameName = "DROP ZONE";
    public string gameVersion = "v1.0.0";

    [Header("Visual Settings")]
    public Color primaryColor = new Color(0.87f, 0.31f, 0.06f, 1f); // Orange (#DF4F0F)
    public Color accentColor = new Color(1f, 0.84f, 0.42f, 1f);    // Golden yellow
    public Color backgroundColor = new Color(0.06f, 0.04f, 0.04f, 1f); // Dark sepia

    [Header("Animation Timing")]
    public float introAnimationDuration = 0.8f;
    public float progressSmoothSpeed = 3f;
    public float phaseTextChangeInterval = 3.5f;
    public float completionAnimationDuration = 0.5f;

    [Header("Scene Loading")]
    public string targetSceneName = "GameScene";

    [Header("Audio")]
    public bool playAmbientSound = true;
    public bool playSoundOnCompletion = true;

    [TextArea(4, 6)]
    public string[] loadingTips = new string[]
    {
        "Tip: Equip multiple weapons before engaging.",
        "Tip: Stay inside the safe zone to avoid damage.",
        "Tip: Use headphones for better audio cues.",
        "Tip: Loot buildings for rare equipment.",
        "Tip: Use vehicles to travel faster.",
        "Tip: Squad play increases survival chances."
    };
}
