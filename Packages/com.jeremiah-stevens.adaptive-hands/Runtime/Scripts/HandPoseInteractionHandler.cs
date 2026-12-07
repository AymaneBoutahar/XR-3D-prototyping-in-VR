using UnityEngine;

namespace AdaptiveHands
{
    /// <summary>
    /// Bridges a grab system (e.g. XRI) to RiggedHand pose calls.
    /// Wire OnGrab and OnRelease to your interactor's select events.
    /// </summary>
    public class HandPoseInteractionHandler : MonoBehaviour
    {
        [SerializeField] RiggedHand riggedHand;

        public bool IsHeld { get; private set; }

        public void OnGrab()
        {
            IsHeld = true;
            riggedHand.PoseHandDynamic();
        }

        public void OnRelease()
        {
            IsHeld = false;
            riggedHand.UnposeHand();
        }
    }
}