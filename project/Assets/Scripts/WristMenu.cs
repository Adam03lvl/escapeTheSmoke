using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class VRMenuController : MonoBehaviour
{
    [Header("UI Components")]
    // Drag the panel child here
    // This allows the Canvas/Script to stay awake while the UI visuals toggle!
    [SerializeField]
    private GameObject menuPanel;

    [Header("Input Actions")]
    [SerializeField]
    private InputActionProperty menuButtonAction;

    private void OnEnable()
    {
        menuButtonAction.action.Enable();
        menuButtonAction.action.performed += OnMenuButtonPressed;
    }

    private void OnDisable()
    {
        if (menuButtonAction.action != null)
        {
            menuButtonAction.action.performed -= OnMenuButtonPressed;
            menuButtonAction.action.Disable();
        }
    }

    private void Start()
    {
        Debug.Log("VRMenuController is active and listening for the options button.");
    }

    private void OnMenuButtonPressed(InputAction.CallbackContext context)
    {
        if (menuPanel != null)
        {
            bool isActive = menuPanel.activeSelf;
            menuPanel.SetActive(!isActive);

            // Toggle time scale if you want the game to freeze when looking at your wrist
            Time.timeScale = isActive ? 1f : 0f;

            Debug.Log($"Menu toggled! Visual Panel is now active: {!isActive}");
        }
    }

    public void ResumeGame()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
        Time.timeScale = 1f;
    }

    public void ResetGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game requested.");

#if UNITY_EDITOR
        // If testing inside the Unity Editor, this stops the play mode session safely
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // This closes the app running natively on the Meta Quest 3 headset or PC build
        Application.Quit();
#endif
    }
}
