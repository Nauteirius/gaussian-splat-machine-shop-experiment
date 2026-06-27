using System.Collections;
using System.Collections.Generic;
using UltimateReplay;
using UnityEngine;

public class RootMovementController : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(ReplayControls.Instance != null)
        {
            if(ReplayControls.Instance.IsReplaying) 
                return;
        }

        Ray ray = new Ray();
        ray.origin = transform.position + Vector3.up * 1000f;
        ray.direction = Vector3.down;

        RaycastHit[] hit;

        hit = (Physics.RaycastAll(ray.origin, ray.direction, 1010f)); 
            foreach(RaycastHit raycastHit in hit)
        {
            if (raycastHit.transform != transform && raycastHit.transform != transform.GetChild(0))
            {
                transform.position = raycastHit.point;
                break;
            }
        }
    }
}
