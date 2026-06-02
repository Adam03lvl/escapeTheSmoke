using ETS;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class VapeAssembler : MonoBehaviour
{
  public List<SubstanceWheel> Wheels;
  public TextMeshPro screen;
  public TextMeshPro vapeScreen;

  public VapeSlot slot;

  int p0, p1, p2, p3;
  int max1, max2, max3;

  public Vape ActiveVape => slot.Vape;

  public float CyanValue => Wheels[3].GetPercentage() / 100f;
  public float MagentaValue => Wheels[2].GetPercentage() / 100f;
  public float YellowValue => Wheels[1].GetPercentage() / 100f;
  public float KeyValue => Wheels[0].GetPercentage() / 100f;

  public void ConfirmSubstances()
    => ActiveVape.SetVapeColor(
      cyan: CyanValue,
      magenta: MagentaValue,
      yellow: YellowValue,
      key: KeyValue);

  private void Update()
  {
    //if (slot.isFull)
    TextUpdate();

    p0 = Wheels[0].GetPercentage();
    p1 = (100 - Wheels[0].GetPercentage()) / 3;
    p2 = (100 - Wheels[0].GetPercentage() - Wheels[1].GetPercentage()) / 2;
    p3 = (100 - Wheels[0].GetPercentage() - Wheels[1].GetPercentage() - Wheels[2].GetPercentage());

    max1 = (100 - p0);
    max2 = max1 - p1;
    max3 = max2 - p2;

    if (Wheels[0].IsSelected)
    {
      Wheels[1].SetRotation(p1);
      Wheels[2].SetRotation(p2);
      Wheels[3].SetRotation(p3);
    }
    else if (Wheels[1].IsSelected)
    {
      Wheels[1].Constrain(max1);
      Wheels[2].SetRotation(p2);
      Wheels[3].SetRotation(p3);
    }
    else if (Wheels[2].IsSelected)
    {
      Wheels[2].Constrain(max2);
      Wheels[3].SetRotation(p3);
    }
    else if (Wheels[3].IsSelected)
    {
      Wheels[3].Constrain(max3);
    }
  }

  private void TextUpdate()
  {
    int total = 0;
    foreach (var w in Wheels)
      total += w.GetPercentage();

    vapeScreen.text = $"Total: {total}";
    screen.text = "";
    foreach (SubstanceWheel wheel in Wheels)
      screen.text += $" {wheel.GetPercentage()} ";
  }
}
