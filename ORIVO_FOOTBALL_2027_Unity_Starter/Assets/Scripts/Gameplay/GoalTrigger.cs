using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public MatchManager matchManager;
    [Tooltip("Enable for the home team's attacking goal; disable for away team's.")]
    public bool awardsHomeTeam = true;
    public Transform ballResetPoint;

    private void OnTriggerEnter(Collider other)
    {
        BallController ball = other.GetComponent<BallController>();
        if (ball == null || matchManager == null) return;

        matchManager.AddGoal(awardsHomeTeam);
        if (ballResetPoint != null)
            ball.ResetBall(ballResetPoint.position);
    }
}
