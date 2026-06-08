using UnityEngine;

public class Respawn : MonoBehaviour
{
  private void OnTriggerEnter(Collider other)
  {
    Destroy(other.gameObject);
  }
}
