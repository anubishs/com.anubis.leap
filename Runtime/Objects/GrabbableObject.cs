using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class GrabbableObject : MonoBehaviour
{
    [Header("Status")]
    //https://answers.unity.com/questions/38429/how-can-i-calculate-velocity-without-using-rigidbo.html
    public Vector3 velocity;
    private Vector3 previous;
    [Header("Settings")]
    public bool parentsOnGrab = true;
    public bool hasCollision = true;
    public bool descending = false;
    [Tooltip("How long before we commit the release logic of an object if it was released now? (Enable hand collision)")]
    public float releaseDelay = 0.25f;
    private float _internalReleaseTimer = 0f;
    public bool released = false;
    [Header("Components")]
    public MyHand attachedHand;
    public Rigidbody rgb;
    public Collider coll;
    public Vector3 startPos;
    public quaternion startRot;

    [Header("Internal timers")]
    [SerializeField]
    private float _internalSlottingTimer = 0f;

    private void Awake()
    {
        startPos = transform.position;
        startRot = transform.rotation;
        // transform.rotation = Random.rotation;
        try
        {
            if (!rgb) rgb = gameObject.GetComponent<Rigidbody>();
            if (!coll) coll = gameObject.GetComponent<Collider>();
        }
        catch
        {
            Debug.LogWarning("Could not find rigidbody or collider at: " + gameObject.name);
        }
    }
    private void Update()
    {
        if (attachedHand)
        {
            //Keep the object inside the hand constantly. (if parenting is enabled)
            if (parentsOnGrab)
            {
                transform.localPosition = Vector3.zero + attachedHand.grabOffset;
            }
            //The hand that this object is attached to is no longer grabbing. Release it from the hand.
            if (!attachedHand.grabbing )
            {
                Release();
            }
            // if(!attachedHand.handRend.gameObject.activeInHierarchy){
            //     if (attachedHand.heldObject == this)
            //     {
            //         attachedHand.heldObject = null;
            //     }
            //     gameObject.transform.SetParent(null);
            //     gameObject.layer = LayerMask.NameToLayer("Default"); 
            //     if (rgb)
            //     {
            //         rgb.useGravity = true;
            //         rgb.constraints = MyHand.defaultConstrains;
            //         //Debug.Log("Applying force: " + velocity);
            //         // rgb.AddForce(velocity, ForceMode.Impulse);
            //     } 
            //     attachedHand = null;
            //     released = true;
            // }

        }
        if (rgb)
        {
            velocity = (transform.position - previous) / Time.deltaTime;
            previous = transform.position;
        }
        //Enable hand collision after certain time on release.
        if (released)
        {
            _internalReleaseTimer += Time.deltaTime;
            if (_internalReleaseTimer > releaseDelay)
            {
                released = false;
                gameObject.layer = LayerMask.NameToLayer("Default");
            }
        }
        else
        {
            _internalReleaseTimer = 0f;
        }
        if (coll)
        {
            if (hasCollision && !coll.enabled)
            {
                coll.enabled = true;
            }
            else if (!hasCollision && coll.enabled)
            {
                coll.enabled = false;
            }
        }
        if(descending){
            if(gameObject.transform.localScale.x > 0){
                gameObject.transform.localScale -= new Vector3(0.02f, 0.02f, 0.02f);
            }
            else{
                Destroy(gameObject);
            }
        }
        // if(transform.position.y < -10){
        //     transform.position = startPos;
        // }
    }
    public virtual void Attach(MyHand hand)
    {
        // if (!canBeGrabbed ) return;


        //There is already a GrabbableObject inside this hand, don't attach.
        if (hand.heldObject)
        {
            return;
        }
        if (attachedHand)
        {
            Release();
        }
        released = false;
        hand.heldObject = this;
        attachedHand = hand;
        gameObject.layer = LayerMask.NameToLayer("GrabbedObject");
        if (rgb)
        {
            rgb.useGravity = false;
            rgb.constraints = MyHand.rotationConstrains;
        } 
        gameObject.transform.SetParent(hand.transform);

    }
    public void Release()
    {
        //There is no hand to release this object from, don't release.
        if (!attachedHand) return;
        //Debug.Log(gameObject.name + " released from: " + attachedHand.gameObject.name);

        if (attachedHand.heldObject == this)
        {
            attachedHand.heldObject = null;
        }
        gameObject.transform.SetParent(null);
        gameObject.layer = LayerMask.NameToLayer("Default"); 
        if (rgb)
        {
            // rgb.useGravity = true;
            // rgb.constraints = MyHand.defaultConstrains;
            //Debug.Log("Applying force: " + velocity);
            // rgb.AddForce(velocity, ForceMode.Impulse);
        } 
        transform.position = startPos;
        transform.rotation = startRot;
        attachedHand = null;
        released = true;
        
    }
    public void SetCollisionTo(bool _b)
    {
        if (coll)
        {
            hasCollision = _b;
        }
    }    

}
