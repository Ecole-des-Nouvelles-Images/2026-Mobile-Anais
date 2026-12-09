using System;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters
{
    public class EncounterResilience : MonoBehaviour
    {
        [SerializeField] private int _maxHealth = 2;
        private int _currentHealth;
        
        public event EventHandler OnDeath;

        void Start()
        {
            _currentHealth = _maxHealth;
        }
        
        void Update()
        {
            if (_currentHealth <= 0)
            {
                Dies();
            }
        }
        
        public void TakeDamage(int damage)
        {
            _currentHealth -= damage;
        }

        private void Dies()
        {
            Destroy(gameObject);
            OnDeath?.Invoke(this, EventArgs.Empty);
        }
    }
}