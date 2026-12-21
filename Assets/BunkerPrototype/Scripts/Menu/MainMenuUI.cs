using System.Collections.Generic;
using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    public string gameTitle = "МЁРТВАЯ ЗОНА";
    public string versionLabel = "Прототип 0.3";
    public Texture2D background;

    private enum MenuPage { Main, Continue, Settings, Create }
    private MenuPage screen = MenuPage.Main;

    private Texture2D[] avatars = new Texture2D[4];
    private Texture2D panelTex, darkTex, buttonNormal, buttonHover, buttonActive, buttonOn, borderTex;
    private GUIStyle titleStyle, subStyle, buttonStyle, toggleStyle, labelStyle, smallLabel, smallLabelCenter,
        smallLabelRight, rowTitle, nameFieldStyle, wrapLabel;
    private bool stylesReady;

    private string playerName = "";
    private int avatarIndex;
    private int difficulty = 1;
    private readonly Dictionary<string, int> basket = new Dictionary<string, int>();
    private Vector2 scroll;

    private string toast;
    private float toastUntil;
    private float deleteConfirmUntil;

    private float S { get { return Mathf.Min(Screen.width, Screen.height) / 720f; } }
    private float DW { get { return Screen.width / S; } }
    private float DH { get { return Screen.height / S; } }

    private void Start()
    {
        GameSettings.Load();
        if (background == null) background = Resources.Load<Texture2D>("Menu/menu_background");
        for (int i = 0; i < avatars.Length; i++) avatars[i] = Resources.Load<Texture2D>("Avatars/avatar_0" + (i + 1));

        panelTex = MakeTex(new Color(0.035f, 0.04f, 0.04f, 0.88f));
        darkTex = MakeTex(new Color(0f, 0f, 0f, 0.55f));
        buttonNormal = MakeTex(new Color(0.12f, 0.13f, 0.12f, 0.95f));
        buttonHover = MakeTex(new Color(0.18f, 0.19f, 0.17f, 0.98f));
        buttonActive = MakeTex(new Color(0.62f, 0.46f, 0.18f, 1f));
        buttonOn = MakeTex(new Color(0.38f, 0.29f, 0.12f, 0.95f));
        borderTex = MakeTex(new Color(0.85f, 0.68f, 0.32f, 1f));

        if (Camera.main != null) Camera.main.gameObject.SetActive(false);
        AudioListener.volume = GameSettings.MasterVolume;
    }

    private void OnGUI()
    {
        EnsureStyles();

        if (background != null) GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), background, ScaleMode.ScaleAndCrop);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), darkTex);

        switch (screen)
        {
            case MenuPage.Main: DrawMain(); break;
            case MenuPage.Continue: DrawContinue(); break;
            case MenuPage.Settings: DrawSettings(); break;
            case MenuPage.Create: DrawCreate(); break;
        }

        DrawToast();
    }

    // ---------------- Main ----------------

    private void DrawMain()
    {
        float x = 36f, y = (DH - 500f) * 0.5f, w = 600f;
        GUI.DrawTexture(R(x, y, w, 500f), panelTex);

        GUI.Label(R(x + 26f, y + 22f, w - 52f, 92f), gameTitle, titleStyle);
        GUI.Label(R(x + 26f, y + 116f, w - 52f, 44f), versionLabel + "  •  офлайн-рейды", subStyle);

        float by = y + 190f;
        if (Button(R(x + 26f, by, w - 52f, 88f), "НАЧАТЬ ИГРУ", true, true)) OnStartPressed();
        if (Button(R(x + 26f, by + 104f, w - 52f, 88f), "НАСТРОЙКИ")) screen = MenuPage.Settings;
        if (Button(R(x + 26f, by + 208f, w - 52f, 88f), "ВЫХОД")) QuitGame();
    }

    private void OnStartPressed()
    {
        if (ProfileSave.HasProfile) screen = MenuPage.Continue;
        else StartNewCharacter();
    }

    // ---------------- Continue ----------------

    private void DrawContinue()
    {
        PlayerProfile saved = ProfileSave.Load();
        float x = 36f, y = (DH - 470f) * 0.5f, w = 600f;
        GUI.DrawTexture(R(x, y, w, 470f), panelTex);

        GUI.Label(R(x + 26f, y + 22f, w - 52f, 92f), "СОХРАНЁННЫЙ ПЕРСОНАЖ", titleStyle);
        GUI.Label(R(x + 26f, y + 116f, w - 52f, 90f),
            "Имя: " + saved.playerName + "\nСложность: " + DifficultyInfo.Name(saved.difficulty) + "  •  предметов: " + saved.TotalCount, wrapLabel);

        if (Button(R(x + 26f, y + 230f, w - 52f, 84f), "ПРОДОЛЖИТЬ", true, true)) Launch(saved);
        if (Button(R(x + 26f, y + 326f, w - 52f, 64f), "НОВЫЙ ПЕРСОНАЖ")) StartNewCharacter();
        if (Button(R(x + 26f, y + 398f, w - 52f, 56f), "НАЗАД")) screen = MenuPage.Main;
    }

    // ---------------- Settings ----------------

    private void DrawSettings()
    {
        float w = 660f, h = 620f;
        float x = (DW - w) * 0.5f, y = (DH - h) * 0.5f;
        GUI.DrawTexture(R(x, y, w, h), panelTex);

        float ix = x + 28f, iy = y + 24f, iw = w - 56f;
        GUI.Label(R(ix, iy, iw, 80f), "НАСТРОЙКИ", titleStyle);
        float ry = iy + 100f;

        // Качество
        GUI.Label(R(ix, ry, 220f, 76f), "Качество", labelStyle);
        if (Button(R(ix + 220f, ry + 8f, 76f, 60f), "<"))
            GameSettings.QualityPreset = (GameSettings.QualityPreset + QualityInfo.Names.Length - 1) % QualityInfo.Names.Length;
        GUI.Label(R(ix + 304f, ry, 220f, 76f), QualityInfo.Names[GameSettings.QualityPreset], smallLabelCenter);
        if (Button(R(ix + 532f, ry + 8f, 76f, 60f), ">"))
            GameSettings.QualityPreset = (GameSettings.QualityPreset + 1) % QualityInfo.Names.Length;
        ry += 100f;

        // FPS
        int fpsIndex = QualityInfo.NearestFpsIndex(GameSettings.TargetFps);
        GUI.Label(R(ix, ry, 220f, 76f), "Макс. FPS", labelStyle);
        if (Button(R(ix + 220f, ry + 8f, 76f, 60f), "<"))
            fpsIndex = (fpsIndex + QualityInfo.FpsOptions.Length - 1) % QualityInfo.FpsOptions.Length;
        GUI.Label(R(ix + 304f, ry, 220f, 76f), QualityInfo.FpsOptions[fpsIndex].ToString(), smallLabelCenter);
        if (Button(R(ix + 532f, ry + 8f, 76f, 60f), ">"))
            fpsIndex = (fpsIndex + 1) % QualityInfo.FpsOptions.Length;
        GameSettings.TargetFps = QualityInfo.FpsOptions[fpsIndex];
        ry += 112f;

        // Чувствительность
        GUI.Label(R(ix, ry, 400f, 50f), "Чувствительность обзора: " + Mathf.RoundToInt(GameSettings.LookSensitivity * 100f) + "%", labelStyle);
        GameSettings.LookSensitivity = GUI.HorizontalSlider(R(ix, ry + 62f, iw, 40f), GameSettings.LookSensitivity, 0.5f, 2f);
        ry += 140f;

        // Звук
        GUI.Label(R(ix, ry, 400f, 50f), "Громкость: " + Mathf.RoundToInt(GameSettings.MasterVolume * 100f) + "%", labelStyle);
        GameSettings.MasterVolume = GUI.HorizontalSlider(R(ix, ry + 62f, iw, 40f), GameSettings.MasterVolume, 0f, 1f);
        AudioListener.volume = GameSettings.MasterVolume;
        ry += 150f;

        if (Button(R(ix, ry, 200f, 70f), "СБРОСИТЬ")) GameSettings.ResetToDefaults();
        if (Button(R(ix + 220f, ry, 260f, 70f), "УДАЛИТЬ ПРОГРЕСС")) OnDeletePressed();
        if (Button(R(ix + iw - 200f, ry, 200f, 70f), "НАЗАД", true, true))
        {
            GameSettings.Save();
            screen = MenuPage.Main;
        }
    }

    private void OnDeletePressed()
    {
        if (Time.unscaledTime < deleteConfirmUntil)
        {
            ProfileSave.Delete();
            deleteConfirmUntil = 0f;
            ShowToast("Прогресс удалён.");
            return;
        }
        deleteConfirmUntil = Time.unscaledTime + 4f;
        ShowToast("Нажми ещё раз, чтобы удалить сохранение.");
    }

    // ---------------- Create ----------------

    private void StartNewCharacter()
    {
        basket.Clear();
        playerName = "";
        avatarIndex = 0;
        difficulty = 1;
        scroll = Vector2.zero;
        screen = MenuPage.Create;
    }

    private int SpentPoints()
    {
        int total = 0;
        foreach (KeyValuePair<string, int> pair in basket)
        {
            StarterItemDef def = StarterCatalog.Find(pair.Key);
            if (def != null) total += def.Price * pair.Value;
        }
        return total;
    }

    private int CountOf(string id)
    {
        return basket.ContainsKey(id) ? basket[id] : 0;
    }

    private void SetCount(StarterItemDef def, int count)
    {
        if (count <= 0) basket.Remove(def.Id);
        else basket[def.Id] = Mathf.Min(count, def.MaxCount);
    }

    private void DrawCreate()
    {
        float barH = 150f;
        float viewH = DH - barH;

        float x = 28f, w = DW - 56f, gap = 12f;
        float aw = (w - gap * 3f) / 4f;
        float ah = aw * 1.33f;
        float contentH = 90f + 52f + 96f + 52f + ah + 24f + 52f + 100f + 110f + 64f +
                         StarterCatalog.Items.Length * 116f + 120f;

        Rect viewRect = new Rect(0, 0, Screen.width, viewH * S);
        Rect contentRect = new Rect(0, 0, Screen.width, contentH * S);
        scroll = GUI.BeginScrollView(viewRect, scroll, contentRect);

        float y = 24f;
        GUI.Label(R(x, y, w, 70f), "СОЗДАНИЕ ПЕРСОНАЖА", titleStyle);
        y += 90f;

        // Имя
        GUI.Label(R(x, y, w, 44f), "Имя сталкера", smallLabel);
        y += 48f;
        playerName = GUI.TextField(R(x, y, w, 84f), playerName ?? "", 14, nameFieldStyle);
        y += 104f;

        // Аватары
        GUI.Label(R(x, y, w, 44f), "Аватар", smallLabel);
        y += 48f;
        for (int i = 0; i < avatars.Length; i++)
        {
            Rect ar = R(x + i * (aw + gap), y, aw, ah);
            GUI.DrawTexture(ar, avatars[i] != null ? avatars[i] : darkTex, ScaleMode.ScaleAndCrop);
            if (avatarIndex == i) DrawBorder(ar, 5f);
            if (GUI.Button(ar, GUIContent.none, GUIStyle.none)) avatarIndex = i;
            GUI.Label(R(ar.x / S, ar.yMax / S - 44f, aw, 36f), "№ " + (i + 1), smallLabelCenter);
        }
        y += ah + 24f;

        // Сложность
        GUI.Label(R(x, y, w, 44f), "Сложность", smallLabel);
        y += 48f;
        float bw = (w - gap * 3f) / 4f;
        for (int i = 0; i < DifficultyInfo.Names.Length; i++)
        {
            if (Toggle(R(x + i * (bw + gap), y, bw, 88f), DifficultyInfo.Names[i], difficulty == i)) difficulty = i;
        }
        y += 100f;
        GUI.Label(R(x, y, w, 96f), DifficultyInfo.Descriptions[difficulty], wrapLabel);
        y += 110f;

        // Снаряжение
        int spent = SpentPoints();
        GUI.Label(R(x, y, w * 0.6f, 56f), "СТАРТОВОЕ СНАРЯЖЕНИЕ", labelStyle);
        GUI.Label(R(x + w * 0.4f, y, w * 0.6f, 56f),
            "Очки: " + (StarterCatalog.TotalPoints - spent) + " / " + StarterCatalog.TotalPoints, smallLabelRight);
        y += 64f;

        foreach (StarterItemDef def in StarterCatalog.Items)
        {
            GUI.DrawTexture(R(x, y, w, 108f), darkTex);
            int count = CountOf(def.Id);

            GUI.Label(R(x + 16f, y + 8f, w - 300f, 48f), def.Name, rowTitle);
            GUI.Label(R(x + 16f, y + 56f, w - 300f, 44f), def.Description, smallLabel);
            GUI.Label(R(x + w - 290f, y + 28f, 100f, 52f), def.Price + " оч.", smallLabel);

            bool canAdd = count < def.MaxCount && spent + def.Price <= StarterCatalog.TotalPoints;
            if (Button(R(x + w - 186f, y + 24f, 60f, 60f), "-", count > 0)) SetCount(def, count - 1);
            GUI.Label(R(x + w - 126f, y + 24f, 60f, 60f), count.ToString(), smallLabelCenter);
            if (Button(R(x + w - 66f, y + 24f, 60f, 60f), "+", canAdd)) SetCount(def, count + 1);

            y += 116f;
        }

        y += 20f;
        GUI.Label(R(x, y, w, 60f), "Неиспользованные очки сгорят. Уникальные предметы берутся по одному, расходники — до 3 шт.", smallLabel);

        GUI.EndScrollView();

        // Нижняя панель
        GUI.DrawTexture(R(0, DH - barH, DW, barH), panelTex);
        if (Button(R(24f, DH - barH + 30f, 280f, 90f), "НАЗАД")) screen = MenuPage.Main;
        if (Button(R(DW - 304f, DH - barH + 30f, 280f, 90f), "В БУНКЕР", true, true)) ConfirmCharacter();
    }

    private void ConfirmCharacter()
    {
        string trimmed = playerName != null ? playerName.Trim() : "";
        if (trimmed.Length < 2)
        {
            ShowToast("Введи имя сталкера (минимум 2 символа).");
            return;
        }

        PlayerProfile profile = new PlayerProfile();
        profile.playerName = trimmed;
        profile.avatarIndex = avatarIndex;
        profile.difficulty = difficulty;
        profile.items.Clear();
        foreach (KeyValuePair<string, int> pair in basket)
        {
            if (pair.Value > 0) profile.items.Add(new StarterItem { id = pair.Key, count = pair.Value });
        }

        ProfileSave.Save(profile);
        GameSettings.Save();
        Launch(profile);
    }

    private void Launch(PlayerProfile profile)
    {
        if (!enabled) return;
        enabled = false;
        BunkerGameLauncher.Launch(profile);
        Destroy(gameObject);
    }

    // ---------------- Helpers ----------------

    private void DrawBorder(Rect rect, float thickness)
    {
        float t = thickness * S;
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width, t), borderTex);
        GUI.DrawTexture(new Rect(rect.x, rect.yMax - t, rect.width, t), borderTex);
        GUI.DrawTexture(new Rect(rect.x, rect.y, t, rect.height), borderTex);
        GUI.DrawTexture(new Rect(rect.xMax - t, rect.y, t, rect.height), borderTex);
    }

    private void ShowToast(string text)
    {
        toast = text;
        toastUntil = Time.unscaledTime + 3f;
    }

    private void DrawToast()
    {
        if (Time.unscaledTime >= toastUntil || string.IsNullOrEmpty(toast)) return;
        float w = Mathf.Min(DW - 40f, 720f), h = 110f;
        Rect r = R((DW - w) * 0.5f, DH - h - 40f, w, h);
        GUI.DrawTexture(r, buttonOn);
        GUI.Label(r, toast, smallLabelCenter);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private Rect R(float x, float y, float w, float h)
    {
        float s = S;
        return new Rect(x * s, y * s, w * s, h * s);
    }

    private bool Button(Rect r, string text, bool isEnabled = true, bool highlight = false)
    {
        bool previous = GUI.enabled;
        GUI.enabled = isEnabled && previous;
        bool clicked = GUI.Button(r, text, highlight ? toggleStyle : buttonStyle);
        GUI.enabled = previous;
        return clicked;
    }

    private bool Toggle(Rect r, string text, bool on)
    {
        return GUI.Button(r, text, on ? toggleStyle : buttonStyle);
    }

    private void EnsureStyles()
    {
        if (stylesReady) return;
        float s = S;

        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(46f * s), fontStyle = FontStyle.Bold };
        titleStyle.normal.textColor = new Color(0.95f, 0.78f, 0.45f);

        subStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(24f * s) };
        subStyle.normal.textColor = new Color(0.7f, 0.72f, 0.68f);

        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(28f * s), fontStyle = FontStyle.Bold };
        buttonStyle.normal.background = buttonNormal;
        buttonStyle.hover.background = buttonHover;
        buttonStyle.active.background = buttonActive;
        buttonStyle.normal.textColor = new Color(0.88f, 0.87f, 0.8f);
        buttonStyle.hover.textColor = new Color(1f, 0.95f, 0.85f);

        toggleStyle = new GUIStyle(buttonStyle);
        toggleStyle.normal.background = buttonOn;
        toggleStyle.normal.textColor = new Color(1f, 0.85f, 0.55f);

        labelStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(27f * s), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
        labelStyle.normal.textColor = new Color(0.9f, 0.88f, 0.8f);

        smallLabel = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(20f * s), wordWrap = true };
        smallLabel.normal.textColor = new Color(0.68f, 0.7f, 0.66f);

        smallLabelCenter = new GUIStyle(smallLabel) { alignment = TextAnchor.MiddleCenter, wordWrap = false };
        smallLabelCenter.normal.textColor = new Color(0.92f, 0.9f, 0.82f);

        smallLabelRight = new GUIStyle(smallLabel) { alignment = TextAnchor.MiddleRight, wordWrap = false, fontStyle = FontStyle.Bold };
        smallLabelRight.normal.textColor = new Color(0.95f, 0.78f, 0.45f);

        rowTitle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(23f * s), fontStyle = FontStyle.Bold };
        rowTitle.normal.textColor = new Color(0.9f, 0.88f, 0.8f);

        wrapLabel = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(24f * s), wordWrap = true };
        wrapLabel.normal.textColor = new Color(0.82f, 0.82f, 0.75f);

        nameFieldStyle = new GUIStyle(GUI.skin.textField) { fontSize = Mathf.RoundToInt(30f * s), alignment = TextAnchor.MiddleLeft, padding = new RectOffset(18, 18, 8, 8) };

        stylesReady = true;
    }

    private static Texture2D MakeTex(Color color)
    {
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.SetPixels(new[] { color, color, color, color });
        tex.Apply();
        return tex;
    }
}
