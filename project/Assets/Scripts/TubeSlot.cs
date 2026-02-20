using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TubeSlot : MonoBehaviour
{
  public int substanceID = 0;
  public bool IsOn { get; private set; } = false;
  public bool IsCorrect { get; private set; } = false;

  public Color Hint;
  public Color Off;
  public Color Wrong;
  public MeshRenderer outline;

  private Material mat;

  private void Awake()
  {
    mat = outline.material;
    setOutlineColor(Off);
  }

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

        if(other.name.Equals(substanceID.ToString()) || substanceID == -1)
        {
          IsCorrect = true;
          setOutlineColor(other.GetComponent<MeshRenderer>().material.color);
        }
        else
        {
          IsCorrect = false;
          setOutlineColor(Wrong);
        } 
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
      setOutlineColor(Off);
    }
  }

  private bool IsHeld(Collider other)
  {
    var grab = other.GetComponent<XRGrabInteractable>();
    return grab != null && grab.isSelected;
  }

  private void setHintAlpha(float a)
  {
    Hint.a = a;
    GetComponent<MeshRenderer>().material.SetColor("_BaseColor", Hint);
  }

  private void setOutlineColor(Color color)
  {
    mat.SetColor("_BaseColor", color);
  }
}
