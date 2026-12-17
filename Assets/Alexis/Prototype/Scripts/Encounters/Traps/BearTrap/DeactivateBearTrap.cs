using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters.Traps.BearTrap
{
    public class DeactivateBearTrap : MonoBehaviour
    {
        [SerializeField] private GameObject _damageZone;
        
        public void TrapDeactivated() {
            _damageZone.SetActive(false);
        }
    }
}