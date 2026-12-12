
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance { get; private set; }

    [Header("Game Settings")]
    public float gameTime = 60f;

    [Header("UI Text Settings")]
    public string moneyPrefix = "♛ Money: $";
    public string timerPrefix = "♪ Time: ";
    public string finalMoneyPrefix = "Final Money: $";

    [Header("UI References")]
    public TMP_Text moneyText;
    public TMP_Text timerText;
    public GameObject gameOverPanel;
    public TMP_Text finalMoneyText;
    public GameObject startPanel;

    [Header("Game Objects")]
    public CoinFactory coinFactory;
    public PlayerController player;

    private int money = 0;
    private float remainingTime;

    private bool gameStarted = false;
    private bool gameEnded = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        money = 0;
        remainingTime = gameTime;

        gameStarted = false;
        gameEnded = false;

        UpdateMoneyUI();
        UpdateTimerUI();

        // 開始畫面隱藏金額及時間
        SetGameUI(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (coinFactory != null)
            coinFactory.StopSpawning();

        if (player != null)
            player.SetCanMove(false);

        if (startPanel != null)
        {
            startPanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        if (gameStarted || gameEnded)
            return;

        gameStarted = true;
        gameEnded = false;

        money = 0;
        remainingTime = gameTime;

        Time.timeScale = 1f;

        if (startPanel != null)
            startPanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // 遊戲開始後顯示金額及時間
        SetGameUI(true);

        if (coinFactory != null)
            coinFactory.StartSpawning();

        if (player != null)
            player.SetCanMove(true);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClick();
            AudioManager.Instance.PlayBGM();
        }

        UpdateMoneyUI();
        UpdateTimerUI();

        Debug.Log("GAME START!");
    }

    void Update()
    {
        if (!gameStarted || gameEnded)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndGame();
        }

        UpdateTimerUI();
    }

    public void AddMoney(int amount)
    {
        if (!gameStarted || gameEnded)
            return;

        money += amount;

        UpdateMoneyUI();

        Debug.Log("Total Money: $" + money);
    }

    void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text =
                moneyPrefix + money.ToString("N0");
        }
    }

    void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text =
                timerPrefix +
                Mathf.CeilToInt(remainingTime) + "s";
        }
    }

    // 控制遊戲中的 UI 顯示
    void SetGameUI(bool visible)
    {
        if (moneyText != null)
            moneyText.gameObject.SetActive(visible);

        if (timerText != null)
            timerText.gameObject.SetActive(visible);
    }

    void EndGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        if (coinFactory != null)
            coinFactory.StopSpawning();

        if (player != null)
            player.SetCanMove(false);

        // 結束時隱藏金額及時間
        SetGameUI(false);

        if (finalMoneyText != null)
        {
            finalMoneyText.text =
                finalMoneyPrefix +
                money.ToString("N0");
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        else
        {
            Debug.LogError(
                "GameOverPanel is not assigned!"
            );
        }

        // 播放結束音效，BGM 繼續
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayGameOver();

        Time.timeScale = 0f;

        Debug.Log(
            "GAME OVER! Final Money: $" + money
        );
    }

    public void RestartGame()
    {
        // 播放 Restart 按鈕音效
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayClick();

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
