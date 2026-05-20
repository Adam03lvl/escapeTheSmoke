using UnityEngine;

public class VapeSpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject vapeObject;

    void Update()
    {
        // Check if the user pressed the "V" key down this frame
        if (Input.GetKeyDown(KeyCode.V))
        {
            SpawnVape();
        }
    }

    public void SpawnVape()
    {
        Instantiate(vapeObject, spawnPoint.position, Quaternion.identity);
    }
}
