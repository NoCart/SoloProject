using UnityEngine;

public class UI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.gameEnd += OnGameEnd;
        GameManager.playerWin += OnPlayerWin;
        GameManager.playerLose += OnPlayerLose;
        transform.GetChild(0).gameObject.SetActive(false);
    }

    // Update is called once per frame
    public void OnGameEnd()
    {

    }
    public void OnPlayerWin()
    {
        transform.GetChild(0).gameObject.SetActive(true);
    }

    public void OnPlayerLose()
    {
        transform.GetChild(0).gameObject.SetActive(true);
    }

    private void OnDestroy()
    {
        GameManager.gameEnd -= OnGameEnd;
        GameManager.playerWin -= OnPlayerWin;
        GameManager.playerLose -= OnPlayerLose;
    }
}
