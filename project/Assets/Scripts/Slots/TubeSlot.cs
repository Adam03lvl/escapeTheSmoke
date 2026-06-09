using ETS;
using System.Collections;
using UnityEngine;

public class TubeSlot : BaseSlot
{
  [Header("Tube Slot Settings")]
  [SerializeField] private GameObject tubePrefab;
  [SerializeField] private MeshRenderer outline;
  [SerializeField] private MeshRenderer pipe;
  [SerializeField] private Color correctColor;
  [SerializeField] private bool respawns = false;

  private bool hasPipe = false;
  private bool isSpawning = false;

  protected override bool CheckIfCorrect(GameObject obj)
    => tubePrefab.CompareTag(obj.tag);
  public void Confirm() => SetOutlineColor(correctColor);

  private void Awake()
  {
    hasPipe = (pipe != null);

    if (respawns)
      SpawnTube();
  }

  private void Update()
  {
    if (respawns && CurrentObject == null && !isSpawning)
    {
      isSpawning = true;
      StartCoroutine(SpawnTubeDelayed(1));
    }
  }

  private IEnumerator SpawnTubeDelayed(float s)
  {
    yield return new WaitForSeconds(s);
    isSpawning = false;
    SpawnTube();
  }

  public GameObject SpawnTube()
  {
    if (CurrentObject == null)
      CurrentObject = Instantiate(tubePrefab, transform);

    return CurrentObject;
  }

  private void SetOutlineColor(Color color)
  {
    outline.material.SetColor("_BaseColor", color);
    if (hasPipe)
      pipe.material.SetColor("_BaseColor", color);
  }
}
