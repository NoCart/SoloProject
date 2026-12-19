using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static UnityAction gameEnd;
    public static UnityAction playerWin;
    public static UnityAction playerLose;
    public static UnityAction respawnPlayer;
    public static UnityAction<Vector3, AudioClip> playSoundAt;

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

    public static void PlaySoundAt(Vector3 position, AudioClip sound)
    {
        playSoundAt.Invoke(position, sound);
    }

}
