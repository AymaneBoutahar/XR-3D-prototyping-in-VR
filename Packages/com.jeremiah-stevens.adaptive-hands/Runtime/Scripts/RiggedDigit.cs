using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace AdaptiveHands
{
    /// <summary>
    /// Represents a single digit on a rigged hand, allowing for dynamic posing based on physical obstructions.
    /// </summary>
    public class RiggedDigit : MonoBehaviour
    {
        [SerializeField] LayerMask layersToConsider;
        [SerializeField] [Range(1, 20)] int searchIterations = 8;
        [SerializeField] [Range(0.0001f, 1f)] float sphereCastRadius = 0.015f;
        [SerializeField] Transform tipTransform;

        readonly Collider[] overlapBuffer = new Collider[1];


        /// <summary>
        /// Gets the dynamic limit for how far a digit can be posed before it hits an obstacle, using a binary search approach.
        /// </summary>
        /// <param name="animator">Animator to adjust</param>
        /// <param name="parameter">Parameter to adjust</param>
        /// <returns>Dynamic limit of the digit</returns>
        public float GetDynamicLimit(Animator animator, string parameter)
        {
            float saved = animator.GetFloat(parameter);
            float low = 0f, high = 1f;

            for (int i = 0; i < searchIterations; i++)
            {
                float mid = (low + high) * 0.5f;
                animator.SetFloat(parameter, mid);
                animator.Update(0f);

                bool hit = Physics.OverlapSphereNonAlloc(tipTransform.position, sphereCastRadius, overlapBuffer, layersToConsider) > 0;
                if (hit) high = mid;
                else     low  = mid;
            }

            animator.SetFloat(parameter, saved);
            animator.Update(0f);
            return low;
        }
    }
}