using UnityEngine;
using UnityEngine.UI;

public class CanvasNoHint : UICanvas
{
    [SerializeField] private Button adButton;
    [SerializeField] private Button closeButton;

    // noi nut voi ham
    private void Awake()
    {
        closeButton.onClick.AddListener(() => Close(0f));
        adButton.onClick.AddListener(() =>
        {
            Close(0f);
            HelpManager.Instance.AddHintByAd();
        });
    }
}
