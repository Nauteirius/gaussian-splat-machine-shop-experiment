using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MachineController : MonoBehaviour
{
    public UnityEvent<GameObject> machineDestroyedEvent;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void DestroyMachine()
    {
        Destroy(gameObject);
    }
}
