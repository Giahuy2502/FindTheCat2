using MyNamespace;
using UnityEngine;
using UnityEngine.UI;

// Nen cua Home: chon dung tranh ngay hoac dem va cho thu bay qua lai
public class HomeScenery : MonoBehaviour
{
    [SerializeField] private HomeSceneSO homeSceneSO;
    [SerializeField] private Image background;
    [SerializeField] private RectTransform airArea;
    [SerializeField] private HomeAir[] airs;
    private int index;

    // dat nen thu may roi ve lai
    public void OnInit(int newIndex)
    {
        index = newIndex;
        Apply();
    }

    // goi khi mo Home va khi nguoi choi bat tat Night
    public void Apply()
    {
        bool isNight = ThemeManager.Instance.IsNight;
        HomeSceneSO.Place place = homeSceneSO.GetPlace(index);
        background.sprite = isNight ? place.night : place.day;
        HomeSceneSO.Air data = homeSceneSO.GetAir(isNight ? HomeAirType.Glow : place.air);
        int amount = isNight ? homeSceneSO.NightAirAmount : place.airAmount;
        for (int i = 0; i < airs.Length; i++)
        {
            airs[i].gameObject.SetActive(i < amount);
            if (i < amount) airs[i].OnInit(data, i, airArea.rect.size);
        }
    }
}
