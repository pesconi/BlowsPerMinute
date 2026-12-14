using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The finger on the glass whose gesture is not known yet (decision T25). A tap is only known when the finger lifts and a
    /// swipe when it has moved far enough, but both are judged at the touch-down: until then the referee must not call a
    /// strike that touch could still answer. Fed with every gesture event; bounded by the recognizer's hold time, after
    /// which every touch has said what it is. No allocation.
    /// </summary>
    public struct OpenTouch
    {
        private double downTime;

        /// <summary>True while a touch came down and was not recognized yet.</summary>
        public bool IsOpen { get; private set; }

        /// <summary>System seconds of the open touch's down event.</summary>
        public double DownTime => downTime;

        /// <summary>One gesture event of the recognizer, in order.</summary>
        public void Take(GestureEvent gesture)
        {
            IsOpen = gesture.Kind == GestureKind.Press;
            downTime = gesture.Time;
        }

        /// <summary>The touch was lost without a gesture (the app paused, the fight restarted).</summary>
        public void Clear()
        {
            IsOpen = false;
        }
    }
}
