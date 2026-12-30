using System;
using System.Collections;
using UnityEngine;

public class DataManager : Singleton<DataManager>
{
    [SerializeField] private MapDataSO mapDataSO;
    private readonly PlayerData playerData = new PlayerData();
    private readonly LevelSlot currentSlot = new LevelSlot();
    private readonly LevelSlot nextSlot = new LevelSlot();
    private Level currentLevel;

    public PlayerData PlayerData => playerData;
    public MapDataSO MapDataSO => mapDataSO;
    // tien do tai truoc, LoadingManager ve len thanh nap. Tai loi cung tinh la xong, vao level se bao sau
    public float PreloadProgress => nextSlot.IsDone ? 1f : nextSlot.Progress;

    // goi trong luc hien man thang: tai truoc tranh ke tiep, scene do tu an cho toi khi duoc choi
    public void PreloadLevel(int mapId)
    {
        if (currentSlot.IsMap(mapId)) return;
        nextSlot.Load(mapId);
    }

    // onProgress de ve thanh nap. onDone nhan null neu loi, vi du mat mang khi level nam tren server
    public IEnumerator CoLoadLevel(int mapId, Action<float> onProgress, Action<Level> onDone)
    {
        DespawnCurrentLevel();
        if (!currentSlot.IsMap(mapId))
        {
            if (nextSlot.IsMap(mapId)) currentSlot.TakeFrom(nextSlot);
            else currentSlot.Load(mapId);
        }
        while (!currentSlot.IsDone)
        {
            onProgress?.Invoke(currentSlot.Progress);
            yield return null;
        }
        currentLevel = currentSlot.GetLevel();
        if (currentLevel == null) currentSlot.Unload();   // lan sau thu tai lai tu dau
        onDone(currentLevel);
    }

    // don va an level dang choi, chua go scene de choi lai cho nhanh
    public void DespawnCurrentLevel()
    {
        if (currentLevel == null) return;
        currentLevel.Despawn();
        currentLevel = null;
    }

    // cuoi moi frame, co thay doi thi luu 1 lan
    private void LateUpdate() => playerData.SaveIfDirty();

    // luu khi nguoi choi thoat ra ngoai app
    private void OnApplicationPause(bool isPause)
    {
        if (isPause) playerData.SaveIfDirty();
    }
}
