using System.Collections;
using System.Collections.Generic;
using MyNamespace;
using UnityEngine;

// Kinh lup, dua phep va luc vat tu keu khi nguoi choi bi lau
public class HelpManager : Singleton<HelpManager>
{
    [SerializeField] private HelpConfigSO helpConfigSO;
    [SerializeField] private CameraController cameraController;
    private Level level;
    private HintRing ring;
    private float idleTime;
    private bool isFreeHint;

    private GameManager GameManager => GameManager.Instance;
    private LevelManager LevelManager => LevelManager.Instance;
    private RewardManager RewardManager => RewardManager.Instance;
    private UIController UIController => UIController.Instance;
    private SoundManager SoundManager => SoundManager.Instance;
    private PlayerData PlayerData => DataManager.Instance.PlayerData;
    private bool IsDaily => level.Config.mode == LevelMode.Daily;

    // chuan bi khi vao man
    public void OnInit(Level newLevel)
    {
        level = newLevel;
        idleTime = 0f;
        isFreeHint = false;
        UIController.UpdateHint(PlayerData.Save.hint, false);
        RefreshWand();
    }

    // don khi roi man
    public void Despawn()
    {
        StopAllCoroutines();
        HideRing();
        level = null;
    }

    // dem thoi gian bi, chi level thuong
    private void Update()
    {
        if (level == null || !GameManager.IsPlaying || IsDaily || TutorialManager.Instance.IsRunning) return;
        idleTime += Time.unscaledDeltaTime;
        if (idleTime < helpConfigSO.NudgeSecond) return;
        idleTime = 0f;
        Nudge();
    }

    // goi moi khi tim duoc vat
    public void OnItemFound(int left)
    {
        idleTime = 0f;
        HideRing();
        RefreshWand();
    }

    // khoanh 1 vat, isDim thi lam toi phan con lai
    public void ShowRing(Item item, bool isDim)
    {
        HideRing();
        ring = SimplePool.Spawn<HintRing>(PoolType.HintRing, item.TouchCenter, Quaternion.identity);
        ring.OnInit(item, isDim);
    }

    // bo vong khoanh dang hien
    public void HideRing()
    {
        if (ring != null) SimplePool.Despawn(ring);
        ring = null;
    }

    // cho dung kinh lup 1 lan khong tru, huong dan level 1 dung
    public void GiveFreeHint()
    {
        isFreeHint = true;
        UIController.UpdateHint(PlayerData.Save.hint, true);
    }

    // bam kinh lup: dang co vong thi chi luot lai, khong tru them
    public void UseHint()
    {
        if (level == null || !GameManager.IsPlaying || IsDaily) return;
        if (ring == null || ring.IsDim)
        {
            Item item = GetHintItem();
            if (item == null) return;
            if (!isFreeHint && !RewardManager.TryUseHint())
            {
                UIController.ShowNoHint();
                return;
            }
            isFreeHint = false;
            LevelManager.OnHintUsed();
            UIController.UpdateHint(PlayerData.Save.hint, false);
            ShowRing(item, false);
        }
        cameraController.LookAt(ring.Item.TouchCenter);
        SoundManager.PlayFx(FxID.Hint);
        TutorialManager.Instance.OnAction(TutorialAction.Hint);
    }

    // xem quang cao o popup het kinh lup
    public void AddHintByAd()
    {
        AdsManager.Instance.ShowRewarded(() =>
        {
            RewardManager.AddHint(helpConfigSO.AdHintAmount);
            UIController.UpdateHint(PlayerData.Save.hint, isFreeHint);
        });
    }

    // bam dua phep: xem quang cao roi tim ho may vat
    public void UseWand()
    {
        if (level == null || !GameManager.IsPlaying || !IsWandReady()) return;
        AdsManager.Instance.ShowRewarded(() =>
        {
            PlayerData.Save.playing.isWandUsed = true;
            PlayerData.SetDirty();
            RefreshWand();
            StartCoroutine(CoWand());
        });
    }

    // luot toi tung vat roi tim nhu cham tay
    private IEnumerator CoWand()
    {
        yield return null;                                   // cho popup quang cao dong han
        for (int i = 0; i < helpConfigSO.WandAmount; i++)
        {
            Item item = GetHintItem();
            if (item == null || !GameManager.IsPlaying) yield break;
            cameraController.LookAt(item.TouchCenter);
            yield return new WaitForSeconds(0.65f);
            if (!GameManager.IsPlaying) yield break;
            LevelManager.OnItemFound(item, true);
            yield return new WaitForSeconds(0.5f);
        }
    }

    // vat gan giua man hinh nhat tu ngo nguay va keu
    private void Nudge()
    {
        if (level.CountLeft() > helpConfigSO.NudgeMaxLeft) return;
        Vector3 center = cameraController.ScreenToWorld(new Vector2(Screen.width, Screen.height) * 0.5f);
        Item nearest = null;
        foreach (Item item in GetLeftItems())
        {
            if (nearest == null || (item.TouchCenter - center).sqrMagnitude < (nearest.TouchCenter - center).sqrMagnitude) nearest = item;
        }
        if (nearest == null) return;
        nearest.Wiggle();
        SoundManager.PlayFx(FxID.Call, 1.15f);
        float x = cameraController.WorldToScreen(nearest.TouchCenter).x;
        if (x < 0f || x > Screen.width) EffectManager.Instance.PlayCallText(x < 0f);
    }

    // hien hoac an nut dua phep
    private void RefreshWand() => UIController.UpdateWand(IsWandReady());

    // dua phep chi co khi con it vat, moi level 1 lan
    private bool IsWandReady()
    {
        if (IsDaily || PlayerData.Save.playing.isWandUsed) return false;
        int left = level.CountLeft();
        return level.Config.level >= helpConfigSO.WandFromLevel && left > 0 && left <= helpConfigSO.WandMaxLeft
            && level.Items.Count >= helpConfigSO.WandMinItem;
    }

    // uu tien vat chinh, het vat chinh moi chi do phu
    private Item GetHintItem()
    {
        Item first = null;
        foreach (Item item in GetLeftItems())
        {
            if (item.Type == ItemType.Main) return item;
            if (first == null) first = item;
        }
        return first;
    }

    // cac vat bat buoc con lai
    private IEnumerable<Item> GetLeftItems()
    {
        foreach (Item item in level.Items)
        {
            if (!item.IsFound && item.Type != ItemType.Key) yield return item;
        }
    }
}
