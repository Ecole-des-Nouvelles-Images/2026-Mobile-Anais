using UnityEngine;
using UnityEngine.SceneManagement;

namespace Alexis.Prototype.Scripts
{
    public class Restart : MonoBehaviour
    {
        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
