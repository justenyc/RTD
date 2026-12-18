using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [SerializeField] CanvasGroup pauseMenuCG;

    private void Awake()
    {
        if(SceneManager.GetActiveScene().name == "MainMenu")
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void Resume()
    {
        GameStateManager.instance.IsPaused = !GameStateManager.instance.IsPaused;
        OpenMenu(false);
    }

    public void TransitionToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void OpenMenu(bool b)
    {
        Cursor.lockState = b ? CursorLockMode.None : CursorLockMode.Locked; 
        Cursor.visible = b;
        pauseMenuCG.interactable = b;
        pauseMenuCG.alpha = b ? 1 : 0;
        pauseMenuCG.blocksRaycasts = b;
    }
}
