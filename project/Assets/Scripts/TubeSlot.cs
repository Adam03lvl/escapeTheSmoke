using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TubeSlot : MonoBehaviour
{
  public bool IsOn = false;
  public Color hintColor;

  private void OnTriggerEnter(Collider other)
  {
    if (other.tag.Equals("tube"))
    {
      if (IsHeld(other))
        setHintAlpha(0.5f);
      else
      {
        setHintAlpha(0f);
        other.transform.position = transform.position;
        other.transform.rotation = transform.rotation;
        other.attachedRigidbody.freezeRotation = true;
        IsOn = true;
      }
    }
  }

  private void OnTriggerExit(Collider other)
  {
    if (other.tag.Equals("tube"))
    {
      setHintAlpha(0f);
      other.attachedRigidbody.freezeRotation = false;
      IsOn = false;
    }
  }

  private bool IsHeld(Collider other)
  {
    var grab = other.GetComponent<XRGrabInteractable>();
    return grab != null && grab.isSelected;
  }

  private void setHintAlpha(float a)
  {
    hintColor.a = a;
    GetComponent<MeshRenderer>().material.SetColor("_BaseColor", hintColor);
  }
}
