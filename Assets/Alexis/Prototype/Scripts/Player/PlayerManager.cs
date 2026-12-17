using System.Collections.Generic;
using Alexis.Prototype.Scripts.Item;
using TMPro;
using UnityEngine;
using Alexis.Prototype.Scripts.Item;
using UnityEngine.EventSystems;

namespace Alexis.Prototype.Scripts.Player
{
    public class PlayerManager : MonoBehaviour
    {
        public static PlayerManager Instance;
        
        public PlayerHealth playerHealth;

        public int PlayerAttack;
        public bool DodgeNextAttack;
        
        [SerializeField] private TextMeshProUGUI potionsNumber;
        
        [Header("Dico")]
        private Dictionary<Item.Item.ItemType, int> items = new();

        private List<ItemSo> itemSo = new();
        
        void Awake() {
            if (Instance == null) Instance = this;
        }

        void Start()
        {
            potionsNumber.text = "0";
        }
        
        
        public void AddItem(ItemSo addedItem) {
            bool alreadyHas = false;
            foreach (Item.Item.ItemType item in items.Keys) {
                if (addedItem.ItemType == item) {
                    alreadyHas = true;
                }
            }
            if (alreadyHas) {
                items[addedItem.ItemType]++;
            }
            else {
                items.Add(addedItem.ItemType, addedItem.Quantity);
            }
            itemSo.Add(addedItem);
            if (addedItem.ItemType == Item.Item.ItemType.Potion)
            {
                foreach (Item.Item.ItemType item in items.Keys) {
                    if (item == Item.Item.ItemType.Potion) {
                        potionsNumber.text = items[item].ToString();
                    }
                }
            }
        }

        public void HealPlayer()
        {
            if (playerHealth.CurrentHealth < playerHealth.MaxHealth) {
                foreach (Item.Item.ItemType item in items.Keys) {
                    if (item == Item.Item.ItemType.Potion && items[item] > 0) {
                        items[item]--;
                        potionsNumber.text = items[item].ToString();
                        foreach (ItemSo so in itemSo) {
                            if (so.ItemType == Item.Item.ItemType.Potion) {
                                playerHealth.Heal(so.HealAmount);
                                return;
                            }
                        }
                    }
                }
            }
        }
    }
}