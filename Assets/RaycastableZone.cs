using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastableZone : MonoBehaviour
{
    public int ZoneIndex;
    public void Hit()
    {
        SimManager.instance.MachineFound(ZoneIndex);
        print(transform);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
