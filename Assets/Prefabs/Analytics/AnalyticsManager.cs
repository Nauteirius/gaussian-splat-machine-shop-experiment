using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;

public class AnalyticsManager : MonoBehaviour
{
    public string StartTime;
    public float currentTime;
    public static AnalyticsManager instance;
    protected string deviceUserID;
    protected string edxUserID;
    [SerializeField]
    protected string filePath;

    StreamWriter streamWriter;

    public UnityEvent<string> timeSetEvent;

    #region Helper Methods
    public void Awake()
    {
        if (instance == null)
        {
            //connection.Initialize();

            DontDestroyOnLoad(gameObject);
            instance = this;

            CreateAnalytic_ApplicationLoaded();
        }
        else
        {
            Destroy(gameObject);
        }
        StartTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
        timeSetEvent.Invoke(StartTime);


        filePath = Application.persistentDataPath+"/"+StartTime +"Analytics.txt";

        streamWriter = new StreamWriter(File.Create(filePath));

        using (streamWriter)
        {
            streamWriter.Close();
        }
    }
    private void Update()
    {
        currentTime+=Time.deltaTime;
    }

    // Generates event object with shared fields filled out
    // Event type and additional data will be added by the specific event method
    private AnalyticsEventData GetBaseEvent()
    {
        return new AnalyticsEventData()
        {
            Time = currentTime.ToString("#.##"),
            DeviceID = deviceUserID,
            edxID = "N/A",
            EventType = "",
            AdditionalData = ""
        };
    }

    // Helper method to convert events to JSON
    private string FormatAnalyticsInformation(List<string> analyticsKeyValueStrings)
    {
        string combinedString = "{";

        for (int i = 0; i < analyticsKeyValueStrings.Count - 2; i += 2)
        {
            combinedString = combinedString + "'" + analyticsKeyValueStrings[i] + "':'" + analyticsKeyValueStrings[i + 1] + "',";
            //combinedString = combinedString + analyticsKeyValueStrings[i] + ":" + analyticsKeyValueStrings[i + 1] + ",";
        }

        combinedString = combinedString + "'" + analyticsKeyValueStrings[analyticsKeyValueStrings.Count - 2] + "':'" + analyticsKeyValueStrings[analyticsKeyValueStrings.Count - 1] + "'}";
        //combinedString = combinedString + "" + analyticsKeyValueStrings[analyticsKeyValueStrings.Count - 2] + ":" + analyticsKeyValueStrings[analyticsKeyValueStrings.Count - 1] + "}";
        return combinedString;
    }
    public void WriteToFile(string eventData)
    {

        if (streamWriter == null) return;

        if (!File.Exists(filePath))
            File.Create(filePath);

        streamWriter = new StreamWriter(filePath, true);

        using (streamWriter)
        {
            print("dfs");
            streamWriter.WriteLine(eventData);
            streamWriter.Close();
        }
    }
    #endregion

