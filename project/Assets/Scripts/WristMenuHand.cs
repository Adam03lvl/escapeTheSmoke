using UnityEngine;
using UnityEngine.SceneManagement;

public class WristMenuHand : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField]
    private GameObject canvasRoot;

    [SerializeField]
    private GameObject menuPanel;
    public GameObject canvasInteraction;

    [Header("Hand Tracking")]
    [SerializeField]
    private OVRHand leftHand;

    [Header("Menu Placement")]
    [SerializeField]
    private float menuDistance = 1.5f; // How far in front of the camera

    [SerializeField]
    private float menuHeight = -0.2f; // Slight downward offset so it's not dead center

    private Transform _cameraTransform;
    private bool _wasSystemGestureActive = false;

    private void Start()
    {
        // Grab the center eye camera from OVRCameraRig
        _cameraTransform = Camera.main.transform;

        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (canvasInteraction != null)
            canvasInteraction.SetActive(false);
    }

    private void Update()
    {
        if (leftHand != null && leftHand.IsTracked)
        {
            bool isSystemGestureActive = leftHand.IsSystemGestureInProgress;

            if (isSystemGestureActive && !_wasSystemGestureActive)
            {
                ToggleMenu();
            }

            _wasSystemGestureActive = isSystemGestureActive;
        }
    }

    private void ToggleMenu()
    {
        if (menuPanel == null)
            return;

        bool isActive = menuPanel.activeSelf;

        if (!isActive)
            PlaceMenuInFrontOfCamera();

        menuPanel.SetActive(!isActive);
        canvasInteraction.SetActive(!isActive);
        Time.timeScale = 1f;
    }

    private void PlaceMenuInFrontOfCamera()
    {
        if (_cameraTransform == null)
            return;

        // Position: in front of camera, with slight height offset
        Vector3 forward = _cameraTransform.forward;
        forward.y = 0f; // Keep menu upright, don't tilt with head pitch
        forward.Normalize();

        Vector3 position =
            _cameraTransform.position + forward * menuDistance + Vector3.up * menuHeight;

        canvasRoot.transform.position = position;
        canvasRoot.transform.rotation = Quaternion.LookRotation(forward);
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
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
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
