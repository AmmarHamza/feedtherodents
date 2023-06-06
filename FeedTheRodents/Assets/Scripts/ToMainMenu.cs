using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ToMainMenu : MonoBehaviour
{
    public Leaderboard leaderboard;
   public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
        leaderboard.SaveLeaderboard();
    }

    public void Reset()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        leaderboard.SaveLeaderboard();
    }
}
