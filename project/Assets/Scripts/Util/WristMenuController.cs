using UnityEngine;
using UnityEngine.SceneManagement;

public class WristMenuController : MonoBehaviour
{
  [Header("UI Components")]
  [SerializeField]
  private GameObject menuPanel;

  [SerializeField]
  private Transform ParentTransform;

  public GameObject canvasInteraction;

  private void Start()
  {
    // Start with the visual menu closed, but the script stays awake
    if (menuPanel != null)
    {
      menuPanel.SetActive(false);
      canvasInteraction.SetActive(false);
    }

    transform.position = ParentTransform.position;
    transform.SetParent(ParentTransform);
  }

  private void Update()
  {
    // Listen for Left Controller Menu/Options button to toggle the menu
    if (OVRInput.GetDown(OVRInput.Button.Start))
      ToggleMenu();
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
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
  }

  public void LoadMainMenu()
  {
    Time.timeScale = 1f; // Ensure time scale is normal before loading
    SceneManager.LoadScene("Main Menu");
  }

  public void QuitGame() => Application.Quit();
}
