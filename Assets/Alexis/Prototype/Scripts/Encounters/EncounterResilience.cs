using System;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters
{
    public class EncounterResilience : MonoBehaviour
    {
        [SerializeField] private int _maxHealth = 2;
        private int _currentHealth;
        
        [Header("VFX"), Space (5)]
        [SerializeField] private GameObject _slashVfxPrefab;
        [SerializeField] private GameObject _deathVfxPrefab;
        
        [SerializeField] private Vector3 _slashVfxOffset;
        [SerializeField] private Vector3 _deathVfxOffset;
        
        public event EventHandler OnDeath;

        private MeshRenderer _meshRenderer;
        
        void Start()
        {
            _currentHealth = _maxHealth;
            _meshRenderer = gameObject.GetComponent<MeshRenderer>();
        }
        
        void Update()
        {
            if (_currentHealth <= 0)
            {
                Dies();
            }
        }
        
        public void TakeDamage(int damage, Material material)
        {
            Instantiate(_slashVfxPrefab, transform.position + _slashVfxOffset, transform.rotation);
            _currentHealth -= damage;
            _meshRenderer.material = material;
        }

        private void Dies()
        {
            Instantiate(_deathVfxPrefab, transform.position + _deathVfxOffset, transform.rotation);
            Destroy(gameObject);
            OnDeath?.Invoke(this, EventArgs.Empty);
        }
    }
}