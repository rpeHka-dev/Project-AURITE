using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuotaUI : MonoBehaviour
{
    [Header("UI элементы")]
    public TMP_Text valueText;
    public TMP_Text cooldownText;
    public Button sendButton;

    [Header("Панель отправки")]
    public GameObject sendPanel;
    public Slider sendSlider;
    public TMP_Text sliderValueText;
    public Button confirmSendButton;

    [Header("Текст ошибки")]
    public TMP_Text errorText;

    [Header("Дни до квоты")]
    public TMP_Text daysLeftText; // <--- НОВОЕ ПОЛЕ

    [Header("Провалы подряд")]
    public TMP_Text failedText;

    void Start()
    {
        if (QuotaManager.Instance != null)
        {
            QuotaManager.Instance.OnQuotaChanged += UpdateUI;
            UpdateUI();
        }

        if (TimeManager.Instance != null)
        {
            TimeManager.Instance.OnTimeChanged += UpdateUI; // Подписываемся на смену дня
        }

        sendButton.onClick.AddListener(OpenSendPanel);
        confirmSendButton.onClick.AddListener(ConfirmSend);
        sendSlider.onValueChanged.AddListener(UpdateSliderText);

        sendPanel.SetActive(false);
        if (errorText != null) errorText.text = "";
    }

    void OnDestroy()
    {
        if (QuotaManager.Instance != null)
            QuotaManager.Instance.OnQuotaChanged -= UpdateUI;

        if (TimeManager.Instance != null)
            TimeManager.Instance.OnTimeChanged -= UpdateUI;
    }

    void UpdateUI()
    {
        var qm = QuotaManager.Instance;
        var tm = TimeManager.Instance;

        // Обновляем текст квоты
        if (qm != null && valueText != null)
            valueText.text = $"{qm.auriteSentThisMonth} / {qm.currentQuota}";

        if (qm != null && failedText != null)
            failedText.text = $"Провалов подряд: {qm.failedMonthsInRow} / {qm.maxFailedMonths}";

        // Обновляем кулдаун
        if (qm != null && cooldownText != null)
        {
            if (qm.IsOnCooldown)
            {
                sendButton.interactable = false;
                cooldownText.text = $"Перезарядка: {qm.GetCooldownDaysLeft()} дн.";
            }
            else
            {
                sendButton.interactable = qm.CanSend();
                cooldownText.text = "Готово к отправке";
            }
        }

        // === ДНИ ДО КВОТЫ ===
        if (tm != null && daysLeftText != null)
        {
            // Вычисляем, сколько дней осталось до 30-го дня
            int daysLeft = tm.daysPerMonth - (tm.currentDay % tm.daysPerMonth);
            if (daysLeft == 0) daysLeft = tm.daysPerMonth; // Если сегодня день сдачи
            daysLeftText.text = $"Осталось: {daysLeft} дн.";
        }
    }

    void OpenSendPanel()
    {
        var qm = QuotaManager.Instance;
        if (!qm.CanSend()) return;

        sendPanel.SetActive(true);
        if (errorText != null) errorText.text = "";

        int maxSend = qm.GetMaxSendAmount();
        int maxByResources = ResourceManager.Instance.aurite;
        sendSlider.maxValue = Mathf.Min(maxSend, maxByResources);
        sendSlider.value = qm.minSendAmount;

        UpdateSliderText(qm.minSendAmount);
    }

    void UpdateSliderText(float value)
    {
        sliderValueText.text = $"{Mathf.RoundToInt(value)} / {QuotaManager.Instance.GetMaxSendAmount()}";
        if (errorText != null) errorText.text = "";
    }

    void ConfirmSend()
    {
        int amount = Mathf.RoundToInt(sendSlider.value);

        if (ResourceManager.Instance.aurite < amount)
        {
            if (errorText != null)
                errorText.text = "Не хватает аурита!";
            return;
        }

        QuotaManager.Instance.SendAurite(amount);
        sendPanel.SetActive(false);
    }
}