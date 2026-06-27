using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class SimManager : MonoBehaviour
{
    public static SimManager instance;

    public List<bool> MachinesFound = new List<bool>();

    public UnityEvent<int> MachineFoundEvent;

    private void Awake()
    {
        if (SimManager.instance != null)
        { 
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        for (int i = 0; i < MachinesFound.Count; i++)
        { 
            MachinesFound[i] = false; 
        }
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MachineFound(int i)
    {
            MachinesFound[i] = true;
        MachineFoundEvent.Invoke(i);
    }
    private void OnEnable()
    {

        for (int i = 0; i < MachinesFound.Count; i++)
        {
            MachinesFound[i] = false;
        }
    }
}
