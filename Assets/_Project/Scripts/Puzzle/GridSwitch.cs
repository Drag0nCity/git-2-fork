
using System.Collections;
using UnityEngine;
using Zenject;

[RequireComponent(typeof(BoxCollider))]
public class GridSwitch : MonoBehaviour
{
    [Header("Switch Settings")]
    [SerializeField] private GridDoor targetDoor;

    [Header("Timed Switch")]
    [SerializeField] private bool useTimer = false;
    [SerializeField, Min(1)] private int openForMoves = 3;

    private SignalBus signalBus;

    private bool isOccupied;
    private bool wasPhysicallyOccupied;

    private int remainingMoves;
    private bool timerRunning;
    private bool skipActivationMove;
    private bool isSubscribed;

    public void Initialize(SignalBus bus)
    {
        signalBus = bus;
        SubscribeToSignals();
    }

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;

        if (targetDoor == null)
        {
            Debug.LogError(
                "GridSwitch: Target Door is not assigned!",
                this
            );
        }
    }

    private void OnEnable()
    {
        SubscribeToSignals();
    }

    private void OnDisable()
    {
        UnsubscribeFromSignals();
    }

    private void SubscribeToSignals()
    {
        if (signalBus == null ||
            isSubscribed ||
            !isActiveAndEnabled)
        {
            return;
        }

        signalBus.Subscribe<PlayerMovedSignal>(HandlePlayerMoved);
        isSubscribed = true;
    }

    private void UnsubscribeFromSignals()
    {
        if (signalBus == null || !isSubscribed)
            return;

        signalBus.Unsubscribe<PlayerMovedSignal>(HandlePlayerMoved);
        isSubscribed = false;
    }

    private void Start()
    {
        if (targetDoor != null)
        {
            targetDoor.RegisterSwitch(this);
            targetDoor.SetSwitchOccupied(this, isOccupied);
        }
    }

    public void SetOccupied(bool occupied)
    {
        if (!useTimer)
        {
            if (isOccupied == occupied)
                return;

            isOccupied = occupied;
            UpdateDoor();
            return;
        }

        bool justEntered = occupied && !wasPhysicallyOccupied;

        wasPhysicallyOccupied = occupied;

        if (justEntered && !timerRunning)
        {
            StartTimer();
        }
    }

    private void StartTimer()
    {
        remainingMoves = Mathf.Max(1, openForMoves);
        timerRunning = true;

        SetActive(true);

        skipActivationMove = true;
        StartCoroutine(ResetSkipFlagNextFrame());

        Debug.Log(
            "Timed switch activated! Remaining moves: " + remainingMoves,
            this
        );
    }

    private IEnumerator ResetSkipFlagNextFrame()
    {
        yield return null;
        skipActivationMove = false;
    }

    private void HandlePlayerMoved(PlayerMovedSignal signal)
    {
        if (!useTimer || !timerRunning)
            return;

        if (skipActivationMove)
        {
            skipActivationMove = false;
            return;
        }

        remainingMoves--;

        Debug.Log(
            "Timed switch remaining moves: " + remainingMoves,
            this
        );

        if (remainingMoves <= 0)
        {
            timerRunning = false;
            SetActive(false);

            Debug.Log("Timed switch expired!", this);
        }
    }

    private void SetActive(bool active)
    {
        if (isOccupied == active)
            return;

        isOccupied = active;
        UpdateDoor();
    }

    private void UpdateDoor()
    {
        if (targetDoor != null)
        {
            targetDoor.SetSwitchOccupied(this, isOccupied);
        }
    }

    private void OnDestroy()
    {
        if (targetDoor != null)
        {
            targetDoor.UnregisterSwitch(this);
        }
    }
}
