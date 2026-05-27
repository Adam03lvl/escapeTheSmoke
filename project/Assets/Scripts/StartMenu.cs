using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public string chosenScene;

    public void StartButton()
    {
        SceneManager.LoadScene(chosenScene, LoadSceneMode.Single);
    }
}
