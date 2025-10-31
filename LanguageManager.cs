using UnityEngine;
using UnityEngine.SceneManagement;

public class LanguageManager : MonoBehaviour
{
    // Called when the user clicks the "English" button on the menu
    public void SelectEnglish()
    {
        // Save the selected language ("EN") in PlayerPrefs 
        // (Unity’s small built-in storage that keeps data between scenes)
        PlayerPrefs.SetString("Language", "EN");

        // Save all PlayerPrefs changes to disk immediately
        PlayerPrefs.Save();

        // Load the next scene called "MainOptions"
        // (make sure this scene is added to the Build Settings later)
        SceneManager.LoadScene("MainOptions");
    }

    // Called when the user clicks the "French" button on the menu
    public void SelectFrench()
    {
        // Save the selected language ("FR")
        PlayerPrefs.SetString("Language", "FR");

        // Save changes
        PlayerPrefs.Save();

        // Load the same next scene
        SceneManager.LoadScene("MainOptions");
    }
}
