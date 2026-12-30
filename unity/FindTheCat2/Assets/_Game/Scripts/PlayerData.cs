using System;
using MyNamespace;
using UnityEngine;

// Giu va ghi save, khong goi manager nao
public class PlayerData
{
    private PlayerSaveData save = new PlayerSaveData();
    private bool isDirty;

    public PlayerSaveData Save => save;
    // bao la du lieu vua doi, can luu
    public void SetDirty() => isDirty = true;

    // doc save, hong thi doc ban du phong, khong co thi tao moi
    public void LoadData()
    {
        save = Read(Variables.SAVE_KEY) ?? Read(Variables.SAVE_BACKUP_KEY) ?? new PlayerSaveData();
    }

    // xoa tien do nhung giu cai dat am thanh va giao dien
    public void ResetData()
    {
        PlayerSaveData old = save;
        save = new PlayerSaveData { isSoundOn = old.isSoundOn, isMusicOn = old.isMusicOn, isNightOn = old.isNightOn };
        SetDirty();
    }

    // DataManager goi trong LateUpdate va OnApplicationPause: nhieu thay doi trong 1 frame chi ghi 1 lan
    public void SaveIfDirty()
    {
        if (!isDirty) return;
        isDirty = false;
        PlayerPrefs.SetString(Variables.SAVE_KEY, JsonUtility.ToJson(save));
        PlayerPrefs.Save();
    }

    // goi khi thang level: ban luu tot gan nhat
    public void SaveBackup()
    {
        PlayerPrefs.SetString(Variables.SAVE_BACKUP_KEY, JsonUtility.ToJson(save));
    }

    // doc 1 ban save theo key, loi thi tra ve null
    private static PlayerSaveData Read(string key)
    {
        if (!PlayerPrefs.HasKey(key)) return null;
        try
        {
            return JsonUtility.FromJson<PlayerSaveData>(PlayerPrefs.GetString(key));
        }
        catch (Exception e)
        {
            Debug.LogError("Save hong: " + key + " " + e.Message);
            return null;
        }
    }
}
