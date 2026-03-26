using UnityEngine.SceneManagement;

namespace NotionTestwork.Infrastructure.SceneManagement
{
    public sealed class SceneNavigator : UnityEngine.MonoBehaviour
    {
        private string menuSceneName;

        public void Initialize(string menuScene)
        {
            menuSceneName = menuScene;
        }

        public void LoadMenuScene()
        {
            if (string.IsNullOrWhiteSpace(menuSceneName))
                return;

            var activeScene = SceneManager.GetActiveScene();

            if (activeScene.name == menuSceneName)
                return;

            SceneManager.LoadScene(menuSceneName);
        }
    }
}
