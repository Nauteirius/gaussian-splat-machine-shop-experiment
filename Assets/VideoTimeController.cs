using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Video;

public class VideoTimeController : MonoBehaviour
{
    int index = 0;
    [SerializeField]
    float[] timeStamps;
    [SerializeField]
    GameObject[] zones;

    public VideoPlayer player;

    public UnityEvent<int> JumpedToPointEvent;
    // Start is called before the first frame update
    void Start()
    {
        JumpToPoint1();
    }

    // Update is called once per frame
    void Update()
    {
        //print(player.time);
    }
    public void NextFrame()
    {
        index++;
        if (index > timeStamps.Length)
        {
            index = 0;
        }
        JumpToPoint(index);
    }
    public void PreviousFrame()
    {
        index--;
        if (index <= 0)
        {
            index = timeStamps.Length;
        }
        JumpToPoint(index);
    }
    public void JumpToPoint(int index)
    {
        player.time = timeStamps[index];
        JumpedToPointEvent.Invoke(index);   
        foreach (GameObject gameObject in zones)
        {
            gameObject.SetActive(false);
        }
        zones[index].SetActive(true);
    }
    [ContextMenu("JumpToPoint1")]
    public void JumpToPoint1()
    {
        JumpToPoint(0);

    }
    [ContextMenu("JumpToPoint2")]

    public void JumpToPoint2()
    {
        JumpToPoint(1);
    }
    [ContextMenu("JumpToPoint3")]

    public void JumpToPoint3()
    {
        JumpToPoint(2);
    }
    [ContextMenu("JumpToPoint4")]

    public void JumpToPoint4()
    {
        JumpToPoint(3);
    }
    [ContextMenu("JumpToPoint5")]

    public void JumpToPoint5()
    {
        JumpToPoint(4);
    }
    [ContextMenu("JumpToPoint6")]

    public void JumpToPoint6()
    {
        JumpToPoint(5);
    }
    [ContextMenu("JumpToPoint7")]

    public void JumpToPoint7()
    {
        JumpToPoint(6);
    }
}
