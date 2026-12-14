using Unity.VisualScripting;
using UnityEngine;

public class CreateFortress : MonoBehaviour
{
    public UnitSpawner spawnerParent;
    public GameObject fortPos;

    public GameObject fortress;
    public bool spawnedFort = false;
    void Update()
    {
        Fortress();
    }
    void Fortress()
    {
        if (spawnerParent.level == 10 && spawnedFort == false)
        {
            Instantiate(fortress, fortPos.transform.position, Quaternion.identity);
            spawnedFort = true;
            return;
        }
    }
}
