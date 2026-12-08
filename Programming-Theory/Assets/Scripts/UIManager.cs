using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; } // Singleton instance

    [SerializeField] private TextMeshProUGUI InfoText; // Reference to the score text UI element

    private void Awake()
    {
        // Implementing Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;   
    }

    public void UpdateInfoText(string message)
    {
        if (InfoText != null)
        {
            InfoText.text = message; // Update the text of the UI element
        }
    }
}
