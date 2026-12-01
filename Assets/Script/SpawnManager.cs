using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemy;
    [SerializeField]
    private GameObject _enemyContainer;
    private bool _isPlayerDead = false;


    [SerializeField]
    private GameObject[] _powerups;
    public void StartSpawining()
    {
        StartCoroutine(EnemySpawnRoutine());
        StartCoroutine(PowerupSpawnRoutine());
    }
    IEnumerator EnemySpawnRoutine()
    {
        yield return new WaitForSeconds(3.0f);
        while (_isPlayerDead == false)
        {
            var x = Instantiate(_enemy, new Vector3(Random.Range(-9.24f, 9.24f), 7, 0), Quaternion.identity);
            x.transform.parent = _enemyContainer.transform;
            yield return new WaitForSeconds(5f);
        }      
    }
    IEnumerator PowerupSpawnRoutine()
    {
        yield return new WaitForSeconds(3.0f);
        while (_isPlayerDead == false)
        {
            yield return new WaitForSeconds(Random.Range(5, 8));
            Instantiate(_powerups[Random.Range(0,_powerups.Length)], new Vector3(Random.Range(-9.24f, 9.24f), 7, 0), Quaternion.identity);
        }
    }
    public void OnPlayerDeath()
    {
        _isPlayerDead = true;
    }
}
