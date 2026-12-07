using UnityEngine;

namespace AdaptiveHands
{
    /// <summary>
    /// Poses the hand dynamically when an object is detected ahead, and returns to a
    /// rest pose when the path is clear. Suppressed while the hand is holding an object.
    /// </summary>
    public class ReactiveHandPose : MonoBehaviour
    {
        [SerializeField] RiggedHand riggedHand;
        [SerializeField] HandPoseInteractionHandler interactionHandler;

        [Header("Reactive Check")]
        [SerializeField] Vector3 reactiveCheckDirection = -Vector3.forward;
        [SerializeField] [Range(0.0001f, 10f)] float reactiveCheckDistance = 0.2f;
        [SerializeField] LayerMask reactiveCheckLayers = -1;
        [SerializeField] [Range(0f, 1f)] float restPoseAmount = 0.3f;




        private Vector3 WorldCheckDirection()
        {
            return (transform.right   * reactiveCheckDirection.x
                  + transform.up      * reactiveCheckDirection.y
                  + transform.forward * reactiveCheckDirection.z).normalized;
        }




        private void FixedUpdate()
        {
            if (riggedHand == null) return;
            if (interactionHandler != null && interactionHandler.IsHeld) return;

            if (Physics.Raycast(transform.position, WorldCheckDirection(), out RaycastHit hit, reactiveCheckDistance, reactiveCheckLayers))
            {
                float t = 1f - (hit.distance / reactiveCheckDistance);
                riggedHand.PoseHandStatic(Mathf.Lerp(restPoseAmount, 0f, t));
            }
            else
                riggedHand.PoseHandStatic(restPoseAmount);
        }

        private void OnDrawGizmos()
        {
            Gizmos.DrawLine(transform.position, transform.position + WorldCheckDirection() * reactiveCheckDistance);
        }
    }
}