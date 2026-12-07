using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text reasonText;
    public Button restartButton;
    public Button menuButton;
    public string menuSceneName = "Main menu";

    void Start()
    {
        panel.SetActive(false);
        restartButton.onClick.AddListener(Restart);
        menuButton.onClick.AddListener(OpenMenu);

        if (QuotaManager.Instance != null)
            QuotaManager.Instance.OnGameOver += Show;
    }

    void OnDestroy()
    {
        if (QuotaManager.Instance != null)
            QuotaManager.Instance.OnGameOver -= Show;
    }

    void Show()
    {
        reasonText.text = $"Квота не сдана месяцев подряд: {QuotaManager.Instance.failedMonthsInRow}";
        panel.SetActive(true);
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OpenMenu()
    {
        SceneManager.LoadScene(menuSceneName);
    }
}
