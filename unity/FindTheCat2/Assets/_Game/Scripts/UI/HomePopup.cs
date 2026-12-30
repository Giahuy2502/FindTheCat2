// Popup mo tu Home. Dong lai thi Home ve lai vi so do va dau bao co the da doi
public class HomePopup : UICanvas
{
    // dong va cap nhat Home
    public override void CloseDirectly()
    {
        base.CloseDirectly();
        UIController.Instance.RefreshHome();
    }
}
