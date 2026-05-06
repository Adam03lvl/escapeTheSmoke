using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
  public void StartButton()
  {
    SceneManager.LoadScene("Main Scene", LoadSceneMode.Single);
  }
}
