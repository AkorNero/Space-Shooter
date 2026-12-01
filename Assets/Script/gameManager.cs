using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class gameManager : MonoBehaviour
{
    private bool _isGameOver = false;
    private Scene _currentlyActiveScene;
    private UImanager _uiManager;

    public bool isCoOp { get; private set; }
    private void Start()
    {
        _currentlyActiveScene = SceneManager.GetActiveScene();
        int i = _currentlyActiveScene.buildIndex;
        switch (i)
        {
            case 1:
                isCoOp = false;
                break;
            case 2:
                isCoOp = true;
                break;
        }
        _uiManager = GameObject.Find("Canvas").GetComponent<UImanager>();
    }
    private void Update()
    {
        if (_isGameOver == true)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                if(isCoOp == false)
                {
                    SceneManager.LoadScene(1);
                }
                else if(isCoOp == true)
                {
                    SceneManager.LoadScene(2);
                }
            }
            if(Input.GetKeyDown(KeyCode.T))
            {
                SceneManager.LoadScene(0);
            }
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            _uiManager.IsPaused();
        }

    }
    public void GameOver()
    {
        _isGameOver = true;
    }
    public void MainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
