using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class powerup : MonoBehaviour
{
    [SerializeField]
    private float _powerSpeed = 3;
    [SerializeField]
    private int _powerId;
    [SerializeField]
    private GameObject _powerupAudio;
    private void Update()
    {
        transform.Translate(Vector3.down * _powerSpeed * Time.deltaTime);
        if(transform.position.y < -6.6)
        {
            Destroy(this.gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "player")
        {
            if(other != null)
            {
                var x = other.transform.GetComponent<player>();
                switch (_powerId)
                {
                    case 0:
                        x.Powerup(_powerId);
                        Destroy(this.gameObject);
                        Instantiate(_powerupAudio, transform.position, Quaternion.identity);
                        break;
                    case 1:
                        x.Powerup(_powerId);
                        Destroy(this.gameObject);
                        Instantiate(_powerupAudio, transform.position, Quaternion.identity);
                        break;
                    case 2:
                        x.Powerup(_powerId);
                        Destroy(this.gameObject);
                        Instantiate(_powerupAudio, transform.position, Quaternion.identity);
                        break;
                }
            }
        }
    }
}
