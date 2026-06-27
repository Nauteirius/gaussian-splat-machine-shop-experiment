using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelToPlayerController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = new Vector3(Camera.main.transform.position.x,0, Camera.main.transform.position.z);
        transform.LookAt(new Vector3(Camera.main.transform.position.x, 0, Camera.main.transform.position.z));
    }
}
