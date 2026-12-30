using DG.Tweening;
using MyNamespace;
using UnityEngine;
using UnityEngine.UI;

// 1 con buom, canh hoa, bong bay hoac dom dom bay trong nen Home. Goc toa do la goc tren trai cua nen
public class HomeAir : MonoBehaviour
{
    private static readonly float[] SCALES = { 1f, 0.65f, 0.8f, 0.55f };
    private const float START_GAP = 3.1f;                    // moi con lech nhau may giay de khong bay cung nhip

    [SerializeField] private RectTransform rect;
    [SerializeField] private Image image;
    private Tween tween;

    // rai theo so thu tu, khong ngau nhien, de lan nao mo Home cung thay can doi
    public void OnInit(HomeSceneSO.Air data, int index, Vector2 area)
    {
        tween?.Kill();
        image.sprite = data.sprites[index % data.sprites.Length];
        image.color = Color.white;
        float width = data.size * SCALES[index % SCALES.Length];
        rect.sizeDelta = new Vector2(width, width * image.sprite.rect.height / image.sprite.rect.width);
        rect.localRotation = Quaternion.identity;
        float x = (index * 37 + 11) % 88 / 100f * area.x + width / 2f;
        float y = -(0.26f + index * 17 % 30 / 100f) * area.y;
        rect.anchoredPosition = new Vector2(x, y);
        tween = CreateTween(data, new Vector2(x, y), area).SetLoops(-1).SetLink(gameObject);
        tween.Goto(index * START_GAP % data.second, true);
    }

    // dung khi an Home
    private void OnDisable() => tween?.Pause();

    // bay tiep khi hien lai Home
    private void OnEnable() => tween?.Play();

    // moi loai co mot kieu bay
    private Sequence CreateTween(HomeSceneSO.Air data, Vector2 start, Vector2 area)
    {
        float unit = area.x / 100f;
        float time = data.second;
        Sequence sequence = DOTween.Sequence();
        switch (data.type)
        {
            case HomeAirType.Fly:                            // luon mot vong roi ve cho cu
                Move(sequence, start + new Vector2(12f, 7f) * unit, -18f, time / 4f);
                Move(sequence, start + new Vector2(18f, -3f) * unit, 10f, time / 4f);
                Move(sequence, start + new Vector2(6f, -8f) * unit, -12f, time / 4f);
                Move(sequence, start, 0f, time / 4f);
                break;
            case HomeAirType.Leaf:                           // roi tu tren xuong, vua roi vua xoay
                sequence.Append(rect.DOAnchorPosY(-0.92f * area.y, time).From(new Vector2(start.x, 0.04f * area.y)).SetEase(Ease.Linear));
                sequence.Insert(0f, rect.DOAnchorPosX(start.x + 9f * unit, time / 2f).SetEase(Ease.InOutSine));
                sequence.Insert(time / 2f, rect.DOAnchorPosX(start.x - 3f * unit, time / 2f).SetEase(Ease.InOutSine));
                sequence.Insert(0f, rect.DOLocalRotate(new Vector3(0f, 0f, -420f), time, RotateMode.FastBeyond360).SetEase(Ease.Linear));
                break;
            case HomeAirType.Rise:                           // bay tu giua man len khoi mep tren
                sequence.Append(rect.DOAnchorPosY(0.14f * area.y, time).From(new Vector2(start.x, -0.6f * area.y)).SetEase(Ease.Linear));
                sequence.Insert(0f, rect.DOAnchorPosX(start.x + 5f * unit, time / 2f).SetEase(Ease.InOutSine));
                sequence.Insert(time / 2f, rect.DOAnchorPosX(start.x - 2f * unit, time / 2f).SetEase(Ease.InOutSine));
                sequence.Insert(0f, image.DOFade(1f, time * 0.08f).From(0f));
                break;
            case HomeAirType.Glow:                           // lap loe quanh mot cho, thap hon buom
                Vector2 low = start + Vector2.down * 0.14f * area.y;
                sequence.Append(rect.DOAnchorPos(low + new Vector2(5f, 4f) * unit, time * 0.3f).From(low).SetEase(Ease.InOutSine));
                sequence.Append(rect.DOAnchorPos(low + new Vector2(-3f, -3f) * unit, time * 0.5f).SetEase(Ease.InOutSine));
                sequence.Append(rect.DOAnchorPos(low, time * 0.2f).SetEase(Ease.InOutSine));
                sequence.Insert(0f, image.DOFade(1f, time * 0.3f).From(0f));
                sequence.Insert(time * 0.3f, image.DOFade(0.2f, time * 0.3f));
                sequence.Insert(time * 0.6f, image.DOFade(1f, time * 0.2f));
                sequence.Insert(time * 0.8f, image.DOFade(0f, time * 0.2f));
                break;
        }
        return sequence;
    }

    // mot chang bay, vua di vua nghieng
    private void Move(Sequence sequence, Vector2 position, float angle, float time)
    {
        sequence.Append(rect.DOAnchorPos(position, time).SetEase(Ease.InOutSine));
        sequence.Join(rect.DOLocalRotate(new Vector3(0f, 0f, angle), time).SetEase(Ease.InOutSine));
    }
}
