using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class logicscript : MonoBehaviour
{
    public int Score;
    public Text scoreText;
    public GameObject gameoverscreen;

    [ContextMenu("Increase Score")]
    public void addScore(int scoreToAdd)
    {
        Score = Score + scoreToAdd;
        scoreText.text = Score.ToString();
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        gameoverscreen.SetActive(true);
    }
}
