using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    private  GameObject _coopButton;
    [SerializeField]
    private Text _buttonText;
    private void Start()
    {
#if UNITY_ANDROID
        if(_buttonText != null)
        {
            _buttonText.text = "START";
        }
        _coopButton = gameObject.transform.Find("co-op_start_button").gameObject;
        _coopButton.SetActive(false);
#endif
    }
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }
    public void QuitApplication()
    {
        Application.Quit();
    }
#if UNITY_STANDALONE_WIN
    public void coopStartGame()
    {
        SceneManager.LoadScene(2);
    }
#endif
}