    #region General Events
    // Called when application is launched
    private void CreateAnalytic_ApplicationLoaded()
    {
        bool firstVisitByUser;

        if (PlayerPrefs.HasKey("User ID"))
        {
            deviceUserID = PlayerPrefs.GetString("User ID");

            firstVisitByUser = false;
        }
        else
        {
            deviceUserID = SystemInfo.deviceUniqueIdentifier;
            PlayerPrefs.SetString("User ID", deviceUserID);

            firstVisitByUser = true;
        }

        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Application Loaded";

        // DynamoDB event
        List<string> eventDataKeyValueStrings = new List<string>
        {
            "New User",
            firstVisitByUser.ToString(),
            "Load Time",
            Time.realtimeSinceStartup.ToString("F1")
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);


        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData));
    }

    // Called when navigating between menu, tutorial, and disassembly scenes
    public void OpenScene(string sceneName)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Scene Changed";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Scene", sceneName
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //DynamoDBConnection.instance.SendAnalyticsEvent(eventData);
        //Debug.Log("Sending scene change event");
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }
    // Called when navigating between menu, tutorial, and disassembly scenes
    public void MachinePlaced(PlaceableMachineController placeableMachineController)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "MachineSubmitted";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Machine", placeableMachineController.gameObject.name,
            "Location", placeableMachineController.transform.position.ToString()
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //DynamoDBConnection.instance.SendAnalyticsEvent(eventData);
        //Debug.Log("Sending scene change event");
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }
    // Called when navigating between menu, tutorial, and disassembly scenes
    public void DifficultySet(string difficulty)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Difficulty Changed";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Difficulty", difficulty
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //DynamoDBConnection.instance.SendAnalyticsEvent(eventData);
        //Debug.Log("Sending scene change event");
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }
    public void RanOutOfTime()
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Ran out of time";

        //List<string> eventDataKeyValueStrings = new List<string>
        //{
        //};

        //eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //DynamoDBConnection.instance.SendAnalyticsEvent(eventData);
        //Debug.Log("Sending scene change event");
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }
    // Called when navigating between menu, tutorial, and disassembly scenes
    public void LikertScaleAnswered(string question, string likertValue)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Likert Answered";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Question", question,
            "Likert Value", likertValue
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //DynamoDBConnection.instance.SendAnalyticsEvent(eventData);
        //Debug.Log("Sending scene change event");
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }
    public void MultipleChoiceAnswered(string question, string Answer)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Multiple Choice Answered";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Question", question,
            "Answer", Answer
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //DynamoDBConnection.instance.SendAnalyticsEvent(eventData);
        //Debug.Log("Sending scene change event");
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }
    public void YesNoAnswered(string question, string Answer)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Yes No Answered";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Question", question,
            "Answer", Answer
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //DynamoDBConnection.instance.SendAnalyticsEvent(eventData);
        //Debug.Log("Sending scene change event");
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }
    public void CenterDrillAttempted(string difficulty, string withinTolerance, string distanceFromTarget,string x,string y)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Center Hole Drilled";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Difficulty Level", difficulty,
            "Within Tolerance", withinTolerance,
            "X : ",x,
            "Y : ",y,
            "Distance from Target", distanceFromTarget
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //DynamoDBConnection.instance.SendAnalyticsEvent(eventData);
        //Debug.Log("Sending scene change event");
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }

    // TODO: Do we want an event for closing the info panel? For navigating between screens?

    public void SendTimedUpdate(string position, string rotation, string assembledObjects, string disassembledObjects)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Timed Update";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Camera position", position,
            "Camera rotation", rotation,
            "Assembled objects", assembledObjects,
            "Diassembled objects", disassembledObjects
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        Debug.Log(eventData);

        WriteToFile(JsonUtility.ToJson(eventData));

    }
    public void SendToolStateUpdate(string tool, string state)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Tool Changed";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Tool Changed", tool,
            "Tool State", state,
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        Debug.Log(eventData);

        WriteToFile(JsonUtility.ToJson(eventData));

    }
    public void SendTutorialStateUpdate(string lastState, string newState)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Tutorial Changed";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Last State", lastState,
            "New State", newState,
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        Debug.Log(eventData);

        WriteToFile(JsonUtility.ToJson(eventData));

    }
    public void SendTriedToInteract(string objectAttempted)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Tutorial Changed";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Object interaction Attempted", objectAttempted,
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        Debug.Log(eventData);

        WriteToFile(JsonUtility.ToJson(eventData));

    }
    public void SendDROStateUpdate( string newState)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "DRO Changed Changed";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "New State", newState,
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        Debug.Log(eventData);

        WriteToFile(JsonUtility.ToJson(eventData));

    }
    public void SendDROValueSet( string axis,string value)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "DRO Changed Changed";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Axis", axis,
            "Value", value,
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        Debug.Log(eventData);

        WriteToFile(JsonUtility.ToJson(eventData));

    }
    #endregion

    #region Disassembly Events
    //Device reset - No additional info
    public void ResetDisassembly()
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Reset Disassembly";

        //List<string> eventDataKeyValueStrings = new List<string>
        //{

        //};

        //eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        eventData.AdditionalData = "{}";
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }

    //Device flipped - Front/Rear
    public void DeviceOrientationChanged(string orientation)
    {

        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Device Orientation Changed";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Orientation", orientation
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);

        Debug.Log(JsonUtility.ToJson(eventData, true));
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));
    }

    //Piece selected - What piece
    public void PieceSelected(string piece)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Piece Selected";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Piece", piece
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }
    // TODO: Should this include whether or not the piece is currently able to be removed?

    //Piece removed - What piece, what tool
    public void PieceRemoved(string piece, string tool)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Piece Removed";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Piece", piece,
            "Tool", tool
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }

    public void ToolSelected(string tool)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Tool Selected";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Tool", tool
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }

    public void ToolInformationViewed(string tool)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Tool Information Viewed";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Tool", tool
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }

    //Incorrect tool use attempted - What piece, what tool
    public void IncorrectToolUsed(string piece, string tool)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Incorrect Tool Used";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Piece", piece,
            "Tool", tool
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }

    //Piece inspected
    public void PieceInspected(string piece)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Piece Inspected";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Piece", piece
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }
    #endregion

    #region Inspection Events
    public void RulerToggled(bool isActive)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Ruler Toggled";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Active", isActive.ToString()
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }

    public void SubAssemblyModeToggled(bool isActive)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Sub-Assembly Mode Toggled";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Active", isActive.ToString()
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }

    public void SubAssemblyViewed(string subassembly)
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Sub-Assembly Viewed";

        List<string> eventDataKeyValueStrings = new List<string>
        {
            "Sub-Assembly", subassembly
        };

        eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }

    public void InspectionViewReset()
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Inspection View Reset";

        //List<string> eventDataKeyValueStrings = new List<string>
        //{

        //};

        //eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        eventData.AdditionalData = "{}";
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }

    public void InspectionViewExited()
    {
        AnalyticsEventData eventData = GetBaseEvent();
        eventData.EventType = "Inspection View Exited";

        //List<string> eventDataKeyValueStrings = new List<string>
        //{

        //};

        //eventData.AdditionalData = FormatAnalyticsInformation(eventDataKeyValueStrings);
        eventData.AdditionalData = "{}";
        //connection.SendAnalyticsEvent(eventData);
        WriteToFile(JsonUtility.ToJson(eventData, true));

    }
    #endregion

    public UnityEvent ApplicationQuit;
    private void OnApplicationQuit()
    {
        ApplicationQuit?.Invoke();
    }

}