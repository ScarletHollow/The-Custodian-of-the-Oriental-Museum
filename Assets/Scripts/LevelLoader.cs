using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    // Hook this up to the "Next Level" button on your Win Panel
    public void LoadNextLevel()
    {
        // Get the current scene index and calculate the next one
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // Check if a next scene actually exists in Build Settings
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            Time.timeScale = 1.0f; // Unpause the game
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            // No more levels? Go back to menu
            Debug.Log("All levels completed. Returning to Menu.");
            Time.timeScale = 1.0f;
            SceneManager.LoadScene("MainMenu"); 
        }
    }

    // Hook this up to the "Menu" button
    public void LoadMainMenu()
    {
        Time.timeScale = 1.0f; // Always unpause before leaving
        SceneManager.LoadScene("MainMenu");
    }

    // Hook this up to the "Restart" button on your Lose Panel
    public void RestartLevel()
    {
        Time.timeScale = 1.0f;
        // Reload the scene we are currently in
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}