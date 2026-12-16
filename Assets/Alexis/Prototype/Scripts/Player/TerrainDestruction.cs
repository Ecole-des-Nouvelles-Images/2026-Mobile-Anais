using System;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Player
{
    public class TerrainDestruction : MonoBehaviour
    {
        public event EventHandler<GameObject> TileDestroyed;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("Terrain"))
            {
                Destroy(other.gameObject);
                TileDestroyed?.Invoke(this, other.gameObject);
            }
        }
    }
}