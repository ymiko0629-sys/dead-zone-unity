[System.Serializable]
public class StarterItemDef
{
    public string Id;
    public string Name;
    public string Description;
    public int Price;
    public int MaxCount;
}

public static class StarterCatalog
{
    public const int TotalPoints = 100;

    public static readonly StarterItemDef[] Items =
    {
        new StarterItemDef { Id = "pm", Name = "Пистолет ПМ «Ветеран»", Description = "Старый служебный пистолет. Надёжный, но потрёпанный.", Price = 15, MaxCount = 1 },
        new StarterItemDef { Id = "shotgun", Name = "Обрез", Description = "Оружие ближнего боя. Громкий и смертельный в упор.", Price = 25, MaxCount = 1 },
        new StarterItemDef { Id = "ak", Name = "Автомат АКМ б/у", Description = "Списанный армейский автомат с царапинами и подтёками.", Price = 45, MaxCount = 1 },
        new StarterItemDef { Id = "ammo_pm", Name = "Патроны 9×18", Description = "Пачка на 16 патронов к пистолету.", Price = 5, MaxCount = 3 },
        new StarterItemDef { Id = "ammo_shot", Name = "Патроны 12 калибра", Description = "Картечь для обреза, 10 штук.", Price = 6, MaxCount = 3 },
        new StarterItemDef { Id = "ammo_ak", Name = "Патроны 7.62", Description = "Магазин для автомата, 30 патронов.", Price = 8, MaxCount = 3 },
        new StarterItemDef { Id = "coat", Name = "Старый комбинезон", Description = "Защищает от грязи и слабой радиации.", Price = 20, MaxCount = 1 },
        new StarterItemDef { Id = "armor", Name = "Бронежилет", Description = "Броня с вставками. Снижает урон в бою.", Price = 30, MaxCount = 1 },
        new StarterItemDef { Id = "gasmask", Name = "Противогаз", Description = "Защита от газов и пыли в аномальных зонах.", Price = 15, MaxCount = 1 },
        new StarterItemDef { Id = "dosimeter", Name = "Дозиметр", Description = "Измеряет уровень радиации вокруг.", Price = 10, MaxCount = 1 },
        new StarterItemDef { Id = "detector", Name = "Детектор аномалий", Description = "Сигнализирует о близких аномалиях.", Price = 25, MaxCount = 1 },
        new StarterItemDef { Id = "flashlight", Name = "Фонарик", Description = "Освещает тёмные подвалы и ночную Зону.", Price = 6, MaxCount = 1 },
        new StarterItemDef { Id = "medkit", Name = "Аптечка", Description = "Восстанавливает здоровье.", Price = 8, MaxCount = 3 },
        new StarterItemDef { Id = "bandage", Name = "Бинт", Description = "Останавливает кровотечение.", Price = 3, MaxCount = 3 },
        new StarterItemDef { Id = "antidote", Name = "Препарат от лучевой болезни", Description = "Снижает накопленную дозу облучения.", Price = 12, MaxCount = 2 },
        new StarterItemDef { Id = "food", Name = "Консервы", Description = "Утоляют голод в рейде.", Price = 4, MaxCount = 3 },
        new StarterItemDef { Id = "backpack", Name = "Большой рюкзак", Description = "Увеличивает место в инвентаре.", Price = 12, MaxCount = 1 },
    };

    public static StarterItemDef Find(string id)
    {
        foreach (StarterItemDef def in Items)
        {
            if (def.Id == id) return def;
        }
        return null;
    }
}
