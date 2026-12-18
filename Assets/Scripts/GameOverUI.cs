using System;
using UnityEngine;

[CreateAssetMenu(fileName = "GameOverUI", menuName = "Custom/GameOverUI")]
public class GameOverUI : ScriptableObject
{

    public float opacity = 1.0f;

    public string result = "Game Over";
    public string bonususList = "+ Bonus1";

    public void OnGameStart()
    {
        opacity = 0f;
    }
    public void OnGameEnd()
    {
        Cursor.lockState = CursorLockMode.None;
        opacity = 1.0f;
    }
    public void OnPlayerWin(RunStats stats)
    {
        result = "You won!";
        bonususList = "+ " + stats.damage + " damage";
        bonususList = bonususList + "\n+ " + stats.distanceTraveled + " distance traveled";
    }

    public void OnPlayerLose(RunStats stats)
    {
        result = "You lost :(";
        bonususList = "+ " + stats.damage + " damage";
        bonususList = bonususList + "\n+ " + stats.distanceTraveled + " distance traveled";
    }

    public void OnResetButtonPressed()
    {
        opacity = 0f;
        GameManager.RespawnPlayer();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created


}
