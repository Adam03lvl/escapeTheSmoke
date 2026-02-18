using UnityEngine;

public class InputSlot : MonoBehaviour
{
  public bool IsOn  = false;

  private void OnTriggerEnter(Collider other)
  {
    if (other.tag.Equals("tube"))
    {
      other.transform.position = transform.position;
      other.transform.rotation = transform.rotation;
      IsOn = true;
    }
  }
}
