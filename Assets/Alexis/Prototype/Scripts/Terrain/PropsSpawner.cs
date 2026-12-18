using System.Collections.Generic;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Terrain
{
    public class PropsSpawner : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _props;
        
        [SerializeField] private List<Transform> _spawnpoints;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            foreach (Transform spawnpoint in _spawnpoints)
            {
                if (Random.Range(0, 100) <= 70)
                {
                    Instantiate(_props[Random.Range(0, _props.Count)], spawnpoint.position, spawnpoint.rotation, spawnpoint.gameObject.transform);
                }
            }
        }
    }
}