using UnityEngine;

public class VapeSpawner : MonoBehaviour
{
  public Transform spawnPoint;
  public GameObject vapeObject;

  public void SpawnVape()
  {
    Instantiate(vapeObject, spawnPoint.position, spawnPoint.rotation);
  }
}
