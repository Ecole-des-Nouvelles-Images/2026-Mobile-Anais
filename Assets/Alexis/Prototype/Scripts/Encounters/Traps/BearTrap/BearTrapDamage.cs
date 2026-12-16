using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters.Traps.BearTrap
{
    public class BearTrapDamage : MonoBehaviour
    {
        [SerializeField] private int _damageAmount = 1;
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                GameManager.Instance.PlayerHealth.TakeDamage(_damageAmount);
            }
        }
    }
}