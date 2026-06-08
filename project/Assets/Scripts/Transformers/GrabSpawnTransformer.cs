using Oculus.Interaction;
using UnityEngine;

namespace ETS
{
  public class GrabSpawnTransformer : MonoBehaviour, ITransformer
  {
    [SerializeField] private GameObject prefab;

    private IGrabbable _grabbable;
    private GrabFreeTransformer freeTransformer = new GrabFreeTransformer();
    private bool _hasSpawned = false;

    public void UpdateTransform() => freeTransformer.UpdateTransform();
    public void EndTransform() => freeTransformer.EndTransform();

    public void Initialize(IGrabbable grabbable)
    {
      _grabbable = grabbable;
      freeTransformer.Initialize(grabbable);
    }

    public void BeginTransform()
    {
      if (!_hasSpawned)
      {
        _hasSpawned = true;
        NumberSpawnManager.Instance.AddNumber(gameObject);
        Instantiate(prefab, transform.position, transform.rotation);
      }
      freeTransformer.BeginTransform();
    }
  }
}
