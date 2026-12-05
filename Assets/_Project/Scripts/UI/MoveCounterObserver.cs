using UnityEngine;
using TMPro;
using Zenject;

public class MoveCounterObserver : MonoBehaviour
{
    [SerializeField] private TMP_Text moveCounterText;

    private SignalBus signalBus;

    [Inject]
    private void Construct(SignalBus bus)
    {
        signalBus = bus;
        signalBus.Subscribe<MoveCountChangedSignal>(UpdateMoveCounter);
    }

    private void OnDestroy()
    {
        if (signalBus != null)
        {
            signalBus.Unsubscribe<MoveCountChangedSignal>(UpdateMoveCounter);
        }
    }

    private void UpdateMoveCounter(MoveCountChangedSignal signal)
    {
        if (moveCounterText != null)
        {
            moveCounterText.text = "Moves: " + signal.MoveCount;
        }
    }
}
