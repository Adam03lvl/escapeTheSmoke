using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Collider))]
public class ContactPointGrabInteractable : XRGrabInteractable
{
  private Transform dynamicAttachTransform;

  protected override void Awake()
  {
    base.Awake();

    if (!dynamicAttachTransform)
    {
      GameObject go = new GameObject("DynamicAttach");
      go.transform.SetParent(transform, false);
      dynamicAttachTransform = go.transform;
    }

    base.attachTransform = dynamicAttachTransform;
  }

  protected override void OnSelectEntering(SelectEnterEventArgs args)
  {
    TrySetAttachToContactPoint(args.interactorObject);
    base.OnSelectEntering(args);
  }

  private void TrySetAttachToContactPoint(IXRInteractor interactor)
  {
    if (interactor is not NearFarInteractor nearFarInteractor) return;

    Transform interactorTransform = nearFarInteractor.attachTransform != null
        ? nearFarInteractor.attachTransform
        : (nearFarInteractor as MonoBehaviour).transform;

    Collider[] myColliders = GetComponentsInChildren<Collider>();

    Vector3 bestPoint = interactorTransform.position;
    float closestDist = float.MaxValue;

    foreach (var col in myColliders)
    {
      Vector3 closest = col.ClosestPoint(interactorTransform.position);
      float dist = Vector3.Distance(closest, interactorTransform.position);

      if (dist < closestDist)
      {
        closestDist = dist;
        bestPoint = closest;
      }
    }

    dynamicAttachTransform.position = bestPoint;
    dynamicAttachTransform.rotation = interactorTransform.rotation;
  }
}