using UnityEngine;
using UnityEngine.InputSystem;

namespace AdaptiveHands
{
    /// <summary>
    /// Handles dynamic animation of the hand based on controller inputs.
    /// </summary>
    public class RiggedHandControllerInput : MonoBehaviour
    {
        [SerializeField] RiggedHand riggedHand;

        float triggerInput;
        float gripInput;

        [Header("Inputs")]
        [SerializeField] InputActionProperty triggerPress;
        [SerializeField] InputActionProperty gripPress;




        private void PoseTrigger(float animationAmount)
        {
            animationAmount = Mathf.Clamp(animationAmount, 0.2f, 1f);

            riggedHand.PoseDigit(RiggedHand.FingerType.Index, animationAmount);

            if (animationAmount >= 1f) riggedHand.PoseHandDynamic();
        }

        private void PoseGrip(float animationAmount)
        {
            animationAmount = Mathf.Clamp(animationAmount, 0.2f, 1f);

            riggedHand.PoseDigit(RiggedHand.FingerType.Middle, animationAmount);
            riggedHand.PoseDigit(RiggedHand.FingerType.Ring,   animationAmount);
            riggedHand.PoseDigit(RiggedHand.FingerType.Pinky,  animationAmount);
        }




        private void Start()
        {
            triggerPress.action.Enable();
            triggerPress.action.performed += context => triggerInput = context.ReadValue<float>();
            triggerPress.action.canceled += context => triggerInput = 0.2f;

            gripPress.action.Enable();
            gripPress.action.performed += context => gripInput = context.ReadValue<float>();
            gripPress.action.canceled += context => gripInput = 0.2f;
        }

        private void Update()
        {
            PoseTrigger(triggerInput);
            PoseGrip(gripInput);
        }
    }
}