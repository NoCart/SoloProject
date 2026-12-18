using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static UnityAction gameEnd;
    public static UnityAction playerWin;
    public static UnityAction playerLose;
    public static UnityAction respawnPlayer;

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

}
