using Unity.Cinemachine;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Terrain
{
    public class BossZoneCam : MonoBehaviour
    {
        
        private CinemachineCamera mainCamera;
        private CinemachineCamera bossCamera;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            mainCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<CinemachineCamera>();
            bossCamera = GameObject.FindGameObjectWithTag("BossCamera").GetComponent<CinemachineCamera>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                mainCamera.Priority.Value = 0;
                bossCamera.Priority.Value = 1;
            }
        }
    }
}