using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Ba tab cung 1 co khung: hinh album, vat dac biet va moi vat da tim
public class CanvasAlbum : HomePopup
{
    [SerializeField] private AlbumDataSO albumDataSO;
    [SerializeField] private ItemThumbSO itemThumbSO;
    [SerializeField] private SpecialDataSO specialDataSO;
    [SerializeField] private AlbumCard[] cards;
    [SerializeField] private Button[] tabButtons;
    [SerializeField] private GameObject[] tabSelecteds;
    [SerializeField] private GameObject[] tabContents;
    [SerializeField] private Transform specialParent;
    [SerializeField] private SpecialCard specialPrefab;
    [SerializeField] private Transform sectionParent;
    [SerializeField] private AlbumSection sectionPrefab;
    [SerializeField] private Button closeButton;
    private readonly List<SpecialCard> specialCards = new List<SpecialCard>();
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
        for (int i = 0; i < cards.Length; i++) cards[i].OnInit(albumDataSO.GetCard(i), i < owned, i * step);
        ShowTab(0);
    }

    // doi tab, hai tab sau chi dung khi mo lan dau
    private void ShowTab(int index)
    {
        for (int i = 0; i < tabContents.Length; i++)
        {
            tabContents[i].SetActive(i == index);
            tabSelecteds[i].SetActive(i == index);
        }
        if (index == 1) RefreshSpecials();
        if (index == 2) RefreshSections();
    }

    // ve cac vat dac biet, level cua no trung so canh vi chi co o lan choi dau
    private void RefreshSpecials()
    {
        SpecialDataSO.Special[] specials = specialDataSO.Specials;
        while (specialCards.Count < specials.Length) specialCards.Add(Instantiate(specialPrefab, specialParent));
        for (int i = 0; i < specials.Length; i++)
        {
            specialCards[i].OnInit(specials[i], DataManager.PlayerData.Save.specials.Contains(specials[i].mapId), specials[i].mapId);
        }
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
