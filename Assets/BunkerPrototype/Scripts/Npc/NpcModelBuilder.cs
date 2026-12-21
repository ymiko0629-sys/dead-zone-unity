using UnityEngine;

public static class NpcModelBuilder
{
    private struct NpcStyle
    {
        public Color jacket;
        public Color pants;
        public Color accent;
        public bool vest;
        public bool hood;
        public bool cloak;
        public bool rifle;
        public bool bag;
        public bool apron;
        public bool radio;
    }

    public static GameObject Create(string npcId, string displayName, string roleTitle, string action, string description,
        InteractableKind kind, Vector3 position, float yaw, Transform parent)
    {
        NpcStyle style = GetStyle(npcId);

        GameObject root = new GameObject("NPC_" + displayName);
        if (parent != null) root.transform.SetParent(parent);
        root.transform.position = position;
        root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        Transform body = new GameObject("Body").transform;
        body.SetParent(root.transform, false);

        Material skin = Solid(new Color(0.72f, 0.58f, 0.48f), 0f, 0.35f);
        Material dark = Solid(new Color(0.07f, 0.07f, 0.07f), 0f, 0.2f);
        Material jacket = Solid(style.jacket, 0f, 0.2f);
        Material pants = Solid(style.pants, 0f, 0.2f);
        Material accent = Solid(style.accent, 0.1f, 0.35f);

        Cube(body, "Leg_L", new Vector3(-0.11f, 0.42f, 0f), new Vector3(0.17f, 0.84f, 0.2f), pants);
        Cube(body, "Leg_R", new Vector3(0.11f, 0.42f, 0f), new Vector3(0.17f, 0.84f, 0.2f), pants);
        Cube(body, "Boot_L", new Vector3(-0.11f, 0.06f, 0.04f), new Vector3(0.19f, 0.12f, 0.3f), dark);
        Cube(body, "Boot_R", new Vector3(0.11f, 0.06f, 0.04f), new Vector3(0.19f, 0.12f, 0.3f), dark);

        Cube(body, "Torso", new Vector3(0f, 1.13f, 0f), new Vector3(0.5f, 0.62f, 0.28f), jacket);
        Cube(body, "Belt", new Vector3(0f, 0.85f, 0f), new Vector3(0.52f, 0.07f, 0.3f), dark);

        if (style.vest) Cube(body, "Vest", new Vector3(0f, 1.18f, 0f), new Vector3(0.54f, 0.4f, 0.33f), accent);
        if (style.apron) Cube(body, "Apron", new Vector3(0f, 0.98f, 0.16f), new Vector3(0.42f, 0.85f, 0.03f), accent);
        if (style.cloak) Cube(body, "Cloak", new Vector3(0f, 1.05f, -0.18f), new Vector3(0.58f, 0.98f, 0.04f), accent);
        if (style.bag) Cube(body, "Bag", new Vector3(-0.33f, 0.95f, -0.03f), new Vector3(0.16f, 0.24f, 0.32f), dark);
        if (style.rifle)
        {
            Transform rifle = Cube(body, "Rifle", new Vector3(0.16f, 1.12f, -0.22f), new Vector3(0.06f, 1.0f, 0.07f), dark);
            rifle.localRotation = Quaternion.Euler(0f, 0f, 18f);
        }
        if (style.radio)
        {
            Cube(body, "Radio", new Vector3(-0.24f, 1.42f, 0.1f), new Vector3(0.08f, 0.14f, 0.06f), accent);
            Cube(body, "Antenna", new Vector3(-0.24f, 1.64f, 0.1f), new Vector3(0.012f, 0.3f, 0.012f), dark);
        }

        Cube(body, "Arm_L", new Vector3(-0.33f, 1.08f, 0.01f), new Vector3(0.14f, 0.62f, 0.16f), jacket);
        Cube(body, "Arm_R", new Vector3(0.33f, 1.08f, 0.01f), new Vector3(0.14f, 0.62f, 0.16f), jacket);
        Sphere(body, "Hand_L", new Vector3(-0.33f, 0.74f, 0.02f), Vector3.one * 0.11f, skin);
        Sphere(body, "Hand_R", new Vector3(0.33f, 0.74f, 0.02f), Vector3.one * 0.11f, skin);

        Cylinder(body, "Neck", new Vector3(0f, 1.5f, 0f), new Vector3(0.1f, 0.05f, 0.1f), skin);

        Transform head = new GameObject("Head").transform;
        head.SetParent(body, false);
        head.localPosition = new Vector3(0f, 1.64f, 0f);
        Sphere(head, "Skull", Vector3.zero, Vector3.one * 0.24f, skin);
        Cube(head, "Eyes", new Vector3(0f, 0.02f, 0.115f), new Vector3(0.13f, 0.025f, 0.012f), dark);

        if (style.hood) Sphere(head, "Hood", new Vector3(0f, 0.02f, -0.06f), Vector3.one * 0.29f, accent);
        else Sphere(head, "Cap", new Vector3(0f, 0.1f, -0.01f), new Vector3(0.26f, 0.12f, 0.27f), accent);

        GameObject label = new GameObject("NameLabel");
        label.transform.SetParent(root.transform, false);
        label.transform.localPosition = new Vector3(0f, 2.2f, 0f);
        TextMesh text = label.AddComponent<TextMesh>();
        text.text = "<b>" + displayName + "</b>\n<size=28>" + roleTitle + "</size>";
        text.fontSize = 40;
        text.characterSize = 0.045f;
        text.anchor = TextAnchor.LowerCenter;
        text.color = new Color(0.95f, 0.85f, 0.6f);

        BoxCollider trigger = root.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = new Vector3(0.9f, 2.0f, 0.9f);
        trigger.center = new Vector3(0f, 1f, 0f);

        Interactable interactable = root.AddComponent<Interactable>();
        interactable.kind = kind;
        interactable.title = displayName + " — " + roleTitle;
        interactable.action = action;
        interactable.description = description;

        NpcCharacter character = root.AddComponent<NpcCharacter>();
        character.displayName = displayName;
        character.head = head;
        character.body = body;

        return root;
    }

