using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class NumberSpawnGrab : XRBaseInteractable
{
  public GameObject numberPrefab;

  protected override void OnSelectEntered(SelectEnterEventArgs args)
  {
    GameObject grabbed = Instantiate(numberPrefab);
    grabbed.transform.position = transform.position;
    grabbed.transform.rotation = transform.rotation;

    var interactor = args.interactorObject;
    var newInteractable = grabbed.GetComponent<XRGrabInteractable>();

    if (newInteractable != null && interactor != null)
    {
      var interactionManager = this.interactionManager;

      interactionManager.SelectExit(interactor, this);
      interactionManager.SelectEnter(interactor, newInteractable);
    }
  }
}
