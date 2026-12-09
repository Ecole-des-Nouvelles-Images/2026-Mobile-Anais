using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Alexis.Prototype.Scripts.Player
{
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private List<Image> healthImages;
        
        [SerializeField] private int maxHealth;
        [SerializeField] private int currentHealth;
        
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            maxHealth = healthImages.Count;
            currentHealth = maxHealth;
        }

        public void TakeDamage(int amount)
        {
            healthImages[currentHealth - 1].fillAmount = 0; 
            currentHealth -= amount;
        }
    }
}