    public static GameObject CreatePlayerVisual(Transform player, int avatarIndex)
    {
        Color[] jackets =
        {
            new Color(0.26f, 0.30f, 0.20f),
            new Color(0.28f, 0.19f, 0.12f),
            new Color(0.16f, 0.17f, 0.18f),
            new Color(0.24f, 0.26f, 0.22f),
        };
        Color jacketColor = jackets[Mathf.Clamp(avatarIndex, 0, jackets.Length - 1)];

        GameObject visual = new GameObject("PlayerVisual");
        visual.transform.SetParent(player, false);

        Material jacket = Solid(jacketColor, 0f, 0.2f);
        Material pants = Solid(new Color(0.14f, 0.14f, 0.13f), 0f, 0.2f);
        Material skin = Solid(new Color(0.72f, 0.58f, 0.48f), 0f, 0.35f);
        Material dark = Solid(new Color(0.06f, 0.06f, 0.06f), 0f, 0.2f);

        Cube(visual.transform, "Leg_L", new Vector3(-0.11f, 0.42f, 0f), new Vector3(0.17f, 0.84f, 0.2f), pants);
        Cube(visual.transform, "Leg_R", new Vector3(0.11f, 0.42f, 0f), new Vector3(0.17f, 0.84f, 0.2f), pants);
        Cube(visual.transform, "Torso", new Vector3(0f, 1.13f, 0f), new Vector3(0.5f, 0.62f, 0.28f), jacket);
        Cube(visual.transform, "Arm_L", new Vector3(-0.33f, 1.08f, 0.01f), new Vector3(0.14f, 0.62f, 0.16f), jacket);
        Cube(visual.transform, "Arm_R", new Vector3(0.33f, 1.08f, 0.01f), new Vector3(0.14f, 0.62f, 0.16f), jacket);
        Sphere(visual.transform, "Head", new Vector3(0f, 1.64f, 0f), Vector3.one * 0.24f, skin);
        Sphere(visual.transform, "Cap", new Vector3(0f, 1.74f, -0.01f), new Vector3(0.26f, 0.12f, 0.27f), dark);

        return visual;
    }

    private static NpcStyle GetStyle(string npcId)
    {
        switch (npcId)
        {
            case "trader":
                return new NpcStyle { jacket = new Color(0.30f, 0.26f, 0.18f), pants = new Color(0.15f, 0.14f, 0.12f), accent = new Color(0.22f, 0.24f, 0.20f), vest = true, bag = true };
            case "mechanic":
                return new NpcStyle { jacket = new Color(0.22f, 0.24f, 0.27f), pants = new Color(0.14f, 0.15f, 0.16f), accent = new Color(0.42f, 0.30f, 0.14f), apron = true };
            case "hunter":
                return new NpcStyle { jacket = new Color(0.20f, 0.24f, 0.17f), pants = new Color(0.13f, 0.15f, 0.11f), accent = new Color(0.17f, 0.19f, 0.14f), hood = true, cloak = true, rifle = true };
            case "guide":
                return new NpcStyle { jacket = new Color(0.26f, 0.22f, 0.16f), pants = new Color(0.15f, 0.13f, 0.11f), accent = new Color(0.30f, 0.34f, 0.24f), vest = true, radio = true };
            default:
                return new NpcStyle { jacket = new Color(0.3f, 0.3f, 0.3f), pants = new Color(0.15f, 0.15f, 0.15f), accent = new Color(0.2f, 0.2f, 0.2f) };
        }
    }

    private static Transform Cube(Transform parent, string objectName, Vector3 position, Vector3 scale, Material material)
    {
        return Primitive(PrimitiveType.Cube, parent, objectName, position, scale, material);
    }

    private static Transform Sphere(Transform parent, string objectName, Vector3 position, Vector3 scale, Material material)
    {
        return Primitive(PrimitiveType.Sphere, parent, objectName, position, scale, material);
    }

    private static Transform Cylinder(Transform parent, string objectName, Vector3 position, Vector3 scale, Material material)
    {
        return Primitive(PrimitiveType.Cylinder, parent, objectName, position, scale, material);
    }

    private static Transform Primitive(PrimitiveType type, Transform parent, string objectName, Vector3 position, Vector3 scale, Material material)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = objectName;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;

        Collider collider = go.GetComponent<Collider>();
        if (collider != null)
        {
            collider.enabled = false;
            Object.Destroy(collider);
        }

        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.sharedMaterial = material;

        return go.transform;
    }

    private static Material Solid(Color color, float metallic, float smoothness)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        if (shader == null) return null;
        Material material = new Material(shader);
        if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smoothness);
        if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", smoothness);
        return material;
    }
}
