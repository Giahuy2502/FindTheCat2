using System;
using UnityEngine;
using UnityEngine.UI;

// Nut bat / tat trong Settings
public class ToggleButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Sprite offSprite;
    [SerializeField] private GameObject slash;
    private bool isOn;
    private Action<bool> onChange;

    // noi nut
    private void Awake() => button.onClick.AddListener(() =>
    {
        SetOn(!isOn);
        onChange?.Invoke(isOn);
    });

    // dat trang thai dau va ham goi khi doi
    public void OnInit(bool value, Action<bool> onValueChange)
    {
        onChange = onValueChange;
        SetOn(value);
    }

    // doi hinh theo trang thai
    private void SetOn(bool value)
    {
        isOn = value;
        background.sprite = value ? onSprite : offSprite;
        slash.SetActive(!value);
    }
}
