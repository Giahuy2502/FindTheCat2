using MyNamespace;
using UnityEngine;

public class GameUnit : MonoBehaviour
{
    [SerializeField] private PoolType poolType;
    private Transform tf;

    public PoolType PoolType => poolType;
    public bool IsSpawned { get; set; }   // chi Pool duoc ghi
    public Transform TF
    {
        get
        {
            if (tf == null) tf = transform;
            return tf;
        }
    }

    // Pool goi khi thu hoi: dung tween, coroutine, invoke cua chinh minh o day
    public virtual void OnDespawn()
    {
    }
}
