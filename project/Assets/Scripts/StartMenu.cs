using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenu : MonoBehaviour
{
    public string chosenScene;

    [Tooltip("The button object to hide (lab button) when the shop scene is selected")]
    public GameObject LabButton;

    public TMP_Text shopText;
    public TMP_Text message;
    public TMP_Text instructions;

    public void SwitchButtons()
    {
        if (chosenScene == "Shop Scene")
        {
            if (shopText.text == "Shop")
            {
                if (LabButton != null)
                    LabButton.SetActive(false);

                instructions.text = "";

                message.text =
                    "De gemene Dr. Vapalicious heeft je opgesloten in zijn fabriek waar hij vapes maakt! Zijn snode plan is om Pukkelpop te vullen met zijn giftige vape-rook en het festival te verpesten. Zet de vapes in elkaar, ontgrendel de deur en maak een einde aan zijn snode plannen!";
                message.fontSize = 11;
                shopText.text = "Start";
            }
            else if (shopText.text == "Start")
            {
                StartButton();
            }
        }
    }

    public void StartButton()
    {
        SceneManager.LoadScene(chosenScene, LoadSceneMode.Single);
    }
}
