#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class AndroidBuildSetup
{
    private const string MainScenePath = "Assets/BunkerPrototype/Scenes/MainMenu.unity";
    private const string BuildPath = "Builds/Android/DeadZone.apk";
    private const string PackageName = "com.indie.deadzone";

    [InitializeOnLoadMethod]
    private static void EnsureCloudBuildScene()
    {
        // Cloud Build does not execute MenuItem commands. Ensure the project has
        // a real scene and a persisted build-settings entry before the build starts.
        EnsureSceneAndBuildSettings();
    }

    private static void EnsureSceneAndBuildSettings()
    {
        EnsureFolders();

        if (!File.Exists(MainScenePath))
        {
            Debug.LogError("Сохранённая стартовая сцена отсутствует: " + MainScenePath + ". Создание сцены во время InitializeOnLoad запрещено Unity.");
            return;
        }

        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        bool registered = false;
        foreach (EditorBuildSettingsScene scene in scenes)
        {
            if (scene.path == MainScenePath && scene.enabled)
            {
                registered = true;
                break;
            }
        }

        if (!registered)
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(MainScenePath, true)
            };
            AssetDatabase.SaveAssets();
            Debug.Log("Стартовая сцена добавлена в EditorBuildSettings: " + MainScenePath);
        }
    }

    [MenuItem("Мёртвая Зона/1. Создать стартовую сцену")]
    public static void CreateMainScene()
    {
        EnsureFolders();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject menu = new GameObject("MainMenu");
        menu.AddComponent<MainMenuUI>();

        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        EditorSceneManager.SaveScene(scene, MainScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MainScenePath, true)
        };

        Debug.Log("Стартовая сцена создана: " + MainScenePath);
        Selection.activeGameObject = menu;
    }

    [MenuItem("Мёртвая Зона/2. Настроить Android")]
    public static void ConfigureAndroid()
    {
        PlayerSettings.applicationIdentifier = PackageName;
        PlayerSettings.productName = "Мёртвая Зона";
        PlayerSettings.companyName = "Independent Zone Studio";
        PlayerSettings.bundleVersion = "0.5.0";

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;

        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;

        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        EditorUserBuildSettings.development = false;
        EditorUserBuildSettings.connectProfiler = false;
        EditorUserBuildSettings.buildWithDeepProfilingSupport = false;

        ConfigureTextures();
        AssetDatabase.SaveAssets();
        Debug.Log("Android настроен: IL2CPP, ARM64, min SDK 26, Gradle.");
    }

    [MenuItem("Мёртвая Зона/3. Собрать APK")]
    public static void BuildApk()
    {
        EnsureFolders();
        if (!File.Exists(MainScenePath)) CreateMainScene();
        ConfigureAndroid();

        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        string absolutePath = Path.GetFullPath(BuildPath);
        Directory.CreateDirectory(Path.GetDirectoryName(absolutePath));

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { MainScenePath },
            locationPathName = absolutePath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded)
        {
            Debug.Log("APK готов: " + absolutePath + " (" + report.summary.totalSize + " bytes)");
        }
        else
        {
            throw new System.Exception("Сборка APK завершилась с ошибкой: " + report.summary.result);
        }
    }

    private static void ConfigureTextures()
    {
        string textureFolder = "Assets/BunkerPrototype/Resources/Textures";
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { textureFolder });
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            importer.textureType = TextureImporterType.Default;
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = 1024;
            importer.mipmapEnabled = true;
            importer.textureCompression = TextureImporterCompression.Compressed;
            importer.SaveAndReimport();
        }
    }

    private static void EnsureFolders()
    {
        Directory.CreateDirectory("Assets/BunkerPrototype/Scenes");
        Directory.CreateDirectory("Builds/Android");
    }
}
#endif
