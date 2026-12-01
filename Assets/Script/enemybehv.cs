using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemybehv : MonoBehaviour
{
    [SerializeField]
    private int _health = 1; 
    private float _speed = 4;
    private player _playerent;
    private Animator _ifEnemyDies;
    private AudioSource _enemyAudioSoure;
    [SerializeField]
    private AudioClip _explosion;
    private bool _enemyKilled = false;

    [SerializeField]
    private GameObject _enemyLaser;
    private float _canFire;
    [SerializeField]
    private float _fireRate;
    [SerializeField]
    private AudioClip _laserAudio;

    private gameManager _gameManager;
    private bool _gameMode;

    private player _coopp1;
    private player _coopp2;
    private void Start()
    {
        _gameManager = GameObject.Find("GameManager").GetComponent<gameManager>();
        _ifEnemyDies = gameObject.GetComponent<Animator>();
        _enemyAudioSoure = gameObject.GetComponent<AudioSource>();
        _gameMode = _gameManager.isCoOp;
        if(_gameMode == false)
        {
            _playerent = GameObject.Find("player").GetComponent<player>();
        }
        else if (_gameMode == true)
        {
            _coopp1 = GameObject.Find("player1").GetComponent<player>();
            _coopp2 = GameObject.Find("player2").GetComponent<player>();
        }
    }
    private void Update()
    {
        transform.Translate(Vector3.down * _speed * Time.deltaTime);
        if (transform.position.y < -5.4f)
        {
            transform.position = new Vector3(Random.Range(-8f, 8f), 7.5f, 0);
        }
        if(_enemyKilled == false)
        {
            EnemyFireControll();
        }
    }

    private void EnemyFireControll()
    {
        if(Time.time > _canFire)
        {
            _fireRate = Random.Range(3, 7);
            Instantiate(_enemyLaser, this.transform.position , Quaternion.identity);
            _canFire = Time.time + _fireRate;
            _enemyAudioSoure.clip = _laserAudio;
            _enemyAudioSoure.Play();
        }
    }
    public void Damaged()
    {
        _health -= 1;
        if (_health <= 0)
        {
            int x = transform.childCount;
            for(int l = 0 ; l < x ; l++)
            {
                var child = gameObject.transform.GetChild(l).gameObject;
                child.SetActive(false);
            }
            _ifEnemyDies.SetTrigger("death");
            Destroy(gameObject.GetComponent<Collider2D>());
            _enemyKilled = true;
            Destroy(this.gameObject,2);
            _enemyAudioSoure.clip = _explosion;
            _enemyAudioSoure.Play();
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "laser" && _gameMode == false)
        {
            Destroy(other.gameObject);
            _playerent.PlayerScoreUpdate(Random.Range(10,21));
            _speed = 0;
            Damaged();
        }
        if(other.name == "PlayerOneLaser" && _gameMode == true)
        {
            Destroy(other.gameObject);
            _coopp1.PlayerScoreUpdate(Random.Range(10, 21));
            _speed = 0;
            Damaged();
        }
        if (other.name == "PlayerTwoLaser" && _gameMode == true)
        {
            Destroy(other.gameObject);
            _coopp2.PlayerScoreUpdate(Random.Range(10, 21));
            _speed = 0;
            Damaged();
        }
        if ((other.name == "player1") || (other.name == "player2") || (other.tag == "player" && _gameMode == false))
        {
            var x = other.transform.GetComponent<player>();
            if(x != null)
            {
                x.damage();
            }
            _speed = 0;
            Damaged();
        }
    }
}
