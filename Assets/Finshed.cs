using System.Collections;
using System.Collections.Generic;
using UltimateReplay;
using UnityEngine;
using UnityEngine.Events;

public class Finshed : MonoBehaviour
{
    public UnityEvent FinishedEvent;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnEnable()
    {
        AnalyticsManager.instance.ApplicationQuit.Invoke();
        FinishedEvent.Invoke();
        ReplayControls.Instance.End();
    }
}
