using ETS;
using UnityEngine;

public class InputSlot : BaseSlot
{
  [Header("Input Slot Settings")]
  public int answer;

  protected override bool CheckIfCorrect(GameObject obj)
    => int.Parse(obj.tag) == answer;
}
