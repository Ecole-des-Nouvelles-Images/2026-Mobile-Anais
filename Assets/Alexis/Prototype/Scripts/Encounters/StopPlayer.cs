using Alexis.Prototype.Scripts.Player;
using Alexis.Prototype.Scripts.Terrain;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters
{
    public class StopPlayer : MonoBehaviour
    {
        private TileSpawner tileSpawner;
        [SerializeField] private GameObject minigamePart;
        [SerializeField] private Minigame minigame;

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
                    minigame.PlayerHealth = playerHealth;
                }
                if (minigame.TypeOfEncounter != Minigame.EncounterType.Trap) {
                    tileSpawner.StopMovement = true;
                }
                minigamePart.SetActive(true);
            }
        }
    }
}