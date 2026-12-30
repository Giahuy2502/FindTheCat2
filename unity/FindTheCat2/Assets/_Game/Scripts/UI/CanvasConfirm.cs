using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Hoi lai truoc khi choi lai
public class CanvasConfirm : UICanvas
{
    [SerializeField] private TextMeshProUGUI contentText;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;
    [SerializeField] private Button closeButton;
    private Action onYes;

    // noi nut voi ham
    private void Awake()
    {
        yesButton.onClick.AddListener(() =>
        {
            Close(0f);
            onYes?.Invoke();
        });
        noButton.onClick.AddListener(() => Close(0f));
        closeButton.onClick.AddListener(() => Close(0f));
    }

    // dat cau hoi va viec lam khi dong y
    public void OnInit(string content, Action action)
    {
        contentText.text = content;
        onYes = action;
    }
}
