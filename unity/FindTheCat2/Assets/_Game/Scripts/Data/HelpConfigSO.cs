using UnityEngine;

// Con so cua kinh lup, dua phep va luc vat tu goi y
[CreateAssetMenu(fileName = "HelpConfigSO", menuName = "Game/HelpConfigSO")]
public class HelpConfigSO : ScriptableObject
{
    [SerializeField] private float nudgeSecond = 16f;        // khong tim them duoc bao lau thi vat tu keu
    [SerializeField] private int nudgeMaxLeft = 8;           // chi keu khi con it vat
    [SerializeField] private int wandFromLevel = 8;
    [SerializeField] private int wandMaxLeft = 5;
    [SerializeField] private int wandAmount = 3;
    [SerializeField] private int wandMinItem = 15;
    [SerializeField] private int adHintAmount = 2;

    public float NudgeSecond => nudgeSecond;
    public int NudgeMaxLeft => nudgeMaxLeft;
    public int WandFromLevel => wandFromLevel;
    public int WandMaxLeft => wandMaxLeft;
    public int WandAmount => wandAmount;
    public int WandMinItem => wandMinItem;
    public int AdHintAmount => adHintAmount;
}
