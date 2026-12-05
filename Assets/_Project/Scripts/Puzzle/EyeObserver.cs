
using System.Collections;
using TMPro;
using UnityEngine;
using Zenject;

public class EyeObserver : MonoBehaviour
{
    [Header("Eye")]
    [SerializeField] private SpriteRenderer eyeSprite;

    [Header("Vision Zone")]
    [SerializeField] private EyeVisionZone visionZone;

    [Header("Warning Text")]
    [SerializeField] private TMP_Text warningText;

    [Header("Timings")]
    [SerializeField, Min(0f)] private float closedDuration = 7f;
    [SerializeField, Min(0f)] private float warningDuration = 3f;
    [SerializeField, Min(0f)] private float openDuration = 4f;

    [Header("Text Flash")]
    [SerializeField, Range(0f, 1f)] private float minAlpha = 0.1f;
    [SerializeField, Range(0f, 1f)] private float maxAlpha = 1f;
    [SerializeField, Min(0.1f)] private float pulseSpeed = 3f;

    private SignalBus signalBus;

    private bool isOpen;
    private bool hasFailed;
    private bool isSubscribed;

    public void SetWarningText(TMP_Text text)
    {
        warningText = text;

        if (warningText == null)
        {
            Debug.LogError("EyeObserver: Warning Text reference is null!", this);
            return;
        }

        HideWarning();
    }

    public void SetSignalBus(SignalBus bus)
    {
        signalBus = bus;
        SubscribeToSignals();
    }

    private void Awake()
    {
        if (eyeSprite == null)
            eyeSprite = GetComponent<SpriteRenderer>();

        if (eyeSprite == null)
            Debug.LogError("EyeObserver: SpriteRenderer is not assigned!", this);

        if (visionZone == null)
            Debug.LogError("EyeObserver: Vision Zone is not assigned!", this);

        SetClosed();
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
        if (signalBus == null || isSubscribed || !isActiveAndEnabled)
            return;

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
        if (warningText == null)
            Debug.LogError("EyeObserver: Warning Text was not provided!", this);

        StartCoroutine(EyeCycle());
    }

    private IEnumerator EyeCycle()
    {
        while (!hasFailed)
        {
            SetClosed();

            yield return new WaitForSeconds(closedDuration);

            if (hasFailed)
                yield break;

            yield return StartCoroutine(ShowWarning());

            if (hasFailed)
                yield break;

            HideWarning();
            SetOpen();

            yield return new WaitForSeconds(openDuration);

            SetClosed();
        }
    }

    private IEnumerator ShowWarning()
    {
        if (warningText == null)
            yield break;

        warningText.gameObject.SetActive(true);

        Color color = warningText.color;
        float elapsed = 0f;

        while (elapsed < warningDuration && !hasFailed)
        {
            elapsed += Time.deltaTime;

            float pulse = Mathf.PingPong(elapsed * pulseSpeed, 1f);
            pulse = Mathf.SmoothStep(0f, 1f, pulse);

            color.a = Mathf.Lerp(minAlpha, maxAlpha, pulse);
            warningText.color = color;

            yield return null;
        }
    }

    private void SetClosed()
    {
        isOpen = false;

        if (eyeSprite != null)
            eyeSprite.color = Color.black;

        if (visionZone != null)
            visionZone.SetVisible(false);
    }

    private void SetOpen()
    {
        isOpen = true;

        if (eyeSprite != null)
            eyeSprite.color = Color.white;

        if (visionZone != null)
            visionZone.SetVisible(true);
    }

    private void HideWarning()
    {
        if (warningText == null)
            return;

        Color color = warningText.color;
        color.a = 0f;
        warningText.color = color;

        warningText.gameObject.SetActive(false);
    }

    private void HandlePlayerMoved(PlayerMovedSignal signal)
    {
        if (!isOpen || hasFailed || visionZone == null)
            return;

        bool wasVisible = visionZone.ContainsPosition(
            signal.PreviousPosition
        );

        bool isVisible = visionZone.ContainsPosition(
            signal.CurrentPosition
        );

        if (wasVisible || isVisible)
        {
            hasFailed = true;

            Debug.Log("EyeObserver: Player was caught!");

            signalBus.Fire(new LevelFailedSignal());
        }
    }
}