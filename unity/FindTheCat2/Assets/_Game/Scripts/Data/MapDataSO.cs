using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapDataSO", menuName = "Game/MapDataSO")]
public class MapDataSO : ScriptableObject
{
    [Serializable] private struct MapInfo { public int mapId; public int itemCount; public int spotCount; }

    [SerializeField] private List<LevelEntry> levels;        // level dat tay, tu 1
    [SerializeField] private List<int> loopMaps;             // tranh dung lai khi het level dat tay
    [SerializeField] private List<MapInfo> mapInfos;         // tool dien, khong tro toi scene level
    [SerializeField] private int keyFromLevel = 6;
    [SerializeField] private int keyPerLevel = 3;

    // tao cau hinh cho level thuong
    public LevelConfig GetNormal(int level)
    {
        LevelEntry entry = LevelRule.GetEntry(level, levels, loopMaps);
        MapInfo info = GetInfo(entry.mapId);
        int keyCount = level >= keyFromLevel ? keyPerLevel : 0;
        return LevelRule.GetNormal(level, entry, info.itemCount, info.spotCount, keyCount);
    }

    // tao cau hinh cho Daily cua ngay date
    public LevelConfig GetDaily(DateTime date, MyNamespace.DailyMode dailyMode, int itemAmount)
    {
        int mapId = loopMaps[date.Day % loopMaps.Count];
        LevelConfig config = LevelRule.GetDaily(date.Month, date.Day, mapId, itemAmount, GetInfo(mapId).itemCount);
        config.date = date.Date;
        config.dailyMode = dailyMode;
        return config;
    }

    // lay so vat va so cho dat do cua 1 tranh
    private MapInfo GetInfo(int mapId) => mapInfos.Find(info => info.mapId == mapId);
}
