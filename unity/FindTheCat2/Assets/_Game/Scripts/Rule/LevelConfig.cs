using System;
using System.Collections.Generic;

// Du lieu 1 level da tinh xong. Level.OnInit chi doc cai nay, khong biet level thu may hay Daily
public class LevelConfig
{
    public MyNamespace.LevelMode mode;
    public int level;
    public int mapId;         // so cua thu muc LevelX chua tranh
    public bool isFlip;
    public bool isHard;
    public bool isSpecial;                     // level co vat dac biet dat san trong scene
    public DateTime date;                      // chi dung cho Daily
    public MyNamespace.DailyMode dailyMode;
    public List<int> itemIds = new List<int>();
    public List<SpotItem> spotItems = new List<SpotItem>();
}

public struct SpotItem
{
    public MyNamespace.ItemType type;
    public int spotId;
    // tao 1 do phu dat tai cho spotId
    public SpotItem(MyNamespace.ItemType type, int spotId) { this.type = type; this.spotId = spotId; }
}

// 1 dong trong bang level dat tay (level 1 den 10)
[Serializable]
public class LevelEntry
{
    public int mapId;
    public int[] itemIds;      // de trong = lay het vat chinh trong level
    public int sideACount;
    public int sideBCount;
    public bool isHard;
    public bool isFlip;
    public bool isSpecial;     // bat vat dac biet cua tranh
    public int[] hideIds;      // vat chinh nhuong cho cho vat dac biet
}
