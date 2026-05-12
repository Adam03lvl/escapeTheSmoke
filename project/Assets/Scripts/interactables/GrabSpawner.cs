using Oculus.Interaction;
using UnityEngine;

public class GrabSpawner : MonoBehaviour
{
  [SerializeField] private GameObject prefab;

  private Grabbable _grabbable;
  private bool _hasSpawned = false;

  private void Awake()
  {
    _grabbable = GetComponent<Grabbable>();
  }

  private void Update()
  {
    if (!_hasSpawned && _grabbable.SelectingPointsCount > 0)
    {
      _hasSpawned = true;
      NumberSpawnManager.Instance.AddNumber(gameObject);
      Instantiate(prefab, transform.position, transform.rotation);
    }
  }
}