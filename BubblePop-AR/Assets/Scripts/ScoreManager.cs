using UnityEngine;
using TMPro;

/// <summary>
/// Менеджер игрового состояния, очков, комбо-серий и таймера раунда.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    [Header("UI Ссылки")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highscoreText;

    [Header("Настройки раунда")]
    [SerializeField] private float roundDuration = 60f;
    [SerializeField] private float comboWindow = 2.0f;

    private int score = 0;
    private int highscore = 0;
    private float timeRemaining;
    private bool isGameOver = false;

    private int comboCount = 1;
    private float comboTimer = 0f;

    public bool IsGameOver => isGameOver;
    public int CurrentScore => score;
    public float TimeRemaining => timeRemaining;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        highscore = PlayerPrefs.GetInt("highscore_bubbles", PlayerPrefs.GetInt("highscore", 0));
        RestartGame();
    }

    private void Update()
    {
        if (isGameOver) return;

        // Отсчет времени раунда
        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame();
            return;
        }

        // Обновление таймера комбо
        if (comboCount > 1)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0f)
            {
                comboCount = 1;
                UpdateUI();
            }
        }

        UpdateTimerDisplay();
    }

    /// <summary>
    /// Начисление очков с учетом комбо и штрафов.
    /// </summary>
    public void AddScore(int points)
    {
        if (isGameOver) return;

        if (points > 0)
        {
            // Положительные очки увеличиваются за счет комбо
            int gained = points * comboCount;
            score += gained;

            comboCount++;
            comboTimer = comboWindow;
        }
        else
        {
            // Ловушка сбрасывает серию комбо и отнимает очки
            score = Mathf.Max(0, score + points);
            comboCount = 1;
            comboTimer = 0f;
        }

        // Проверка нового рекорда
        if (score > highscore)
        {
            highscore = score;
            PlayerPrefs.SetInt("highscore_bubbles", highscore);
        }

        UpdateUI();
    }

    /// <summary>
    /// Для обратной совместимости со старыми вызовами
    /// </summary>
    public void AddPoint()
    {
        AddScore(10);
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            string comboBonus = !isGameOver && comboCount > 1
                ? $"  <size=17><color=#FFD37C>КОМБО ×{comboCount}</color></size>"
                : "";
            scoreText.text = $"ОЧКИ: {score}{comboBonus}";
        }

        UpdateTimerDisplay();
    }

    private void UpdateTimerDisplay()
    {
        if (highscoreText != null)
        {
            if (isGameOver)
            {
                highscoreText.text = $"<color=#FFD37C>РАУНД ЗАВЕРШЁН</color>   |   РЕКОРД: {highscore}";
                return;
            }

            int seconds = Mathf.CeilToInt(timeRemaining);
            highscoreText.text = $"ВРЕМЯ: {seconds / 60}:{seconds % 60:00}   |   РЕКОРД: {highscore}";
        }
    }

    private void EndGame()
    {
        isGameOver = true;
        UpdateUI();
    }

    /// <summary>
    /// Перезапуск раунда (вызывается при нажатии кнопки Reset)
    /// </summary>
    public void RestartGame()
    {
        score = 0;
        comboCount = 1;
        comboTimer = 0f;
        timeRemaining = roundDuration;
        isGameOver = false;

        UpdateUI();
    }
}
