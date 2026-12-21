using UnityEngine;

public static class GameSettings
{
    private const string KeyQuality = "bp_quality";
    private const string KeyFps = "bp_fps";
    private const string KeySens = "bp_sensitivity";
    private const string KeyVolume = "bp_volume";

    private static bool loaded;

    public static int QualityPreset = 2;
    public static int TargetFps = 60;
    public static float LookSensitivity = 1f;
    public static float MasterVolume = 1f;

    public static void Load()
    {
        if (loaded) return;
        loaded = true;
        QualityPreset = Mathf.Clamp(PlayerPrefs.GetInt(KeyQuality, 2), 0, 4);
        TargetFps = Mathf.Clamp(PlayerPrefs.GetInt(KeyFps, 60), 30, 120);
        LookSensitivity = Mathf.Clamp(PlayerPrefs.GetFloat(KeySens, 1f), 0.5f, 2f);
        MasterVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyVolume, 1f));
    }

    public static void Save()
    {
        PlayerPrefs.SetInt(KeyQuality, QualityPreset);
        PlayerPrefs.SetInt(KeyFps, TargetFps);
        PlayerPrefs.SetFloat(KeySens, LookSensitivity);
        PlayerPrefs.SetFloat(KeyVolume, MasterVolume);
        PlayerPrefs.Save();
    }

    public static void ResetToDefaults()
    {
        QualityPreset = 2;
        TargetFps = 60;
        LookSensitivity = 1f;
        MasterVolume = 1f;
    }
}

public static class QualityInfo
{
    public static readonly string[] Names = { "Очень низкое", "Низкое", "Среднее", "Высокое", "Ультра" };
    public static readonly int[] FpsOptions = { 30, 45, 60, 90, 120 };

    public static int NearestFpsIndex(int fps)
    {
        int best = 0;
        int bestDiff = int.MaxValue;
        for (int i = 0; i < FpsOptions.Length; i++)
        {
            int diff = Mathf.Abs(FpsOptions[i] - fps);
            if (diff < bestDiff)
            {
                bestDiff = diff;
                best = i;
            }
        }
        return best;
    }
}
