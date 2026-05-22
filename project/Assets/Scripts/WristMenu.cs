using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VRMenuController : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField]
    private GameObject menuPanel;

    [Header("Fade Settings")]
    [SerializeField]
    private float fadeDuration = 1.0f;

    private GameObject globalFadeOverlay;
    private Image fadeImage;
    private bool isResetting = false;

    private void Awake()
    {
        // Dynamically build the full-screen fade setup
        CreateGlobalFadeCanvas();
    }

    private void Start()
    {
        // Start with the visual menu closed, but the script stays awake
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
    }

    private void Update()
    {
        // 1. Listen for Left Controller Menu/Options button to toggle the menu
        if (OVRInput.GetDown(OVRInput.Button.Start))
        {
            ToggleMenu();
        }

        // 2. If the menu is open, listen for the Right Controller Index Trigger to select things
        if (menuPanel != null && menuPanel.activeSelf && !isResetting)
        {
            if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
            {
                ExecuteSelectedButton();
            }
        }
    }

    private void ToggleMenu()
    {
        if (isResetting || menuPanel == null)
            return;

        bool isActive = menuPanel.activeSelf;
        menuPanel.SetActive(!isActive);

        // Freeze game time when open, unfreeze when closed
        Time.timeScale = isActive ? 1f : 0f;
    }

    private void ExecuteSelectedButton()
    {
        // Look for whatever button the user is currently hovering over with their laser pointer
        if (OVRInput.GetDown(OVRInput.Button.SecondaryIndexTrigger))
        {
            // If you are using Meta's OVRRaycaster / Event System, it automatically
            // handles button clicks via the trigger. This method acts as your backup
            // check or explicit execution hub if needed.
            Debug.Log("Right trigger pressed while menu is open.");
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
        if (isResetting)
            return;
        StartCoroutine(ResetSequence());
    }

    private IEnumerator ResetSequence()
    {
        isResetting = true;
        Time.timeScale = 1f; // Unfreeze time so the fade coroutine can count seconds

        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }

        globalFadeOverlay.SetActive(true);
        float elapsedTime = 0f;
        Color color = fadeImage.color;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Clamp01(elapsedTime / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 1f;
        fadeImage.color = color;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void CreateGlobalFadeCanvas()
    {
        globalFadeOverlay = new GameObject("GlobalVRFadeOverlay");
        DontDestroyOnLoad(globalFadeOverlay);

        Canvas canvas = globalFadeOverlay.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        globalFadeOverlay.AddComponent<CanvasScaler>();
        globalFadeOverlay.AddComponent<GraphicRaycaster>();

        GameObject imageObject = new GameObject("FadeImage");
        imageObject.transform.SetParent(globalFadeOverlay.transform, false);

        fadeImage = imageObject.AddComponent<Image>();
        fadeImage.color = new Color(0f, 0f, 0f, 0f);

        RectTransform rect = fadeImage.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;

        globalFadeOverlay.SetActive(false);
    }
}
