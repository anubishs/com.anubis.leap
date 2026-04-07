using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;
using Leap.Unity;

public class HandsManager : MonoBehaviour
{
    public static HandsManager instance;

    [Header("Status")]
    public Vector3 leftHandPos = new Vector3(0,0,0);
    public Vector3 rightHandPos = new Vector3(0,0,0);

    [Header("Components")]
    public MyHand leftHand;
    public MyHand rightHand;
    private void Awake()
    {
        instance = this;
    }
    private void Update()
    {
        // Hand leap_LH = Hands.Left;
        Hand leap_LH = Hands.Provider.GetHand(Chirality.Left);
        // Hand leap_RH = Hands.Right;
        Hand leap_RH = Hands.Provider.GetHand(Chirality.Right);

        if (leftHand)
        {
            if (leap_LH != null)
            {
                if(leap_LH.GetFistStrength() > 0.65f){
                    if (!leftHand.grabbing) leftHand.ToggleGrab();
                }
                else
                {
                    if (leftHand.grabbing) leftHand.ToggleGrab();
                }  
            }
        }
        if (rightHand)
        {
            if (leap_RH != null)
            {
                if(leap_RH.GetFistStrength() > 0.65f){
                    if (!rightHand.grabbing) rightHand.ToggleGrab();
                }
                else
                {
                    if (rightHand.grabbing) rightHand.ToggleGrab();
                } 
            }
        }
    }
}
