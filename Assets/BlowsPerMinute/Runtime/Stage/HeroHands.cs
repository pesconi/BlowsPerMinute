using System;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The hero's view (first person): the head (where the eyes are), the camera under it and the cast's hands under the
    /// head, each a forearm with its hand turned at the wrist (rigid pieces of the studio cast, origin at the wrist, +Z along
    /// the arm, +Y the back of the hand). The poses are data in eye space (+Z ahead, +Y up): guard, dodge (the head leaves
    /// to the left and rolls while the strike passes; mirrored for a dodge to the right), parry (the right hand crosses to
    /// meet the glove), jab (the counter and the fury blows) and recoil (a strike taken). A left arm is its right pose
    /// mirrored. <see cref="Show"/> blends them in that order, bobs the guard on the beat and, since L.7f, lets it sink and
    /// heave as the hero wears out and leans in while the opponent is open; nothing allocates.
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

        /// <summary>The poses <see cref="SetPoses"/> takes, in order.</summary>
        [Serializable]
        public struct PoseSet
        {
            public Pose guard;
            [Tooltip("The dodge to the left (mirrored for the right).")]
            public Pose dodge;
            [Tooltip("The duck under a strike from above.")]
            public Pose duck;
            [Tooltip("The hop over a low sweep.")]
            public Pose hop;
            public Pose parry;
            public Pose jab;
            public Pose recoil;
        }

        /// <summary>How far each move is (0..1); the dodge's side is −1 (left), +1 (right) or 0 (the duck or the hop).</summary>
        public struct Weights
        {
            public float Dodge;
            public int DodgeSide;
            public bool Hop;
            public float Parry;
            public float JabRight;
            public float JabLeft;
            public float Recoil;
            [Tooltip("How worn out the hero is: the guard sinks and heaves with the breath.")]
            public float Tired;
            [Tooltip("Where the breath is (0 out, 1 in).")]
            public float Breath;
            [Tooltip("How far the hero leans in on an open opponent.")]
            public float Press;
        }

        [SerializeField] private Transform cameraPivot;
        [SerializeField] private Transform forearmRight;
        [SerializeField] private Transform handRight;
        [SerializeField] private Transform forearmLeft;
        [SerializeField] private Transform handLeft;
        [SerializeField] private PoseSet poses;
        [Tooltip("How far the guard bobs down on a beat (metres).")]
        [SerializeField, Range(0f, 0.03f)] private float beatBob = 0.008f;
        [Tooltip("How far the guard sinks when the hero is worn out (metres).")]
        [SerializeField, Range(0f, 0.08f)] private float tiredSink = 0.03f;
        [Tooltip("How far the worn-out guard heaves with each breath (metres).")]
        [SerializeField, Range(0f, 0.04f)] private float tiredHeave = 0.014f;
        [Tooltip("How far the head goes in on an open opponent (metres).")]
        [SerializeField, Range(0f, 0.15f)] private float pressIn = 0.05f;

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
        private Solved solvedDodgeLeft;
        private Solved solvedDodgeRight;
        private Solved solvedDuck;
        private Solved solvedHop;
        private Solved solvedParry;
        private Solved solvedJabRight;
        private Solved solvedJabLeft;
        private Solved solvedRecoil;
        private bool ready;
        private Vector3 shake;
        private MaterialPropertyBlock wrapBlock;

        private static readonly int WrapColorId = Shader.PropertyToID("_WrapColor");

        /// <summary>Sets the poses (the Editor's builder; the art sheet's numbers).</summary>
        public void SetPoses(PoseSet set)
        {
            poses = set;
        }

        /// <summary>Dyes the wraps (the shop's choice, L.8): the shader's _WrapColor on the four pieces, by a property block (no
        /// material is copied).</summary>
        public void SetWrapColor(Color color)
        {
            wrapBlock ??= new MaterialPropertyBlock();
            wrapBlock.SetColor(WrapColorId, color);
            foreach (Transform piece in new[] { forearmRight, handRight, forearmLeft, handLeft })
            {
                if (piece != null && piece.TryGetComponent(out Renderer renderer))
                {
                    renderer.SetPropertyBlock(wrapBlock);
                }
            }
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

            Show(default, 0f);
        }

        /// <summary>Solves the poses (once the pieces are wired); false when a piece is missing. The Editor calls it to save
        /// the scene in the guard.</summary>
        public bool Prepare()
        {
            if (cameraPivot == null || forearmRight == null || handRight == null || forearmLeft == null || handLeft == null)
            {
                return false;
            }

            solvedGuard = Solve(poses.guard);
            solvedDodgeLeft = Solve(poses.dodge);
            solvedDodgeRight = Solve(MirroredPose(poses.dodge));
            solvedDuck = Solve(poses.duck);
            solvedHop = Solve(poses.hop);
            solvedParry = Solve(poses.parry);
            solvedJabRight = Solve(poses.jab);
            solvedJabLeft = Solve(MirroredPose(poses.jab));
            solvedRecoil = Solve(poses.recoil);
            ready = true;
            return true;
        }

        /// <summary>The view at the moves' weights and the beat's pulse (0..1).</summary>
        public void Show(Weights weights, float pulse)
        {
            if (!ready)
            {
                return;
            }

            float dodge = Mathf.Clamp01(weights.Dodge);
            float parry = Mathf.Clamp01(weights.Parry);
            float jabRight = Mathf.Clamp01(weights.JabRight);
            float jabLeft = Mathf.Clamp01(weights.JabLeft);
            float recoil = Mathf.Clamp01(weights.Recoil);
            int side = weights.DodgeSide;
            Solved vertical = weights.Hop ? solvedHop : solvedDuck;
            Solved pose = Mix(solvedGuard, side > 0 ? solvedDodgeRight : side < 0 ? solvedDodgeLeft : vertical, dodge);
            pose = Mix(pose, solvedParry, parry);
            pose = Mix(pose, solvedJabRight, jabRight);
            pose = Mix(pose, solvedJabLeft, jabLeft);
            pose = Mix(pose, solvedRecoil, recoil);

            float busy = Mathf.Max(Mathf.Max(dodge, parry), Mathf.Max(Mathf.Max(jabRight, jabLeft), recoil));
            float tired = Mathf.Clamp01(weights.Tired);
            float sunk = beatBob * Mathf.Clamp01(pulse) + tired * (tiredSink - tiredHeave * Mathf.Clamp01(weights.Breath));
            Vector3 down = new Vector3(0f, -sunk * (1f - busy), 0f);
            Vector3 eye = pose.Offset + new Vector3(0f, 0f, pressIn * Mathf.Clamp01(weights.Press));
            cameraPivot.localPosition = eye + shake;
            cameraPivot.localRotation = pose.Roll;
            forearmRight.localPosition = eye + down + pose.WristRight;
            forearmRight.localRotation = pose.ArmRight;
            handRight.localRotation = pose.HandRight;
            forearmLeft.localPosition = eye + down + pose.WristLeft;
            forearmLeft.localRotation = pose.ArmLeft;
            handLeft.localRotation = pose.HandLeft;
        }

        private static Solved Mix(Solved a, Solved b, float t)
        {
            if (t <= 0f)
            {
                return a;
            }

            return new Solved
            {
                Offset = Vector3.Lerp(a.Offset, b.Offset, t),
                Roll = Quaternion.Slerp(a.Roll, b.Roll, t),
                WristRight = Vector3.Lerp(a.WristRight, b.WristRight, t),
                ArmRight = Quaternion.Slerp(a.ArmRight, b.ArmRight, t),
                HandRight = Quaternion.Slerp(a.HandRight, b.HandRight, t),
                WristLeft = Vector3.Lerp(a.WristLeft, b.WristLeft, t),
                ArmLeft = Quaternion.Slerp(a.ArmLeft, b.ArmLeft, t),
                HandLeft = Quaternion.Slerp(a.HandLeft, b.HandLeft, t),
            };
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

        /// <summary>The whole pose seen in a mirror: the head goes the other way, rolls the other way, the arms swap.</summary>
        private static Pose MirroredPose(Pose pose)
        {
            return new Pose
            {
                headOffset = new Vector3(-pose.headOffset.x, pose.headOffset.y, pose.headOffset.z),
                roll = -pose.roll,
                right = pose.left,
                left = pose.right,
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
