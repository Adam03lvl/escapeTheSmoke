using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI; // Required for InputSystemUIInputModule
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
    private Button lastHoveredButton = null;
    private InputSystemUIInputModule uiInputModule;

    void Start()
    {
        if (EventSystem.current != null)
        {
            // Cache the modern input module
            uiInputModule = EventSystem.current.GetComponent<InputSystemUIInputModule>();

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

        // If the menu is open, handle input mechanics
        if (menuCanvas != null && menuCanvas.activeSelf)
        {
            HandleLaserHoverTracking(); // Syncs index to your VR Controller Ray
            HandleJoystickNavigation();
            HandleTriggerAndButtonPresses();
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

            // Default selection back to top on open
            currentSelectionIndex = 0;
            lastHoveredButton = null;
            HighlightCurrentButton();
        }
        else
        {
            Time.timeScale = 1f; // Resume game actions
        }
    }

    private void HandleLaserHoverTracking()
    {
        if (EventSystem.current == null || uiInputModule == null)
            return;

        // The magic fix: Get the current UI raycast result from the active tracked VR pointer (index 0)
        RaycastResult lastRaycast = uiInputModule.GetLastRaycastResult(0);

        if (lastRaycast.isValid && lastRaycast.gameObject != null)
        {
            // Find if the hovered UI item or its parent contains a Button component
            Button hoveredButton = lastRaycast.gameObject.GetComponentInParent<Button>();

            if (hoveredButton != null && hoveredButton != lastHoveredButton)
            {
                lastHoveredButton = hoveredButton;

                // Dynamically sync our script index to track your hand pointer location
                if (hoveredButton == resumeButton)
                    currentSelectionIndex = 0;
                else if (hoveredButton == resetButton)
                    currentSelectionIndex = 1;
                else if (hoveredButton == quitButton)
                    currentSelectionIndex = 2;

                HighlightCurrentButton();
            }
        }
        else
        {
            // If the laser completely leaves the panel, clear tracking references
            lastHoveredButton = null;
        }
    }

    private void HandleJoystickNavigation()
    {
        Vector2 thumbstick = OVRInput.Get(OVRInput.Axis2D.PrimaryThumbstick);

        // Flicking Down
        if (thumbstick.y < -0.5f && joystickReset)
        {
            currentSelectionIndex = (currentSelectionIndex + 1) % 3; // Loops forward
            HighlightCurrentButton();
            joystickReset = false;
            lastHoveredButton = null; // Joystick bypasses current laser hover memory
        }
        // Flicking Up
        else if (thumbstick.y > 0.5f && joystickReset)
        {
            currentSelectionIndex--;
            if (currentSelectionIndex < 0)
                currentSelectionIndex = 2; // Loops backward
            HighlightCurrentButton();
            joystickReset = false;
            lastHoveredButton = null;
        }
        else if (Mathf.Abs(thumbstick.y) < 0.2f)
        {
            joystickReset = true;
        }
    }

    private void HandleTriggerAndButtonPresses()
    {
        // Execute whenever standard face button X OR controller triggers are pressed
        if (
            OVRInput.GetDown(OVRInput.RawButton.X)
            || OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger)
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

        // Clean previous system selection highlight state
        EventSystem.current.SetSelectedGameObject(null);

        // Force selection graphic to match our active target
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
        Time.timeScale = 1f;
        StartCoroutine(FadeAndReload());
    }

    private IEnumerator FadeAndReload()
    {
        screenFader.FadeOut();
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
