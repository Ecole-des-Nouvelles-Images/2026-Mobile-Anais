using UnityEngine;

namespace Alexis.Prototype.Scripts.Item
{
    [CreateAssetMenu(fileName = "ItemSO", menuName = "Scriptable Objects/ItemSO")]
    public class ItemSo : ScriptableObject
    {
        public Item.ItemType ItemType;
        public int Quantity;
        public int HealAmount;
    }
}
