using UnityEngine;

/// <summary>
/// Optional helper for quickly wiring a prototype scene. Assign references in Inspector.
/// This does not generate a full pitch, teams, stadium or UI automatically.
/// </summary>
public class PrototypeBootstrap : MonoBehaviour
{
    public PlayerController humanPlayer;
    public BallController ball;
    public CameraFollow followCamera;

    private void Start()
    {
        if (humanPlayer != null && humanPlayer.ball == null)
            humanPlayer.ball = ball;

        if (followCamera != null && humanPlayer != null)
            followCamera.target = humanPlayer.transform;
    }
}
