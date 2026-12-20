using UnityEngine;

[CreateAssetMenu(fileName = "MainMenu", menuName = "Custom/MainMenu")]
public class MainMenuUI : ScriptableObject
{
    public float opacity = 1.0f;

    public void OnGameStart()
    {
        opacity = 0f;
    }

    public void OnMainMenuOpen()
    {
        Cursor.lockState = CursorLockMode.None;
        opacity = 1f;
    }

    public void OnMainMenuClose()
    {
        Cursor.lockState = CursorLockMode.Locked;
        opacity = 0f;
    }

}
