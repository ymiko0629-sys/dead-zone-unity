using System.Collections.Generic;
using UnityEngine;

public class NpcServiceUI : MonoBehaviour
{
    private enum Service { None, Trader, Mechanic, Hunter, Guide }
    private Service active = Service.None;
    private PlayerProfile profile;
    private PlayerInteractor interactor;
    private Vector2 scroll;
    private GUIStyle title, body, button, selected, small, warning;
    private Texture2D panel, row, gold;
    private bool stylesReady;
    private string message = "";
    private float messageUntil;

    private readonly string[] routes = { "Старая промзона", "Затопленный тоннель", "Северный кордон" };
    private readonly string[] routeDescriptions =
    {
        "Развалины заводских цехов. Опасность: средняя. Возможная добыча: детали и патроны.",
        "Тёмный подземный маршрут. Опасность: высокая. Возможная добыча: артефакты.",
        "Открытая территория у периметра. Опасность: низкая. Возможная добыча: провизия."
    };
    private readonly int[] routeRequirements = { 0, 80, 30 };
    private int selectedRouteIndex;
    private int selectedContract;

    private readonly string[] contracts = { "След зверя", "Пропавший тайник", "Тихий периметр" };
    private readonly string[] contractDescriptions =
    {
        "Найти следы мутанта в промзоне и вернуться с доказательством.",
        "Проверить старый тайник у тоннеля и забрать содержимое.",
        "Доставить сообщение на северный кордон без стрельбы."
    };
    private readonly int[] contractRewards = { 180, 260, 140 };

    private void Start()
    {
        profile = BunkerGameLauncher.Current;
        interactor = FindObjectOfType<PlayerInteractor>();
        if (interactor != null) interactor.CustomInteraction = OpenFor;
        panel = Solid(new Color(0.035f, 0.04f, 0.04f, 0.97f));
        row = Solid(new Color(0.10f, 0.11f, 0.10f, 0.96f));
        gold = Solid(new Color(0.42f, 0.30f, 0.10f, 0.96f));
    }

    private void OnDestroy()
    {
        if (interactor != null && interactor.CustomInteraction != null) interactor.CustomInteraction = null;
    }

    public bool OpenFor(Interactable target)
    {
        if (target == null) return false;
        switch (target.kind)
        {
            case InteractableKind.Trader: active = Service.Trader; break;
            case InteractableKind.Mechanic: active = Service.Mechanic; break;
            case InteractableKind.Hunter: active = Service.Hunter; break;
            case InteractableKind.Guide: active = Service.Guide; break;
            default: return false;
        }

        profile = BunkerGameLauncher.Current ?? ProfileSave.Load();
        scroll = Vector2.zero;
        message = "";
        if (interactor != null) interactor.GetType();
        MobileControls controls = MobileControls.Instance;
        if (controls != null) controls.PushLock();
        return true;
    }

