using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [Header("Настройки времени")]
    public float secondsPerDay = 5f;
    public int daysPerMonth = 30;

    [Header("Текущее время")]
    public int currentDay = 1;

    [Header("Управление")]
    public bool IsPaused { get; private set; } = true;
    public float GameSpeed { get; private set; } = 1f;

    [Header("События")]
    public System.Action OnDayPassed;
    public System.Action OnMonthPassed;
    public System.Action OnTimeChanged;

    private float dayTimer = 0f;
    private bool isStopped = false;

    // Вычисляемый номер месяца (1, 2, 3...)
    public int CurrentMonth => Mathf.CeilToInt((float)currentDay / daysPerMonth);

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        if (IsPaused) return;

        dayTimer += Time.deltaTime * GameSpeed;

        if (dayTimer >= secondsPerDay)
        {
            dayTimer -= secondsPerDay;
            PassDay();
        }
    }

    void PassDay()
    {
        currentDay++;


        if (currentDay % daysPerMonth == 1)
        {
            OnMonthPassed?.Invoke();
            Debug.Log($"=== Прошёл месяц: {CurrentMonth} ===");
        }

        OnDayPassed?.Invoke();
        OnTimeChanged?.Invoke();

        Debug.Log($"День {currentDay} (Месяц {CurrentMonth})");
    }

    public void TogglePause()
    {
        if (isStopped) return;
        IsPaused = !IsPaused;
    }

    // Остановить время насовсем (конец игры)
    public void StopTime()
    {
        isStopped = true;
        IsPaused = true;
    }

    public void SetSpeed(float speed)
    {
        GameSpeed = speed;
    }

    public void SetSpeedNormal() => SetSpeed(1f);
    public void SetSpeedFast() => SetSpeed(2f);

    public string GetTimeString()
    {
        return $"День {currentDay}";
    }
}