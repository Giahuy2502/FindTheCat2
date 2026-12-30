using DG.Tweening;
using UnityEngine;

// Vong xanh khoanh vat trong canh. Loai co man toi dung cho huong dan
public class HintRing : GameUnit
{
    private const float RING_SCALE = 1.35f;                  // vong rong hon vung cham mot chut

    [SerializeField] private Transform ring;
    [SerializeField] private GameObject shade;               // nen toi co lo tron o giua
    private Tween tween;

    public Item Item { get; private set; }
    public bool IsDim { get; private set; }

    // khoanh quanh item, isDim thi lam toi phan con lai cua canh
    public void OnInit(Item item, bool isDim)
    {
        Item = item;
        IsDim = isDim;
        TF.position = item.TouchCenter;
        TF.localScale = Vector3.one * (item.TouchRadius * RING_SCALE * 2f);   // hinh trong prefab rong dung 1 don vi
        shade.SetActive(isDim);
        ring.localScale = Vector3.one * 1.22f;
        tween = ring.DOScale(1f, 0.7f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    // dung tween khi ve pool
    public override void OnDespawn()
    {
        tween?.Kill();
        tween = null;
        Item = null;
    }
}
