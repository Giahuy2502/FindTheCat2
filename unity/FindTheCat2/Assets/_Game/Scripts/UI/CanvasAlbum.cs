using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Hai tab cung 1 co khung: hinh album va cac vat da tim
public class CanvasAlbum : HomePopup
{
    [SerializeField] private AlbumDataSO albumDataSO;
    [SerializeField] private ItemThumbSO itemThumbSO;
    [SerializeField] private AlbumCard[] cards;
    [SerializeField] private Button[] tabButtons;
    [SerializeField] private GameObject[] tabSelecteds;
    [SerializeField] private GameObject[] tabContents;
    [SerializeField] private Transform sectionParent;
    [SerializeField] private AlbumSection sectionPrefab;
    [SerializeField] private Button closeButton;
    private readonly List<AlbumSection> sections = new List<AlbumSection>();

    private DataManager DataManager => DataManager.Instance;

    // noi nut voi ham
    private void Awake()
    {
        closeButton.onClick.AddListener(() => Close(0f));
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;
            tabButtons[i].onClick.AddListener(() => ShowTab(index));
        }
    }

    // mo album thi xoa dau bao moi
    public override void Setup()
    {
        base.Setup();
        DataManager.PlayerData.Save.isNewAlbum = false;
        DataManager.PlayerData.SetDirty();
        int owned = RewardManager.Instance.CardCount;
        int step = RewardManager.Instance.RewardConfigSO.AlbumStep;
        for (int i = 0; i < cards.Length; i++) cards[i].OnInit(albumDataSO.GetCard(i), i < owned, (i + 1) * step);
        ShowTab(0);
    }

    // doi tab, tab hai chi dung khi mo lan dau
    private void ShowTab(int index)
    {
        for (int i = 0; i < tabContents.Length; i++)
        {
            tabContents[i].SetActive(i == index);
            tabSelecteds[i].SetActive(i == index);
        }
        if (index == 1) RefreshSections();
    }

    // ve cac vat da tim theo tung canh
    private void RefreshSections()
    {
        ItemThumbSO.Map[] maps = itemThumbSO.Maps;
        while (sections.Count < maps.Length) sections.Add(Instantiate(sectionPrefab, sectionParent));
        for (int i = 0; i < maps.Length; i++)
        {
            int mapId = maps[i].mapId;
            MapItems found = DataManager.PlayerData.Save.collection.Find(info => info.mapId == mapId);
            sections[i].OnInit(albumDataSO.GetMap(mapId).name, maps[i].sprites, found);
        }
    }
}
