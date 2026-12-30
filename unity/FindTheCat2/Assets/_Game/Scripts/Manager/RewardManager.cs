using System;
using MyNamespace;
using UnityEngine;

// Moi thu cong vao save cua nguoi choi di qua day: cong va luu truoc, popup hien sau
public class RewardManager : Singleton<RewardManager>
{
    [SerializeField] private RewardConfigSO rewardConfigSO;
    [SerializeField] private DailyConfigSO dailyConfigSO;
    [SerializeField] private AlbumDataSO albumDataSO;

    private PlayerData PlayerData => DataManager.Instance.PlayerData;
    private PlayerSaveData Save => PlayerData.Save;

    public RewardConfigSO RewardConfigSO => rewardConfigSO;
    public bool IsFirstDailyWin { get; private set; }
    public int DailyWinHint => dailyConfigSO.FirstWinHint;
    // so hinh album da co: co san hinh dau, sau do moi AlbumStep level them 1 hinh
    public int CardCount => Mathf.Min((Save.level - 1) / rewardConfigSO.AlbumStep + 1, albumDataSO.CardCount);

    // doi ngay thanh chuoi de luu va so sanh
    public static string ToKey(DateTime date) => date.ToString(Variables.DATE_FORMAT);

    // kiem tra tinh nang da mo o level hien tai chua
    public bool IsUnlocked(FeatureType feature) => Save.level >= rewardConfigSO.GetUnlockLevel(feature);

    // ghi nho da gioi thieu tinh nang. Tra ve true neu day la lan dau
    public bool TrySeeFeature(FeatureType feature)
    {
        if (Save.seenFeatures.Contains((int)feature)) return false;
        Save.seenFeatures.Add((int)feature);
        PlayerData.SetDirty();
        return true;
    }

    // thang level nay thi nhan hinh album thu may, -1 la khong co
    public int GetCardOnWin(int level)
    {
        int index = level / rewardConfigSO.AlbumStep;
        return level % rewardConfigSO.AlbumStep == 0 && index < albumDataSO.CardCount ? index : -1;
    }

    // ghi vat vua tim vao album, nhiem vu va so chia khoa
    public void OnItemFound(Item item, LevelConfig config)
    {
        if (item.Type == ItemType.Key) Save.key++;
        if (item.Type != ItemType.Main) return;
        GetTask().item++;
        if (item.IsSpecial)
        {
            if (!Save.specials.Contains(config.mapId)) Save.specials.Add(config.mapId);
            return;
        }
        MapItems map = Save.collection.Find(info => info.mapId == config.mapId);
        if (map == null)
        {
            map = new MapItems { mapId = config.mapId };
            Save.collection.Add(map);
        }
        if (!map.itemIds.Contains(item.Id)) map.itemIds.Add(item.Id);
    }

    // tang level va tien do thuong ngay luc thang
    public void OnWin(LevelConfig config)
    {
        IsFirstDailyWin = false;
        if (config.mode == LevelMode.Daily)
        {
            GetTask().daily++;
            string key = ToKey(config.date);
            DailyWin win = Save.dailyWins.Find(info => info.date == key);
            IsFirstDailyWin = win == null;
            if (win == null)
            {
                Save.dailyWins.Add(new DailyWin { date = key, mode = (int)config.dailyMode });
                AddHint(dailyConfigSO.FirstWinHint);
            }
            else win.mode = (int)config.dailyMode;
            return;
        }
        GetTask().level++;
        Save.level = Mathf.Max(Save.level, config.level + 1);
        Save.giftBar++;
        Save.playing = new PlayingSave();
        if (GetCardOnWin(config.level) >= 0) Save.isNewAlbum = true;
    }

    // choi lai tu dau: tra lai chia khoa nhat trong lan choi do, hint da dung thi khong tra
    public void OnRestart()
    {
        foreach (int id in Save.playing.foundIds)
        {
            if (FoundRule.ToType(id) == ItemType.Key) Save.key = Mathf.Max(0, Save.key - 1);
        }
        Save.playing = new PlayingSave();
        PlayerData.SetDirty();
    }

    // cong kinh lup
    public void AddHint(int amount)
    {
        Save.hint += amount;
        PlayerData.SetDirty();
    }

    // tru 1 kinh lup, tra ve false neu da het
    public bool TryUseHint()
    {
        if (Save.hint <= 0) return false;
        Save.hint--;
        PlayerData.SetDirty();
        return true;
    }

    // mo hop qua neu da du level
    public bool TryClaimGift(out int hint)
    {
        hint = rewardConfigSO.GiftHint;
        if (Save.giftBar < rewardConfigSO.GetGiftGoal(Save.giftCount)) return false;
        Save.giftBar = 0;
        Save.giftCount++;
        AddHint(hint);
        return true;
    }

    // nhan thuong moc chia khoa neu da du chia
    public bool TryClaimKeyTier(out int hint)
    {
        RewardConfigSO.KeyTier tier = rewardConfigSO.GetKeyTier(Save.keyTier);
        hint = tier.hint;
        if (Save.key < tier.key) return false;
        Save.keyTier++;
        AddHint(hint);
        return true;
    }

    // lay nhiem vu hom nay, qua ngay moi thi lam lai tu 0
    public TaskSave GetTask()
    {
        string today = ToKey(DateTime.Now);
        if (Save.task.date != today)
        {
            Save.task = new TaskSave { date = today };
            PlayerData.SetDirty();
        }
        return Save.task;
    }

    // kiem tra da xong ca ba nhiem vu chua
    public bool IsTaskDone()
    {
        TaskSave task = GetTask();
        return task.level >= rewardConfigSO.TaskLevel && task.item >= rewardConfigSO.TaskItem && task.daily >= rewardConfigSO.TaskDaily;
    }

    // nhan thuong nhiem vu ngay, moi ngay 1 lan
    public bool TryClaimTask(out int hint)
    {
        hint = rewardConfigSO.TaskHint;
        if (!IsTaskDone() || GetTask().isClaimed) return false;
        GetTask().isClaimed = true;
        AddHint(hint);
        return true;
    }

    // lay vong quay hom nay, qua ngay moi thi du luot tro lai
    public WheelSave GetWheel()
    {
        string today = ToKey(DateTime.Now);
        if (Save.wheel.date != today || Save.wheel.values == null || Save.wheel.values.Length != rewardConfigSO.WheelValues.Length)
        {
            Save.wheel = new WheelSave { date = today, spinLeft = rewardConfigSO.SpinPerDay, values = (int[])rewardConfigSO.WheelValues.Clone() };
            PlayerData.SetDirty();
        }
        return Save.wheel;
    }

    // luot dau tien trong ngay mien phi, cac luot sau xem quang cao
    public bool IsFreeSpin() => GetWheel().spinLeft == rewardConfigSO.SpinPerDay;

    // quay 1 luot: chon o deu nhau, cong thuong ngay, o vua trung tang them 1. Tra ve so o, -1 neu het luot
    public int Spin(out int hint)
    {
        WheelSave wheel = GetWheel();
        hint = 0;
        if (wheel.spinLeft <= 0) return -1;
        int index = UnityEngine.Random.Range(0, wheel.values.Length);
        wheel.spinLeft--;
        hint = wheel.values[index]++;
        AddHint(hint);
        return index;
    }

    // kiem tra ngay nay da thang Daily chua
    public bool IsDailyWon(DateTime date)
    {
        string key = ToKey(date);
        return Save.dailyWins.Exists(info => info.date == key);
    }
}
