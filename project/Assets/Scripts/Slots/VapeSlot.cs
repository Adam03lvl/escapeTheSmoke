using UnityEngine;

namespace ETS
{
  public class VapeSlot : BaseSlot
  {
    [Header("Vape Slot Settings")]
    public Vape Vape => CurrentObject ?
      CurrentObject.GetComponent<Vape>()
      : null;
    protected override bool CheckIfCorrect(GameObject obj)
      => true;
  }
}
