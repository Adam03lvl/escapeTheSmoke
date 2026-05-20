using Oculus.Interaction;
using UnityEngine;

public class VapeSlot : MonoBehaviour
{
  private Material material;
  private Color hintColor;

  public bool isFull = false;
  public GameObject vape;

  private void Awake()
  {
    material = GetComponent<MeshRenderer>().material;
    hintColor = material.color;
  }

  private void OnTriggerEnter(Collider other)
  {
    hintColor.a = .5f;
    material.SetColor("_BaseColor", hintColor);
  }

  private void OnTriggerExit(Collider other)
  {
    hintColor.a = 0f;
    material.SetColor("_BaseColor", hintColor);
  }

  private void OnTriggerStay(Collider other)
  {
    if (!isFull && other.GetComponent<Grabbable>().SelectingPointsCount > 0)
    {
      other.transform.position = transform.position;
      other.transform.rotation = transform.rotation;
      isFull = true;
      vape = other.gameObject;
    }
  }
}
