using Alexis.Prototype.Scripts.Player;
using UnityEngine;

namespace Alexis.Prototype.Scripts.Item
{
    public class ItemPickUp : Item
    {
        [SerializeField] private ItemSo _itemSo;
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                PlayerManager.Instance.AddItem(_itemSo);
                Debug.Log("Picked up " + _itemSo);
            }
        }
    }
}