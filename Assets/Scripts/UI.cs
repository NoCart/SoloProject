using UnityEngine;
using UnityEngine.UIElements;
public class UI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameOverUI gameOverUI;
    public RunStats runStats;

    private PanelRenderer panelRenderer;


    void Start()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        GameManager.gameEnd += OnGameEnd;
        GameManager.playerWin += OnPlayerWin;
        GameManager.playerLose += OnPlayerLose;
        gameOverUI.OnGameStart();
        panelRenderer = GetComponent<PanelRenderer>();
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
        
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

    public void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        Button resetButton = new Button();
        resetButton.text = "Try again";
        resetButton.clicked += OnResetButtonPressed;
        root.ElementAt(0).Add(resetButton);
    }

    // UI Button functions

    public void OnResetButtonPressed()
    {
        gameOverUI.OnResetButtonPressed();
    }

    private void OnDestroy()
    {
        GameManager.gameEnd -= OnGameEnd;
        GameManager.playerWin -= OnPlayerWin;
        GameManager.playerLose -= OnPlayerLose;
    }
}
