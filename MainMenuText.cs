using TMPro;     // Needed for TextMeshPro (advanced text UI)
using UnityEngine;

public class MainMenuText : MonoBehaviour
{
    // These will be linked in the Unity Editor.
    // You drag and drop the TextMeshPro objects from the UI into these fields.
    public TMP_Text requirementsText;  
    public TMP_Text trainingText;

    void Start()
    {
        // Read the stored language from PlayerPrefs.
        // If nothing was saved yet, use English as the default.
        string lang = PlayerPrefs.GetString("Language", "EN");

        // Check which language is selected and update the button labels
        if (lang == "FR")
        {
            // Set French text for both buttons
            requirementsText.text = "Exigences";   // “Requirements” in French
            trainingText.text = "Formation";       // “Training” in French
        }
        else
        {
            // Set English text for both buttons
            requirementsText.text = "Requirements";
            trainingText.text = "Training";
        }
    }
}
