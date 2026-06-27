using System.Collections;
using System.Collections.Generic;
using UltimateReplay;
using UnityEngine;
using UnityEngine.Events;

public class PlaceableMachineController : MonoBehaviour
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

    public void SubmitLayout()
    {
        print("dfs");
        //GetComponent<ReplayObject>().
        AnalyticsManager.instance.MachinePlaced(this);
    }
}
