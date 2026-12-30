using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Cac vat cua 1 canh trong album
public class AlbumSection : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private Transform grid;
    [SerializeField] private AlbumCell cellPrefab;
    private readonly List<AlbumCell> cells = new List<AlbumCell>();

    // tao o neu chua co roi ve theo save
    public void OnInit(string mapName, Sprite[] sprites, MapItems found)
    {
        nameText.text = mapName;
        while (cells.Count < sprites.Length) cells.Add(Instantiate(cellPrefab, grid));
        int count = 0;
        for (int i = 0; i < sprites.Length; i++)
        {
            bool isFound = found != null && found.itemIds.Contains(i);
            if (isFound) count++;
            cells[i].OnInit(sprites[i], isFound);
        }
        countText.text = count + " / " + sprites.Length;
    }
}
