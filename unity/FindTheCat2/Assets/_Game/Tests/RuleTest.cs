using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using MyNamespace;
using NUnit.Framework;
using UnityEditor;

// So luat choi voi ket qua lay tu demo web (DemoGolden.txt)
public class RuleTest
{
    private const string GOLDEN = "Assets/_Game/Tests/DemoGolden.txt";
    private MapDataSO mapData;

    // nap bang level dang dung trong game
    [OneTimeSetUp]
    public void LoadMapData() => mapData = AssetDatabase.LoadAssetAtPath<MapDataSO>("Assets/_Game/ScriptableObject/MapDataSO.asset");

    // doc cac dong co chu dau la key, da bo phan key
    private static IEnumerable<string> ReadLines(char key) => File.ReadLines(GOLDEN).Where(line => line[0] == key).Select(line => line.Substring(2));

    // doi 1 day so cach nhau bang dau phay
    private static float[] ToFloats(string text) => text.Split(',').Select(part => float.Parse(part, CultureInfo.InvariantCulture)).ToArray();

    // level thuong phai ra dung tranh, vat va cho dat do nhu demo
    [Test]
    public void NormalLevel_SameAsDemo()
    {
        int count = 0;
        foreach (string line in ReadLines('N'))
        {
            string[] part = line.Split('|');
            LevelConfig config = mapData.GetNormal(int.Parse(part[0]));
            string actual = string.Join("|", part[0], config.mapId, config.isFlip ? 1 : 0, config.isHard ? 1 : 0, string.Join(",", config.itemIds),
                string.Join(",", config.spotItems.Select(spot => "?abk"[(int)spot.type] + spot.spotId.ToString())));
            Assert.AreEqual(line, actual);
            count++;
        }
        Assert.Greater(count, 100);
    }

    // Daily cung ngay thi moi may ra cung cac vat
    [Test]
    public void Daily_SameAsDemo()
    {
        int count = 0;
        foreach (string line in ReadLines('D'))
        {
            string[] part = line.Split('|');
            int month = int.Parse(part[0]), day = int.Parse(part[1]);
            if (day > System.DateTime.DaysInMonth(2028, month)) continue;
            LevelConfig config = mapData.GetDaily(new System.DateTime(2028, month, day), DailyMode.Easy, int.Parse(part[2]));
            string actual = string.Join("|", part[0], part[1], part[2], config.mapId, config.isFlip ? 1 : 0, string.Join(",", config.itemIds));
            Assert.AreEqual(line, actual);
            count++;
        }
        Assert.Greater(count, 100);
    }

    // cham vao dau thi trung vat nao phai giong demo
    [Test]
    public void Touch_SameAsDemo()
    {
        List<HitArea> areas = null;
        List<bool> founds = null;
        int count = 0;
        foreach (string line in File.ReadLines(GOLDEN))
        {
            string body = line.Substring(2);
            if (line[0] == 'T') areas = body.Substring(body.IndexOf('|') + 1).Split(';').Select(ToArea).ToList();
            else if (line[0] == 'F') founds = body.Select(mark => mark == '1').ToList();
            else if (line[0] == 'H')
            {
                float[] value = ToFloats(body.Replace('|', ','));
                Assert.AreEqual((int)value[3], HitRule.FindNearest(areas, founds, value[0], value[1], value[2]), line);
                count++;
            }
        }
        Assert.Greater(count, 1000);
    }

    // doi 7 so thanh 1 vung cham
    private static HitArea ToArea(string text)
    {
        float[] v = ToFloats(text);
        return new HitArea { x = v[0], y = v[1], radius = v[2], left = v[3], top = v[4], width = v[5], height = v[6] };
    }

    // id trong save phai doi qua doi lai dung loai
    [Test]
    public void FoundId_KeepsType()
    {
        foreach (ItemType type in System.Enum.GetValues(typeof(ItemType)))
        {
            Assert.AreEqual(type, FoundRule.ToType(FoundRule.ToId(type, 7)));
        }
        Assert.AreEqual(12, FoundRule.ToId(ItemType.Main, 12));
    }

    // ban cap nhat doi cho dat do phu: giu so luong da tim, khong trung, khong co id la
    [Test]
    public void Restore_KeepsAmountWhenSpotsMove()
    {
        List<int> level = Enumerable.Range(0, 45).Concat(new[] { 1002, 1003, 1005, 1012, 3001, 3002 }).ToList();
        List<int> saved = Enumerable.Range(0, 43).Concat(new[] { 1011, 1010, 1012, 3009 }).ToList();
        List<int> result = FoundRule.Restore(saved, level);
        Assert.AreEqual(43, result.Count(id => FoundRule.ToType(id) == ItemType.Main));
        Assert.AreEqual(3, result.Count(id => FoundRule.ToType(id) == ItemType.SideA));
        Assert.AreEqual(1, result.Count(id => FoundRule.ToType(id) == ItemType.Key));
        Assert.AreEqual(result.Count, result.Distinct().Count());
        Assert.IsEmpty(result.Except(level));
    }

    // save ghi ra JSON roi doc lai phai con nguyen
    [Test]
    public void SaveData_SurvivesJson()
    {
        PlayerSaveData save = new PlayerSaveData { level = 12, hint = 3, keyTier = 2 };
        save.playing.level = 12;
        save.playing.foundIds.AddRange(new[] { 4, 1003 });
        save.collection.Add(new MapItems { mapId = 5, itemIds = new List<int> { 1, 2 } });
        PlayerSaveData copy = UnityEngine.JsonUtility.FromJson<PlayerSaveData>(UnityEngine.JsonUtility.ToJson(save));
        Assert.AreEqual(12, copy.level);
        CollectionAssert.AreEqual(save.playing.foundIds, copy.playing.foundIds);
        CollectionAssert.AreEqual(save.collection[0].itemIds, copy.collection[0].itemIds);
    }

    // file save cu thieu field moi thi lay gia tri mac dinh, khong loi
    [Test]
    public void SaveData_OldFileGetsDefaults()
    {
        PlayerSaveData save = UnityEngine.JsonUtility.FromJson<PlayerSaveData>("{\"level\":7}");
        Assert.AreEqual(7, save.level);
        Assert.AreEqual(4, save.hint);
        Assert.IsTrue(save.isSoundOn);
        Assert.IsNotNull(save.playing.foundIds);
    }
}
