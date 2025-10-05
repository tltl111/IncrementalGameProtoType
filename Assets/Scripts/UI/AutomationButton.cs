using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AutomationButton : MonoBehaviour
{
    public AutomationManager automationManager;
    public Button button;
    public TextMeshProUGUI buttonText;

    void Start()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (buttonText == null)
            buttonText = GetComponentInChildren<TextMeshProUGUI>();

        // Add click listener
        button.onClick.AddListener(ToggleAutomation);

        UpdateButtonText();
    }

    void Update()
    {
        // Update button text every frame to show current state
        UpdateButtonText();
    }

    void ToggleAutomation()
    {
        if (automationManager != null)
        {
            automationManager.ToggleAutomation();
            UpdateButtonText();
        }
    }

    void UpdateButtonText()
    {
        if (buttonText != null && automationManager != null)
        {
            if (automationManager.automationEnabled)
            {
                buttonText.text = "Auto: ON";
                // Optional: Change button color when active
                button.GetComponent<Image>().color = Color.green;
            }
            else
            {
                buttonText.text = "Auto: OFF";
                button.GetComponent<Image>().color = Color.white;
            }
        }
    }
}
