using System.Collections;
using System.Collections.Generic;
using UltimateReplay;
using UnityEngine;
using UnityEngine.UI;

public class MachineSpawnerController : MonoBehaviour
{
    public Transform SpawnPosition;

    public List<Button> MachineButtons = new List<Button>();
    public List<PlaceableMachineController> MachinesSpawned = new List<PlaceableMachineController>();
    // Start is called before the first frame update
    void Start()
    {
        for(int i = 0; i < SimManager.instance.MachinesFound.Count; i++)
        {
            if (MachineButtons[i])
                MachineButtons[i].gameObject.SetActive(SimManager.instance.MachinesFound[i]);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SpawnMachine(GameObject machine)
    {
        {
            GameObject result = Instantiate(machine);
            MachinesSpawned.Add(result.GetComponent<PlaceableMachineController>());
            result.transform.position = SpawnPosition.position;
            ReplayManager.AddReplayObjectToRecordScenes(result.GetComponent<ReplayObject>());
        }
    }
    private void OnEnable()
    {
        for (int i = 0; i < SimManager.instance.MachinesFound.Count; i++)
        {
            if (MachineButtons[i])
                MachineButtons[i].gameObject.SetActive(SimManager.instance.MachinesFound[i]);
        }
    }
    public void Submit()
    {
        foreach(PlaceableMachineController controller in MachinesSpawned)
        {
            if(controller != null)
            controller.SubmitLayout();
        }
    }
}
