using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class WheelInteractable : XRBaseInteractable
{
  private Quaternion initialWheelRotation;
  private Vector3 initialDirectionToController;
  private Transform currentInteractor;

  protected override void OnSelectEntered(SelectEnterEventArgs args)
  {
    base.OnSelectEntered(args);
    currentInteractor = args.interactorObject.transform;

    initialWheelRotation = transform.rotation;

    Vector3 initialDir = (currentInteractor.position - transform.position).normalized;
    initialDir.z = 0;
    initialDirectionToController = initialDir;
  }

  protected override void OnSelectExited(SelectExitEventArgs args)
  {
    base.OnSelectExited(args);
    currentInteractor = null;
  }

  public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
  {
    base.ProcessInteractable(updatePhase);
    if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Dynamic && currentInteractor != null)
    {
      UpdateRotation();
    }
  }

  private void UpdateRotation()
  {
    Vector3 currentDirection = (currentInteractor.position - transform.position).normalized;
    currentDirection.z = 0;

    Quaternion deltaRotation = Quaternion.FromToRotation(initialDirectionToController, currentDirection);
    transform.rotation = initialWheelRotation * deltaRotation;
  }
}