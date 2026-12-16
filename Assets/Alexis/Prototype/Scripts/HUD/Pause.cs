using UnityEngine;

namespace Alexis.Prototype.Scripts.HUD
{
    public class Pause : MonoBehaviour
    {
        [SerializeField] private GameObject pausePanel;
        
        public void PauseGame()
        {
            Time.timeScale = 0;
            pausePanel.SetActive(true);
        }
    }
}
