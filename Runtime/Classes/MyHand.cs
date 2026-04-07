using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyHand : MonoBehaviour
{
    public static RigidbodyConstraints defaultConstrains = RigidbodyConstraints.None;
    public static RigidbodyConstraints rotationConstrains = RigidbodyConstraints.FreezeRotation;

    public enum HandType {LEFT, RIGHT};
    [Header("Status")]
    public bool grabbing;
    [Header("Settings")]
    public HandType handType = HandType.LEFT;
    public bool canGrab = false;
    public Vector3 grabOffset = new Vector3(0,0,0);
    [Header("Components")]
    public BoxCollider grabTrigger;
    public GrabbableObject heldObject;
    public Material neutralMat, grabMat1;
    public Renderer handRend;

    private void Start()
    {
        // DisableGrabbing();
        // EnableGrabbing();
    }
    private void OnEnable()
    {
        // GameManager.onGameStart += EnableGrabbing;
    }
    private void OnDisable()
    {
        // GameManager.onGameStart -= EnableGrabbing;
    }

    private void Update()
    {
        if (grabTrigger)
        {
            // if (canGrab && !heldObject)
            // {
            //    grabTrigger.enabled = grabbing;
            // }
            // else
            // {
            //    grabTrigger.enabled = false;
            // }
        }
        if(!handRend.gameObject.activeInHierarchy){
            grabbing = false;
        }
    }
    public void EnableGrabbing()
    {
        if (grabTrigger)
        {
            grabTrigger.enabled = true;
            canGrab = true;
        } 
    }
    public void DisableGrabbing()
    {
        if (grabTrigger)
        {
            grabTrigger.enabled = false;
            canGrab = false;
        } 
    }
    public void ToggleGrab()
    {
        grabbing = !grabbing;

        if (!handRend) return;

        if (grabbing)
        {
            if (grabMat1) handRend.material = grabMat1;
        }
        else
        {
            if (neutralMat) handRend.material = neutralMat;
        }
    }
}
