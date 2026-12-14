using UnityEngine;
using UnityEngine.SceneManagement;

namespace Alexis.Prototype.Scripts.MainMenu
{
    public class Play : MonoBehaviour
    {
        public void StartGame()
        {
            SceneManager.LoadScene("PrototypeLevel");
        }
    }
}
