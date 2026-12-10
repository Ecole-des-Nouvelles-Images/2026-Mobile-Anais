using System.Collections.Generic;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Terrain
{
    public class TileSpawner : MonoBehaviour
    {
        [SerializeField] private List<GameObject> _tiles;
        [SerializeField] private GameObject _firstTile;
        [SerializeField] private GameObject _bossTile;
        [SerializeField] private Vector3 _offset;
        [SerializeField] private Vector3 _bossTileOffset;
        
        private List<TerrainMovement> spawnedTiles = new();
        private Vector3 _lastSpawnedTilePosition;
        
        public bool stopMovement;
        public bool resumeMovement;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            int numberOfSpawnedObjects = 0;
            GameObject firstTile = Instantiate(_firstTile, transform.position + _offset * numberOfSpawnedObjects, Quaternion.identity, gameObject.transform);
            numberOfSpawnedObjects ++;
            spawnedTiles.Add(firstTile.GetComponentInChildren<TerrainMovement>());
            foreach (GameObject tile in _tiles)
            {
                GameObject spawnedTile = Instantiate(tile, transform.position + _offset * numberOfSpawnedObjects, Quaternion.identity, gameObject.transform);
                numberOfSpawnedObjects ++;
                spawnedTiles.Add(spawnedTile.GetComponent<TerrainMovement>());
                _lastSpawnedTilePosition = spawnedTile.transform.position;
            }
            GameObject bossTile = Instantiate(_bossTile, transform.position + _bossTileOffset + _lastSpawnedTilePosition, Quaternion.identity, gameObject.transform);
            numberOfSpawnedObjects ++;
            spawnedTiles.Add(bossTile.GetComponentInChildren<TerrainMovement>());
        }

        // Update is called once per frame
        void Update()
        {
            if (stopMovement)
            {
                foreach (TerrainMovement tile in spawnedTiles)
                {
                    tile.MustMove = false;
                    stopMovement = false;
                }
            }

            if (resumeMovement)
            {
                foreach (TerrainMovement tile in spawnedTiles)
                {
                    tile.ResumeMovement = true;
                    resumeMovement = false;
                }
            }
        }
    }
}
