using System;
using UnityEngine;

// Anh nho cua moi vat, chi CanvasAlbum tro toi nen chi nap khi mo album
[CreateAssetMenu(fileName = "ItemThumbSO", menuName = "Game/ItemThumbSO")]
public class ItemThumbSO : ScriptableObject
{
    [Serializable] public struct Map { public int mapId; public Sprite[] sprites; }

    [SerializeField] private Map[] maps;

    public Map[] Maps => maps;
}
