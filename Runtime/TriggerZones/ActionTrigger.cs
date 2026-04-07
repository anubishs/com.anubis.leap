using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ActionTrigger : MonoBehaviour
{
    [Header("Settings")]
    public string keyTag = "";
    [Header("Components")]
    public UnityEvent triggerEnterAction;
    public UnityEvent triggerExitAction;
    public UnityEvent pressedAction;
    public bool increaseObjectOnEnter;
    public GameObject targetObject;

    // Variables to track scaling and the target scale
    private Vector3 originalScale;
    private Vector3 targetScale;
    public float scaleMult = 1.2f;
    private bool shouldScaleUp = false;
    private bool shouldScaleDown = false;
    private float _internalCountdownTimer = 0f;
    public int countdownSeconds = 3;
    public int handsNeeded = 2;
    public int handsInPlace = 0;
    public bool startPrompted = false;
    public bool startQueued = false;
    
    private void OnDisable()
    {
      Leap.Unity.HandEnableDisableCustom.OnHandDisabled -= DecreaseHandsInArea;
    }
    private void OnEnable()
    {
      Leap.Unity.HandEnableDisableCustom.OnHandDisabled += DecreaseHandsInArea;
    }
    void Start()
    {
        if (targetObject != null)
        {
            // Store the original scale of the target object
            originalScale = targetObject.transform.localScale;
            targetScale = originalScale * scaleMult;
        }
    }

    void Update()
    {
        if (increaseObjectOnEnter)
        {
            if (targetObject != null)
            {
                // Check if the target object should scale up
                if (shouldScaleUp)
                {
                    ScaleUp();
                }

                // Check if the target object should scale down
                if (shouldScaleDown)
                {
                    ScaleDown();
                }
            }
        }

        if (handsInPlace >= handsNeeded && !startPrompted)
        {
            InitiateCountdown();
        }
        else if (handsInPlace < handsNeeded && startPrompted)
        {
            InterruptCountdown();
        }

        if (startPrompted)
        {
            if (_internalCountdownTimer > 0)
            {
                _internalCountdownTimer -= Time.deltaTime;
            }
            else
            {
                // StartGame();
                if (!startQueued)
                {
                    startQueued = true;
                    pressedAction.Invoke();
                }
            }
        }
        if (handsInPlace < 0) handsInPlace = 0;
        if (handsInPlace > 2) handsInPlace = 2;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("[<color=green>ActionTrigger</color>] Object entered ActionTrigger with tag: " + other.gameObject.tag);
        if (!string.IsNullOrWhiteSpace(keyTag))
        {
            if (other.gameObject.tag.Contains(keyTag))
            {
                triggerEnterAction.Invoke();
                IncreaseHandsInArea();
                shouldScaleUp = true;  // Trigger the scale up when entering the trigger
                shouldScaleDown = false; // Stop scaling down when entering the trigger
            }
        }
        else
        {
            // triggerEnterAction.Invoke();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        Debug.Log("[<color=red>ActionTrigger</color>] Object exited ActionTrigger with tag: " + other.gameObject.tag);
        if (!string.IsNullOrWhiteSpace(keyTag))
        {
            if (other.gameObject.tag.Contains(keyTag))
            {
                triggerExitAction.Invoke();
                DecreaseHandsInArea();
                shouldScaleDown = true; // Trigger the scale down when leaving the trigger
                shouldScaleUp = false;  // Stop scaling up when leaving the trigger
                // shouldIncrease = false;
            }
        }
        else
        {
            // triggerExitAction.Invoke();
        }
    }
    public void IncreaseHandsInArea()
    {
        handsInPlace++;
    }
    public void DecreaseHandsInArea()
    {
        handsInPlace--;
    }

    // Function to scale up the target object to 1.1 times its original size
    void ScaleUp()
    {
        targetObject.transform.localScale = Vector3.Lerp(targetObject.transform.localScale, targetScale, Time.deltaTime * 2);

        // Stop scaling when close enough to target scale
        if (Vector3.Distance(targetObject.transform.localScale, targetScale) < 0.01f)
        {
            targetObject.transform.localScale = targetScale;
            shouldScaleUp = false;  // Stop scaling up
        }
    }

    // Function to scale down the target object back to its original size (1.0)
    void ScaleDown()
    {
        targetObject.transform.localScale = Vector3.Lerp(targetObject.transform.localScale, originalScale, Time.deltaTime * 2);

        // Stop scaling when close enough to the original scale
        if (Vector3.Distance(targetObject.transform.localScale, originalScale) < 0.01f)
        {
            targetObject.transform.localScale = originalScale;
            shouldScaleDown = false;  // Stop scaling down
        }
    }

    public void InitiateCountdown()
    {
        Debug.Log("Countdown initiated!");
        _internalCountdownTimer = countdownSeconds;
        startPrompted = true;
    }
    public void InterruptCountdown()
    {
        Debug.Log("Countdown interrupted!");
        _internalCountdownTimer = countdownSeconds;
        startPrompted = false;
    }
}
