using UnityEngine;
public class UI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameOverUI gameOverUI;
    public RunStats runStats;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        GameManager.gameEnd += OnGameEnd;
        GameManager.playerWin += OnPlayerWin;
        GameManager.playerLose += OnPlayerLose;
        gameOverUI.OnGameStart();
        
    }

    // Update is called once per frame
    public void OnGameEnd()
    {
        gameOverUI.OnGameEnd();
    }
    public void OnPlayerWin()
    {
        print("FINAL DAMAGE: " + runStats.damage);
        gameOverUI.OnPlayerWin(runStats);
    }

    public void OnPlayerLose()
    {
        print("FINAL DAMAGE: " + runStats.damage);
        gameOverUI.OnPlayerLose(runStats);
    }

    private void OnDestroy()
    {
        GameManager.gameEnd -= OnGameEnd;
        GameManager.playerWin -= OnPlayerWin;
        GameManager.playerLose -= OnPlayerLose;
    }
}
