using System;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Bao vua mo tinh nang moi
public class CanvasNewFeature : HomePopup
{
    [Serializable] private struct Info { public FeatureType feature; [TextArea] public string content; }

    [SerializeField] private Info[] infos;
    [SerializeField] private TextMeshProUGUI contentText;
    [SerializeField] private Button okButton;

    // noi nut
    private void Awake() => okButton.onClick.AddListener(() => Close(0f));

    // lay cau gioi thieu cua tinh nang
    public void OnInit(FeatureType feature) => contentText.text = Array.Find(infos, info => info.feature == feature).content;
}
