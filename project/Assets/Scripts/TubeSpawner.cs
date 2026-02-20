using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class TubeSpawner : MonoBehaviour
{
  public GameObject TubePefab;
  public List<Transform> slots;
  public List<string> names;
  public List<Color> colors;

  private List<GameObject> tubes = new List<GameObject>();

  public void Spawn()
  {
    for (int i = 0; i < slots.Count; i++)
    {
      GameObject tube = Instantiate(TubePefab, slots[i]);
      tube.name = $"{i+1}";
      tube.GetComponent<MeshRenderer>().material.color = colors[i];
      tube.GetComponentInChildren<TextMeshPro>().text = names[i];

      tubes.Add(tube);
    }
  }

  public void DestroyTubes()
  {
    foreach (GameObject tube in tubes)
    {
      Destroy(tube);
    }
  }
}
