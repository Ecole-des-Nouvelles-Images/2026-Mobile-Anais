using Alexis.Prototype.Scripts.Player;
using Alexis.Prototype.Scripts.Terrain;
using Unity.Cinemachine;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters
{
    public class StopPlayer : MonoBehaviour
    {
        private TileSpawner tileSpawner;
        
        
        [SerializeField] private GameObject _minigamePart;
        [SerializeField] private Minigame _minigame;
        [SerializeField] private Minigame.EncounterType _encounterType;

        private void Start()
        {
            tileSpawner = GetComponentInParent<TileSpawner>();
            if (tileSpawner == null) {
                
                Debug.Log("No TileSpawner found!");
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) {
                
                PlayerHealth playerHealth = other.gameObject.GetComponentInChildren<PlayerHealth>();
                if (playerHealth != null) {
                    _minigame.PlayerHealth = playerHealth;
                }
                if (_minigame.TypeOfEncounter != Minigame.EncounterType.Trap) {
                    tileSpawner.StopMovement = true;
                }
                _minigamePart.SetActive(true);
            }
        }
    }
}