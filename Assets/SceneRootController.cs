using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneRootController : MonoBehaviour
{
    public SimState SimState;
    // Start is called before the first frame update
    void Start()
    {
        GSSceneManager.Instance.simStateChangedEvent.AddListener(SimStateChanged);
        this.gameObject.SetActive(SimState == GSSceneManager.Instance.state);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SimStateChanged(SimState state)
    {
        this.gameObject.SetActive(state == SimState);
    }
}
