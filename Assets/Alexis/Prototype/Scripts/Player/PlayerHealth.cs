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
        public int MaxHealth;
        public int CurrentHealth;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            GameManager.Instance.AddPlayer(gameObject);
            MaxHealth = _healthImages.Count;
            CurrentHealth = MaxHealth;
        }

        void Update()
        {
            if (CurrentHealth <= 0) {
                GameManager.Instance.PlayerDead();
            }
        }

        public void TakeDamage(int amount)
        {
            _healthImages[CurrentHealth - 1].fillAmount = 0; 
            CurrentHealth -= amount;
        }

        public void Heal(int amount)
        {
            _healthImages[CurrentHealth].fillAmount = 100;
            CurrentHealth += amount;
        }
    }
}
