using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StarterItem
{
    public string id;
    public int count = 1;
}

[System.Serializable]
public class PlayerProfile
{
    public string playerName = "Сталкер";
    public int avatarIndex = 0;
    public int difficulty = 1;
    public int credits = 500;
    public int repairLevel = 0;
    public string selectedRoute = "";
    public string acceptedContract = "";
    public List<StarterItem> items = new List<StarterItem>();

    public int TotalCount
    {
        get
        {
            int total = 0;
            foreach (StarterItem item in items) total += item.count;
            return total;
        }
    }

    public int SpentPoints
    {
        get
        {
            int total = 0;
            foreach (StarterItem item in items)
            {
                StarterItemDef def = StarterCatalog.Find(item.id);
                if (def != null) total += def.Price * item.count;
            }
            return total;
        }
    }
}

public static class ProfileSave
{
    private const string Key = "bp_profile";

    public static bool HasProfile { get { return PlayerPrefs.HasKey(Key); } }

    public static PlayerProfile Load()
    {
        string json = PlayerPrefs.GetString(Key, "");
        if (string.IsNullOrEmpty(json)) return new PlayerProfile();
        PlayerProfile profile = JsonUtility.FromJson<PlayerProfile>(json);
        return profile ?? new PlayerProfile();
    }

    public static void Save(PlayerProfile profile)
    {
        PlayerPrefs.SetString(Key, JsonUtility.ToJson(profile));
        PlayerPrefs.Save();
    }

    public static void Delete()
    {
        PlayerPrefs.DeleteKey(Key);
        PlayerPrefs.Save();
    }
}

public static class DifficultyInfo
{
    public static readonly string[] Names = { "Лёгкая", "Нормальная", "Тяжёлая", "Хардкор" };

    public static readonly string[] Descriptions =
    {
        "Урон врагов -25%, добыча +25%, радиация растёт медленнее.",
        "Классические правила Зоны: баланс риска и добычи.",
        "Урон врагов +25%, добыча -15%, меньше боеприпасов.",
        "Смерть отнимает снаряжение. Сохранение только у кровати. Без подсказок на карте.",
    };

    public static string Name(int difficulty) { return Names[Mathf.Clamp(difficulty, 0, Names.Length - 1)]; }

    public static float EnemyDamage(int difficulty)
    {
        switch (difficulty) { case 0: return 0.75f; case 2: return 1.25f; case 3: return 1.35f; default: return 1f; }
    }

    public static float Loot(int difficulty)
    {
        switch (difficulty) { case 0: return 1.25f; case 2: return 0.85f; default: return 1f; }
    }

    public static float RadiationRate(int difficulty)
    {
        switch (difficulty) { case 0: return 0.75f; case 3: return 1.25f; default: return 1f; }
    }
}
