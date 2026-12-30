using System;
using MyNamespace;
using UnityEngine;

// Con so cua Daily, moi muc 1 dong theo thu tu cua DailyMode
[CreateAssetMenu(fileName = "DailyConfigSO", menuName = "Game/DailyConfigSO")]
public class DailyConfigSO : ScriptableObject
{
    [Serializable] public struct ModeInfo { public int itemAmount; public float second; }

    [SerializeField] private ModeInfo[] modes;
    [SerializeField] private int heart = 3;
    [SerializeField] private float reviveSecond = 30f;
    [SerializeField] private int firstWinHint = 1;

    public int Heart => heart;
    public float ReviveSecond => reviveSecond;
    public int FirstWinHint => firstWinHint;

    // lay so vat va thoi gian cua 1 muc
    public ModeInfo GetMode(DailyMode mode) => modes[(int)mode];
}
