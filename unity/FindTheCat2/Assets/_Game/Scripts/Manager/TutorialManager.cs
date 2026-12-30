using MyNamespace;
using UnityEngine;

// Huong dan level 1 va loi gioi thieu khi co loai vat moi
public class TutorialManager : Singleton<TutorialManager>
{
    private enum Step { None, FindFirst, Drag, Zoom, Hint }

    [SerializeField] private CameraController cameraController;
    private Level level;
    private Step step;
    private bool isZoomed;

    private HelpManager HelpManager => HelpManager.Instance;
    private UIController UIController => UIController.Instance;
    private RewardManager RewardManager => RewardManager.Instance;
    private PlayerData PlayerData => DataManager.Instance.PlayerData;

    public bool IsRunning => step != Step.None;

    // bat dau huong dan neu la lan choi dau tien
    public void OnInit(Level newLevel)
    {
        level = newLevel;
        step = Step.None;
        isZoomed = false;
        bool isFirst = level.Config.mode == LevelMode.Normal && level.Config.level == 1
            && !PlayerData.Save.isTutorialDone && PlayerData.Save.playing.foundIds.Count == 0;
        if (!isFirst) return;
        step = Step.FindFirst;
        Focus(level.Items[0]);
        UIController.ShowCoach("Did you spot the cat?\nTap on it!", 0f);
    }

    // don khi roi man
    public void Despawn()
    {
        step = Step.None;
        level = null;
        UIController.HideCoach();
    }

    // gioi thieu 1 thu moi moi level: bat, ca, chia khoa, level kho
    public void ShowIntro()
    {
        if (IsRunning || level.Config.mode == LevelMode.Daily) return;
        if (level.CountLeft(ItemType.SideA) > 0 && RewardManager.TrySeeFeature(FeatureType.SideA))
            UIController.ShowCoach("New challenge!\nFind the cat bowls too.", 4.5f);
        else if (level.CountLeft(ItemType.SideB) > 0 && RewardManager.TrySeeFeature(FeatureType.SideB))
            UIController.ShowCoach("New challenge!\nFind the fish toys too.", 4.5f);
        else if (level.CountLeft(ItemType.Key) > 0 && RewardManager.TrySeeFeature(FeatureType.Key))
        {
            foreach (Item item in level.Items)
            {
                if (item.Type != ItemType.Key || item.IsFound) continue;
                Focus(item);
                break;
            }
            UIController.ShowCoach("Find the hidden keys\nto win extra hints.", 6f);
        }
        else if (level.Config.isHard) UIController.ShowCoach("Hard level: more to find than usual!", 3f);
    }

    // nguoi choi vua lam gi, dung buoc thi sang buoc sau
    public void OnAction(TutorialAction action)
    {
        if (action == TutorialAction.Zoom && step < Step.Zoom) isZoomed = true;
        switch (step)
        {
            case Step.FindFirst when action == TutorialAction.Found:
                step = Step.Drag;
                UIController.ShowCoach("More cats are hiding.\nDrag to look around!", 5f);
                break;
            case Step.Drag when action == TutorialAction.Drag:
                if (isZoomed)
                {
                    StartHintStep();
                    break;
                }
                step = Step.Zoom;
                UIController.ShowCoach("Need a closer look?\nPinch to zoom in.", 8f);
                break;
            case Step.Zoom when action == TutorialAction.Zoom || action == TutorialAction.Found:
                StartHintStep();
                break;
            case Step.Hint when action == TutorialAction.Hint:
                Finish();
                UIController.ShowCoach("Now find them all!", 2.5f);
                break;
            case Step.Hint when action == TutorialAction.Found:
                Finish();
                UIController.HideCoach();
                break;
        }
    }

    // cho dung thu kinh lup mien phi
    private void StartHintStep()
    {
        step = Step.Hint;
        HelpManager.GiveFreeHint();
        UIController.ShowCoach("Tap the magnifier\nto find a hidden cat.", 6f);
    }

    // danh dau da xong huong dan
    private void Finish()
    {
        step = Step.None;
        PlayerData.Save.isTutorialDone = true;
        PlayerData.SetDirty();
    }

    // luot toi va khoanh vat, lam toi phan con lai
    private void Focus(Item item)
    {
        cameraController.LookAt(item.TouchCenter);
        HelpManager.ShowRing(item, true);
    }
}
