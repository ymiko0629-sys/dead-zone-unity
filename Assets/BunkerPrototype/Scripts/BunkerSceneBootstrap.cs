using UnityEngine;

public class BunkerSceneBootstrap : MonoBehaviour
{
    public bool buildOnStart = true;
    public bool buildLighting = true;
    public bool hideOtherCameras = true;
    public bool spawnNpcs = true;
    public bool buildPlayerVisual = true;

    private void Start()
    {
        if (buildOnStart) Build();
    }

    [ContextMenu("Build Prototype Scene")]
    public void Build()
    {
        if (hideOtherCameras && Camera.main != null && Camera.main.GetComponentInParent<MobilePlayerController>() == null)
        {
            Camera.main.gameObject.SetActive(false);
        }

        CreatePlayer();
        if (buildLighting) CreateLighting();
        CreateBunker();
    }

    private void CreateBunker()
    {
        Material concrete = BunkerMaterialLibrary.Create("concrete_wall", new Color(0.32f, 0.34f, 0.33f), 0f, 0.08f, new Vector2(2.2f, 2.2f));
        Material metal = BunkerMaterialLibrary.Create("rusted_metal", new Color(0.22f, 0.23f, 0.24f), 0.65f, 0.35f, new Vector2(2.5f, 2.5f));
        Material floor = BunkerMaterialLibrary.Create("metal_floor", new Color(0.22f, 0.23f, 0.24f), 0.8f, 0.45f, new Vector2(2.0f, 2.0f));
        Material pipe = BunkerMaterialLibrary.Create("painted_pipe", new Color(0.19f, 0.22f, 0.20f), 0.35f, 0.25f, new Vector2(1.2f, 3.0f));
        Material wood = BunkerMaterialLibrary.Create("dark_wood", new Color(0.30f, 0.20f, 0.12f), 0f, 0.15f, new Vector2(2.0f, 2.0f));

        GameObject bunker = new GameObject("Bunker");
        BunkerBlockoutGenerator generator = bunker.AddComponent<BunkerBlockoutGenerator>();
        generator.concreteMaterial = concrete;
        generator.metalMaterial = metal;
        generator.pipeMaterial = pipe;
        generator.woodMaterial = wood;
        generator.floorMaterial = floor;
        generator.warmLightMaterial = metal;
        generator.spawnNpcs = spawnNpcs;
        generator.generateOnStart = false;
        generator.Generate();
    }

    private void CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.transform.position = new Vector3(-2.4f, 0.05f, -0.6f);
        player.transform.rotation = Quaternion.Euler(0f, 55f, 0f);

        CharacterController character = player.AddComponent<CharacterController>();
        character.height = 1.75f;
        character.radius = 0.3f;
        character.center = new Vector3(0f, 0.875f, 0f);
        character.slopeLimit = 45f;
        character.stepOffset = 0.3f;

        GameObject headPivot = new GameObject("HeadPivot");
        headPivot.transform.SetParent(player.transform, false);
        headPivot.transform.localPosition = new Vector3(0f, 1.62f, 0f);

        GameObject fpObject = new GameObject("FirstPersonCamera");
        fpObject.transform.SetParent(headPivot.transform, false);
        fpObject.tag = "MainCamera";
        Camera fpCamera = fpObject.AddComponent<Camera>();
        fpCamera.fieldOfView = 70f;
        fpCamera.nearClipPlane = 0.05f;
        fpCamera.farClipPlane = 80f;
        fpCamera.clearFlags = CameraClearFlags.SolidColor;
        fpCamera.backgroundColor = new Color(0.01f, 0.015f, 0.017f);

        GameObject tpObject = new GameObject("ThirdPersonCamera");
        Camera tpCamera = tpObject.AddComponent<Camera>();
        tpCamera.fieldOfView = 65f;
        tpCamera.nearClipPlane = 0.1f;
        tpCamera.farClipPlane = 80f;
        tpCamera.enabled = false;

        MobilePlayerController controller = player.AddComponent<MobilePlayerController>();
        controller.Configure(fpCamera, tpCamera, headPivot.transform);

        if (buildPlayerVisual)
        {
            int avatarIndex = BunkerGameLauncher.Current != null ? BunkerGameLauncher.Current.avatarIndex : 0;
            controller.playerVisual = NpcModelBuilder.CreatePlayerVisual(player.transform, avatarIndex);
            controller.SetView(true);
        }

        PlayerInteractor interactor = player.AddComponent<PlayerInteractor>();
        interactor.eyeCamera = fpCamera;
    }

    private void CreateLighting()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.035f, 0.05f, 0.06f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.03f;
        RenderSettings.fogColor = new Color(0.02f, 0.03f, 0.035f);

        AddLight("Ceiling_Light_Center", new Vector3(0f, 2.9f, 0f), new Color(1f, 0.78f, 0.5f), 3.0f, 9f);
        AddLight("Desk_Lamp", new Vector3(0.7f, 1.45f, 0.3f), new Color(1f, 0.7f, 0.38f), 1.8f, 4.5f);
        AddLight("Mechanic_Light", new Vector3(4.8f, 2.9f, 2.8f), new Color(1f, 0.9f, 0.7f), 1.9f, 5.5f);
        AddLight("Guide_Light", new Vector3(-4.8f, 2.9f, 2.8f), new Color(0.7f, 0.85f, 1f), 1.5f, 5f);
        AddLight("Trader_Light", new Vector3(-4.8f, 2.9f, -2.8f), new Color(1f, 0.75f, 0.45f), 1.7f, 5f);
        AddLight("Hunter_Light", new Vector3(4.8f, 2.9f, -2.8f), new Color(0.85f, 0.8f, 0.7f), 1.3f, 5f);
        AddLight("Bed_Light", new Vector3(-4.8f, 2.9f, 0.1f), new Color(1f, 0.8f, 0.55f), 1.0f, 4f);
        AddLight("Exit_Light", new Vector3(0f, 2.7f, 4.1f), new Color(0.4f, 1f, 0.5f), 1.2f, 4f);

        Light generatorLight = AddLight("Generator_Light", new Vector3(0.3f, 1.6f, -3.3f), new Color(1f, 0.15f, 0.1f), 1.4f, 3f);
        generatorLight.gameObject.AddComponent<FlickeringLight>();
    }

    private Light AddLight(string lightName, Vector3 position, Color color, float intensity, float range)
    {
        GameObject lightObject = new GameObject(lightName);
        lightObject.transform.position = position;

        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.shadows = LightShadows.None;

        GameObject bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bulb.name = "Bulb";
        bulb.transform.SetParent(lightObject.transform, false);
        bulb.transform.localScale = Vector3.one * 0.07f;
        Collider bulbCollider = bulb.GetComponent<Collider>();
        if (bulbCollider != null) Destroy(bulbCollider);

        return light;
    }

    private Material MakeMaterial(Color color, float metallic, float smoothness)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material material = new Material(shader);

        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
        return material;
    }
}
