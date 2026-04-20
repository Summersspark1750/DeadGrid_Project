using System.Collections;
using UnityEngine;

public class LivesManager : MonoBehaviour
{
    public int maxLives = 3;
    public int currentLives;

    public ResetManager reset;

    public System.Action OnLivesChanged;

    [Header("GAME OVER UI")]
    public GameObject gameOverUI;

    private bool isProcessingDamage;
    private bool isGameOver;

    void Awake()
    {
        currentLives = maxLives;
        isGameOver = false;

        if (gameOverUI != null)
            gameOverUI.SetActive(false);
    }

    // DAMAGE ENTRY
    public void LoseLife()
    {
        if (isGameOver) return;
        if (isProcessingDamage) return;

        StartCoroutine(ProcessDamage());
    }
    void Update()
    {
        if (!isGameOver) return;

        // press r reset
        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }

        // click reset
        if (Input.GetMouseButtonDown(0))
        {
            RestartGame();
        }
    }
    IEnumerator ProcessDamage()
    {
        isProcessingDamage = true;

        currentLives--;

        Debug.Log("Lives: " + currentLives);

        OnLivesChanged?.Invoke();

        if (currentLives <= 0)
        {
            HandleGameOver();
        }
        else
        {
            reset.ResetLevel();
        }

        yield return new WaitForSeconds(0.1f);

        isProcessingDamage = false;
    }

    // GAME OVER
    void HandleGameOver()
    {
        if (isGameOver) return;

        isGameOver = true;

        Debug.Log("GAME OVER");

        // show ui
        if (gameOverUI != null)
            gameOverUI.SetActive(true);

        // end game
        Time.timeScale = 0f;
    }

    // UI BUTTON CALL
    public void RestartGame()
    {
        Time.timeScale = 1f;

        currentLives = maxLives;
        OnLivesChanged?.Invoke();

        isGameOver = false;

        if (gameOverUI != null)
            gameOverUI.SetActive(false);

        reset.ResetLevel();
    }
}