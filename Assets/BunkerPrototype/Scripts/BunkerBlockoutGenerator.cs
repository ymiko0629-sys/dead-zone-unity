using UnityEngine;

public class BunkerBlockoutGenerator : MonoBehaviour
{
    [Header("Room size")]
    public float roomWidth = 12f;
    public float roomDepth = 9f;
    public float roomHeight = 3.2f;
    public float wallThickness = 0.25f;
    public bool generateOnStart = true;
    public bool spawnNpcs = true;

    [Header("Materials")]
    public Material concreteMaterial;
    public Material metalMaterial;
    public Material floorMaterial;
    public Material pipeMaterial;
    public Material woodMaterial;
    public Material warmLightMaterial;

    private Transform generatedRoot;

    private void Start()
    {
        if (generateOnStart) Generate();
    }

    [ContextMenu("Generate Bunker")]
    public void Generate()
    {
        ClearGenerated();
        generatedRoot = new GameObject("Generated_Bunker_Blockout").transform;
        generatedRoot.SetParent(transform);

        CreateRoom();
        CreateCentralTable();
        CreatePlayerCorner();
        CreateGenerator();
        CreateNpcZones();
        CreateDoorway(new Vector3(0, 1.25f, roomDepth / 2f - 0.05f));
    }

    private void CreateRoom()
    {
        CreateCube("Floor", new Vector3(0, -0.15f, 0), new Vector3(roomWidth, 0.3f, roomDepth), floorMaterial != null ? floorMaterial : metalMaterial);
        CreateCube("Ceiling", new Vector3(0, roomHeight, 0), new Vector3(roomWidth, 0.3f, roomDepth), concreteMaterial);
        CreateCube("Wall_North", new Vector3(0, roomHeight / 2f, roomDepth / 2f), new Vector3(roomWidth, roomHeight, wallThickness), concreteMaterial);
        CreateCube("Wall_South", new Vector3(0, roomHeight / 2f, -roomDepth / 2f), new Vector3(roomWidth, roomHeight, wallThickness), concreteMaterial);
        CreateCube("Wall_East", new Vector3(roomWidth / 2f, roomHeight / 2f, 0), new Vector3(wallThickness, roomHeight, roomDepth), concreteMaterial);
        CreateCube("Wall_West", new Vector3(-roomWidth / 2f, roomHeight / 2f, 0), new Vector3(wallThickness, roomHeight, roomDepth), concreteMaterial);

        // Вентиляционные трубы под потолком
        CreateCube("Pipe_A", new Vector3(0, 2.85f, -2.2f), new Vector3(roomWidth, 0.18f, 0.18f), pipeMaterial != null ? pipeMaterial : metalMaterial);
        CreateCube("Pipe_B", new Vector3(-2.6f, 2.92f, 0), new Vector3(0.14f, 0.14f, roomDepth), pipeMaterial != null ? pipeMaterial : metalMaterial);
    }

    private void CreateCentralTable()
    {
        GameObject table = CreateCube("Центральный стол", new Vector3(0, 0.7f, 0), new Vector3(3.0f, 1.0f, 1.6f), woodMaterial);
        var box = table.GetComponent<BoxCollider>();
        if (box != null) box.isTrigger = true;

        var interactable = table.AddComponent<Interactable>();
        interactable.kind = InteractableKind.Laptop;
        interactable.title = "Ноутбук сталкера";
        interactable.action = "Открыть ноутбук";
        interactable.description = "Журнал заданий, карта Зоны, статистика рейдов и настройки.\nФункционал появится в следующей версии.";

        CreateCube("Laptop_Base", new Vector3(-0.2f, 1.215f, 0.1f), new Vector3(0.36f, 0.03f, 0.26f), metalMaterial, table.transform);
        GameObject laptopScreen = CreateCube("Laptop_Screen", new Vector3(-0.2f, 1.33f, -0.02f), new Vector3(0.36f, 0.24f, 0.02f), metalMaterial, table.transform);
        laptopScreen.transform.localRotation = Quaternion.Euler(10f, 0f, 0f);

        CreateCylinder("Lamp_Stand", new Vector3(0.7f, 1.25f, 0.3f), new Vector3(0.03f, 0.1f, 0.03f), metalMaterial, table.transform);
        GameObject shade = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shade.name = "Lamp_Shade";
        shade.transform.SetParent(table.transform, false);
        shade.transform.localPosition = new Vector3(0.7f, 1.4f, 0.3f);
        shade.transform.localScale = new Vector3(0.22f, 0.16f, 0.22f);
        if (metalMaterial != null) shade.GetComponent<Renderer>().sharedMaterial = metalMaterial;

        CreateCylinder("Mug", new Vector3(0.3f, 1.28f, 0.45f), new Vector3(0.07f, 0.05f, 0.07f), woodMaterial, table.transform);

        CreateLabel("НОУТБУК СТАЛКЕРА", new Vector3(0, 1.75f, 0));
    }

