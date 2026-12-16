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
        
        private Material material;
        
        void Start()
        {
            _currentHealth = _maxHealth;
            material = gameObject.GetComponentInChildren<MeshRenderer>().material;
        }
        
        void Update()
        {
            if (_currentHealth <= 0)
            {
                Dies();
            }
        }

        public void HealMax()
        {
            _currentHealth = _maxHealth;
        }
        
        public void TakeDamage(int damage, Texture2D texture)
        {
            Instantiate(_slashVfxPrefab, transform.position + _slashVfxOffset, transform.rotation);
            _currentHealth -= damage;
            material.SetTexture("_Texture2D", texture) ;
        }

        private void Dies()
        {
            Instantiate(_deathVfxPrefab, transform.position + _deathVfxOffset, transform.rotation);
            Destroy(gameObject);
            OnDeath?.Invoke(this, EventArgs.Empty);
        }
    }
}