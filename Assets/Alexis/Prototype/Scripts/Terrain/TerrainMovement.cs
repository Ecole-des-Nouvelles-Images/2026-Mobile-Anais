using UnityEngine;

namespace Alexis.Prototype.Scripts.Terrain
{
    public class TerrainMovement : MonoBehaviour
    {
        [SerializeField] private float _translationSpeed;
        private Rigidbody _rb;

        public bool MustMove = true;
        public bool ResumeMovement;

        void Start()
        {
            _rb = GetComponent<Rigidbody>();
            DoTerrainMovement();
        }
        
        void Update()
        {
            if (!MustMove)
            {
                StopMovement();
            }

            if (ResumeMovement)
            {
                DoTerrainMovement();
                ResumeMovement = false;
            }
        }
        
        public void DoTerrainMovement() { 
            MustMove = true;
            _rb.linearVelocity = new Vector3(0, 0, - _translationSpeed);
        }

        public void StopMovement()
        {
            _rb.linearVelocity = new Vector3(0, 0, 0);
        }
    }
}
