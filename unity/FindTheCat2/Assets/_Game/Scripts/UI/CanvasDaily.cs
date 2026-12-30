using System;
using System.Globalization;
using MyNamespace;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Lich Daily cua thang nay: chon ngay, chon muc roi choi
public class CanvasDaily : HomePopup
{
    [SerializeField] private DailyConfigSO dailyConfigSO;
    [SerializeField] private TextMeshProUGUI monthText;
    [SerializeField] private DayCell[] cells;                // 42 o, o dau la chu nhat
    [SerializeField] private Button[] modeButtons;           // theo thu tu cua DailyMode
    [SerializeField] private GameObject[] modeSelecteds;
    [SerializeField] private TextMeshProUGUI infoText;
    [SerializeField] private Button startButton;
    [SerializeField] private Button closeButton;
    private DateTime date;
    private DailyMode mode;

    private RewardManager RewardManager => RewardManager.Instance;
    private DateTime FirstDay => new DateTime(date.Year, date.Month, 1);

    // noi nut voi ham
    private void Awake()
    {
        closeButton.onClick.AddListener(() => Close(0f));
        startButton.onClick.AddListener(OnStartButton);
        for (int i = 0; i < cells.Length; i++)
        {
            int index = i;
            cells[i].Button.onClick.AddListener(() => OnInit(FirstDay.AddDays(index - (int)FirstDay.DayOfWeek), mode));
        }
        for (int i = 0; i < modeButtons.Length; i++)
        {
            DailyMode value = (DailyMode)i;
            modeButtons[i].onClick.AddListener(() => OnInit(date, value));
        }
    }

    // ve lai lich theo ngay va muc dang chon
    public void OnInit(DateTime selectedDate, DailyMode selectedMode)
    {
        date = selectedDate.Date;
        mode = selectedMode;
        int dayCount = DateTime.DaysInMonth(date.Year, date.Month);
        int offset = (int)FirstDay.DayOfWeek;
        int wonCount = 0;
        for (int i = 0; i < cells.Length; i++)
        {
            int day = i - offset + 1;
            bool isDay = day >= 1 && day <= dayCount;
            cells[i].gameObject.SetActive(i / 7 <= (offset + dayCount - 1) / 7);   // bo hang cuoi neu trong
            DateTime cellDate = isDay ? FirstDay.AddDays(day - 1) : default;
            bool isWon = isDay && RewardManager.IsDailyWon(cellDate);
            if (isWon) wonCount++;
            cells[i].OnInit(isDay ? day : 0, isDay && cellDate <= DateTime.Now.Date, isWon, isDay && cellDate == date);
        }
        monthText.text = date.ToString("MMMM", CultureInfo.InvariantCulture) + "  " + wonCount + " / " + dayCount + " won";
        for (int i = 0; i < modeSelecteds.Length; i++) modeSelecteds[i].SetActive(i == (int)mode);
        DailyConfigSO.ModeInfo info = dailyConfigSO.GetMode(mode);
        infoText.text = info.itemAmount + " cats, " + info.second / 60f + " minutes, " + dailyConfigSO.Heart + " hearts";
    }

    // vao choi ngay dang chon
    private void OnStartButton()
    {
        Close(0f);
        GameManager.Instance.PlayDaily(date, mode, dailyConfigSO.GetMode(mode).itemAmount);
    }
}
