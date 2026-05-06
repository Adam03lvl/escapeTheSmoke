using UnityEngine;

namespace ETS
{
  public enum State
  {
    PIN = 0,
    SQ,
    EXIT,
    END
  }

  public class GameManager : Singleton<GameManager>
  {
    public State state = State.PIN;

    public ExtractionMachine extractionMachine;
    public BreathingMachine breathingMachine;
    public CentralComputer centralComputer;
    public ExitDoor exitDoor;
    public GameObject lightsParent;

    private void Start()
    {
      InstructionManager.Instance.InitComputer();
      lightsParent.SetActive(false);
    }

    private void Update()
    {
      if (centralComputer.isPINCorrect && state == State.PIN)
      {
        InstructionManager.Instance.InitExtraction();
        lightsParent.SetActive(true);
        state = State.SQ;
      }

      if (centralComputer.isAuthorized && state == State.SQ)
      {
        exitDoor.enable();
        state = State.EXIT;
      }

      if (exitDoor.solved && state == State.EXIT)
        state = State.END;
    }
  }
}
