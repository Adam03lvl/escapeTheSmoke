using UnityEngine;

public class ExtractorMachine : MonoBehaviour
{
  public InputSlot StarterSlot;
  public TubeSpawner spawner;

  private bool hasExtracted = false;

  private void Update()
  {
    if (StarterSlot.IsOn && !hasExtracted)
    {
      spawner.Spawn();
      hasExtracted = true;
    }
  }
}
