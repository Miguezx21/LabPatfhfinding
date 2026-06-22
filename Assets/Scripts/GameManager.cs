using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject gameOverPanel;
    public GameObject victoryPanel;

    private bool isGameOver;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (gameOverPanel == null)
            gameOverPanel = GameObject.Find("GameOverPanel");
        if (victoryPanel == null)
            victoryPanel = GameObject.Find("VictoryPanel");

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel   != null) victoryPanel.SetActive(false);

        EnsureEventSystem();
    }

    void Update()
    {
        if (isGameOver && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            Retry();
    }

    void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;
        var esGO = new GameObject("EventSystem");
        esGO.AddComponent<EventSystem>();
        esGO.AddComponent<InputSystemUIInputModule>();
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        PauseGame();
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void TriggerVictory()
    {
        if (isGameOver) return;
        isGameOver = true;
        PauseGame();
        if (victoryPanel != null) victoryPanel.SetActive(true);
    }

    void PauseGame()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
