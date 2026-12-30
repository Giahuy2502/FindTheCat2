using MyNamespace;
using TMPro;
using UnityEngine;

// 1 moc thuong chia khoa
public class KeyTierRow : MonoBehaviour
{
    [SerializeField] private ThemeItem background;
    [SerializeField] private TextMeshProUGUI keyText;
    [SerializeField] private TextMeshProUGUI hintText;

    // ve so chia can va thuong
    public void OnInit(int key, int hint, bool isDone)
    {
        background.SetRole(isDone ? ThemeRole.BoxDone : ThemeRole.Box);
        keyText.text = key + " keys";
        hintText.text = "+" + hint;
    }
}
