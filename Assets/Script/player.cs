using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

public class player : MonoBehaviour
{
    [SerializeField]
    private float speed;
    [SerializeField]
    private GameObject laser;
    private float _canFire = 0;
    [SerializeField]
    private float _fireRate = 0.5f;
    [SerializeField]
    private int _health = 3;
    private SpawnManager _playerState;

    private bool _isSpeedupEnabled = false, _isShieldPowerupEnabled = false, _isTripleShotEnabled = false;
    [SerializeField]
    private GameObject _tripleShot;
    [SerializeField]
    private float _buffSpeed = 8;
    private GameObject _shield;

    private int _score, _p1Score, _p2Score;
    private UImanager _uiUpdate;

    private Animator _turning;
    private List<GameObject> _hurt;
    private int rand ;

    [SerializeField]
    private AudioClip _laserAudio;
    private AudioSource _audioSource;
    [SerializeField]
    private GameObject _explosion;

    private gameManager _gameManagerp;
    public bool _gameMod = false;

    [SerializeField]
    private bool player1;
    [SerializeField]
    private bool player2;

    private void Start()
    {
        _gameManagerp = GameObject.Find("GameManager").GetComponent<gameManager>();
        if(_gameManagerp == null)
        {
            Debug.Log("null");
        }
        _gameMod = _gameManagerp.isCoOp;
        _playerState = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
        _shield = gameObject.transform.GetChild(0).gameObject;
        _uiUpdate = GameObject.Find("Canvas").GetComponent<UImanager>();
        _turning = gameObject.GetComponent<Animator>();
        rand = Random.Range(2,4);
        _audioSource = gameObject.GetComponent<AudioSource>();
    }
    private void Update()
    {
#if UNITY_ANDROID
        if (player1 == true)
        {
            CalculateMovement();
            if (CrossPlatformInputManager.GetButtonDown("Fire") && Time.time > _canFire)
            {
                FireControl();
            }
        }
#else
        if (player1 == true)
        {
            CalculateMovement();
            if (Input.GetKeyDown(KeyCode.Q) && Time.time > _canFire)
            {
                FireControl();
            }
        }
        else if (player2 == true)
        {
            CalculateMovement();
            if (Input.GetKeyDown(KeyCode.Space) && Time.time > _canFire)
            {
                FireControl();
            }
        }

#endif

    }


    private void CalculateMovement()
    {
        if (_isSpeedupEnabled == true)                                //speedboost
        {
            speed = _buffSpeed;
        }

#if UNITY_ANDROID
        var k = CrossPlatformInputManager.GetAxis("Horizontal");
        var l = CrossPlatformInputManager.GetAxis("Vertical");
        var x = new Vector3(k, l, 0);
        if (k == 0)                            //animation
        {
            _turning.SetInteger("state", 0);
        }
        else
        {
            _turning.SetInteger("state", 1);
        }
        _turning.SetFloat("horizontal", k);   //animation  
        transform.Translate(x * speed * Time.deltaTime);
#else
        if (player1 == true)
        {
            if (Input.GetKey(KeyCode.W))
            {
                transform.Translate(Vector3.up * speed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.S))
            {
                transform.Translate(Vector3.down * speed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.A))
            {
                _turning.SetInteger("state", 1);
                _turning.SetFloat("horizontal", -0.1f);
                transform.Translate(Vector3.left * speed * Time.deltaTime);
            }
            else if (Input.GetKey(KeyCode.D))
            {
                _turning.SetInteger("state", 1);
                _turning.SetFloat("horizontal", 0.1f);
                transform.Translate(Vector3.right * speed * Time.deltaTime);
            }
            else
            {
                _turning.SetFloat("horizontal", 0);
                _turning.SetInteger("state", 0);
            }
        }
        if(player2 == true)
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                transform.Translate(Vector3.up * speed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                transform.Translate(Vector3.down * speed * Time.deltaTime);
            }
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                _turning.SetInteger("state", 1);
                _turning.SetFloat("horizontal", -0.1f);
                transform.Translate(Vector3.left * speed * Time.deltaTime);
            }
            else if (Input.GetKey(KeyCode.RightArrow))
            {
                _turning.SetInteger("state", 1);
                _turning.SetFloat("horizontal", 0.1f);
                transform.Translate(Vector3.right * speed * Time.deltaTime);
            }
            else
            {
                _turning.SetFloat("horizontal", 0);
                _turning.SetInteger("state", 0);
            }
        }
