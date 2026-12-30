using System;
using MyNamespace;
using UnityEngine;

// Cac nen cua Home, moi nen co ban ngay va ban dem. Doi nen cung luc nhan hinh album moi
[CreateAssetMenu(fileName = "HomeSceneSO", menuName = "Game/HomeSceneSO")]
public class HomeSceneSO : ScriptableObject
{
    [Serializable]
    public struct Place
    {
        public string name;
        public Sprite day;
        public Sprite night;
        public HomeAirType air;                              // thu bay ban ngay, ban dem luon la dom dom
        public int airAmount;
    }

    [Serializable]
    public struct Air
    {
        public HomeAirType type;
        public Sprite[] sprites;
        public float size;                                   // be ngang tren man chuan
        public float second;                                 // thoi gian 1 vong
    }

    [SerializeField] private Place[] places;
    [SerializeField] private Air[] airs;
    [SerializeField] private int nightAirAmount = 9;

    public Place[] Places => places;
    public int NightAirAmount => nightAirAmount;

    // lay nen thu index, het thi quay lai nen dau
    public Place GetPlace(int index) => places[index % places.Length];

    // tim hinh va toc do cua 1 thu bay
    public Air GetAir(HomeAirType type) => Array.Find(airs, item => item.type == type);
}
