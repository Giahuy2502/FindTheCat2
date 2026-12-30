using UnityEngine;

[CreateAssetMenu(fileName = "AdsConfigSO", menuName = "Game/AdsConfigSO")]
public class AdsConfigSO : ScriptableObject
{
    [SerializeField] private bool isInterstitialOn;          // quang cao giua level, demo khong co nen tat
    [SerializeField] private float fakeAdSecond = 3f;

    public bool IsInterstitialOn => isInterstitialOn;
    public float FakeAdSecond => fakeAdSecond;
}
