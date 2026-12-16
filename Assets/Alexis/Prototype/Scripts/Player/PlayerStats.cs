using UnityEngine;

namespace Alexis.Prototype.Scripts.Player
{
    public class PlayerStats : MonoBehaviour
    {
        public static PlayerStats Instance;

        public int PlayerAttack;
        public bool DodgeNextAttack;
        
        
        
        void Awake()
        {
            if (Instance == null) Instance = this;
        }
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
