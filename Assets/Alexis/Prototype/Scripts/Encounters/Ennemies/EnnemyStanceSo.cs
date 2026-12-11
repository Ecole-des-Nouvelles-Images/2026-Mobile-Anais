using UnityEngine;

namespace Alexis.Prototype.Scripts.Encounters.Ennemies
{
    [CreateAssetMenu(fileName = "EnnemiesSO", menuName = "Scriptable Objects/EnnemiesSO")]
    public class EnnemyStanceSo : ScriptableObject
    {
        public Minigame.TouchType TouchType;
        public Texture2D Texture2D;
    }
}
