using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;

    public static GameManager Instance => instance;

    [Header("Scene References")]
    [SerializeField]
    private Player player;
    public Player Player => player;

    [SerializeField]
    private Fort fort;
    public Fort Fort => fort;

    [SerializeField]
    private EnemyWave wave;
    public EnemyWave Wave => wave;

    [Header("Panels")]
    [SerializeField] private GameObject gameViewPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameWinPanel;
    [SerializeField] private GameObject pausePanel;

    private GameState state = GameState.Playing;
    private enum GameState
    {
        Playing,
        Paused,
        GameOver,
        GameWin
    }

    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
    }

    private void Start()
    {
        fort.OnFortDestroy += GameOver;
        wave.allFinished += GameWin;
    }
    public void Pause()
    {
        if (state != GameState.Playing)
            return;
        state = GameState.Paused;
        Time.timeScale = 0f;
        gameViewPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void Resume()
    {
        if (state != GameState.Paused)
            return;
        state = GameState.Playing;
        Time.timeScale = 1f;
        gameViewPanel.SetActive(true);
        pausePanel.SetActive(false);
    }

    private void GameWin()
    {
        if (state == GameState.GameWin || state == GameState.GameOver)
            return;

        Resume();
        state = GameState.GameOver;
        gameViewPanel.SetActive(false);
        gameWinPanel.SetActive(true);
    }

    private void GameOver()
    {
        if (state == GameState.GameWin || state == GameState.GameOver)
            return;

        state = GameState.GameOver;
        gameViewPanel.SetActive(false);
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }

    public void MainMenu() {
        
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDestroy()
    {
        wave.allFinished -= GameWin;
        fort.OnFortDestroy -= GameOver;
    }
}