using UnityEngine;
using UnityEngine.SceneManagement;

public class GameWin : MonoBehaviour
{
    public void ReloadGame()
    {
        Time.timeScale = 1;

        Cursor.lockState = CursorLockMode.Locked;

        Cursor.visible = false;

        SceneManager.LoadScene(1);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0);
    }


}
