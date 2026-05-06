using Oculus.Interaction;
using UnityEngine;

namespace ETS.Interactables
{
  public class PosterGrabTransformer : MonoBehaviour, ITransformer
  {
    private Material material;
    private Rigidbody rb;
    private GrabFreeTransformer freeTransformer = new GrabFreeTransformer();

    public void Initialize(IGrabbable grabbable)
    {
      material = grabbable.Transform.GetComponent<MeshRenderer>().material;
      rb = grabbable.Transform.GetComponent<Rigidbody>();
      freeTransformer.Initialize(grabbable);
    }

    public void BeginTransform()
    {
      material.SetInt("_IsGrabbed", 1);
      rb.useGravity = true;
      freeTransformer.BeginTransform();
    }

    public void UpdateTransform() => freeTransformer.UpdateTransform();

    public void EndTransform() => freeTransformer.EndTransform();
  }
}