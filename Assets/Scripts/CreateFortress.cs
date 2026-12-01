using Unity.VisualScripting;
using UnityEngine;

public class CreateFortress : MonoBehaviour
{
    public UnitSpawner spawnerParent;

    public GameObject fortress;
    void Update()
    {
        if(spawnerParent.level >= 10)
        {
            Fortress();
        }
    }
    void Fortress()
    {
        Instantiate(fortress, spawnerParent.transform.position, Quaternion.identity);
    }
}
