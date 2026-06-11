using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETS
{
  public class CentralComputer : MonoBehaviour
  {
    public GameObject pinParent;
    public GameObject sqParent;

    private List<InputSlot> pinSlots = new List<InputSlot>();
    private List<InputSlot> sqSlots = new List<InputSlot>();
    private AudioSource confirmSound;

    public bool isPINCorrect { get; private set; } = false;
    public bool isAuthorized { get; private set; } = false;

    private void Awake()
    {
      pinSlots = pinParent.GetComponentsInChildren<InputSlot>().ToList();
      sqSlots = sqParent.GetComponentsInChildren<InputSlot>().ToList();
      confirmSound = GetComponent<AudioSource>();
    }

    private void Update()
    {
      if (!isPINCorrect && pinSlots.TrueForAll((slot) => slot.IsCorrect))
      {
        isPINCorrect = true;
        confirmSound.Play();
        NumberSpawnManager.Instance.ClearNumbers();
        InstructionManager.Instance.NextComputerInstruction();
      }

      if (!isAuthorized && sqSlots.TrueForAll((slot) => slot.IsCorrect))
      {
        isAuthorized = true;
        confirmSound.Play();
        NumberSpawnManager.Instance.ClearNumbers();
        InstructionManager.Instance.NextComputerInstruction();
      }
    }
  }
}
