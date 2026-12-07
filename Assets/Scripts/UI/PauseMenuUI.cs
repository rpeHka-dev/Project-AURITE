using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Срабатывает раньше BuildUIManager, чтобы Esc сначала отменял выбор здания
[DefaultExecutionOrder(-10)]
public class PauseMenuUI : MonoBehaviour
{
    public GameObject panel;
    public Button continueButton;
    public Button menuButton;
    public BuildUIManager buildUI;
    public string menuSceneName = "Main menu";

    private bool wasPaused;

    void Start()
    {
        panel.SetActive(false);
        continueButton.onClick.AddListener(Close);
        menuButton.onClick.AddListener(OpenMainMenu);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            OnEscape();
    }

    void OnEscape()
    {
        if (panel.activeSelf)
        {
            Close();
            return;
        }

        if (buildUI != null && buildUI.HasSelection) return;
        if (QuotaManager.Instance != null && QuotaManager.Instance.IsGameOver) return;

        Open();
    }

    void Open()
    {
        // Запоминаем, стояла ли игра на паузе до меню
        wasPaused = TimeManager.Instance.IsPaused;
        if (!wasPaused)
            TimeManager.Instance.TogglePause();

        panel.SetActive(true);
    }

    void Close()
    {
        panel.SetActive(false);
        if (!wasPaused)
            TimeManager.Instance.TogglePause();
    }

    void OpenMainMenu()
    {
        SceneManager.LoadScene(menuSceneName);
    }
}
