using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*using Amazon;
using Amazon.Runtime;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;*/
using System;

//[DynamoDBTable("ProductTeardown_2.008xSU22_Temp")]
[Serializable]
public class AnalyticsEventData
{
    public string DeviceID;

    public string Time;

 public string edxID;

 public string EventType;

 public string AdditionalData;
}