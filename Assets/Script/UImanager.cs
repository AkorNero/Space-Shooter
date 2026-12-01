using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UImanager : MonoBehaviour
{
    [SerializeField]
    private Text _scoreText;

    [SerializeField]
    private Sprite[] _playerLife = new Sprite[4];
    [SerializeField]
    private Image _playerLives;

    [SerializeField]
    private Text _gameOver;
    [SerializeField]
    private Text _restartText;
    [SerializeField]
    private Text _mainmenuText;

    [SerializeField]
    private GameObject _pauseMenu;
    private Animator _pauseMenuAnim;
    private gameManager _gameStateToMng;
    public bool _gameMode = false;

    [SerializeField]
    private Text _p1Text;
    [SerializeField]
    private Text _p2Text;
    [SerializeField]
    private Text _winnerText;
    [SerializeField]
    private Image _p2Life;

    private int _p1score,_p2score,_playerScore;
    [SerializeField]
    private Text _bestScoreText;

    private int _bestScore;
    private void Start()
    {
        _gameStateToMng = GameObject.Find("GameManager").GetComponent<gameManager>();
        _gameMode = _gameStateToMng.isCoOp;
        if(_gameMode == false)
        {
            _scoreText.text = "Score: " + 0;
            _bestScore = PlayerPrefs.GetInt("bestscore", 0);
            _bestScoreText.text = "Best Score: " + _bestScore;
            _gameOver.gameObject.SetActive(false);
            _restartText.gameObject.SetActive(false);
            _mainmenuText.gameObject.SetActive(false);
        }
        else
        {
            _p1Text.text = "P1 Score:" + 0;
            _p2Text.text = "P2 Score:" + 0;
            _gameOver.gameObject.SetActive(false);
            _winnerText.gameObject.SetActive(false);
            _restartText.gameObject.SetActive(false);
            _mainmenuText.gameObject.SetActive(false);
        }
        _pauseMenuAnim = _pauseMenu.GetComponent<Animator>();
        _pauseMenuAnim.updateMode = AnimatorUpdateMode.UnscaledTime;
    }
    
    public void scoreUpdated(int x)
    {
        _playerScore = x;
        _scoreText.text = "Score: " + x;
    }
    private void CheckForBestScore()
    {
        if (_playerScore > _bestScore)
        {
            _bestScore = _playerScore;
            _bestScoreText.text = "Best Score: " + _bestScore;
            PlayerPrefs.SetInt("bestscore", _bestScore);
        }
    }
    public void P1ScoreUpdate(int x)
    {
        _p1score = x;
        _p1Text.text = "P1 Score:" + x;
    }

    public void P2ScoreUpdate(int x)
    {
        _p2score = x;
        _p2Text.text = "P2 Score:" + x;
    }

    public void LifeUpdate(int x)
    {
        _playerLives.sprite = _playerLife[x];
        if(x == 0)
        {
            CheckForBestScore();
            _gameOver.gameObject.SetActive(true);
            StartCoroutine(GameOverFlicker());
            _restartText.gameObject.SetActive(true);
            _mainmenuText.gameObject.SetActive(true);
            _gameStateToMng.GameOver();
            if (_gameMode == true)
            {
                if (_p1score > _p2score)
                {
                    _winnerText.text = "WINNER IS PLAYER1";
                }
                else if (_p1score < _p2score)
                {
                    _winnerText.text = "WINNER IS PLAYER2";
                }
                else
                {
                    _winnerText.text = "DRAW";
                }
                _winnerText.gameObject.SetActive(true);
            }
        }
    }
    public void P2LifeUpdate(int x)
    {
        _p2Life.sprite = _playerLife[x];
        if (x == 0)
        {
            _gameOver.gameObject.SetActive(true);
            StartCoroutine(GameOverFlicker());
            _restartText.gameObject.SetActive(true);
            _mainmenuText.gameObject.SetActive(true);
            if (_p1score > _p2score)
            {
                _winnerText.text = "WINNER IS PLAYER1";
            }
            else if (_p1score < _p2score)
            {
                _winnerText.text = "WINNER IS PLAYER2";
            }
            else
            {
                _winnerText.text = "DRAW";
            }
            _winnerText.gameObject.SetActive(true);
            _gameStateToMng.GameOver();
        }
    }
    IEnumerator GameOverFlicker()
    {
        while (true)
        {
            _gameOver.enabled = false;
            yield return new WaitForSeconds(0.5f);
            _gameOver.enabled = true;
            yield return new WaitForSeconds(0.5f);
        }
        
    }
    public void IsPaused()
    {
        Time.timeScale = 0;
        _pauseMenu.SetActive(true);
        _pauseMenuAnim.SetBool("isPaused", true);
    }
    public void IsNotPaused()
    {
        Time.timeScale = 1;
        _pauseMenu.SetActive(false);
    }
}
