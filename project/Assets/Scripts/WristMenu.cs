using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems; // REQUIRED to manually control button selection
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WristMenu : MonoBehaviour
{
    [Header("UI Element")]
    public GameObject menuCanvas;

    [Header("ScreenFader")]
    public OVRScreenFade screenFader;

    [Header("Placement References")]
    public Transform centerEyeAnchor;
    public float spawnDistance = 1.5f;

    [Header("Navigation Buttons")]
    public Button resumeButton;
    public Button resetButton;
    public Button quitButton;

    private int currentSelectionIndex = 0; // 0 = Resume, 1 = Reset, 2 = Quit
    private bool joystickReset = true; // Prevents rapid scrolling when holding stick

    void Start()
    {
        // Tell Unity's UI system to ignore Time.timeScale when updating animations/highlights
        if (EventSystem.current != null)
        {
            // Ensures the event system functions smoothly when paused
            EventSystem.current.GetComponent<BaseInputModule>().UpdateModule();
        }
    }

    void Update()
    {
        // Check for Left Controller Options Button
        if (OVRInput.GetDown(OVRInput.Button.Start))
        {
            ToggleMenu();
        }

        // If the menu is open, manually read the Quest Joystick input
        if (menuCanvas != null && menuCanvas.activeSelf)
        {
            HandleJoystickNavigation();
        }
    }

    public void ToggleMenu()
    {
        if (menuCanvas == null)
            return;

        bool isCurrentlyActive = menuCanvas.activeSelf;
        menuCanvas.SetActive(!isCurrentlyActive);

        if (menuCanvas.activeSelf)
        {
            PositionMenuInFront();
            Time.timeScale = 0f; // Freeze game actions

            // Reset navigation index to the top button
            currentSelectionIndex = 0;
            HighlightCurrentButton();
        }
        else
        {
            Time.timeScale = 1f; // Resume game actions
        }
    }

    private void HandleJoystickNavigation()
    {
        // Get the vertical axis of the primary thumbstick (Left controller)
        // Swap to SecondaryThumbstick if you want to use the Right controller stick!
        Vector2 thumbstick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);

        // Flicking Down
        if (thumbstick.y < -0.5f && joystickReset)
        {
            currentSelectionIndex = (currentSelectionIndex + 1) % 3; // Loops forward
            HighlightCurrentButton();
            joystickReset = false; // Require them to center the stick before flicking again
        }
        // Flicking Up
        else if (thumbstick.y > 0.5f && joystickReset)
        {
            currentSelectionIndex--;
            if (currentSelectionIndex < 0)
                currentSelectionIndex = 2; // Loops backward
            HighlightCurrentButton();
            joystickReset = false;
        }
        // Joystick returned to center position
        else if (Mathf.Abs(thumbstick.y) < 0.2f)
        {
            joystickReset = true;
        }

        // Pressing "A" (PrimaryButtonOne) or Index Trigger to click the highlighted option
        if (
            OVRInput.GetDown(OVRInput.Button.One)
            || OVRInput.GetDown(OVRInput.Button.PrimaryIndexTrigger)
        )
        {
            ExecuteSelectedButton();
        }
    }

    private void HighlightCurrentButton()
    {
        if (EventSystem.current == null)
            return;

        // Clear previous selection
        EventSystem.current.SetSelectedGameObject(null);

        // Highlight the active button index layout
        switch (currentSelectionIndex)
        {
            case 0:
                resumeButton.Select();
                break;
            case 1:
                resetButton.Select();
                break;
            case 2:
                quitButton.Select();
                break;
        }
    }

    private void ExecuteSelectedButton()
    {
        switch (currentSelectionIndex)
        {
            case 0:
                ResumeGame();
                break;
            case 1:
                ResetGame();
                break;
            case 2:
                QuitApplication();
                break;
        }
    }

    public void ResumeGame()
    {
        menuCanvas.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ResetGame()
    {
        Time.timeScale = 1f; // CRUCIAL: Unfreeze time so the Coroutine can actually run!
        StartCoroutine(FadeAndReload());
    }

    private IEnumerator FadeAndReload()
    {
        screenFader.FadeOut();
        // Use Realtime instead of standard seconds so it works regardless of timescale state
        yield return new WaitForSecondsRealtime(screenFader.fadeTime);
        ReloadCurrentScene();
    }

    private void ReloadCurrentScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    public void QuitApplication()
    {
        Debug.Log("Quitting App...");
        Application.Quit();
    }

    private void PositionMenuInFront()
    {
        if (centerEyeAnchor == null)
            return;

        Vector3 headPosition = centerEyeAnchor.position;
        Vector3 headForward = centerEyeAnchor.forward;

        headForward.y = 0;
        headForward.Normalize();

        menuCanvas.transform.position = headPosition + (headForward * spawnDistance);

        menuCanvas.transform.LookAt(
            new Vector3(headPosition.x, menuCanvas.transform.position.y, headPosition.z)
        );
        menuCanvas.transform.Rotate(0, 180, 0);
    }
}