    private void CreatePlayerCorner()
    {
        GameObject bed = CreateCube("Кровать", new Vector3(-4.4f, 0.6f, 0.1f), new Vector3(2.2f, 0.9f, 1.4f), woodMaterial);
        var box = bed.GetComponent<BoxCollider>();
        if (box != null) box.isTrigger = true;

        var interactable = bed.AddComponent<Interactable>();
        interactable.kind = InteractableKind.Bed;
        interactable.title = "Кровать";
        interactable.action = "Отдых";
        interactable.description = "Сохранение прогресса и восстановление сил.";

        CreateCube("Pillow", new Vector3(-5.25f, 1.1f, 0.1f), new Vector3(0.5f, 0.14f, 0.9f), metalMaterial, bed.transform);
        CreateCube("Blanket", new Vector3(-4.2f, 1.08f, 0.1f), new Vector3(1.4f, 0.08f, 1.3f), concreteMaterial, bed.transform);
        CreateCube("Locker", new Vector3(-4.9f, 1.0f, -1.3f), new Vector3(0.9f, 2.0f, 0.6f), metalMaterial);

        CreateLabel("ЛИЧНОЕ МЕСТО", new Vector3(-4.4f, 2.3f, 0.1f));
    }

    private void CreateGenerator()
    {
        GameObject generator = CreateCube("Генератор", new Vector3(0, 0.7f, -3.7f), new Vector3(1.5f, 1.4f, 1.0f), metalMaterial);
        var box = generator.GetComponent<BoxCollider>();
        if (box != null) box.isTrigger = true;

        var interactable = generator.AddComponent<Interactable>();
        interactable.kind = InteractableKind.Generic;
        interactable.title = "Генератор";
        interactable.action = "Осмотреть";
        interactable.description = "Питает свет и ноутбук базы. Индикатор топлива появится позже.";

        CreateCylinder("Exhaust", new Vector3(0.5f, 2.0f, -3.7f), new Vector3(0.1f, 0.35f, 0.1f), metalMaterial);
        CreateLabel("ГЕНЕРАТОР", new Vector3(0, 1.85f, -3.0f));
    }

    private void CreateNpcZones()
    {
        CreateNpcStation("trader", "Хмурый", "Торговец", "Торговать",
            "Покупка и продажа снаряжения, боеприпасов и медикаментов.\nСкоро: каталог товаров и деньги.",
            InteractableKind.Trader, new Vector3(-5.5f, 0.45f, -2.8f), new Vector3(0.7f, 0.9f, 2.4f),
            new Vector3(-4.5f, 0f, -2.8f), 90f);

        CreateNpcStation("guide", "Вектор", "Проводник", "Выбор рейда",
            "Маршруты рейдов, уровень опасности и ожидаемая добыча.\nСкоро: выбор локации и отправка в Зону.",
            InteractableKind.Guide, new Vector3(-5.5f, 0.45f, 2.8f), new Vector3(0.7f, 0.9f, 2.2f),
            new Vector3(-4.5f, 0f, 2.8f), 90f);

        CreateNpcStation("mechanic", "Ключ", "Механик", "Ремонт и модернизация",
            "Ремонт оружия и брони, установка обвесов и улучшений.\nСкоро: меню деталей и состояние снаряжения.",
            InteractableKind.Mechanic, new Vector3(5.5f, 0.45f, 2.8f), new Vector3(0.7f, 0.9f, 2.6f),
            new Vector3(4.5f, 0f, 2.8f), -90f);

        CreateNpcStation("hunter", "Тень", "Охотник", "Контракты",
            "Контракты на мутантов, продажа трофеев и советы по охоте.\nСкоро: список заказов и награды.",
            InteractableKind.Hunter, new Vector3(5.5f, 0.45f, -2.8f), new Vector3(0.7f, 0.9f, 2.2f),
            new Vector3(4.5f, 0f, -2.8f), -90f);
    }

