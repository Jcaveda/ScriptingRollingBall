using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour

{
    public GameObject mainMenu;

    public void PlayGame()
    {

        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");

    }

    public void QuitGame()
    {
        
        Application.Quit();
    }
}
