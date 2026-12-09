using System;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The hero's view (first person): the head (where the eyes are), the camera under it and the cast's hands under the
    /// head, each a forearm with its hand turned at the wrist (rigid pieces of the studio cast, origin at the wrist, +Z along
    /// the arm, +Y the back of the hand). The poses are data in eye space (+Z ahead, +Y up), the art sheet's: guard, dodge
    /// (the head leaves to one side and rolls while the strike passes) and parry (the right hand crosses to meet the glove).
    /// A left arm is its right pose mirrored. <see cref="Show"/> blends them and bobs the guard on the beat; nothing allocates.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HeroHands : MonoBehaviour
    {
        [Serializable]
        public struct ArmPose
        {
            [Tooltip("The wrist in eye space (metres; the right arm's, mirrored for the left).")]
            public Vector3 wrist;
            [Tooltip("Direction along the forearm toward the knuckles.")]
            public Vector3 along;
            [Tooltip("Direction of the back of the hand.")]
            public Vector3 back;
            [Tooltip("The hand's bend at the wrist (degrees about the forearm's X).")]
            public float bend;
        }

        [Serializable]
        public struct Pose
        {
            [Tooltip("Where the head moves (eye space, metres); the arms move with it.")]
            public Vector3 headOffset;
            [Tooltip("The camera's roll (degrees about the view axis); the arms do not roll.")]
            public float roll;
            public ArmPose right;
            [Tooltip("The left arm, given as a right arm (it is mirrored).")]
            public ArmPose left;
        }

        [SerializeField] private Transform cameraPivot;
        [SerializeField] private Transform forearmRight;
        [SerializeField] private Transform handRight;
        [SerializeField] private Transform forearmLeft;
        [SerializeField] private Transform handLeft;
        [SerializeField] private Pose guard;
        [SerializeField] private Pose dodge;
        [SerializeField] private Pose parry;
        [Tooltip("How far the guard bobs down on a beat (metres).")]
        [SerializeField, Range(0f, 0.03f)] private float beatBob = 0.008f;

        private struct Solved
        {
            public Vector3 Offset;
            public Quaternion Roll;
            public Vector3 WristRight;
            public Quaternion ArmRight;
            public Quaternion HandRight;
            public Vector3 WristLeft;
            public Quaternion ArmLeft;
            public Quaternion HandLeft;
        }

        private Solved solvedGuard;
        private Solved solvedDodge;
        private Solved solvedParry;
        private bool ready;
        private Vector3 shake;

        /// <summary>Sets the poses (the Editor's builder; the art sheet's numbers).</summary>
        public void SetPoses(Pose guardPose, Pose dodgePose, Pose parryPose)
        {
            guard = guardPose;
            dodge = dodgePose;
            parry = parryPose;
        }

        /// <summary>A small camera offset (metres, eye space) added on top of the pose: the hit's shake.</summary>
        public void Shake(Vector3 offset)
        {
            shake = offset;
        }

        private void Awake()
        {
            if (!Prepare())
            {
                Debug.LogError("[Stage] hero hands: missing pieces", this);
                enabled = false;
                return;
            }

            Show(0f, 0f, 0f);
        }

        /// <summary>Solves the poses (once the pieces are wired); false when a piece is missing. The Editor calls it to save
        /// the scene in the guard.</summary>
        public bool Prepare()
        {
            if (cameraPivot == null || forearmRight == null || handRight == null || forearmLeft == null || handLeft == null)
            {
                return false;
            }

            solvedGuard = Solve(guard);
            solvedDodge = Solve(dodge);
            solvedParry = Solve(parry);
            ready = true;
            return true;
        }

        /// <summary>The view at a dodge and a parry weight (0..1 each; the parry wins) and the beat's pulse (0..1).</summary>
        public void Show(float dodgeWeight, float parryWeight, float pulse)
        {
            if (!ready)
            {
                return;
            }

            dodgeWeight = Mathf.Clamp01(dodgeWeight);
            parryWeight = Mathf.Clamp01(parryWeight);
            float bob = beatBob * Mathf.Clamp01(pulse) * (1f - Mathf.Max(dodgeWeight, parryWeight));
            Vector3 offset = Blend(solvedGuard.Offset, solvedDodge.Offset, solvedParry.Offset, dodgeWeight, parryWeight);
            cameraPivot.localPosition = offset + shake;
            cameraPivot.localRotation = Blend(solvedGuard.Roll, solvedDodge.Roll, solvedParry.Roll, dodgeWeight, parryWeight);
            Vector3 down = new Vector3(0f, -bob, 0f);
            forearmRight.localPosition = offset + down
                + Blend(solvedGuard.WristRight, solvedDodge.WristRight, solvedParry.WristRight, dodgeWeight, parryWeight);
            forearmRight.localRotation = Blend(solvedGuard.ArmRight, solvedDodge.ArmRight, solvedParry.ArmRight, dodgeWeight, parryWeight);
            handRight.localRotation = Blend(solvedGuard.HandRight, solvedDodge.HandRight, solvedParry.HandRight, dodgeWeight, parryWeight);
            forearmLeft.localPosition = offset + down
                + Blend(solvedGuard.WristLeft, solvedDodge.WristLeft, solvedParry.WristLeft, dodgeWeight, parryWeight);
            forearmLeft.localRotation = Blend(solvedGuard.ArmLeft, solvedDodge.ArmLeft, solvedParry.ArmLeft, dodgeWeight, parryWeight);
            handLeft.localRotation = Blend(solvedGuard.HandLeft, solvedDodge.HandLeft, solvedParry.HandLeft, dodgeWeight, parryWeight);
        }

        private static Vector3 Blend(Vector3 a, Vector3 b, Vector3 c, float tb, float tc)
        {
            return Vector3.Lerp(Vector3.Lerp(a, b, tb), c, tc);
        }

        private static Quaternion Blend(Quaternion a, Quaternion b, Quaternion c, float tb, float tc)
        {
            return Quaternion.Slerp(Quaternion.Slerp(a, b, tb), c, tc);
        }

        private static Solved Solve(Pose pose)
        {
            ArmPose left = Mirrored(pose.left);
            return new Solved
            {
                Offset = pose.headOffset,
                Roll = Quaternion.AngleAxis(pose.roll, Vector3.forward),
                WristRight = pose.right.wrist,
                ArmRight = Quaternion.LookRotation(pose.right.along, pose.right.back),
                HandRight = Quaternion.AngleAxis(pose.right.bend, Vector3.right),
                WristLeft = left.wrist,
                ArmLeft = Quaternion.LookRotation(left.along, left.back),
                HandLeft = Quaternion.AngleAxis(left.bend, Vector3.right),
            };
        }

        private static ArmPose Mirrored(ArmPose pose)
        {
            return new ArmPose
            {
                wrist = new Vector3(-pose.wrist.x, pose.wrist.y, pose.wrist.z),
                along = new Vector3(-pose.along.x, pose.along.y, pose.along.z),
                back = new Vector3(-pose.back.x, pose.back.y, pose.back.z),
                bend = pose.bend,
            };
        }
    }
}
