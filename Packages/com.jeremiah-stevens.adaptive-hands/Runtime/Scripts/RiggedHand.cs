using UnityEngine;


namespace AdaptiveHands {
    /// <summary>
    /// Controls a rigged hand, allowing for dynamic posing of fingers and hand based on follow hand inputs.
    /// </summary>
    public class RiggedHand : MonoBehaviour
    {
        public enum FingerType
        {
            Thumb = 0,
            Index = 1,
            Middle = 2,
            Ring = 3,
            Pinky = 4,  
        };

        [Header("Animations")]
        [SerializeField] Animator animator;
        [SerializeField] bool poseEnabled;
        [SerializeField] string thumbParameter  = "Thumb";
        [SerializeField] string indexParameter  = "Index";
        [SerializeField] string middleParameter = "Middle";
        [SerializeField] string ringParameter   = "Ring";
        [SerializeField] string pinkyParameter  = "Pinky";


        [Header("Rigged Digits")]
        [SerializeField] RiggedDigit thumb;
        [SerializeField] RiggedDigit index;
        [SerializeField] RiggedDigit middle;
        [SerializeField] RiggedDigit ring;
        [SerializeField] RiggedDigit pinky;

        RiggedDigit[] digits;
        string[] parameters;

#if UNITY_EDITOR
        [Header("Debug")]
        [SerializeField] bool debugOverrideAnimation;
        [SerializeField] [Range(0f, 1f)] float debugOverrideAnimationAmount;
        [SerializeField] bool debugInterpolateAnimationAmount;
        [SerializeField] [Range(0f, 10f)] float debugInterpolationDuration;
        [SerializeField] bool debugPoseHandDynamic;
        [SerializeField] bool debugOverrideFingerPoses;
        [SerializeField] [Range(0f, 1f)] float debugPoseThumb;
        [SerializeField] [Range(0f, 1f)] float debugPoseIndex;
        [SerializeField] [Range(0f, 1f)] float debugPoseMiddle;
        [SerializeField] [Range(0f, 1f)] float debugPoseRing;
        [SerializeField] [Range(0f, 1f)] float debugPosePinky;
#endif




        /// <summary>
        /// Poses a specific digit based on the given animation amount, using the RiggedDigit's
        /// dynamic limit to adjust the pose if there are obstructions.
        /// </summary>
        /// <param name="finger">Finger to adjust</param>
        /// <param name="amount">Amount to adjust</param>
        public void PoseDigit(FingerType finger, float amount)
        {
            if (!poseEnabled) return;
            int i = (int)finger;
            animator.SetFloat(parameters[i], Mathf.Min(amount, digits[i].GetDynamicLimit(animator, parameters[i])));
        }

        /// <summary>
        /// Poses the hand dynamically by adjusting each digit's pose based on its dynamic limit,
        /// allowing for natural interaction with physical obstructions.
        /// </summary>
        public void PoseHandDynamic()
        {
            if (!poseEnabled) return;
            for (int i = 0; i < digits.Length; i++)
                animator.SetFloat(parameters[i], digits[i].GetDynamicLimit(animator, parameters[i]));
        }

        /// <summary>
        /// Poses the hand to a static amount for each digit, ignoring any physical obstructions.
        /// </summary>
        /// <param name="amount">Amount to set for each digit</param>
        public void PoseHandStatic(float amount)
        {
            if (!poseEnabled) return;
            foreach (string parameter in parameters)
                animator.SetFloat(parameter, amount);
        }

        /// <summary>
        /// Unpose the entire hand.
        /// </summary>
        public void UnposeHand() => PoseHandStatic(0.2f);


        private void Awake()
        {
            digits     = new RiggedDigit[] { thumb, index, middle, ring, pinky };
            parameters = new string[] { thumbParameter, indexParameter, middleParameter, ringParameter, pinkyParameter };
        }

        private void FixedUpdate()
        {
#if UNITY_EDITOR
            if (debugOverrideAnimation)
                PoseHandStatic(debugOverrideAnimationAmount);
            else if (debugInterpolateAnimationAmount)
                PoseHandStatic(0.5f * Mathf.Sin((Mathf.PI * Time.time) / debugInterpolationDuration) + 0.5f);
            else if (debugPoseHandDynamic)
            {
                debugPoseHandDynamic = false;
                PoseHandDynamic();
            }
            else if (debugOverrideFingerPoses)
            {
                PoseDigit(FingerType.Thumb,  debugPoseThumb);
                PoseDigit(FingerType.Index,  debugPoseIndex);
                PoseDigit(FingerType.Middle, debugPoseMiddle);
                PoseDigit(FingerType.Ring,   debugPoseRing);
                PoseDigit(FingerType.Pinky,  debugPosePinky);
            }
#endif
        }
    }
}