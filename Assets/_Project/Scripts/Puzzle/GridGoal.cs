
using UnityEngine;
using Zenject;

[RequireComponent(typeof(BoxCollider))]
public class GridGoal : MonoBehaviour
{
    private bool isCompleted;
    private SignalBus signalBus;

    [Inject]
    private void Construct(SignalBus bus)
    {
        signalBus = bus;
    }

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    public void Complete(int levelNumber, int memoriesAwarded)
    {
        if (isCompleted)
            return;

        isCompleted = true;

        Debug.Log("Goal reached! Level completed!");

        if (signalBus != null)
        {
            signalBus.Fire(
                new LevelCompletedSignal(levelNumber, memoriesAwarded)
            );
        }
        else
        {
            Debug.LogError("GridGoal: SignalBus was not injected!");
        }
    }
}
