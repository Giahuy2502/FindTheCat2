using System;
using UnityEngine;

// Ban dau dung quang cao gia. Khi gan SDK that chi sua ben trong lop nay
public class AdsManager : Singleton<AdsManager>
{
    [SerializeField] private AdsConfigSO adsConfigSO;

    private DataManager DataManager => DataManager.Instance;
    private UIManager UIManager => UIManager.Instance;

    // cho xem quang cao co thuong. onReward goi khi xem het, onFail goi khi khong co quang cao
    public void ShowRewarded(Action onReward, Action onFail = null)
    {
        UIManager.Open<CanvasFakeAd>().OnInit(adsConfigSO.FakeAdSecond, onReward);
    }

    // quang cao giua level. onDone luon duoc goi, neu khong nguoi choi se ket
    public void TryShowInterstitial(Action onDone)
    {
        if (!adsConfigSO.IsInterstitialOn || DataManager.PlayerData.Save.isNoAds) onDone?.Invoke();
        else UIManager.Open<CanvasFakeAd>().OnInit(adsConfigSO.FakeAdSecond, onDone);
    }
}
