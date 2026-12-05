using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TimeUI : MonoBehaviour
{
    public TMP_Text timeText;

    [Header("Кнопки управления временем")]
    public Button btnPause;
    public Button btnSpeed1x;
    public Button btnSpeed2x;

    void Start()
    {
        if (TimeManager.Instance != null)
            TimeManager.Instance.OnTimeChanged += UpdateUI;

        UpdateUI();
        UpdateButtonHighlights();
    }

    void Update()
    {
        UpdateButtonHighlights();
    }

    void UpdateUI()
    {
        if (timeText != null && TimeManager.Instance != null)
            timeText.text = TimeManager.Instance.GetTimeString();
    }

    void UpdateButtonHighlights()
    {
        SetButtonColor(btnPause, new Color(0.169f, 0.169f, 0.169f));
        SetButtonColor(btnSpeed1x, new Color(0.169f, 0.169f, 0.169f));
        SetButtonColor(btnSpeed2x, new Color(0.169f, 0.169f, 0.169f));
        if (TimeManager.Instance.IsPaused)
            SetButtonColor(btnPause, new Color(1f, 0.549f, 0f));
        else if (Mathf.Approximately(TimeManager.Instance.GameSpeed, 2f))
            SetButtonColor(btnSpeed2x, new Color(1f, 0.549f, 0f));
        else
            SetButtonColor(btnSpeed1x, new Color(1f, 0.549f, 0f));
    }

    void SetButtonColor(Button btn, Color color)
    {
        if (btn != null && btn.GetComponent<Image>() != null)
            btn.GetComponent<Image>().color = color;
    }
}