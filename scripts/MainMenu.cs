using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartGame()
    {
        // Replace "GameScene" with the name of your gameplay scene
        SceneManager.LoadScene("MainScene");
    }

    public void OpenSettings()
    {
        Debug.Log("Settings Menu Opened!");
        // You can later load a settings panel or another scene
    }

    public void ExitGame()
    {
        Debug.Log("Game Exited!");
        Application.Quit();

#if UNITY_EDITOR
        // Makes Exit work inside the editor for testing
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
