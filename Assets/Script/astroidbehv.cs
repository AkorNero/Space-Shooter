using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class astroidbehv : MonoBehaviour
{
    [SerializeField]
    private float _rotationSpeed = 25.0f;
    [SerializeField]
    private GameObject _explosion;
    private SpawnManager _starter;

    private void Update()
    {
        _starter = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();
        transform.Rotate(new Vector3(0, 0, 1) * _rotationSpeed * Time.deltaTime );
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.tag == "laser")
        {
            Instantiate(_explosion, this.transform.position, Quaternion.identity);
            Destroy(other.gameObject);
            Destroy(this.gameObject,0.25f);
            _starter.StartSpawining();
        }
    }
}
