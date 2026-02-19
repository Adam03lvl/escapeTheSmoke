using UnityEngine;

public class ExtractorMachine : MonoBehaviour
{
  public TubeSlot Starter;
  public TubeSpawner spawner;

  private bool hasExtracted = false;

  private void Update()
  {
    if (Starter.IsOn && !hasExtracted)
    {
      spawner.Spawn();
      hasExtracted = true;
      InstructionManager.Instance.NextInstruction();
    }
  }
}
