using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private float _delay = 4f;
    [SerializeField] private Enemy _prefab;
	[SerializeField] private Target _terget;
    
    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        var wait = new WaitForSeconds(_delay);
        
        while (true)
        {
            Enemy enemy = Instantiate(_prefab, transform.position, Quaternion.identity);
            enemy.SetTarget(_terget);
            
            yield return wait;
        }
    }
}
