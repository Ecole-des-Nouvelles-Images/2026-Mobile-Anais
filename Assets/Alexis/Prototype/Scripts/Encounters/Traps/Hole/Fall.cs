using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters.Traps.Hole
{
    public class Fall : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                GameManager.Instance.PlayerHealth.TakeDamage(3);
            }
        }
    }
}