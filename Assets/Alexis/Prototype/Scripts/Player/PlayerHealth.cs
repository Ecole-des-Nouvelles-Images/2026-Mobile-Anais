using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Alexis.Prototype.Scripts.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [Header("Hearts")]
        [SerializeField] private List<Image> _healthImages;
        
        [Header("Health"), Space(10)]
        [SerializeField] private int _maxHealth;
        private int currentHealth;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            GameManager.Instance.AddPlayer(gameObject);
            _maxHealth = _healthImages.Count;
            currentHealth = _maxHealth;
        }

        void Update()
        {
            if (currentHealth <= 0) {
                GameManager.Instance.PlayerDead();
            }
        }

        public void TakeDamage(int amount)
        {
            _healthImages[currentHealth - 1].fillAmount = 0; 
            currentHealth -= amount;
        }
    }
}
