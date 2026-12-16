using System;
using System.Collections.Generic;
using Alexis.Prototype.Scripts.Player;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Terrain
{
    public class TileSpawner : MonoBehaviour
    {
        [Header("Tiles")]
        [SerializeField] private List<GameObject> _tiles;
        [SerializeField] private GameObject _firstTile;
        [SerializeField] private GameObject _bossTile;
        
        [Header("Offsets"), Space(5)]
        [SerializeField] private Vector3 _offset;
        [SerializeField] private Vector3 _bossTileOffset;
        
        [Header("Player"), Space(5)]
        [SerializeField] private Transform _player;
        
        [Header("VFX"), Space(5)]
        [SerializeField] private GameObject _walkVfxPrefab;
        
        [Header("VFXOffsets"), Space(5)]
        [SerializeField] private Vector3 _walkVfxOffset;
        
        private List<TerrainMovement> spawnedTiles = new();
        private Vector3 _lastSpawnedTilePosition;
        
        public bool StopMovement;
        public bool ResumeMovement;
        private bool spawnWalkVFX = true;

        [SerializeField] private float _walkVFXDuration = 0.5f;
        private float lastWalkVFXTime;
        
        [SerializeField] private TerrainDestruction _terrainDestruction;
        
        
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            int numberOfSpawnedObjects = 0;
            _terrainDestruction.TileDestroyed += OnTileDestroyed;
            Vector3 trueOffset = new Vector3(transform.position.x, transform.position.y + _offset.y, transform.position.z + _offset.z * numberOfSpawnedObjects);
            GameObject firstTile = Instantiate(_firstTile, trueOffset, Quaternion.identity, gameObject.transform);
            numberOfSpawnedObjects ++;
            trueOffset = new Vector3(transform.position.x, transform.position.y + _offset.y,
                transform.position.z + _offset.z * numberOfSpawnedObjects);
            spawnedTiles.Add(firstTile.GetComponentInChildren<TerrainMovement>());
            foreach (GameObject tile in _tiles)
            {
                GameObject spawnedTile = Instantiate(tile, trueOffset, Quaternion.identity, gameObject.transform);
                numberOfSpawnedObjects ++;
                trueOffset = new Vector3(transform.position.x, transform.position.y + _offset.y,
                    transform.position.z + _offset.z * numberOfSpawnedObjects);
                spawnedTiles.Add(spawnedTile.GetComponent<TerrainMovement>());
                _lastSpawnedTilePosition = spawnedTile.transform.position;
            }
            GameObject bossTile = Instantiate(_bossTile, transform.position + _bossTileOffset + _lastSpawnedTilePosition, Quaternion.identity, gameObject.transform);
            spawnedTiles.Add(bossTile.GetComponentInChildren<TerrainMovement>());
            DoWalkVfx();
        }

        // Update is called once per frame
        void Update()
        {
            if (StopMovement)
            {
                foreach (TerrainMovement tile in spawnedTiles)
                {
                    tile.MustMove = false;
                    StopMovement = false;
                    spawnWalkVFX = false;
                }
            }

            if (ResumeMovement)
            {
                foreach (TerrainMovement tile in spawnedTiles)
                {
                    tile.ResumeMovement = true;
                    ResumeMovement = false;
                    lastWalkVFXTime = _walkVFXDuration;
                    spawnWalkVFX = true;
                }
            }

            if (spawnWalkVFX)
            {
                lastWalkVFXTime += Time.deltaTime;
                if (lastWalkVFXTime >= _walkVFXDuration)
                {
                    DoWalkVfx();
                    lastWalkVFXTime = 0;
                }
            }
        }

        private void DoWalkVfx() {
            Instantiate(_walkVfxPrefab, _player.position + _walkVfxOffset, Quaternion.identity, _player.gameObject.transform);
        }
        
        private void OnTileDestroyed(object sender, GameObject tile)
        {
                spawnedTiles.Remove(tile.GetComponent<TerrainMovement>());
        }
    }
}
