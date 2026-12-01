using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class laser : MonoBehaviour
{
    [SerializeField]
    private float _speed = 8.0f;
    private void Update()
    {
        LaserBehaviour();
    }
    private void LaserBehaviour()
    {
        transform.Translate(Vector3.up * Time.deltaTime * _speed);
        Destroy(this.gameObject, 2f);
        if(transform.parent != null)
        {
            Destroy(transform.parent.gameObject, 2f);
        }        
    }
}
