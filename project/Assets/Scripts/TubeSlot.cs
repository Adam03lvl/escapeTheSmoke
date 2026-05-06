using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class TubeSlot : MonoBehaviour
{
  public GameObject parent;
  public Color hint;
  public MeshRenderer outline;
  public MeshRenderer pipe;
  public GameObject tubePrefab;
  public Color correctColor;
  public bool isDisabled;

  private LayerMask tubeLayer;
  private Material outlineMaterial;
  private Material pipeMaterial;
  private Material hintMaterial;

  private bool hasPipe = false;

  public bool respawns = false;

  public GameObject tube { get; private set; }
  public bool HasTube { get; private set; } = false;
  public bool IsCorrect { get; private set; } = false;

  private bool isSpawning = false;

  private void Awake()
  {
    hasPipe = (pipe != null);
    pipeMaterial = hasPipe ? pipe.material : null;

    outlineMaterial = outline.material;
    hintMaterial = GetComponent<MeshRenderer>().material;
    tubeLayer = tubePrefab.layer;
    if (respawns)
      SpawnTube();
  }

  private void Update()
  {
    if (respawns && tube == null && !isSpawning)
    {
      isSpawning = false;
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
    if (tube != null) return tube;

    tube = Instantiate(tubePrefab, transform);
    return tube;
  }

  public void Confirm()
  {
    SetOutlineColor(correctColor);
    Destroy(tube);
  }

  private void OnTriggerStay(Collider other)
  {
    if (isDisabled)
      return;

    if (IsHeld(other))
      SetHint(true);
    else
    {
      SetHint(false);
      AttachTube(other.transform);
    }
  }

  private void OnTriggerExit(Collider other)
  {
    SetHint(false);
    other.attachedRigidbody.freezeRotation = false;
    HasTube = false;
  }

  private void AttachTube(Transform tube)
  {
    this.tube = tube.gameObject;
    tube.position = transform.position;
    tube.rotation = transform.rotation;
    HasTube = true;
    IsCorrect = tube.CompareTag(tubePrefab.tag);
  }

  private bool IsHeld(Collider other)
  {
    var grab = other.GetComponent<XRGrabInteractable>();
    return (grab != null && grab.isSelected);
  }

  private void SetHint(bool on)
  {
    hint.a = on ? 0.5f : 0.0f;
    hintMaterial.SetColor("_BaseColor", hint);
  }

  private void SetOutlineColor(Color color)
  {
    outlineMaterial.SetColor("_BaseColor", color);
    if (hasPipe)
      pipeMaterial.SetColor("_BaseColor", color);
  }

  private void OnDestroy()
  {
    Destroy(parent);
    if (tube != null)
      Destroy(tube);
  }
}

