using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Alexis.Prototype.Scripts.Encounters
{
    public class EncounterResilience : MonoBehaviour
    {
        [SerializeField] private int _maxHealth = 2;
        private int _currentHealth;
        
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
            _currentHealth -= damage;
            _meshRenderer.material = material;
        }

        private void Dies()
        {
            Destroy(gameObject);
            OnDeath?.Invoke(this, EventArgs.Empty);
        }
    }
}