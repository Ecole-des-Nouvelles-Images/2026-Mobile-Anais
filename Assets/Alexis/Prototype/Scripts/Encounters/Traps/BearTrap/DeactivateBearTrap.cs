using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters.Traps.BearTrap
{
    public class DeactivateBearTrap : MonoBehaviour
    {
        [SerializeField] private GameObject _damageZone;
        
        public void TrapDeactivated() {
            Debug.Log("Trap deactivated");
            _damageZone.SetActive(false);
        }
    }
}