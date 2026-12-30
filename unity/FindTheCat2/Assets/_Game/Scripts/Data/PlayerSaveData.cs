using System;
using System.Collections.Generic;

// Du lieu nguoi choi ghi ra JSON. Chi them field, khong doi ten field da phat hanh
[Serializable]
public class PlayerSaveData
{
    public int version = 1;
    public int level = 1;
    public int hint = 4;
    public int key;
    public int keyTier;
    public int giftBar;
    public int giftCount;
    public bool isSoundOn = true;
    public bool isMusicOn = true;
    public bool isNightOn;
    public bool isNoAds;
    public bool isTutorialDone;
    public bool isNewAlbum;          // co hinh album moi chua xem
    public List<int> seenFeatures = new List<int>();
    public PlayingSave playing = new PlayingSave();
    public List<int> specials = new List<int>();    // mapId cua cac vat dac biet da tim
    public List<MapItems> collection = new List<MapItems>();
    public List<DailyWin> dailyWins = new List<DailyWin>();
    public WheelSave wheel = new WheelSave();
    public TaskSave task = new TaskSave();
}

[Serializable] public class PlayingSave { public int level; public bool isWandUsed; public List<int> foundIds = new List<int>(); }

[Serializable] public class MapItems { public int mapId; public List<int> itemIds = new List<int>(); }

[Serializable] public class DailyWin { public string date; public int mode; }

[Serializable] public class WheelSave { public string date; public int spinLeft; public int[] values; }

[Serializable] public class TaskSave { public string date; public int level; public int item; public int daily; public bool isClaimed; }
