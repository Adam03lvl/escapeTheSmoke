using System.Collections.Generic;
using UnityEngine;

namespace ETS
{
  public class InstructionManager : Singleton<InstructionManager>
  {
    public List<GameObject> extractionInstructions = new List<GameObject>();
    public List<GameObject> computerInstructions = new List<GameObject>();

    private int exIndex = 0;
    private int ccIndex = 0;

    protected override void OnAwake()
    {
      base.OnAwake();
      foreach (GameObject inst in extractionInstructions)
        inst.SetActive(false);
      foreach (GameObject inst in computerInstructions)
        inst.SetActive(false);
    }
    public void InitComputer()
    {
      computerInstructions[ccIndex].SetActive(true);
    }

    public void InitExtraction()
    {
      extractionInstructions[exIndex].SetActive(true);
    }

    public void NextExtractionInstruction()
    {
      extractionInstructions[exIndex].SetActive(false);
      exIndex++;
      extractionInstructions[exIndex].SetActive(true);
    }

    public void NextComputerInstruction()
    {
      computerInstructions[ccIndex].SetActive(false);
      ccIndex++;
      computerInstructions[ccIndex].SetActive(true);
    }
  }
}
