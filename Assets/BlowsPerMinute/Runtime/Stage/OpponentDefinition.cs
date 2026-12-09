using System;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// One opponent as data (rule 11): its name on the HUD, the eye colours (cold in guard, hot in the wind-up), how long
    /// before the hit the wind-up starts, and its three poses: guard, wind-up and strike. A pose is where the figure stands
    /// (metres from the ring's centre toward its corner, along +Z) and one local rotation per moving piece of its rig, in
    /// the order of <see cref="MovingPieces"/>. The Editor writes the poses from the model script's rig
    /// (Tools/blender/rebite.py); the fight's windows, damage and stamina join this asset in the playable slice (L.3).
    /// </summary>
    [CreateAssetMenu(menuName = "BlowsPerMinute/Opponent", fileName = "Opponent")]
    public sealed class OpponentDefinition : ScriptableObject
    {
        [Serializable]
        public struct Pose
        {
            [Tooltip("Metres from the ring's centre to where the figure stands (the strike lunges toward the hero).")]
            public float standAt;
            [Tooltip("Local rotation of each moving piece, in the order of the moving pieces.")]
            public Quaternion[] rotations;
        }

        [SerializeField] private string displayName = "";
        [SerializeField] private Color eyeIdle = new Color32(0x7F, 0xD3, 0xEE, 0xFF);
        [SerializeField] private Color eyeHot = new Color32(0xFF, 0xC8, 0x3A, 0xFF);
        [Tooltip("Beats between the start of the wind-up and the hit (how early the opponent shows the strike).")]
        [SerializeField, Range(0.25f, 2f)] private float windUpBeats = 1f;
        [Tooltip("Names of the rig's moving pieces, in the order of every pose's rotations.")]
        [SerializeField] private string[] movingPieces = Array.Empty<string>();
        [SerializeField] private Pose guard;
        [SerializeField] private Pose windUp;
        [SerializeField] private Pose strike;

        public string DisplayName => displayName;
        public Color EyeIdle => eyeIdle;
        public Color EyeHot => eyeHot;
        public float WindUpBeats => windUpBeats;
        public string[] MovingPieces => movingPieces;
        public Pose Guard => guard;
        public Pose WindUp => windUp;
        public Pose Strike => strike;

        /// <summary>Fills the asset (the Editor's builder; nothing calls it at run time).</summary>
        public void Set(string name, string[] pieces, Pose guardPose, Pose windUpPose, Pose strikePose)
        {
            displayName = name;
            movingPieces = pieces;
            guard = guardPose;
            windUp = windUpPose;
            strike = strikePose;
        }

        /// <summary>Null when the data can drive a rig, otherwise what is wrong.</summary>
        public string Validate()
        {
            if (string.IsNullOrWhiteSpace(displayName))
            {
                return "no name";
            }

            if (movingPieces == null || movingPieces.Length == 0)
            {
                return "no moving pieces";
            }

            foreach (Pose pose in new[] { guard, windUp, strike })
            {
                if (pose.rotations == null || pose.rotations.Length != movingPieces.Length)
                {
                    return "a pose does not have one rotation per moving piece";
                }

                foreach (Quaternion q in pose.rotations)
                {
                    float norm = q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w;
                    if (float.IsNaN(norm) || Mathf.Abs(norm - 1f) > 1e-3f)
                    {
                        return "a pose rotation is not a unit quaternion";
                    }
                }

                if (float.IsNaN(pose.standAt) || pose.standAt < 0f || pose.standAt > 3f)
                {
                    return "a pose stands outside the ring";
                }
            }

            return null;
        }
    }
}
