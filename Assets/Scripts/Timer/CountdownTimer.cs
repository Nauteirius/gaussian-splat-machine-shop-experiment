using UnityEngine;
using UnityEngine.Events;
using TMPro;

public class CountdownTimer : MonoBehaviour
{
    public float totalTime = 600f;
    public TMP_Text timerDisplay;
    public UnityEvent onTimerComplete;

    public bool IsRunning;

    public float timeRemaining;
    private bool timerFinished;

    void Start()
    {
        timeRemaining = totalTime;
        timerFinished = false;
        UpdateDisplay();
    }

    void Update()
    {
        if (!IsRunning || timerFinished) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerFinished = true;
            IsRunning = false;
            UpdateDisplay();
            onTimerComplete.Invoke();
            GSSceneManager.Instance.EnterPicture();
            return;
        }

        UpdateDisplay();
    }

    public void StartTimer()
    {
        if (timerFinished) return;
        IsRunning = true;
    }

    public void PauseTimer()
    {
        IsRunning = false;
    }

    public void ResetTimer()
    {
        IsRunning = false;
        timerFinished = false;
        timeRemaining = totalTime;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (timerDisplay == null) return;

        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerDisplay.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
