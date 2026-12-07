using UnityEngine;
using UnityEngine.InputSystem;
using AdaptiveHands;

public class HandButtonPose : MonoBehaviour
{
    [SerializeField] RiggedHand riggedHand;
    [SerializeField] InputActionProperty triggerAction;
    [SerializeField] InputActionProperty gripAction;
    [SerializeField] [Range(0f, 1f)] float restPose = 0.25f;

    void OnEnable()
    {
        triggerAction.action.Enable();
        gripAction.action.Enable();
    }

    void Update()
    {
        float trigger = Mathf.Lerp(restPose, 1f, triggerAction.action.ReadValue<float>());
        float grip = Mathf.Lerp(restPose, 1f, gripAction.action.ReadValue<float>());

        riggedHand.PoseDigit(RiggedHand.FingerType.Index, trigger);
        riggedHand.PoseDigit(RiggedHand.FingerType.Middle, grip);
        riggedHand.PoseDigit(RiggedHand.FingerType.Ring, grip);
        riggedHand.PoseDigit(RiggedHand.FingerType.Pinky, grip);
        riggedHand.PoseDigit(RiggedHand.FingerType.Thumb, Mathf.Max(grip, trigger));
    }
}