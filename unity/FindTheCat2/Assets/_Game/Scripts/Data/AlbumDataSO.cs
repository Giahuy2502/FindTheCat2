using System;
using UnityEngine;

// Hinh album va ten, anh nho cua tung canh. Home dung nen khong de anh nho cua 319 vat o day
[CreateAssetMenu(fileName = "AlbumDataSO", menuName = "Game/AlbumDataSO")]
public class AlbumDataSO : ScriptableObject
{
    [Serializable]
    public struct Card
    {
        public string name;
        public string story;
        public Sprite sprite;
        public Sprite halo;                                  // quang sang va bong, dat sau hinh o Home
        public string[] talks;                               // cau noi khi bam vao o Home
    }
    [Serializable] public struct Map { public string name; public Sprite thumb; }

    [SerializeField] private Card[] cards;
    [SerializeField] private Map[] maps;                     // o dau la mapId 1

    public int CardCount => cards.Length;

    // lay hinh album thu index, het hinh thi tra ve hinh cuoi
    public Card GetCard(int index) => cards[Mathf.Clamp(index, 0, cards.Length - 1)];

    // lay ten va anh nho cua canh
    public Map GetMap(int mapId) => maps[mapId - 1];
}
