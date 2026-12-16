namespace JungleDegree.BlowsPerMinute
{
    /// <summary>Where the fight's pause is (L.7d): not paused, the pause page, or the "leave the fight?" confirmation.</summary>
    public enum PauseStep : byte
    {
        Running,
        Paused,
        Confirming,
    }

    /// <summary>
    /// The pause of a fight as a small state machine (L.7d, T49): the pause button opens the pause page; from there the player
    /// resumes or asks to leave, and leaving is only done after a second, separate confirmation, so a stray tap cannot throw
    /// a fight away. Pure logic, no engine: the director holds the music and shows the pages for each step it returns true for.
    /// </summary>
    public sealed class PauseFlow
    {
        public PauseStep Step { get; private set; }

        public bool IsPaused => Step != PauseStep.Running;

        /// <summary>Opens the pause page; false when it is already open.</summary>
        public bool Pause()
        {
            if (Step != PauseStep.Running)
            {
                return false;
            }

            Step = PauseStep.Paused;
            return true;
        }

        /// <summary>Closes the pause page and goes back to the fight; false unless the page was open.</summary>
        public bool Resume()
        {
            if (Step != PauseStep.Paused)
            {
                return false;
            }

            Step = PauseStep.Running;
            return true;
        }

        /// <summary>From the pause page to the confirmation; false from anywhere else.</summary>
        public bool AskToLeave()
        {
            if (Step != PauseStep.Paused)
            {
                return false;
            }

            Step = PauseStep.Confirming;
            return true;
        }

        /// <summary>From the confirmation back to the pause page; false from anywhere else.</summary>
        public bool Stay()
        {
            if (Step != PauseStep.Confirming)
            {
                return false;
            }

            Step = PauseStep.Paused;
            return true;
        }

        /// <summary>The confirmed leave: only from the confirmation; the fight is over for the player and pays nothing.</summary>
        public bool Leave()
        {
            if (Step != PauseStep.Confirming)
            {
                return false;
            }

            Step = PauseStep.Running;
            return true;
        }

        /// <summary>Back to not paused, whatever the step (a new fight begins).</summary>
        public void Reset() => Step = PauseStep.Running;
    }
}
