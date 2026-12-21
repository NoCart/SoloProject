using System;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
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
        CalculateScore(stats);
    }

    public void OnPlayerLose(RunStats stats)
    {
        result = "You lost :(";
        CalculateScore(stats);
    }

    public void OnResetButtonPressed()
    {
        opacity = 0f;
        GameManager.RespawnPlayer();
    }

    // Helper functions
    private void CalculateScore(RunStats stats)
    {
        bonususList = "- " + Mathf.Ceil(stats.damage) + " damage taken";
        bonususList = bonususList + "\n- " + Mathf.Ceil(stats.distanceTraveled) + "m traveled";
        int score = (Mathf.CeilToInt(stats.distanceTraveled) / 20) * Mathf.CeilToInt(stats.damage);
        stats.money += score;
        bonususList = bonususList + "\nScore: " + score;
    }
}
