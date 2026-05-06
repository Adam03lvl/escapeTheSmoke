using TMPro;
using UnityEngine;

public class WheelSelection : MonoBehaviour
{
  public Transform heightCheck;
  public TextMeshPro screen;
  public GameObject selectionsParent;

  public int answer = 0;
  public int selected { get; private set; } = 0;
  public bool IsCorrect => selected == answer;

  private Transform[] selections;

  private void Awake()
  {
    selections = selectionsParent.GetComponentsInChildren<Transform>();
  }

  private void Update()
  {
    float height = heightCheck.position.y;
    foreach (Transform s in selections)
    {
      if (s.position.y > height)
      {
        screen.text = s.tag;
        selected = int.Parse(s.tag);
      }
    }
  }
}
