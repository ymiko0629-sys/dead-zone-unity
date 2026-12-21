using UnityEngine;

public class AndroidQualitySettings : MonoBehaviour
{
    [Range(0, 4)] public int qualityPreset = 2;
    public int targetFps = 60;
    public bool useDynamicResolution = true;

    private void Awake()
    {
        ApplySettings();
    }

    public void SetQualityPreset(int preset)
    {
        qualityPreset = Mathf.Clamp(preset, 0, 4);
        ApplySettings();
    }

    public void SetTargetFps(int fps)
    {
        targetFps = Mathf.Clamp(fps, 30, 120);
        Application.targetFrameRate = targetFps;
    }

    public void ApplySettings()
    {
        QualitySettings.SetQualityLevel(qualityPreset, true);
        Application.targetFrameRate = Mathf.Clamp(targetFps, 30, 120);
        QualitySettings.vSyncCount = 0;

        if (useDynamicResolution)
        {
            ScalableBufferManager.ResizeBuffers(0.85f, 0.85f);
        }
    }
}
