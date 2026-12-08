using Alexis.Prototype.Scripts.Terrain;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters
{
    public class StopPlayer : MonoBehaviour
    {
        private TileSpawner tileSpawner;

        private void Start()
        {
            tileSpawner = GetComponentInParent<TileSpawner>();
            if (tileSpawner == null)
            {
                Debug.Log("No TileSpawner found!");
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) {
                tileSpawner.stopMovement = true;
            }
        }
    }
}