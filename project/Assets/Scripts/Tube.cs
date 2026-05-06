using UnityEngine;

public class Tube : MonoBehaviour
{
  private void OnCollisionEnter(Collision collision)
  {
    if (collision.gameObject.CompareTag("Respawn"))
      Destroy(gameObject);
  }
}
