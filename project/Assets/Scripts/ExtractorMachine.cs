using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class ExtractorMachine : MonoBehaviour
{
  public TubeSlot Starter;
  public TubeSpawner spawner;
  public List<TubeSlot> testSlots = new List<TubeSlot>();

  private bool hasExtracted = false;
  private bool solved = false;

  private void Update()
  {
    if (Starter.IsOn && !hasExtracted)
    {
      spawner.Spawn();
      hasExtracted = true;
      InstructionManager.Instance.NextInstruction();
    }

    if (!solved)
    {
      foreach (var slot in testSlots)
      {
        if (!slot.IsCorrect)
          return;
      }

      solved = true;
      InstructionManager.Instance.NextInstruction();
      spawner.DestroyTubes();
    }

  }
}
