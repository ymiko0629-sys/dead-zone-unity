using UnityEngine;

public static class BunkerGameLauncher
{
    public static PlayerProfile Current { get; set; }
    public static bool IsRunning { get; private set; }

    public static void Launch(PlayerProfile profile)
    {
        if (IsRunning) return;
        IsRunning = true;
        Current = profile ?? new PlayerProfile();

        GameSettings.Load();
        AudioListener.volume = GameSettings.MasterVolume;

        GameObject systems = new GameObject("GameSystems");
        MobileControls controls = systems.AddComponent<MobileControls>();
        AndroidQualitySettings quality = systems.AddComponent<AndroidQualitySettings>();
        systems.AddComponent<NpcServiceUI>();
        quality.qualityPreset = GameSettings.QualityPreset;
        quality.targetFps = GameSettings.TargetFps;
        quality.ApplySettings();

        controls.touchLookSensitivity = 0.1f * GameSettings.LookSensitivity;
        controls.OnCycleQuality += () =>
        {
            quality.SetQualityPreset((quality.qualityPreset + 1) % QualityInfo.Names.Length);
            GameSettings.QualityPreset = quality.qualityPreset;
            GameSettings.Save();
            ToastUI.Show("Качество: " + QualityInfo.Names[quality.qualityPreset], 2f);
        };

        GameObject bootstrapObject = new GameObject("BunkerBootstrap");
        BunkerSceneBootstrap scene = bootstrapObject.AddComponent<BunkerSceneBootstrap>();
        scene.buildOnStart = false;
        scene.hideOtherCameras = true;
        scene.Build();

        PlayerInteractor interactor = Object.FindObjectOfType<PlayerInteractor>();
        if (interactor != null) interactor.OnInteracted = HandleInteraction;

        ToastUI.Show("Добро пожаловать в бункер, " + Current.playerName + ".\nСложность: " +
                     DifficultyInfo.Name(Current.difficulty) + "  •  предметов: " + Current.TotalCount, 4.5f);
    }

    private static void HandleInteraction(Interactable target)
    {
        if (target == null) return;

        if (target.kind == InteractableKind.Bed)
        {
            ProfileSave.Save(Current);
            ToastUI.Show("Прогресс сохранён.", 2.5f);
        }
        else if (target.kind == InteractableKind.RaidDoor)
        {
            ToastUI.Show("Сначала выбери маршрут у проводника.", 3f);
        }
    }
}
