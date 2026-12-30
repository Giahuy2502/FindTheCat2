using System;
using MyNamespace;
using UnityEngine;

// Con so cua moi phan thuong: hop qua, chia khoa, nhiem vu, vong quay
[CreateAssetMenu(fileName = "RewardConfigSO", menuName = "Game/RewardConfigSO")]
public class RewardConfigSO : ScriptableObject
{
    [Serializable] public struct KeyTier { public int key; public int hint; }
    [Serializable] private struct Unlock { public FeatureType feature; public int level; }

    [Header("Mo tinh nang o level nao")]
    [SerializeField] private Unlock[] unlocks;
    [Header("Hop qua")]
    [SerializeField] private int firstGiftGoal = 3;
    [SerializeField] private int giftGoal = 5;
    [SerializeField] private int giftHint = 2;
    [SerializeField] private int adMultiply = 3;
    [Header("Chia khoa")]
    [SerializeField] private KeyTier[] keyTiers;
    [SerializeField] private KeyTier moreTier;               // het bang thi moi moc cong them bay nhieu chia
    [Header("Nhiem vu ngay")]
    [SerializeField] private int taskLevel = 3;
    [SerializeField] private int taskItem = 60;
    [SerializeField] private int taskDaily = 1;
    [SerializeField] private int taskHint = 3;
    [Header("Vong quay")]
    [SerializeField] private int[] wheelValues;
    [SerializeField] private int spinPerDay = 6;
    [Header("Album")]
    [SerializeField] private int albumStep = 5;              // xong bao nhieu level thi duoc 1 hinh

    public int GiftHint => giftHint;
    public int AdMultiply => adMultiply;
    public int TaskLevel => taskLevel;
    public int TaskItem => taskItem;
    public int TaskDaily => taskDaily;
    public int TaskHint => taskHint;
    public int[] WheelValues => wheelValues;
    public int SpinPerDay => spinPerDay;
    public int AlbumStep => albumStep;

    // so level can xong de mo hop qua tiep theo
    public int GetGiftGoal(int giftCount) => giftCount == 0 ? firstGiftGoal : giftGoal;

    // lay moc chia khoa thu index, het bang thi tu tinh tiep
    public KeyTier GetKeyTier(int index)
    {
        if (index < keyTiers.Length) return keyTiers[index];
        int more = index - keyTiers.Length + 1;
        return new KeyTier { key = keyTiers[keyTiers.Length - 1].key + more * moreTier.key, hint = moreTier.hint };
    }

    // level mo tinh nang, khong khai bao thi mo tu dau
    public int GetUnlockLevel(FeatureType feature)
    {
        foreach (Unlock unlock in unlocks)
        {
            if (unlock.feature == feature) return unlock.level;
        }
        return 1;
    }
}
