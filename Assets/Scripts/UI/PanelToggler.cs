using UnityEngine;
using UnityEngine.UI;

public class PanelToggler : MonoBehaviour
{
    [Header("Настройки")]
    public GameObject panel;      // Панель, которую открываем/закрываем
    public Button openButton;     // Кнопка, которая открывает панель
    public Button closeButton;    // Кнопка внутри панели, которая закрывает

    void Start()
    {
        // Панель скрыта при старте
        if (panel != null)
            panel.SetActive(false);

        // Привязываем кнопки
        if (openButton != null)
            openButton.onClick.AddListener(OpenPanel);

        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePanel);
    }

    public void OpenPanel()
    {
        if (panel != null)
            panel.SetActive(true);
    }

    public void ClosePanel()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    // Если хочешь, чтобы одна кнопка и открывала, и закрывала
    public void TogglePanel()
    {
        if (panel != null)
            panel.SetActive(!panel.activeSelf);
    }
}