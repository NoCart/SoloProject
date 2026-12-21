using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    // Game state related
    public static UnityAction gameEnd;
    public static UnityAction playerWin;
    public static UnityAction playerLose;

    // Player related
    public static UnityAction respawnPlayer;
    
    // SoundManager related
    public static UnityAction<Vector3, AudioClip, int> playSoundAt;
    
    // UI related
    public static UnityAction openMainMenu;
    public static UnityAction closeMainMenu;
    public static UnityAction toggleShopMenu;

    // GadgetManager related
    public static UnityAction<GameObject> createGadget;
    public static UnityAction<GameObject> removeGadget;

    public static void EndGame(bool playerWins)
    {
        gameEnd.Invoke();
        if (playerWins) {
            playerWin.Invoke();
        }
        else
        {
            playerLose.Invoke();
        }
    }

    public static void RespawnPlayer() {
        respawnPlayer.Invoke();
    }

    public static void PlaySoundAt(Vector3 position, AudioClip sound, int soundType)
    {
        playSoundAt.Invoke(position, sound, soundType);
    }

    public static void SetMainMenu(bool value)
    {
        if (value) { 
            openMainMenu.Invoke();
        }
        else
        {
            closeMainMenu.Invoke();
        }
    }

    public static void ToggleShopMenu()
    {
        toggleShopMenu.Invoke();
    }

    public static void CreateGadget(GameObject gadgetPrefab) {
        createGadget.Invoke(gadgetPrefab);
    }
    public static void RemoveGadget(GameObject gadgetPrefab)
    {
        removeGadget.Invoke(gadgetPrefab);
    }
}
