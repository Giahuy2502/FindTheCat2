using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Daily het tim hoac het gio
public class CanvasFail : UICanvas
{
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI leftText;
    [SerializeField] private Button reviveButton;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button closeButton;

    private GameManager GameManager => GameManager.Instance;

    // noi nut voi ham
    private void Awake()
    {
        reviveButton.onClick.AddListener(() => AdsManager.Instance.ShowRewarded(() =>
        {
            Close(0f);
            GameManager.Revive();
        }));
        retryButton.onClick.AddListener(() =>
        {
            Close(0f);
            GameManager.Restart();
        });
        closeButton.onClick.AddListener(OnBackButton);
    }

    // hien ly do thua va so con lai
    public void OnInit(bool isTimeUp, int left)
    {
        titleText.text = isTimeUp ? "Time is up" : "Out of hearts";
        leftText.text = "Only " + left + (left == 1 ? " cat" : " cats") + " to go";
    }

    // dong thi ve Home, khong the o lai man da thua
    public override void OnBackButton()
    {
        Close(0f);
        GameManager.GoHomeWithCover();
    }
}
