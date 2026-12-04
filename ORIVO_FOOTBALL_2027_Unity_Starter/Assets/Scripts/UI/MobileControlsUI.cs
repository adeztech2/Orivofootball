using UnityEngine;

public class MobileControlsUI : MonoBehaviour
{
    public PlayerController controlledPlayer;

    public void Pass()
    {
        if (controlledPlayer != null) controlledPlayer.Pass();
    }

    public void Shoot()
    {
        if (controlledPlayer != null) controlledPlayer.Shoot();
    }

    public void Kick()
    {
        if (controlledPlayer != null) controlledPlayer.Kick();
    }

    public void ToggleSprint()
    {
        if (controlledPlayer != null) controlledPlayer.ToggleSprint();
    }

    public void SetMoveInput(Vector2 normalizedDirection)
    {
        if (controlledPlayer != null) controlledPlayer.SetMoveInput(normalizedDirection);
    }

    public void ClearMoveInput()
    {
        if (controlledPlayer != null) controlledPlayer.ClearMoveInput();
    }
}
