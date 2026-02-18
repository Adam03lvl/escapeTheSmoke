using UnityEngine;
using System.Collections.Generic;

public class TubeSpawner : MonoBehaviour
{
  public GameObject TubePefab;
  public List<Transform> slots;
  public List<Color> colors;

  public void Spawn()
  {
    for (int i = 0; i < slots.Count; i++)
    {
      GameObject tube = Instantiate(TubePefab, slots[i]);
      tube.GetComponent<MeshRenderer>().material.color = colors[i];
    }
  }
}
