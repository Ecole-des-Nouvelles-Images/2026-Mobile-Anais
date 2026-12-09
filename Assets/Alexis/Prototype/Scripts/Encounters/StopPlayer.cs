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
            // minigame =  GetComponentInParent<Minigame>();
            // if (tileSpawner == null) {
            //     
            //     Debug.Log("No Minigame found!");
            // }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) {
                
                PlayerHealth playerHealth = other.gameObject.GetComponentInChildren<PlayerHealth>();
                if (playerHealth != null) {
                    Debug.Log("PlayerHealth : " + playerHealth);
                    minigame.PlayerHealth = playerHealth;
                }
                tileSpawner.stopMovement = true;
                minigamePart.SetActive(true);
            }
        }
    }
}