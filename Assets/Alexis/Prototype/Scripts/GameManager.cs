using Alexis.Prototype.Scripts.Player;
using UnityEngine;

namespace Alexis.Prototype.Scripts
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        public GameObject Player;
        public PlayerHealth PlayerHealth;

        [SerializeField] private GameObject _victoryScreen;
        [SerializeField] private GameObject _deathScreen;
        
        void Awake()
        {
            if (Instance == null) Instance = this;
        }

        void Start()
        {
            Time.timeScale = 1;
        }

        void Update()
        {
            if (Time.timeScale >= 1) {
                Cursor.visible = false;
            }
            else {
                Cursor.visible = true;
            }
        }
        
        public void AddPlayer(GameObject player) {
            Player = player;
            PlayerHealth = player.GetComponent<PlayerHealth>();
            Debug.Log(PlayerHealth);
        }

        public void PlayerDead() {
            Time.timeScale = 0;
            _deathScreen.SetActive(true);
        }
    }
}