    private void Update()
    {
        if (active == Service.None) return;
        if (Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    private void Close()
    {
        active = Service.None;
        MobileControls controls = MobileControls.Instance;
        if (controls != null) controls.PopLock();
    }

    private void OnGUI()
    {
        if (active == Service.None) return;
        EnsureStyles();

        float scale = Mathf.Min(Screen.width, Screen.height) / 720f;
        float w = Mathf.Min(Screen.width * 0.94f, 880f * scale);
        float h = Mathf.Min(Screen.height * 0.84f, 650f * scale);
        Rect outer = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
        GUI.DrawTexture(outer, panel);

        GUILayout.BeginArea(new Rect(outer.x + 28f * scale, outer.y + 22f * scale, w - 56f * scale, h - 44f * scale));
        GUILayout.BeginHorizontal();
        GUILayout.Label(ServiceTitle(), title, GUILayout.Height(58f * scale));
        GUILayout.FlexibleSpace();
        GUILayout.Label("КРЕДИТЫ: " + (profile != null ? profile.credits : 0), selected, GUILayout.Width(220f * scale), GUILayout.Height(58f * scale));
        GUILayout.EndHorizontal();
        GUILayout.Space(10f * scale);

        switch (active)
        {
            case Service.Trader: DrawTrader(scale); break;
            case Service.Mechanic: DrawMechanic(scale); break;
            case Service.Hunter: DrawHunter(scale); break;
            case Service.Guide: DrawGuide(scale); break;
        }

        GUILayout.FlexibleSpace();
        if (!string.IsNullOrEmpty(message) && Time.unscaledTime < messageUntil) GUILayout.Label(message, warning);
        GUILayout.Space(8f * scale);
        if (GUILayout.Button("ЗАКРЫТЬ", button, GUILayout.Height(60f * scale))) Close();
        GUILayout.EndArea();
    }

    private string ServiceTitle()
    {
        switch (active)
        {
            case Service.Trader: return "ТОРГОВЕЦ — ХМУРЫЙ";
            case Service.Mechanic: return "МЕХАНИК — КЛЮЧ";
            case Service.Hunter: return "ОХОТНИК — ТЕНЬ";
            case Service.Guide: return "ПРОВОДНИК — ВЕКТОР";
            default: return "БАЗА";
        }
    }

    private void DrawTrader(float s)
    {
        GUILayout.Label("Товары на сегодня", small);
        scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(380f * s));
        foreach (StarterItemDef def in StarterCatalog.Items)
        {
            if (def.Id.StartsWith("ammo_") || def.Id == "medkit" || def.Id == "bandage" || def.Id == "food") DrawItemRow(def, s);
            else if (def.Id == "pm" || def.Id == "shotgun" || def.Id == "coat" || def.Id == "gasmask" || def.Id == "flashlight" || def.Id == "backpack") DrawItemRow(def, s);
        }
        GUILayout.EndScrollView();
        GUILayout.Label("Продажа: открой инвентарь в следующей версии. Сейчас покупка добавляет предметы в профиль.", small);
    }

    private void DrawItemRow(StarterItemDef def, float s)
    {
        GUILayout.BeginHorizontal(GUILayout.Height(70f * s));
        GUILayout.Label(def.Name + "\n" + def.Description, small, GUILayout.Width(450f * s));
        GUILayout.Label(def.Price + " кр.", selected, GUILayout.Width(110f * s));
        bool canBuy = profile != null && profile.credits >= def.Price;
        GUI.enabled = canBuy;
        if (GUILayout.Button("КУПИТЬ", button, GUILayout.Width(150f * s), GUILayout.Height(56f * s)))
        {
            profile.credits -= def.Price;
            AddItem(profile, def.Id, 1);
            SaveProfile();
            Flash("Куплено: " + def.Name);
        }
        GUI.enabled = true;
        GUILayout.EndHorizontal();
        GUILayout.Space(6f * s);
    }

    private void DrawMechanic(float s)
    {
        GUILayout.Label("Состояние снаряжения", small);
        GUILayout.Space(16f * s);
        GUILayout.Label("Оружие: " + (profile != null && HasAny(profile, "pm", "shotgun", "ak") ? "есть" : "не куплено"), body);
        GUILayout.Label("Броня: " + (profile != null && HasAny(profile, "coat", "armor") ? "есть" : "не куплена"), body);
        GUILayout.Label("Уровень обслуживания: " + (profile != null ? profile.repairLevel : 0) + "/3", body);
        GUILayout.Space(16f * s);

        for (int i = 0; i < 3; i++)
        {
            int cost = 60 + i * 40;
            bool enabled = profile != null && profile.credits >= cost && profile.repairLevel == i;
            GUI.enabled = enabled;
            string text = i == 0 ? "Провести диагностику — " + cost + " кр." : "Установить улучшение уровня " + (i + 1) + " — " + cost + " кр.";
            if (GUILayout.Button(text, button, GUILayout.Height(66f * s)))
            {
                profile.credits -= cost;
                profile.repairLevel = i + 1;
                SaveProfile();
                Flash("Механик выполнил работу.");
            }
            GUI.enabled = true;
            GUILayout.Space(8f * s);
        }
        GUILayout.Label("Улучшения будут влиять на характеристики оружия после добавления боевой системы.", small);
    }

    private void DrawHunter(float s)
    {
        GUILayout.Label("Доступные контракты", small);
        scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(370f * s));
        for (int i = 0; i < contracts.Length; i++)
        {
            bool isSelected = selectedContract == i;
            GUILayout.BeginHorizontal();
            if (GUILayout.Button((isSelected ? "> " : "") + contracts[i] + "\n" + contractDescriptions[i], isSelected ? selected : button, GUILayout.Height(78f * s))) selectedContract = i;
            GUILayout.Label("+" + contractRewards[i] + " кр.", selected, GUILayout.Width(125f * s), GUILayout.Height(78f * s));
            GUILayout.EndHorizontal();
            GUILayout.Space(8f * s);
        }
        GUILayout.EndScrollView();

        bool already = profile != null && profile.acceptedContract == contracts[selectedContract];
        if (already)
        {
            GUILayout.Label("Контракт принят: " + contracts[selectedContract], warning);
        }
        else if (GUILayout.Button("ПРИНЯТЬ КОНТРАК", button, GUILayout.Height(68f * s)))
        {
            profile.acceptedContract = contracts[selectedContract];
            SaveProfile();
            Flash("Контракт принят: " + contracts[selectedContract]);
        }
    }

