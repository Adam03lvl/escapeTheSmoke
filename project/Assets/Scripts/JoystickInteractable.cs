using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class JoystickInteractable : XRBaseInteractable
{
  public bool isForwardFixed = false;
  public Vector3 FixedForward;
  public float MaxAngleDeg;
  private Vector3 initPosition;
  private IXRInteractor currentInteractor;

  private void Start()
  {
    initPosition = transform.position;
    if (isForwardFixed)
    {
      transform.rotation = Quaternion.LookRotation(FixedForward, Vector3.up);
    }
  }

  protected override void OnSelectEntered(SelectEnterEventArgs args)
  {
    currentInteractor = args.interactorObject;
  }

  protected override void OnSelectExited(SelectExitEventArgs args)
  {
    //base.OnSelectExited(args);
    transform.position = initPosition;
    if (isForwardFixed)
      transform.rotation = Quaternion.Euler(0, 90, 0);
    else
      transform.rotation = Quaternion.Euler(0, 0, 0);
    currentInteractor = null;
  }

  public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
  {
    base.ProcessInteractable(updatePhase);
    if (updatePhase == XRInteractionUpdateOrder.UpdatePhase.Dynamic && currentInteractor != null)
    {
      updateRotation();
    }
  }

  private void updateRotation()
  {
    transform.position = initPosition;

    Vector3 directionToController = (currentInteractor.transform.position - initPosition).normalized;
    if (directionToController == Vector3.zero) return;

    Vector3 clampedUp = clampDirectionToCone(directionToController);

    if (isForwardFixed)
      transform.rotation = Quaternion.LookRotation(FixedForward, clampedUp);
    else
      transform.rotation *= Quaternion.FromToRotation(transform.up, clampedUp);
  }

  private Vector3 clampDirectionToCone(Vector3 direction)
  {
    float angle = Vector3.Angle(direction, Vector3.up);

    if (angle <= MaxAngleDeg)
      return direction;

    Vector3 axis = Vector3.Cross(Vector3.up, direction).normalized;
    return Quaternion.AngleAxis(MaxAngleDeg, axis) * Vector3.up;
  }
}
