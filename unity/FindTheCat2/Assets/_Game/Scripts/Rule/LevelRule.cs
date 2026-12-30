using System.Collections.Generic;

public static class LevelRule
{
    public const int HARD_STEP = 5;

    // level trong bang thi doc bang, het bang thi quay vong cac tranh trong loopMaps
    public static LevelEntry GetEntry(int level, IReadOnlyList<LevelEntry> table, IReadOnlyList<int> loopMaps)
    {
        if (level <= table.Count) return table[level - 1];
        bool isHard = level % HARD_STEP == 0;
        bool isOdd = level % 2 == 1;
        return new LevelEntry
        {
            mapId = loopMaps[level * 3 % loopMaps.Count],
            isFlip = level / 3 % 2 == 1,
            isHard = isHard,
            sideACount = isHard || isOdd ? 6 : 0,
            sideBCount = isHard ? 6 : isOdd ? 0 : 8
        };
    }

    // tao cau hinh level thuong: vat nao, do phu nam cho nao
    public static LevelConfig GetNormal(int level, LevelEntry entry, int itemCount, int spotCount, int keyCount)
    {
        LevelConfig config = new LevelConfig
        {
            mode = MyNamespace.LevelMode.Normal, level = level,
            mapId = entry.mapId, isFlip = entry.isFlip, isHard = entry.isHard, isSpecial = entry.isSpecial
        };
        bool isAllItems = entry.itemIds == null || entry.itemIds.Length == 0;
        config.itemIds.AddRange(isAllItems ? SeededPick.Pick(itemCount, itemCount, level) : entry.itemIds);
        if (entry.isSpecial && entry.hideIds != null) config.itemIds.RemoveAll(id => System.Array.IndexOf(entry.hideIds, id) >= 0);

        int total = entry.sideACount + entry.sideBCount + keyCount;
        List<int> spots = SeededPick.Pick(total, spotCount, level + 50);
        for (int i = 0; i < spots.Count; i++)
        {
            MyNamespace.ItemType type = i < entry.sideACount ? MyNamespace.ItemType.SideA
                : i < entry.sideACount + entry.sideBCount ? MyNamespace.ItemType.SideB : MyNamespace.ItemType.Key;
            config.spotItems.Add(new SpotItem(type, spots[i]));
        }
        return config;
    }

    // month tinh tu 1 den 12
    public static LevelConfig GetDaily(int month, int day, int mapId, int itemAmount, int itemCount)
    {
        LevelConfig config = new LevelConfig
        {
            mode = MyNamespace.LevelMode.Daily, level = day,
            mapId = mapId, isFlip = day % 2 == 1
        };
        config.itemIds.AddRange(SeededPick.Pick(itemAmount, itemCount, (month - 1) * 40 + day + 99));
        return config;
    }
}
