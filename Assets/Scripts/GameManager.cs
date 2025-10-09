using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private void Update()
    {
        ExitGame();
    }

    void ExitGame()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Game Exited!");
            Application.Quit();
        }
    }
}
