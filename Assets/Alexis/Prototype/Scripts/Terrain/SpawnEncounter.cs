using System.Collections.Generic;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Terrain
{
    public class SpawnEncounter : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _enemyEncounters;
        [SerializeField] private List<GameObject> _trapEncounters;
        [SerializeField] private List<GameObject> _obstacleEncounters;
        
        [SerializeField] private Transform _encounterSpawnpoint;
        
        [SerializeField] private Vector3 _offset;
        [SerializeField] private bool _spawnEnemy;
        [SerializeField] private bool _spawnObstacle;
        [SerializeField] private bool _spawnTrap;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (_spawnEnemy)
            {
                int index = Random.Range(0, _enemyEncounters.Count);
                Instantiate(_enemyEncounters[index], _encounterSpawnpoint.position + _offset,
                    _enemyEncounters[index].transform.rotation, gameObject.transform);
            }
            
            else if (_spawnObstacle)
            {
                int index = Random.Range(0, _obstacleEncounters.Count);
                Instantiate(_obstacleEncounters[index], _encounterSpawnpoint.position + _offset, _enemyEncounters[index].transform.rotation, gameObject.transform);
            }
            
            else if (_spawnTrap)
            {
                int index = Random.Range(0, _trapEncounters.Count);
                Instantiate(_trapEncounters[index], _encounterSpawnpoint.position + _offset,
                    _trapEncounters[index].transform.rotation, gameObject.transform);
            }
            else {
                int randomNumber = Random.Range(0, 100);
                if (randomNumber < 70)
                {
                    int index = Random.Range(0, _enemyEncounters.Count);
                    Instantiate(_enemyEncounters[index], _encounterSpawnpoint.position + _offset,
                        _enemyEncounters[index].transform.rotation, gameObject.transform);
                }
                else if (randomNumber >= 70 && randomNumber < 90)
                {
                    int index = Random.Range(0, _trapEncounters.Count);
                    Instantiate(_trapEncounters[index], _encounterSpawnpoint.position + _offset,
                        _trapEncounters[index].transform.rotation, gameObject.transform);
                }
                else if (randomNumber >= 90 && randomNumber < 100)
                {
                    int index = Random.Range(0, _obstacleEncounters.Count);
                    Instantiate(_obstacleEncounters[index], _encounterSpawnpoint.position + _offset,
                        _obstacleEncounters[index].transform.rotation, gameObject.transform);
                }
            }
        }
    }
}
