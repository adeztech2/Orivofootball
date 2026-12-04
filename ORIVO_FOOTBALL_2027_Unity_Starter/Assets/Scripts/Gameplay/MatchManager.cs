using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MatchManager : MonoBehaviour
{
    [Min(30f)] public float matchDurationSeconds = 300f;
    public Text timerText;
    public Text scoreText;
    public UnityEvent onFullTime;

    public int HomeScore { get; private set; }
    public int AwayScore { get; private set; }
    public float TimeRemaining { get; private set; }
    public bool IsRunning { get; private set; }

    private void Start()
    {
        TimeRemaining = matchDurationSeconds;
        IsRunning = true;
        RefreshUI();
    }

    private void Update()
    {
        if (!IsRunning) return;

        TimeRemaining = Mathf.Max(0f, TimeRemaining - Time.deltaTime);
        RefreshUI();

        if (TimeRemaining <= 0f)
        {
            IsRunning = false;
            onFullTime?.Invoke();
        }
    }

    public void AddGoal(bool homeTeam)
    {
        if (!IsRunning) return;
        if (homeTeam) HomeScore++;
        else AwayScore++;
        RefreshUI();
    }

    public void SetRunning(bool running) => IsRunning = running;

    private void RefreshUI()
    {
        if (timerText != null)
        {
            int total = Mathf.CeilToInt(TimeRemaining);
            timerText.text = $"{total / 60:00}:{total % 60:00}";
        }

        if (scoreText != null)
            scoreText.text = $"{HomeScore} - {AwayScore}";
    }
}
