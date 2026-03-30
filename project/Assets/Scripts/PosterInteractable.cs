using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(Collider))]
public class PosterInteractable : XRGrabInteractable
{
  private Material material;
  private Rigidbody rb;

  protected override void Awake()
  {
    base.Awake();

    material = GetComponent<MeshRenderer>().material;
    rb = GetComponent<Rigidbody>();
  }

  protected override void OnHoverEntering(HoverEnterEventArgs args)
  {
    base.OnHoverEntering(args);

    if (args.interactorObject is XRGazeInteractor)
    {
      material.SetInt("_IsGazedAt", 1);
    }
  }

  protected override void OnHoverExiting(HoverExitEventArgs args)
  {
    base.OnHoverExiting(args);

    if (args.interactorObject is XRGazeInteractor)
    {
      material.SetInt("_IsGazedAt", 0);
    }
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