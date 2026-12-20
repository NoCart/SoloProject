using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.Experimental.GraphView.Port;
public class UI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameOverUI gameOverUI;
    public MainMenuUI mainMenuUI;
    public RunStats runStats;

    private PanelRenderer panelRenderer;


    private void Awake()
    {
        GameManager.gameEnd += OnGameEnd;
        GameManager.playerWin += OnPlayerWin;
        GameManager.playerLose += OnPlayerLose;
        GameManager.openMainMenu += OnMainMenuOpen;
        GameManager.closeMainMenu += OnMainMenuClose;
        panelRenderer = GetComponent<PanelRenderer>();
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }
    void Start()
    {
        gameOverUI.OnGameStart();
        StartCoroutine(DelayedMainMenu());
    }

    IEnumerator DelayedMainMenu()
    {
        yield return null;
        GameManager.SetMainMenu(true);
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

        Button mainMenuButton = new Button();
        mainMenuButton.text = "Main Menu";
        mainMenuButton.clicked += OnMainMenuButtonPressed;
        root.ElementAt(0).Add(mainMenuButton);

        Button playButton = new Button();
        playButton.text = "Play";
        playButton.clicked += OnPlayButtonPressed;
        root.ElementAt(1).Add(playButton);
    }

    // UI Button functions

    public void OnResetButtonPressed()
    {
        gameOverUI.OnResetButtonPressed();
    }

    public void OnMainMenuButtonPressed()
    {
        gameOverUI.opacity = 0f;
        GameManager.SetMainMenu(true);
    }

    public void OnPlayButtonPressed()
    {
        GameManager.SetMainMenu(false);
    }

    private void OnDestroy()
    {
        GameManager.gameEnd -= OnGameEnd;
        GameManager.playerWin -= OnPlayerWin;
        GameManager.playerLose -= OnPlayerLose;
        GameManager.openMainMenu -= OnMainMenuOpen;
        GameManager.closeMainMenu -= OnMainMenuClose;
    }

    public void OnMainMenuOpen()
    {
        mainMenuUI.OnMainMenuOpen();
    }

    public void OnMainMenuClose()
    {
        mainMenuUI.OnMainMenuClose();
    }
}
