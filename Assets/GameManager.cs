
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Base References")]
    [SerializeField] private BaseCore playerBase;
    [SerializeField] private BaseCore enemyBase;

    [Header("Result UI")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;

    private bool gameEnded = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        Time.timeScale = 1f;
    }

    private void Start()
    {
        resultPanel.SetActive(false);

        playerBase.OnDied += HandleBaseDestroyed;
        enemyBase.OnDied += HandleBaseDestroyed;
    }

    private void HandleBaseDestroyed(CombatTarget target)
    {
        if (target == playerBase)
        {
            EndGame(false);
        }
        else if (target == enemyBase)
        {
            EndGame(true);
        }
    }

    private void OnDestroy()
    {
        if (playerBase != null)
            playerBase.OnDied -= HandleBaseDestroyed;

        if (enemyBase != null)
            enemyBase.OnDied -= HandleBaseDestroyed;
    }

    private void EndGame(bool playerWon)
    {
        if (gameEnded) return;

        gameEnded = true;

        Time.timeScale = 0f;

        resultPanel.SetActive(true);

        if (playerWon)
        {
            resultText.text = "VICTORY!";
            Debug.Log("Player Wins!");
        }
        else
        {
            resultText.text = "DEFEAT!";
            Debug.Log("Player Lost!");
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

        Application.Quit();
    }
}
