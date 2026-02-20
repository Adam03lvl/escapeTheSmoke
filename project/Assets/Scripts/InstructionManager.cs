using UnityEngine;
using System.Collections.Generic;

public class InstructionManager : MonoBehaviour
{
  public static InstructionManager Instance { get; private set; }

  public List<GameObject> instructions = new List<GameObject>();
  private int currentInstruction = 0;

  private void Awake()
  {
    if(Instance != null && Instance != this)
    {
      Destroy(this);
    }
    else
    {
      Instance = this;
    }

    instructions[currentInstruction].SetActive(true);
  }

  public void NextInstruction()
  {
    instructions[currentInstruction].SetActive(false);
    currentInstruction++;
    instructions[currentInstruction].SetActive(true);
  }

}
