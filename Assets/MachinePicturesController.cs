using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MachinePicturesController : MonoBehaviour
{
    public List<GameObject> gameObjects = new List<GameObject>();

    private void Start()
    {
        foreach(GameObject gameObject in gameObjects)
        {
            gameObject.SetActive(false);
        }

        SimManager.instance.MachineFoundEvent.AddListener(MachinesUpdated);
    }
    public void MachinesUpdated(int i)
    {
        gameObjects[i].SetActive(true);
    }
}
