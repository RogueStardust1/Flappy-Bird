using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Logic : MonoBehaviour
{
    public int score;
    public Text scoreBoard;
    public GameObject gameOver;

    [ ContextMenu("Increase Score")]
    public void addScore()
    {
        score++;
        scoreBoard.text = score.ToString();
    }

    public void resetGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void endGame()
    {
        gameOver.SetActive(true);
    }
}
