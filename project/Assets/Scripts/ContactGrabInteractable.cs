using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Collider))]
public class ContactPointGrabInteractable : XRGrabInteractable
{
  private Material material;
  private Rigidbody rb;

  protected override void Awake()
  {
    base.Awake();

    material = GetComponent<MeshRenderer>().material;
    rb = GetComponent<Rigidbody>();
  }

  protected override void OnSelectExiting(SelectExitEventArgs args)
  {
    base.OnSelectExiting(args);
  }

  protected override void OnSelectEntering(SelectEnterEventArgs args)
  {
    material.SetInt("_IsGrabbed", 1);
    rb.useGravity = true;
    base.OnSelectEntering(args);
  }
}