using UnityEngine;

public class PlayerMovedSignal
{
    public Vector3 PreviousPosition { get; }
    public Vector3 CurrentPosition { get; }

    public PlayerMovedSignal(Vector3 previousPosition, Vector3 currentPosition)
    {
        PreviousPosition = previousPosition;
        CurrentPosition = currentPosition;
    }
}