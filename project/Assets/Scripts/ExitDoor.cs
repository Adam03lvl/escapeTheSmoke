using UnityEngine;

public class ExitDoor : MonoBehaviour
{

  public Transform heartSolution;
  public Transform brainSolution;
  public Transform lungsSolution;

  public Transform heightCheck;

  public Material right;
  public Material wrong;
  public MeshRenderer verifier;

  private float heartY;
  private float brainY;
  private float lungsY;
  private float height;

  void Start()
  {
    verifier.material = wrong;
  }

  void Update()
  {
    heartY = heartSolution.position.y;
    brainY = brainSolution.position.y;
    lungsY = lungsSolution.position.y;
    height = heightCheck.position.y;

    verifier.material = check() ? right : wrong;
  }

  private bool check()
  {
    return heartY > height
      && brainY > height
      && lungsY > height;
  }
}
