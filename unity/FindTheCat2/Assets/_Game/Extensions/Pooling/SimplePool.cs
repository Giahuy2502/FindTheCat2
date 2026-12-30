using System.Collections.Generic;
using MyNamespace;
using UnityEngine;

public static class SimplePool
{
    private static readonly Dictionary<PoolType, Pool> pools = new Dictionary<PoolType, Pool>();

    // xoa pool cu khi bam Play trong Editor ma tat Domain Reload
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatic() => pools.Clear();

    // tao san mot so object cho pool, PoolControl goi luc mo game
    public static void PreLoad(GameUnit prefab, int amount, Transform parent)
    {
        pools[prefab.PoolType] = new Pool(prefab, amount, parent);
    }

    // lay 1 object tu pool ra dung
    public static T Spawn<T>(PoolType poolType, Vector3 pos, Quaternion rot) where T : GameUnit
    {
        if (pools.TryGetValue(poolType, out Pool pool)) return pool.Spawn(pos, rot) as T;
        Debug.LogError(poolType + " chua PreLoad");
        return null;
    }

    // tra 1 object ve pool
    public static void Despawn(GameUnit unit)
    {
        if (unit != null && pools.TryGetValue(unit.PoolType, out Pool pool)) pool.Despawn(unit);
    }

    // thu tat ca object dang dung ve pool, goi khi doi man
    public static void CollectAll()
    {
        foreach (Pool pool in pools.Values) pool.Collect();
    }
}

public class Pool
{
    private readonly GameUnit prefab;
    private readonly Transform parent;
    private readonly Stack<GameUnit> inActives = new Stack<GameUnit>();
    private readonly List<GameUnit> actives = new List<GameUnit>();

    // tao pool moi va tao san amount object
    public Pool(GameUnit prefab, int amount, Transform parent)
    {
        this.prefab = prefab;
        this.parent = parent;
        for (int i = 0; i < amount; i++) inActives.Push(Create());
    }

    // tao them 1 object moi, dang tat
    private GameUnit Create()
    {
        GameUnit unit = UnityEngine.Object.Instantiate(prefab, parent);
        unit.gameObject.SetActive(false);
        return unit;
    }

    // lay object dang ranh, het thi tao them
    public GameUnit Spawn(Vector3 pos, Quaternion rot)
    {
        GameUnit unit = inActives.Count > 0 ? inActives.Pop() : Create();
        unit.TF.SetPositionAndRotation(pos, rot);
        unit.IsSpawned = true;
        unit.gameObject.SetActive(true);
        actives.Add(unit);
        return unit;
    }

    // tat object va dua ve danh sach ranh
    public void Despawn(GameUnit unit)
    {
        if (!unit.IsSpawned) return;      // goi 2 lan cung khong sao
        unit.IsSpawned = false;
        unit.OnDespawn();
        unit.gameObject.SetActive(false);
        unit.TF.SetParent(parent, false);                // roi khoi level, neu khong se bi huy theo level
        actives.Remove(unit);
        inActives.Push(unit);
    }

    // thu het object dang dung cua pool nay
    public void Collect()
    {
        for (int i = actives.Count - 1; i >= 0; i--) Despawn(actives[i]);
    }
}
