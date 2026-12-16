using System.Collections.Generic;
using Alexis.Prototype.Scripts.Player;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters.Traps.WaterPuddle
{
    public class PuddleDamage : MonoBehaviour
    {
        [SerializeField] List<Collider> _colliders;
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                GameManager.Instance.PlayerHealth.TakeDamage(1);
                foreach (Collider col in _colliders)
                {
                    col.enabled = false;
                }
            }
        }
    }
}
