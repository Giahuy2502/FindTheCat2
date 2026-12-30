using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasKeyHunt : HomePopup
{
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private KeyTierRow[] rows;
    [SerializeField] private Button okButton;
    [SerializeField] private Button closeButton;

    // noi nut voi ham
    private void Awake()
    {
        okButton.onClick.AddListener(() => Close(0f));
        closeButton.onClick.AddListener(() => Close(0f));
    }

    // hien moc vua xong va cac moc ke tiep
    public override void Setup()
    {
        base.Setup();
        PlayerSaveData save = DataManager.Instance.PlayerData.Save;
        keyText.text = save.key.ToString();
        int first = Mathf.Max(0, save.keyTier - 1);
        for (int i = 0; i < rows.Length; i++)
        {
            RewardConfigSO.KeyTier tier = RewardManager.Instance.RewardConfigSO.GetKeyTier(first + i);
            rows[i].OnInit(tier.key, tier.hint, first + i < save.keyTier);
        }
    }
}
