using System;
using UnityEngine;

// Khai bao prefab va so luong tao san cua tung pool, dat trong Game.unity
public class PoolControl : MonoBehaviour
{
    [Serializable]
    private struct PoolAmount
    {
        public GameUnit prefab;
        public Transform parent;
        public int amount;
    }

    [SerializeField] private PoolAmount[] poolAmounts;

    // tao san moi pool truoc khi level dau tien chay
    private void Awake()
    {
        foreach (PoolAmount pool in poolAmounts) SimplePool.PreLoad(pool.prefab, pool.amount, pool.parent);
    }
}
