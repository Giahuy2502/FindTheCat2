using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CanvasTasks : HomePopup
{
    [SerializeField] private TaskRow levelRow;
    [SerializeField] private TaskRow itemRow;
    [SerializeField] private TaskRow dailyRow;
    [SerializeField] private Button claimButton;
    [SerializeField] private TextMeshProUGUI claimText;
    [SerializeField] private Button closeButton;

    private RewardManager RewardManager => RewardManager.Instance;

    // noi nut voi ham
    private void Awake()
    {
        closeButton.onClick.AddListener(() => Close(0f));
        claimButton.onClick.AddListener(OnClaimButton);
    }

    // ve lai tien do 3 nhiem vu
    public override void Setup()
    {
        base.Setup();
        TaskSave task = RewardManager.GetTask();
        RewardConfigSO config = RewardManager.RewardConfigSO;
        levelRow.OnInit(task.level, config.TaskLevel);
        itemRow.OnInit(task.item, config.TaskItem);
        dailyRow.OnInit(task.daily, config.TaskDaily);
        claimButton.interactable = RewardManager.IsTaskDone() && !task.isClaimed;
        claimText.text = task.isClaimed ? "Claimed today" : "Claim " + config.TaskHint + " hints";
    }

    // nhan thuong roi hien popup qua
    private void OnClaimButton()
    {
        if (!RewardManager.TryClaimTask(out int hint)) return;
        Close(0f);
        UIController.Instance.ShowGift("TASKS COMPLETE!", hint, false, UIController.Instance.RefreshHome);
    }
}
