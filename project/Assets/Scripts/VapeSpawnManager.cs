using System.Collections.Generic;
using UnityEngine;

public class VapeSpawnManager : Singleton<VapeSpawnManager>
{
    public int maxNumbers;
    private Queue<GameObject> numbers = new Queue<GameObject>();

    protected override void OnAwake()
    {
        base.OnAwake();
    }

    public void AddNumber(GameObject number)
    {
        if (numbers.Count == maxNumbers)
            Destroy(numbers.Dequeue());
        numbers.Enqueue(number);
    }

    public void ClearNumbers()
    {
        foreach (GameObject num in numbers)
            Destroy(num);

        numbers.Clear();
    }
}
