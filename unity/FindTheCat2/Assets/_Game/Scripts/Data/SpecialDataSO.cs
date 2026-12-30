using System;
using UnityEngine;

// Ten, cau chu va anh nho cua vat dac biet o tung canh. Hinh lon nam trong thu muc LevelX, khong tro toi tu day
[CreateAssetMenu(fileName = "SpecialDataSO", menuName = "Game/SpecialDataSO")]
public class SpecialDataSO : ScriptableObject
{
    [Serializable] public struct Special { public int mapId; public string name; public string topText; public string bottomText; public Sprite thumb; }

    [SerializeField] private Special[] specials;             // thu tu la thu tu trong album

    public Special[] Specials => specials;

    // tim thong tin theo canh
    public Special Get(int mapId) => Array.Find(specials, special => special.mapId == mapId);
}
