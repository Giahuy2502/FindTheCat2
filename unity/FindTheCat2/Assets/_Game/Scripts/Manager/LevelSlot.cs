using MyNamespace;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

// Giu 1 scene level da tai tu Addressables. Quy tac: moi Load phai co dung 1 Unload, nen gom ca hai vao day
public class LevelSlot
{
    private int mapId;                                 // 0 = dang trong
    private AsyncOperationHandle<SceneInstance> handle;

    public bool IsDone => handle.IsDone;
    public float Progress => handle.PercentComplete;

    // kiem tra o nay co dang giu tranh id khong
    public bool IsMap(int id) => mapId == id && mapId != 0;

    // bat dau tai scene level chong len Game.unity, dang giu level khac thi tu tra level cu
    public void Load(int id)
    {
        if (IsMap(id)) return;
        Unload();
        mapId = id;
        handle = Addressables.LoadSceneAsync(Variables.LEVEL_ADDRESS + id, LoadSceneMode.Additive);
    }

    // go scene va giai phong bo nho. Dang tai do thi doi tai xong moi go
    public void Unload()
    {
        if (mapId == 0) return;
        AsyncOperationHandle<SceneInstance> old = handle;
        mapId = 0;
        handle = default;
        if (old.IsDone) UnloadScene(old);
        else old.Completed += UnloadScene;
    }

    // nhan level da tai san tu o khac, o kia thanh trong
    public void TakeFrom(LevelSlot other)
    {
        Unload();
        mapId = other.mapId;
        handle = other.handle;
        other.mapId = 0;
        other.handle = default;
    }

    // tim component Level o goc scene, tra ve null neu tai loi
    public Level GetLevel()
    {
        if (handle.Status != AsyncOperationStatus.Succeeded) return null;
        foreach (GameObject root in handle.Result.Scene.GetRootGameObjects())
        {
            if (root.TryGetComponent(out Level level)) return level;
        }
        return null;
    }

    // tai thanh cong thi go scene, tai loi thi chi can tra handle
    private static void UnloadScene(AsyncOperationHandle<SceneInstance> old)
    {
        if (old.Status == AsyncOperationStatus.Succeeded) Addressables.UnloadSceneAsync(old);
        else Addressables.Release(old);
    }
}
