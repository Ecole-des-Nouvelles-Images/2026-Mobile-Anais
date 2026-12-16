using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters.Traps.WaterPuddle
{
    public class ExitPuddle : MonoBehaviour
    {
        [SerializeField] private GameObject _minigamePart;
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player")) {
                other.transform.Translate(Vector3.zero - other.transform.position, Space.World);
                _minigamePart.SetActive(false);
            }
        }
    }
}
