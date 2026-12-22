using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
public class UI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameOverUI gameOverUI;
    public MainMenuUI mainMenuUI;
    public ShopMenuUI shopMenuUI;

    public RunStats runStats;

    private PanelRenderer panelRenderer;
    private bool shopOpen = false;
    private bool mainMenuOpen = false;
    private bool endScreenOpen = false;


    private void Awake()
    {
        GameManager.gameEnd += OnGameEnd;
        GameManager.playerWin += OnPlayerWin;
        GameManager.playerLose += OnPlayerLose;
        GameManager.openMainMenu += OnMainMenuOpen;
        GameManager.closeMainMenu += OnMainMenuClose;
        GameManager.toggleShopMenu += OnShopMenuToggle;
        panelRenderer = GetComponent<PanelRenderer>();
        panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }
    void Start()
    {
        // Reset money and items
        shopMenuUI.ResetItems();
        runStats.money = 0;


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
        if (mainMenuOpen)
        {
            return;
        }
        shopMenuUI.opacity = 0;
        endScreenOpen = true;
        gameOverUI.OnGameEnd();
    }

    public void OnShopMenuToggle()
    {
       
        if (endScreenOpen || mainMenuOpen)
        {
            return;
        }
        shopOpen = !shopOpen;
        if (shopOpen) { 
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            shopMenuUI.opacity = 1;
        }
        else
        {
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            shopMenuUI.opacity = 0;
        }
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
        // End Game Menu
        Button resetButton = new Button();
        resetButton.text = "Try again";
        resetButton.clicked += OnResetButtonPressed;
        root.ElementAt(0).Add(resetButton);

        Button mainMenuButton = new Button();
        mainMenuButton.text = "Main Menu";
        mainMenuButton.clicked += OnMainMenuButtonPressed;
        root.ElementAt(0).Add(mainMenuButton);

        // Main Menu

        Button playButton = new Button();
        playButton.text = "Play";
        playButton.clicked += OnPlayButtonPressed;
        root.ElementAt(1).Add(playButton);

        Button quitButton = new Button();
        quitButton.text = "Quit";
        quitButton.clicked += OnQuitButtonPressed;
        root.ElementAt(1).Add(quitButton);

        // Shop Menu

        VisualElement itemsContainer = root.ElementAt(2).ElementAt(1);

        for (int i = 0; i < shopMenuUI.items.Count; i++)
        {

            ShopItemData item = shopMenuUI.items[i];
            VisualElement itemRoot = new VisualElement();
            itemRoot.pickingMode = PickingMode.Ignore;
            Label itemLabel = new Label();
            itemLabel.text = item.itemName;
            itemRoot.Add(itemLabel);

            Button buyButton = new Button();
            buyButton.text =  "$" + item.price;

            // Pass some refrences to item since we already have them in UI
            item.itemButton = buyButton;
            item.stats = runStats;

            buyButton.clicked += item.OnButtonPressed;
            itemRoot.Add(buyButton);

            itemsContainer.Add(itemRoot);
        }
    }

    // UI Button functions

    public void OnResetButtonPressed()
    {
        if (!endScreenOpen)
        {
            return;
        }
        endScreenOpen = false;
        gameOverUI.OnResetButtonPressed();
    }

    public void OnMainMenuButtonPressed()
    {
        if (!endScreenOpen) {
            return;
        }
        endScreenOpen = false;
        gameOverUI.opacity = 0f;
        GameManager.SetMainMenu(true);
    }

    public void OnPlayButtonPressed()
    {
        if (!mainMenuOpen)
        {
            return;
        }
        GameManager.SetMainMenu(false);
    }

    private void OnDestroy()
    {
        GameManager.gameEnd -= OnGameEnd;
        GameManager.playerWin -= OnPlayerWin;
        GameManager.playerLose -= OnPlayerLose;
        GameManager.openMainMenu -= OnMainMenuOpen;
        GameManager.closeMainMenu -= OnMainMenuClose;
        GameManager.toggleShopMenu -= OnShopMenuToggle;
    }

    public void OnMainMenuOpen()
    {
        shopMenuUI.opacity = 0;
        mainMenuOpen = true;
        mainMenuUI.OnMainMenuOpen();
    }

    public void OnMainMenuClose()
    {
        mainMenuOpen = false;
        mainMenuUI.OnMainMenuClose();
    }

    public void OnQuitButtonPressed()
    {
        Application.Quit();
    }
}
