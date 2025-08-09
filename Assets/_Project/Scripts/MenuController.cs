using UnityEngine;
using UnityEngine.SceneManagement;

namespace Platformer
{
    public class MenuController : MonoBehaviour
    {
        public void OnStartClick()
        {
            SceneManager.LoadScene("Stage");
        }

        public void OnExitClick()
        {
            Application.Quit();
        }
    }
}
