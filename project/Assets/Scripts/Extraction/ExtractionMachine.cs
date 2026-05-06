using UnityEngine;

namespace ETS
{
  public class ExtractionMachine : MonoBehaviour
  {
    public GameObject output;
    public GameObject test;
    public TubeSlot starterSlot;

    private TubeSlot[] outputSlots;
    private TubeSlot[] testSlots;

    private bool hasExtracted = false;
    public bool solved { get; private set; } = false;

    private void Awake()
    {
      outputSlots = output.GetComponentsInChildren<TubeSlot>();
      testSlots = test.GetComponentsInChildren<TubeSlot>();

      output.SetActive(false);
      test.SetActive(false);
    }

    private void Update()
    {
      if (solved)
        return;

      if (!hasExtracted && starterSlot.IsCorrect)
      {
        hasExtracted = true;
        Destroy(starterSlot.gameObject);
        SpawnOutput();
        InstructionManager.Instance.NextExtractionInstruction();
      }

      if (!hasExtracted)
        return;

      if (CheckSolved())
      {
        confirmSlots();
        InstructionManager.Instance.NextExtractionInstruction();
        solved = true;
      }
    }

    private void SpawnOutput()
    {
      output.SetActive(true);
      test.SetActive(true);
      foreach (TubeSlot slot in outputSlots)
        slot.SpawnTube();
    }

    private bool CheckSolved()
    {
      foreach (TubeSlot slot in testSlots)
        if (!slot.IsCorrect)
          return false;

      return true;
    }

    private void confirmSlots()
    {
      foreach (TubeSlot slot in testSlots)
        slot.Confirm();
    }
  }
}
