using UnityEngine;

namespace Alexis.Prototype.Scripts
{
    public class Resume : MonoBehaviour
    {
        [SerializeField] private GameObject _pauseMenu;
        
        public void ResumeGame()
        {
            _pauseMenu.SetActive(false);
            Time.timeScale = 1;
        }
    }
}