    private void CreateNpcStation(string npcId, string npcName, string role, string action, string description,
        InteractableKind kind, Vector3 counterPosition, Vector3 counterSize, Vector3 npcPosition, float npcYaw)
    {
        CreateCube("Прилавок: " + role, counterPosition, counterSize, woodMaterial);
        float side = Mathf.Sign(counterPosition.x);
        CreateCube("Полка: " + role, new Vector3(counterPosition.x + side * 0.28f, 1.9f, counterPosition.z),
            new Vector3(0.2f, 0.04f, counterSize.z - 0.3f), woodMaterial);

        if (spawnNpcs)
        {
            NpcModelBuilder.Create(npcId, npcName, role, action, description, kind, npcPosition, npcYaw, generatedRoot);
        }
        else
        {
            GameObject placeholder = CreateCube(role, npcPosition + Vector3.up * 1f, new Vector3(0.6f, 1.8f, 0.4f), woodMaterial);
            var box = placeholder.GetComponent<BoxCollider>();
            if (box != null) box.isTrigger = true;
            var interactable = placeholder.AddComponent<Interactable>();
            interactable.kind = kind;
            interactable.title = npcName + " — " + role;
            interactable.action = action;
            interactable.description = description;
            CreateLabel(role.ToUpperInvariant(), npcPosition + Vector3.up * 2.2f);
        }
    }

    private void CreateDoorway(Vector3 position)
    {
        GameObject frame = new GameObject("Рейдовая дверь");
        frame.transform.SetParent(generatedRoot);
        frame.transform.position = position;
        CreateCube("Door_Left", position + new Vector3(-1.25f, 0, 0), new Vector3(0.25f, 2.5f, 0.35f), metalMaterial, frame.transform);
        CreateCube("Door_Right", position + new Vector3(1.25f, 0, 0), new Vector3(0.25f, 2.5f, 0.35f), metalMaterial, frame.transform);
        CreateCube("Door_Top", position + new Vector3(0, 1.15f, 0), new Vector3(2.75f, 0.25f, 0.35f), metalMaterial, frame.transform);
        CreateCube("Door_Plate", position + new Vector3(0, 0f, 0), new Vector3(2.25f, 2.25f, 0.1f), metalMaterial, frame.transform);

        var trigger = frame.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(2.3f, 2.4f, 0.6f);
        trigger.center = new Vector3(0, 0.05f, 0);

        var interactable = frame.AddComponent<Interactable>();
        interactable.kind = InteractableKind.RaidDoor;
        interactable.title = "Выход в Зону";
        interactable.action = "Выйти в рейд";
        interactable.description = "Маршрут рейда выбирается у проводника.\nСкоро: загрузка локации и боевая экипировка.";

        CreateLabel("ВЫХОД В ЗОНУ", position + new Vector3(0, 2.75f, 0));
    }

    private GameObject CreateCube(string objectName, Vector3 position, Vector3 scale, Material material, Transform parent = null)
    {
        return CreatePrimitive(PrimitiveType.Cube, objectName, position, scale, material, parent);
    }

    private GameObject CreateCylinder(string objectName, Vector3 position, Vector3 scale, Material material, Transform parent = null)
    {
        return CreatePrimitive(PrimitiveType.Cylinder, objectName, position, scale, material, parent);
    }

    private GameObject CreatePrimitive(PrimitiveType type, string objectName, Vector3 position, Vector3 scale, Material material, Transform parent)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = objectName;
        Transform target = parent == null ? generatedRoot : parent;
        if (parent == null)
        {
            go.transform.SetParent(target);
            go.transform.position = position;
            go.transform.localScale = scale;
        }
        else
        {
            go.transform.SetParent(target, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
        }
        if (material != null) go.GetComponent<Renderer>().sharedMaterial = material;
        return go;
    }

    private void CreateLabel(string text, Vector3 position)
    {
        GameObject label = new GameObject("Label_" + text);
        label.transform.SetParent(generatedRoot);
        label.transform.position = position;
        TextMesh mesh = label.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.characterSize = 0.06f;
        mesh.fontSize = 40;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.color = new Color(0.8f, 0.9f, 0.75f);
    }

    private void ClearGenerated()
    {
        Transform old = transform.Find("Generated_Bunker_Blockout");
        if (old == null) return;
        if (Application.isPlaying) Destroy(old.gameObject);
        else DestroyImmediate(old.gameObject);
    }
}
