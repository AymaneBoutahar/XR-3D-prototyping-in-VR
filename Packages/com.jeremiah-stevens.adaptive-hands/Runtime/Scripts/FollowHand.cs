using UnityEngine;

namespace AdaptiveHands {
    /// <summary>
    /// Dynamically adjusts a hand to follow a target transform (ex: player controller), allowing
    /// the hand to follow physical obstructions for more realistic interactions.
    /// </summary>
    public class FollowHand : MonoBehaviour
    {
        /// <summary>
        /// Approach for how the hand should follow the target.
        /// </summary>
        public enum FollowApproach
        {
            /// <summary>
            /// Follows by direct transformation (translate, rotate)
            /// </summary>
            Transformation = 0,
            /// <summary>
            /// Follows by physics operations (rigidbody velocities)
            /// </summary>
            Physics = 1,
        };

        /// <summary>
        /// Approach for calculating whether the hand's path to the target is obstructed.
        /// </summary>
        public enum ObstructionCalculationApproach
        {
            /// <summary>
            /// Obstruction is calculated by distance; if too far away, will use as prediction
            /// </summary>
            Distance = 0,
            /// <summary>
            /// Obstruction is calculated by a raycast from the hand to the follow target
            /// </summary>
            Raycast = 1,
            /// <summary>
            /// Obstruction is calculated by casting a sphere and checking if any items are in the way
            /// </summary>
            CheckSphere = 2,
        }

        [Header("Follow Target")]
        /// <summary>
        /// Target for the hand to follow
        /// </summary>
        public Transform followTarget;
        /// <summary>
        /// An offset to apply to the hand's position relative to the follow target
        /// </summary>
        public Vector3 positionOffset;

        [Header("Follow Approach")]
        [SerializeField] FollowApproach clearPathApproach = FollowApproach.Transformation;
        [SerializeField] FollowApproach obstructedPathApproach = FollowApproach.Physics;

        [Header("Obstruction")]
        [SerializeField] ObstructionCalculationApproach obstructionApproach = ObstructionCalculationApproach.CheckSphere;
        [SerializeField] LayerMask obstructionLayers;
        [SerializeField] float obstructionThreshold = 0.2f;

        [Header("Physics Follow")]
        [SerializeField] float linearVelocityMultiplier = 100f;
        [SerializeField] float maxLinearVelocityChange = 50f;
        [SerializeField] float angularVelocityMultiplier = 20f;
        [SerializeField] float maxAngularVelocityChange = 30f;

        new Rigidbody rigidbody;




        private Vector3 WorldSpaceOffset()
        {
            return (followTarget.right   * positionOffset.x)
                + (followTarget.up      * positionOffset.y)
                + (followTarget.forward * positionOffset.z);
        }

        private void FollowTransform()
        {
            rigidbody.linearVelocity = Vector3.zero;
            rigidbody.angularVelocity = Vector3.zero;
            transform.position = followTarget.position + WorldSpaceOffset();
            transform.rotation = followTarget.rotation;
        }

        private void FollowPhysics()
        {
            Vector3 posDelta = (followTarget.position - transform.position) + WorldSpaceOffset();
            rigidbody.linearVelocity = Vector3.MoveTowards(rigidbody.linearVelocity, posDelta * linearVelocityMultiplier * Time.deltaTime, maxLinearVelocityChange);

            Quaternion rotDelta = followTarget.rotation * Quaternion.Inverse(transform.rotation);
            rotDelta.ToAngleAxis(out float angle, out Vector3 axis);
            if (angle > 180f) angle -= 360f;

            Vector3 targetAngular = (angle > 1f) ? angle * axis * angularVelocityMultiplier * Time.deltaTime : Vector3.zero;
            rigidbody.angularVelocity = Vector3.MoveTowards(rigidbody.angularVelocity, targetAngular, maxAngularVelocityChange);
        }

        private bool IsPathObstructed()
        {
            switch (obstructionApproach)
            {
                case ObstructionCalculationApproach.Distance:
                    return Vector3.Distance(transform.position, followTarget.position) <= obstructionThreshold;
                case ObstructionCalculationApproach.Raycast:
                    return Physics.Linecast(transform.position, followTarget.position, obstructionLayers, QueryTriggerInteraction.Ignore);
                case ObstructionCalculationApproach.CheckSphere:
                    return Physics.CheckSphere(transform.position, obstructionThreshold, obstructionLayers);
                default:
                    return false;
            }
        }




        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            FollowApproach approach = IsPathObstructed() ? obstructedPathApproach : clearPathApproach;
            switch (approach)
            {
                case FollowApproach.Transformation:
                    FollowTransform();
                    break;
                case FollowApproach.Physics:
                    FollowPhysics();
                    break;
            }
        }
    }
}