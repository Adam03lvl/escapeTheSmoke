using UnityEngine;
using UnityEngine.SceneManagement;

public class WristMenuController : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField]
    private GameObject menuPanel;

    public GameObject canvasInteraction;

    private void Start()
    {
        // Start with the visual menu closed, but the script stays awake
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
            canvasInteraction.SetActive(false);
        }
    }

    private void Update()
    {
        // Listen for Left Controller Menu/Options button to toggle the menu
        if (OVRInput.GetDown(OVRInput.Button.Start))
        {
            ToggleMenu();
        }

        // If the menu is open, listen for the Right Controller Index Trigger to select things
        if (menuPanel != null && menuPanel.activeSelf)
        {
            if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
            {
                ExecuteSelectedButton();
            }
        }
    }

    private void ToggleMenu()
    {
        if (menuPanel == null)
            return;

        bool isActive = menuPanel.activeSelf;
        menuPanel.SetActive(!isActive);
        canvasInteraction.SetActive(!isActive);

        // Freeze game time when open, unfreeze when closed
        Time.timeScale = isActive ? 1f : 0f;
    }

    private void ExecuteSelectedButton()
    {
        // Debug helper function
        Debug.Log("Right trigger pressed while menu is open.");
    }

    public void ResumeGame()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
            canvasInteraction.SetActive(false);
        }
        Time.timeScale = 1f;
    }

    public void ResetGame()
    {
        Time.timeScale = 1f; // Make sure time scale is normal before loading
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f; // Ensure time scale is normal before loading
        SceneManager.LoadScene("Main Menu");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
