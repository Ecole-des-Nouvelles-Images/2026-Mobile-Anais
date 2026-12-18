using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters.Traps.Hole
{
    public class LandZone : MonoBehaviour
    { 
        [SerializeField] private GameObject _minigame;
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                if (other.transform.position.y > 0)
                {
                    GameManager.Instance.Player.transform.Translate(Vector3.down, Space.World);
                    _minigame.SetActive(false);
                }
            }
        }
    }
}