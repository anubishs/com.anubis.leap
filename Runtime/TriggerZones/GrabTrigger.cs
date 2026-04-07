using System.Collections.Generic;
using UnityEngine;

public class GrabTrigger : MonoBehaviour
{
    [Header("Components")]
    public MyHand hand;

    private List<GrabbableObject> objectsInRange = new List<GrabbableObject>();

    private void Awake()
    {
        if (!hand)
        {
            hand = GetComponentInParent<MyHand>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("GRABOBJECT")) return;

        GrabbableObject obj = other.GetComponent<GrabbableObject>();
        if (obj != null && !objectsInRange.Contains(obj))
        {
            objectsInRange.Add(obj);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("GRABOBJECT")) return;

        GrabbableObject obj = other.GetComponent<GrabbableObject>();
        if (obj != null)
        {
            objectsInRange.Remove(obj);
        }
    }

    private void Update()
    {
        if (hand == null) return;

        // Try grab
        if (hand.grabbing && hand.heldObject == null)
        {
            TryGrab();
        }
    }

    void TryGrab()
    {
        if (objectsInRange.Count == 0) return;

        GrabbableObject closest = GetClosestObject();

        if (closest != null)
        {
            closest.Attach(hand);
        }
    }

    GrabbableObject GetClosestObject()
    {
        GrabbableObject best = null;
        float minDist = float.MaxValue;

        foreach (var obj in objectsInRange)
        {
            if (obj == null) continue;

            float dist = Vector3.Distance(transform.position, obj.transform.position);

            if (dist < minDist)
            {
                minDist = dist;
                best = obj;
            }
        }

        return best;
    }
}