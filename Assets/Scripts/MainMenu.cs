using UnityEngine;
using UnityEngine.SceneManagement; 
public class MainMenu : MonoBehaviour
{

    public void PlayGame()
    {

        SceneManager.LoadScene("Scene_Level1"); 
    }


    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("QUIT!");
    }
}