    private void DrawGuide(float s)
    {
        GUILayout.Label("Выбери маршрут для следующего рейда", small);
        scroll = GUILayout.BeginScrollView(scroll, GUILayout.Height(330f * s));
        for (int i = 0; i < routes.Length; i++)
        {
            bool isSelected = selectedRouteIndex == i;
            GUILayout.BeginHorizontal();
            if (GUILayout.Button((isSelected ? "> " : "") + routes[i] + "\n" + routeDescriptions[i], isSelected ? selected : button, GUILayout.Height(82f * s))) selectedRouteIndex = i;
            GUILayout.Label(routeRequirements[i] == 0 ? "ОТКРЫТО" : "ур. " + routeRequirements[i], small, GUILayout.Width(100f * s), GUILayout.Height(82f * s));
            GUILayout.EndHorizontal();
            GUILayout.Space(8f * s);
        }
        GUILayout.EndScrollView();

        if (GUILayout.Button("ЗАПОМНИТЬ МАРШРУТ", button, GUILayout.Height(68f * s)))
        {
            profile.selectedRoute = routes[selectedRouteIndex];
            SaveProfile();
            Flash("Маршрут выбран: " + profile.selectedRoute);
        }
        if (!string.IsNullOrEmpty(profile.selectedRoute)) GUILayout.Label("Текущий маршрут: " + profile.selectedRoute, warning);
    }

    private void Flash(string text)
    {
        message = text;
        messageUntil = Time.unscaledTime + 3f;
    }

    private void SaveProfile()
    {
        ProfileSave.Save(profile);
        BunkerGameLauncher.Current = profile;
    }

    private static void AddItem(PlayerProfile target, string id, int amount)
    {
        foreach (StarterItem item in target.items)
        {
            if (item.id == id) { item.count += amount; return; }
        }
        target.items.Add(new StarterItem { id = id, count = amount });
    }

    private static bool HasAny(PlayerProfile target, params string[] ids)
    {
        foreach (string id in ids)
        {
            foreach (StarterItem item in target.items) if (item.id == id && item.count > 0) return true;
        }
        return false;
    }

    private void EnsureStyles()
    {
        if (stylesReady) return;
        float s = Mathf.Min(Screen.width, Screen.height) / 720f;
        title = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(34f * s), fontStyle = FontStyle.Bold };
        title.normal.textColor = new Color(0.95f, 0.78f, 0.45f);
        body = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(27f * s), wordWrap = true };
        body.normal.textColor = new Color(0.86f, 0.86f, 0.79f);
        button = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(22f * s), wordWrap = true };
        button.normal.background = row;
        button.hover.background = gold;
        button.normal.textColor = new Color(0.9f, 0.88f, 0.8f);
        selected = new GUIStyle(button);
        selected.normal.background = gold;
        selected.normal.textColor = new Color(1f, 0.9f, 0.65f);
        small = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(20f * s), wordWrap = true };
        small.normal.textColor = new Color(0.7f, 0.72f, 0.68f);
        warning = new GUIStyle(small) { fontStyle = FontStyle.Bold };
        warning.normal.textColor = new Color(0.95f, 0.78f, 0.45f);
        stylesReady = true;
    }

    private static Texture2D Solid(Color color)
    {
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.SetPixels(new[] { color, color, color, color });
        tex.Apply();
        return tex;
    }
}