#endif


        var i = Mathf.Clamp(transform.position.y, -3.98f, 0);                      //boundary
        transform.position = new Vector3(transform.position.x, i, 0);

        var y = transform.position;      // wrap around
        if (y.x >= 10.29f)
        {
            transform.position = new Vector3(-10.29f, transform.position.y, 0);
        }
        else if (y.x <= -10.29f)
        {
            transform.position = new Vector3(10.29f, transform.position.y, 0);     //boundary
        }
    }

    public void FireControl()
    {
        if (_isTripleShotEnabled == false)
        {
            _canFire = Time.time + _fireRate;
            var x = new Vector3(0, 1.05f, 0);
            var y = Instantiate(laser, this.transform.position + x, Quaternion.identity);
            if(player1 == true)
            {
                y.name = "PlayerOneLaser";
            }
            else if (player2 == true)
            {
                y.name = "PlayerTwoLaser";
            }
            
        }
        else
        {
            _canFire = Time.time + _fireRate;
            var y = Instantiate(_tripleShot, this.transform.position, Quaternion.identity);
            if (player1 == true)
            {
                var x = y.transform.childCount;
                for(int i = 0; i < x; i++)
                {
                    var k = y.transform.GetChild(i).gameObject;
                    k.name = "PlayerOneLaser";
                }
            }
            else if (player2 == true)
            {
                var x = y.transform.childCount;
                for (int i = 0; i < x; i++)
                {
                    var k = y.transform.GetChild(i).gameObject;
                    k.name = "PlayerTwoLaser";
                }
            }
        }
        _audioSource.clip = _laserAudio;
        _audioSource.Play();
    }
    public void damage()
    {
        if (_isShieldPowerupEnabled)
        {
            _isShieldPowerupEnabled = false;
            _shield.SetActive(false);
            return;
        }
        _health -= 1;
        if(_health == 2)
        {
            var x = gameObject.transform.GetChild(rand).gameObject;
            x.SetActive(true);
        }
        else if (_health == 1)
        {
            if(rand == 3)
            {
                var x = gameObject.transform.GetChild(2).gameObject;
                x.SetActive(true);
            }
            else
            {
                var x = gameObject.transform.GetChild(3).gameObject;
                x.SetActive(true);
            }
        }
        if (_health < 1)
        {
            _playerState.OnPlayerDeath();
            Instantiate(_explosion, this.transform.position, Quaternion.identity);
            speed = 0;
            _buffSpeed = 0;
            Destroy(this.gameObject,0.25f);

        }
        if(player1 == true)
        {
            _uiUpdate.LifeUpdate(_health);
        }
        else if (player2 == true)
        {
            _uiUpdate.P2LifeUpdate(_health);
        }
    }

    public void Powerup(int x)
    {
        switch (x)
        {
            case 0:
                _isTripleShotEnabled = true;
                StartCoroutine(TripleShotPowerupTimer());
                break;
            case 1:
                _isSpeedupEnabled = true;
                StartCoroutine(SpeedupPowerupTimer());
                break;
            case 2:
                _isShieldPowerupEnabled = true;
                _shield.SetActive(true);
                break;
        }
    }
    IEnumerator TripleShotPowerupTimer()
    {
        yield return new WaitForSeconds(5f);
        _isTripleShotEnabled = false;
    }
    IEnumerator SpeedupPowerupTimer()
    {
        yield return new WaitForSeconds(5f);
        _isSpeedupEnabled = false;
    }
    public void PlayerScoreUpdate(int x)
    {
        if (_gameMod == true)
        {
            if (player1 == true)
            {
                _p1Score += x;
                _uiUpdate.P1ScoreUpdate(_p1Score);
            }
            else if (player2 == true)
            {
                _p2Score += x;
                _uiUpdate.P2ScoreUpdate(_p2Score);
            }
        }
        else
        {
            _score += x;
            _uiUpdate.scoreUpdated(_score);
        }

    }
    /*private void CalculateMovement()
    {

        var k = Input.GetAxis("Horizontal");
        var l = Input.GetAxis("Vertical");
        var x = new Vector3(k, l, 0);
        if(k == 0)                            //animation
        {
            _turning.SetInteger("state", 0);
        }
        else
        {
            _turning.SetInteger("state", 1);
        }
        _turning.SetFloat("horizontal", k);   //animation  


        if (_isSpeedupEnabled == true)                                //speedboost
        {
            speed = _buffSpeed;
        }
        transform.Translate(x * speed * Time.deltaTime);


        var i = Mathf.Clamp(transform.position.y, -3.98f, 0);                      //boundary
        transform.position = new Vector3(transform.position.x, i, 0);

        var y = transform.position;      // wrap around
        if (y.x >= 10.29f)
        {
            transform.position = new Vector3(-10.29f, transform.position.y, 0);
        }
        else if (y.x <= -10.29f)
        {
            transform.position = new Vector3(10.29f, transform.position.y, 0);     //boundary
        }   
    }*/
}
