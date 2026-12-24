using UnityEngine;
using UnityEngine.SceneManagement;

namespace MobileStarterKit
{
    /// <summary>Methods to hook up to UI buttons.</summary>
    public class MenuActions : MonoBehaviour
    {
        public void LoadScene(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        public void Pause() => Time.timeScale = 0f;
        public void Resume() => Time.timeScale = 1f;
        public void Quit() => Application.Quit();
    }
}
