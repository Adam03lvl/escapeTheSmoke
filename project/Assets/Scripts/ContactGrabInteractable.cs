using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(Collider))]
public class ContactPointGrabInteractable : XRGrabInteractable
{
  public Collider myCollider;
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

    dynamicAttachTransform.position = myCollider.ClosestPoint(interactorTransform.position);;
    dynamicAttachTransform.rotation = interactorTransform.rotation;
  }
}