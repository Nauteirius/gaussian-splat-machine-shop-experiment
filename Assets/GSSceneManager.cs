using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public enum SimState { Tutorial, Picture,Placement}
public class GSSceneManager : MonoBehaviour
{
    public UnityEvent EnablePlacementEvent;
    public static GSSceneManager Instance;
    public SimState state;

    public UnityEvent<SimState> simStateChangedEvent;
    private void Awake()
    {
        if(GSSceneManager.Instance == null)
        Instance = this;
        else
            Destroy(gameObject);

        SceneManager.LoadSceneAsync("DemoScene", LoadSceneMode.Additive);
        SceneManager.LoadSceneAsync("DemoScene 1", LoadSceneMode.Additive);
        SceneManager.LoadSceneAsync("ModelPlacement", LoadSceneMode.Additive);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnableScene(string sceneName)
    {
        if (AnalyticsManager.instance != null)
        {
            AnalyticsManager.instance.OpenScene(sceneName);
        }
        if(sceneName == "DemoScene 1")
            EnterPicture();
        if(sceneName == "ModelPlacement")
            EnterPlacement();
/*        SceneManager.LoadScene(sceneName);*/

    }
    public void EnterPlacement()
    {
        state = SimState.Placement;
        simStateChangedEvent.Invoke(state);
    }
    public void EnterPicture()
    {
        state = SimState.Picture;
        simStateChangedEvent.Invoke(state);
    }

}
