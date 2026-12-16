using System;
using JungleDegree.StudioKit.Rhythm;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>What a player's gesture did, for the hero's move, the popups and the latency's fine tune.</summary>
    public enum ReplyKind : byte
    {
        /// <summary>Answered nothing (no strike near, or a gesture this game does not use).</summary>
        Stray = 0,

        /// <summary>The right answer in the good window: <see cref="FightReply.Verdict"/> is perfect or good.</summary>
        Defence = 1,

        /// <summary>The right answer, but early or late (outside the good window): the strike lands.</summary>
        Off = 2,

        /// <summary>The wrong answer to a strike in its good window (GDD 2.4): the strike lands.</summary>
        Wrong = 3,

        /// <summary>A tap on a beat of the lethargy: a fury blow.</summary>
        Fury = 4,

        /// <summary>A tap in the lethargy too far from a free beat.</summary>
        Blow = 5,

        /// <summary>
        /// A tap or a swipe close to a strike that it could not count for (T25): <see cref="FightReply.Verdict"/> early or
        /// late, or none when the strike was already spent by an earlier attempt. Nothing changes in the fight.
        /// </summary>
        Uncounted = 6,

        /// <summary>
        /// An answer to a feint (the malandro's wind-up that comes undone): the player fell for it and is open to the next
        /// strike. <see cref="FightReply.EventIndex"/> is the feint.
        /// </summary>
        Bitten = 7,
    }

    public readonly struct FightReply
    {
        public FightReply(ReplyKind kind, HitVerdict verdict, int eventIndex, double errorSeconds, int damage)
        {
            Kind = kind;
            Verdict = verdict;
            EventIndex = eventIndex;
            ErrorSeconds = errorSeconds;
            Damage = damage;
        }

        public ReplyKind Kind { get; }

        public HitVerdict Verdict { get; }

        /// <summary>The chart event answered (−1 for none, a fury blow included).</summary>
        public int EventIndex { get; }

        /// <summary>Touch minus the strike (or the fury's beat), seconds: negative is early. 0 when nothing was answered.</summary>
        public double ErrorSeconds { get; }

        /// <summary>Life the fury blow took.</summary>
        public int Damage { get; }

        /// <summary>True when the touch was on time (a defence or a fury blow): its error is the player's timing.</summary>
        public bool IsTimed => Kind == ReplyKind.Defence || Kind == ReplyKind.Fury;
    }

    /// <summary>Things that happen in the fight, in song order, for the director to show and sound.</summary>
    public enum FightNews : byte
    {
        /// <summary>A strike reached its beat and was defended (<see cref="FightNote.Verdict"/> perfect or good).</summary>
        Defended = 0,

        /// <summary>A strike landed (<see cref="FightNote.Amount"/> half hearts).</summary>
        Taken = 1,

        /// <summary>A parry's counter landed on the next beat (<see cref="FightNote.Amount"/> life).</summary>
        Counter = 2,

        /// <summary>The player's window opened: every tap is a blow.</summary>
        FuryBegan = 3,

        /// <summary>The fury ended: the opponent gets its breath back, less <see cref="FightNote.Amount"/> life of exhaustion.</summary>
        FuryEnded = 4,

        /// <summary>The fight is over: a knock-out or a defeat (<see cref="FightScore.End"/> says which).</summary>
        Ended = 5,

        /// <summary>A feint reached its beat and was left alone: the opponent tires.</summary>
        Resisted = 6,

        /// <summary>A feint reached its beat after the player fell for it (the strike it opened is the next <see cref="Taken"/>).</summary>
        Bitten = 7,

        /// <summary>The stamina ran out and every strike already warned was thrown: the opponent staggers and its guard falls.</summary>
        Exhausted = 8,

        /// <summary>The opponent has its breath and its stamina back: it attacks again.</summary>
        Recovered = 9,
    }

    public readonly struct FightNote
    {
        public FightNote(FightNews news, int eventIndex, FightKind kind, HitVerdict verdict, int amount)
        {
            News = news;
            EventIndex = eventIndex;
            Kind = kind;
            Verdict = verdict;
            Amount = amount;
        }

        public FightNews News { get; }

        public int EventIndex { get; }

        public FightKind Kind { get; }

        public HitVerdict Verdict { get; }

        public int Amount { get; }
    }

    /// <summary>One answer that named a strike or a fury beat, for the fight's log (every one, on time or not).</summary>
    public readonly struct FightAnswer
    {
        public FightAnswer(ReplyKind reply, FightKind kind, bool tap, double errorSeconds)
        {
            Reply = reply;
            Kind = kind;
            Tap = tap;
            ErrorSeconds = errorSeconds;
        }

        public ReplyKind Reply { get; }

        /// <summary>The strike answered (the straight for a fury blow).</summary>
        public FightKind Kind { get; }

        /// <summary>True for a tap (judged at its touch), false for a swipe.</summary>
        public bool Tap { get; }

        /// <summary>The answer minus the strike or the fury's beat, seconds (negative: early).</summary>
        public double ErrorSeconds { get; }
    }

    /// <summary>How forgiving the opponent is with the dodges (decision T16, data in the <c>OpponentDefinition</c>).</summary>
    public readonly struct AnswerRules
    {
        public const double MaxSwipeLeadSeconds = 0.12d;

        public AnswerRules(bool dodgeEitherSide, double swipeLeadSeconds)
        {
            if (!(swipeLeadSeconds >= 0d && swipeLeadSeconds <= MaxSwipeLeadSeconds))
            {
                throw new ArgumentOutOfRangeException(nameof(swipeLeadSeconds));
            }

            DodgeEitherSide = dodgeEitherSide;
            SwipeLeadSeconds = swipeLeadSeconds;
        }

        /// <summary>A hook is dodged by a swipe to either side (the side of the swipe is where the hero goes).</summary>
        public bool DodgeEitherSide { get; }

        /// <summary>
        /// A swipe is judged this long after its touch-down: the finger meets the glass before the dodge happens (the kit
        /// measured 90–100 ms from the touch to the swipe distance, T71 of the kit).
        /// </summary>
        public double SwipeLeadSeconds { get; }
    }

    /// <summary>
    /// The fight's rules over a song played in passes (pure logic, decisions T10 and T46): gestures are judged by the kit's <see cref="HitJudge"/>
    /// at the song time of the touch (the touch-down event, rule 8), each strike's outcome is settled once and takes effect
    /// on its beat (or as soon as it is known, if later): a defence tires the opponent and a parry's counter lands on the
    /// next beat; a wrong answer, an early or late one, or none lets the strike land. When a defence spends the opponent's
    /// last stamina a cycle of the fight is planned on the beats ahead (<see cref="FightFlow"/>, T51): exhaustion, the fury (every
    /// tap is a blow, the big ones on the beat) and recovery; a strike is thrown only when its whole warning is. The song loops (<see cref="BeginPass"/>) and only a knock-out or a defeat ends the fight. The errors of every timed touch go to a histogram and a fixed list (the
    /// player's mean and spread, the acceptance of the calibration). No allocation after construction.
    /// </summary>
    public sealed class FightReferee
    {
        public const int NoteCapacity = 64;

        /// <summary>Timed touches and answers kept for the statistics (the fight has no length: past them the log stops).</summary>
        public const int ErrorCapacity = 2048;
        public const int AnswerCapacity = 4096;

        /// <summary>The shortest fury a song may give, beats.</summary>
        public const int MinFuryBeats = 2;

        /// <summary>Beats of a fury when the song has no pause part to give its length (T46).</summary>
        public const int DefaultFuryBeats = 16;

        /// <summary>The strike warning a referee built without one assumes (the opponents' default), beats.</summary>
        public const double DefaultWindUpBeats = 1d;

        /// <summary>The histogram's bins (10 ms) and range (±100 ms): 21 bars on the result screen.</summary>
        public const double HistogramBinSeconds = 0.01d;
        public const double HistogramRangeSeconds = 0.1d;

        private enum Outcome : byte
        {
            Pending = 0,
            Defended = 1,
            Taken = 2,

            /// <summary>Not thrown: its warning did not fit in what was left of the attack.</summary>
            Skipped = 3,
        }

        private readonly BeatMap map;
        private readonly ChartRules rules;
        private readonly HitJudge judge;
        private readonly HitWindows furyWindows;
        private readonly Outcome[] outcomes;
        private readonly HitVerdict[] verdicts;
        private readonly bool[] furyUsed;
        private readonly byte[] furyBlows;
        private readonly int furyBeats;
        private readonly double furyTight;
        private readonly int furyMaxBlows;
        private readonly int[] counterEvents;
        private readonly double[] errors;
        private readonly FightAnswer[] answers;
        private readonly AnswerRules answerRules;
        private double maxHookOuter;
        private int answerCount;
        private readonly FightNote[] notes = new FightNote[NoteCapacity];
        private readonly double secondsPerBeat;
        private readonly int endBeat;
        private readonly int loopStartBeat;
        private readonly int loopBeats;
        private readonly double[] warnedFrom;
        private readonly Func<int, bool> thrown;
        private readonly FightFlow flow = new FightFlow();
        private double begun;
        private double passOpening;
        private double recoveryOpening;
        private double recoveredOpening;
        private double maxGood;
        private int applyNext;
        private int counterHead;
        private int counterCount;
        private int errorCount;
        private int noteHead;
        private int noteCount;
        private bool endNoted;

        /// <param name="map">The song's chart.</param>
        /// <param name="rules">Each kind's gesture and windows (<see cref="FightKinds.Rules"/>).</param>
        /// <param name="tuning">The opponent's numbers.</param>
        /// <param name="furyBeats">Beats a fury lasts (the song's pause part, T46); at least <see cref="MinFuryBeats"/>.</param>
        /// <param name="endBeat">The pass's last beat: the song starts over there (<see cref="PassComplete"/>).</param>
        /// <param name="answerRules">How forgiving the dodges are (default: the side matters, swipes judged at the touch).</param>
        /// <param name="windUpBeats">The opponent's wind-up (0.25 to 2): a strike's warning when <paramref name="warnedFrom"/> is not given.</param>
        /// <param name="loopStartBeat">The beat every pass after the first starts on.</param>
        /// <param name="warnedFrom">The beat each strike's warning begins on (<see cref="RehearsalPlan.WarningStarts"/>); null: its wind-up.</param>
        public FightReferee(BeatMap map, ChartRules rules, FightTuning tuning, int furyBeats, int endBeat,
            AnswerRules answerRules = default, double windUpBeats = DefaultWindUpBeats, int loopStartBeat = 0, double[] warnedFrom = null)
        {
            this.map = map ?? throw new ArgumentNullException(nameof(map));
            this.rules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (rules.KindCount != FightKinds.Count)
            {
                throw new ArgumentException("The rules must give every fight kind.", nameof(rules));
            }

            if (furyBeats < MinFuryBeats || endBeat < MinFuryBeats)
            {
                throw new ArgumentOutOfRangeException(nameof(furyBeats), "The fury and the pass must be at least two beats long.");
            }

            for (int i = 0; i < map.EventCount; i++)
            {
                if (map.Kind(i) >= FightKinds.Count || map.Length(i) != 0)
                {
                    throw new ArgumentException($"Event {i} is not a strike of this game.", nameof(map));
                }
            }

            judge = new HitJudge(map, rules.WindowsByKind());
            furyWindows = rules.Rule((int)FightKind.Straight).Windows;
            for (int k = 0; k < FightKinds.Count; k++)
            {
                maxGood = Math.Max(maxGood, rules.Rule(k).Windows.Good);
                if (FightKinds.IsHook((FightKind)k))
                {
                    maxHookOuter = Math.Max(maxHookOuter, rules.Rule(k).Windows.Outer);
                }
            }

            if (!(windUpBeats >= 0.25d && windUpBeats <= 2d))
            {
                throw new ArgumentOutOfRangeException(nameof(windUpBeats), "The wind-up is a quarter of a beat to two.");
            }

            if (loopStartBeat < 0 || loopStartBeat >= endBeat)
            {
                throw new ArgumentOutOfRangeException(nameof(loopStartBeat), "A pass starts before it ends.");
            }

            this.warnedFrom = warnedFrom ?? FuryPlan.WarningStarts(map, windUpBeats);
            if (this.warnedFrom.Length != map.EventCount)
            {
                throw new ArgumentException("One warning per strike.", nameof(warnedFrom));
            }

            this.loopStartBeat = loopStartBeat;
            loopBeats = endBeat - loopStartBeat;
            thrown = i => outcomes[i] != Outcome.Skipped;
            this.answerRules = answerRules;

            Score = new FightScore(tuning);
            Histogram = new ErrorHistogram(HistogramBinSeconds, HistogramRangeSeconds);
            outcomes = new Outcome[map.EventCount];
            verdicts = new HitVerdict[map.EventCount];
            int longestFury = furyBeats + FuryPlan.SlackBeats(furyBeats);
            furyUsed = new bool[2 * longestFury];
            furyBlows = new byte[longestFury];
            this.furyBeats = furyBeats;
            furyTight = tuning.FuryTightMs * 0.001d;
            furyMaxBlows = tuning.FuryMaxBlowsPerBeat;
            counterEvents = new int[map.EventCount];
            errors = new double[ErrorCapacity];
            answers = new FightAnswer[AnswerCapacity];
            secondsPerBeat = map.SecondsPerTick * map.TicksPerBeat;
            this.endBeat = endBeat;
            Restart();
        }

        public BeatMap Map => map;

        public ChartRules Rules => rules;

        public FightScore Score { get; }

        /// <summary>Errors of the timed touches (10 ms bins, ±100 ms).</summary>
        public ErrorHistogram Histogram { get; }

        public double SecondsPerBeat => secondsPerBeat;

        /// <summary>The pass's last beat.</summary>
        public int EndBeat => endBeat;

        /// <summary>The phases of the fight and the weights of their transitions.</summary>
        public FightFlow Flow => flow;

        /// <summary>First beat of the fury planned or in course (or of the last one), on this pass's beats.</summary>
        public int FuryStartBeat => flow.FuryStart;

        /// <summary>The beat after that fury.</summary>
        public int FuryEndBeat => flow.FuryEnd;

        /// <summary>Furies the opponent has fallen into, this fight.</summary>
        public int FuryEpisodes { get; private set; }

        /// <summary>Times the song went through, counting the one in course.</summary>
        public int Passes { get; private set; }

        /// <summary>True once the pass is over: the director plays the song again and calls <see cref="BeginPass"/>.</summary>
        public bool PassComplete { get; private set; }

        /// <summary>Timed touches so far.</summary>
        public int ErrorCount => errorCount;

        public double ErrorAt(int index) => errors[index];

        /// <summary>Answers that named a strike or a fury beat so far, on time or not (the fight's log).</summary>
        public int AnswerCount => answerCount;

        public FightAnswer AnswerAt(int index) => answers[index];

        /// <summary>The errors of the taps that met a parry or a fury beat (on time, early or late), seconds; returns how many.</summary>
        public int TapErrors(double[] into)
        {
            int count = 0;
            for (int i = 0; i < answerCount && count < into.Length; i++)
            {
                FightAnswer answer = answers[i];
                if (answer.Tap && (answer.Reply == ReplyKind.Defence || answer.Reply == ReplyKind.Off || answer.Reply == ReplyKind.Fury))
                {
                    into[count++] = answer.ErrorSeconds;
                }
            }

            return count;
        }

        /// <summary>Mean of the timed touches' errors, seconds (0 for none).</summary>
        public double MeanError
        {
            get
            {
                double sum = 0d;
                for (int i = 0; i < errorCount; i++)
                {
                    sum += errors[i];
                }

                return errorCount == 0 ? 0d : sum / errorCount;
            }
        }

        /// <summary>Sample standard deviation of the timed touches' errors, seconds (0 below two).</summary>
        public double Spread
        {
            get
            {
                if (errorCount < 2)
                {
                    return 0d;
                }

                double mean = MeanError;
                double sum = 0d;
                for (int i = 0; i < errorCount; i++)
                {
                    double d = errors[i] - mean;
                    sum += d * d;
                }

                return Math.Sqrt(sum / (errorCount - 1));
            }
        }

        /// <summary>The outcome's verdict of a strike: perfect or good once defended, None while open or when it landed.</summary>
        public HitVerdict VerdictOf(int eventIndex) => verdicts[eventIndex];

        /// <summary>True once the strike landed on the hero.</summary>
        public bool Landed(int eventIndex) => outcomes[eventIndex] == Outcome.Taken;

        /// <summary>Song beat of a strike.</summary>
        public double BeatOf(int eventIndex) => map.Beat(eventIndex);

        public int EventCount => map.EventCount;

        public FightKind KindOf(int eventIndex) => (FightKind)map.Kind(eventIndex);

        /// <summary>True while a tap is a fury blow: from a little before the fury's first beat to as much before its end.</summary>
        public bool InFury(double beat) => Score.Lethargic && beat >= flow.FuryStart - FightFlow.EarlyBeats
            && beat < flow.FuryEnd - FightFlow.EarlyBeats;

        /// <summary>True when the strike is not thrown in this pass (its warning does not fit), so it is not warned or drawn either.</summary>
        public bool HeldBack(int eventIndex) => outcomes[eventIndex] == Outcome.Skipped;

        /// <summary>
        /// True when the strike belongs to the first phrase after a transition (the turn of a pass, a resume, a recovery): it is
        /// warned in full, whatever the opponent's rule leaves out of its phrase (T51; D9 rules the others).
        /// </summary>
        public bool Opening(int eventIndex) => warnedFrom[eventIndex] == passOpening
            || warnedFrom[eventIndex] == recoveryOpening || warnedFrom[eventIndex] == recoveredOpening;

        /// <summary>True when the next pass will throw this strike as far as it is known now: its warning may be scheduled before the turn.</summary>
        public bool ThrownNextPass(int eventIndex) => warnedFrom[eventIndex] >= loopStartBeat
            && (!flow.Planned || flow.RecoveryEnd <= warnedFrom[eventIndex] + loopBeats
                || flow.ExhaustionStart > map.Beat(eventIndex) + loopBeats);

        /// <summary>A warning of this strike was scheduled: whatever comes, the strike is thrown.</summary>
        public void Commit(int eventIndex, bool nextPass = false) =>
            begun = Math.Max(begun, warnedFrom[eventIndex] + (nextPass ? loopBeats : 0));

        /// <summary>Everything back to the start of a new fight.</summary>
        public void Restart()
        {
            Score.Reset();
            Histogram.Clear();
            errorCount = noteHead = noteCount = answerCount = 0;
            FuryEpisodes = 0;
            Passes = 0;
            endNoted = false;
            flow.Reset();
            begun = double.NegativeInfinity;
            StartPass(0d, double.NegativeInfinity);
        }

        /// <summary>
        /// The song starts over on the loop's first beat (the next pass of the same fight): every strike is pending again and what
        /// the score, the histogram and the log hold stays; a cycle that crosses the turn goes on. A strike whose warning
        /// would start before the pass does is held back, and the first phrase is warned in full. Strikes still open from
        /// the pass that ended are settled first (<see cref="Update"/> does it before it says <see cref="PassComplete"/>).
        /// </summary>
        public void BeginPass()
        {
            flow.Fold(loopBeats);
            begun -= loopBeats;
            StartPass(loopStartBeat, loopStartBeat > 0 ? loopStartBeat : double.NegativeInfinity);
        }

        /// <summary>
        /// The song goes on from a beat already heard (the end of a pause): what took effect does not happen again and a strike
        /// whose warning is not heard whole from there is held back.
        /// </summary>
        public void Resume(double fromBeat)
        {
            for (int i = 0; i < applyNext; i++)
            {
                if (map.Beat(i) >= fromBeat)
                {
                    outcomes[i] = Outcome.Skipped;
                }
            }

            judge.Restart(fromBeat * secondsPerBeat);
            Hold(fromBeat);
            passOpening = FirstWarning(fromBeat);
        }

        private void StartPass(double startBeat, double warnedSince)
        {
            Array.Clear(outcomes, 0, outcomes.Length);
            Array.Clear(verdicts, 0, verdicts.Length);
            applyNext = counterHead = counterCount = 0;
            judge.Restart(startBeat * secondsPerBeat);
            Hold(warnedSince);
            passOpening = Passes > 0 ? FirstWarning(warnedSince) : double.NaN;
            recoveredOpening = double.NaN;
            PassComplete = false;
            Passes++;
        }

        // A strike is thrown only when its whole warning is: from the beat the song starts on and, when a cycle is planned,
        // out of the exhaustion, the fury and the recovery.
        private void Hold(double warnedSince)
        {
            for (int i = 0; i < outcomes.Length; i++)
            {
                bool cut = flow.Planned && map.Beat(i) >= flow.ExhaustionStart && warnedFrom[i] < flow.RecoveryEnd;
                if (outcomes[i] == Outcome.Pending && (cut || warnedFrom[i] < warnedSince))
                {
                    outcomes[i] = Outcome.Skipped;
                }
            }

            recoveryOpening = flow.Planned ? FirstWarning(flow.RecoveryEnd) : double.NaN;
        }

        private double FirstWarning(double since)
        {
            double first = double.NaN;
            for (int i = 0; i < outcomes.Length; i++)
            {
                if (outcomes[i] == Outcome.Pending && warnedFrom[i] >= since && !(warnedFrom[i] >= first))
                {
                    first = warnedFrom[i];
                }
            }

            return first;
        }

        /// <summary>How far from a strike a touch that counted for nothing is still told why, beats.</summary>
        public const double UncountedReachBeats = 1d;

        /// <summary>A recognized gesture (tap, swipe or hold start), at the song time of its touch.</summary>
        public FightReply Answer(GestureEvent gesture, double songSeconds)
        {
            if (Score.IsOver || double.IsNaN(songSeconds) || double.IsInfinity(songSeconds))
            {
                return default;
            }

            bool tap = gesture.Kind == GestureKind.Tap;
            double beat = songSeconds / secondsPerBeat;
            AdvanceFlow(beat);
            if (tap && InFury(beat))
            {
                return Logged(FuryTap(songSeconds, beat), FightKind.Straight, true);
            }

            int kind = rules.KindOf(gesture);
            if (kind == (int)FightKind.Feint)
            {
                // The feint's chart gesture (the hold) is never asked of the player; it only keeps the kit's rules whole.
                kind = -1;
            }

            if (gesture.Kind == GestureKind.Swipe)
            {
                songSeconds += answerRules.SwipeLeadSeconds;
                if (kind >= 0 && answerRules.DodgeEitherSide && FightKinds.IsHook((FightKind)kind))
                {
                    kind = NearestOpenHook(kind, songSeconds);
                }
            }

            FightReply reply = kind < 0 ? Wrong(songSeconds) : Judge(kind, songSeconds);
            if (reply.Kind == ReplyKind.Stray && (tap || gesture.Kind == GestureKind.Swipe))
            {
                reply = Uncounted(songSeconds);
            }

            return Logged(reply, reply.EventIndex >= 0 ? KindOf(reply.EventIndex) : FightKind.Straight, tap);
        }

        /// <summary>An answer of a kind at a song time (what a gesture of that kind does; the autoplay calls it directly).</summary>
        public FightReply Answer(int kind, double songSeconds)
        {
            if (!double.IsNaN(songSeconds) && !double.IsInfinity(songSeconds))
            {
                AdvanceFlow(songSeconds / secondsPerBeat);
            }

            FightReply reply = Judge(kind, songSeconds);
            return Logged(reply, reply.EventIndex >= 0 ? KindOf(reply.EventIndex) : FightKind.Straight, kind == (int)FightKind.Straight);
        }

        private FightReply Judge(int kind, double songSeconds)
        {
            if (Score.IsOver)
            {
                return default;
            }

            if (kind == (int)FightKind.Feint)
            {
                // There is no answer to a feint: any gesture on one is falling for it.
                return Wrong(songSeconds);
            }

            if (kind == (int)FightKind.Straight && InFury(songSeconds / secondsPerBeat))
            {
                return FuryTap(songSeconds, songSeconds / secondsPerBeat);
            }

            HitResult result = judge.Judge(songSeconds, kind);
            if (result.Verdict == HitVerdict.None)
            {
                return Wrong(songSeconds);
            }

            int index = result.EventIndex;
            if (outcomes[index] != Outcome.Pending)
            {
                // Spoiled by a wrong answer before: it lands whatever comes after.
                return new FightReply(ReplyKind.Stray, HitVerdict.None, -1, 0d, 0);
            }

            if (result.IsHit)
            {
                outcomes[index] = Outcome.Defended;
                verdicts[index] = result.Verdict;
                AddError(result.ErrorSeconds);
                return new FightReply(ReplyKind.Defence, result.Verdict, index, result.ErrorSeconds, 0);
            }

            outcomes[index] = Outcome.Taken;
            return new FightReply(ReplyKind.Off, result.Verdict, index, result.ErrorSeconds, 0);
        }

        // Why a touch counted for nothing, told by the nearest strike: still to come (early), already landed (late) or spent
        // by an earlier attempt while the touch was inside its windows. A defended one needs no word.
        private FightReply Uncounted(double songSeconds)
        {
            int best = -1;
            double bestDistance = UncountedReachBeats * secondsPerBeat;
            for (int i = 0; i < outcomes.Length; i++)
            {
                double distance = Math.Abs(songSeconds - map.Seconds(i));
                if (distance <= bestDistance && map.Kind(i) != (byte)FightKind.Feint)
                {
                    best = i;
                    bestDistance = distance;
                }
            }

            if (best < 0 || outcomes[best] == Outcome.Defended || outcomes[best] == Outcome.Skipped)
            {
                return new FightReply(ReplyKind.Stray, HitVerdict.None, -1, 0d, 0);
            }

            double error = songSeconds - map.Seconds(best);
            HitVerdict verdict = outcomes[best] == Outcome.Taken && bestDistance <= rules.Rule(map.Kind(best)).Windows.Outer
                ? HitVerdict.None
                : error < 0d ? HitVerdict.Early : HitVerdict.Late;
            return new FightReply(ReplyKind.Uncounted, verdict, best, error, 0);
        }

        /// <summary>The hook nearest to a swipe among the open ones in reach (either side dodges it); the swipe's own kind when none.</summary>
        private int NearestOpenHook(int kind, double songSeconds)
        {
            int best = kind;
            double bestDistance = double.MaxValue;
            for (int i = judge.FirstOpenEvent; i < outcomes.Length; i++)
            {
                double error = songSeconds - map.Seconds(i);
                if (error < -maxHookOuter)
                {
                    break;
                }

                double distance = Math.Abs(error);
                var eventKind = (FightKind)map.Kind(i);
                if (outcomes[i] == Outcome.Pending && FightKinds.IsHook(eventKind) && distance <= rules.Rule((int)eventKind).Windows.Outer
                    && distance < bestDistance)
                {
                    best = (int)eventKind;
                    bestDistance = distance;
                }
            }

            return best;
        }

        private FightReply Logged(FightReply reply, FightKind kind, bool tap)
        {
            bool named = reply.EventIndex >= 0 || reply.Kind == ReplyKind.Fury;
            if (named && answerCount < answers.Length)
            {
                answers[answerCount++] = new FightAnswer(reply.Kind, kind, tap, reply.ErrorSeconds);
            }

            return reply;
        }

        /// <summary>
        /// Once per frame with the song time heard now: strikes past their window land, outcomes take effect on their beats,
        /// counters land, the phases follow one another, the pass ends. What happened waits in <see cref="TryTakeNote"/>.
        /// </summary>
        /// <param name="songSeconds">The song time heard now.</param>
        /// <param name="openTouchSeconds">
        /// The song time of a touch still on the glass (<see cref="OpenTouch"/>): no strike whose window was open then is
        /// called a miss before the gesture is known (T25). NaN for none.
        /// </param>
        public void Update(double songSeconds, double openTouchSeconds = double.NaN)
        {
            if (double.IsNaN(songSeconds) || double.IsInfinity(songSeconds))
            {
                return;
            }

            double missUntil = openTouchSeconds < songSeconds ? openTouchSeconds : songSeconds;
            while (judge.TryNextMiss(missUntil, out HitResult miss))
            {
                if (outcomes[miss.EventIndex] == Outcome.Pending)
                {
                    // A strike left unanswered lands; a feint left alone is resisted.
                    bool feint = KindOf(miss.EventIndex) == FightKind.Feint;
                    outcomes[miss.EventIndex] = feint ? Outcome.Defended : Outcome.Taken;
                    if (feint)
                    {
                        verdicts[miss.EventIndex] = HitVerdict.Good;
                    }
                }
            }

            double beat = songSeconds / secondsPerBeat;
            while (!Score.IsOver && applyNext < outcomes.Length && map.Beat(applyNext) <= beat && outcomes[applyNext] != Outcome.Pending)
            {
                Apply(applyNext);
                applyNext++;
            }

            while (!Score.IsOver && counterCount > 0 && map.Beat(counterEvents[counterHead]) + 1d <= beat)
            {
                int index = counterEvents[counterHead];
                counterHead = (counterHead + 1) % counterEvents.Length;
                counterCount--;
                int damage = Score.Counter(verdicts[index] == HitVerdict.Perfect);
                Note(FightNews.Counter, index, verdicts[index], damage);
            }

            AdvanceFlow(beat);
            if (Score.IsOver && !endNoted)
            {
                endNoted = true;
                Note(FightNews.Ended, -1, HitVerdict.None, (int)Score.End);
            }

            if (!Score.IsOver && beat >= endBeat)
            {
                PassComplete = true;
            }
        }

        // The stamina spent plans the cycle at once, on the beats ahead; each phase then takes effect when its beat comes.
        private void AdvanceFlow(double beat)
        {
            if (!Score.IsOver && !flow.Planned && Score.OpponentStamina == 0 && beat >= 0d)
            {
                PlanCycle(beat);
            }

            while (!Score.IsOver && flow.Advance(beat))
            {
                EnterPhase();
            }
        }

        private void PlanCycle(double beat)
        {
            FightTuning tuning = Score.Tuning;
            int exhaustion = FuryPlan.EarliestStart(map, warnedFrom, thrown, beat, Math.Max(beat, begun), loopStartBeat, endBeat);
            int fury = exhaustion + tuning.SlumpBeats;
            int end = FuryPlan.End(warnedFrom, fury, furyBeats, tuning.RecoveryBeats, loopStartBeat, endBeat);
            flow.Plan(exhaustion, fury, end, end + tuning.RecoveryBeats);
            Hold(double.NegativeInfinity);
        }

        private void EnterPhase()
        {
            switch (flow.Phase)
            {
                case FightPhase.Exhaustion:
                    Note(FightNews.Exhausted, -1, HitVerdict.None, 0);
                    break;
                case FightPhase.Fury:
                    FuryEpisodes++;
                    Array.Clear(furyUsed, 0, furyUsed.Length);
                    Array.Clear(furyBlows, 0, furyBlows.Length);
                    Score.BeginFury();
                    Note(FightNews.FuryBegan, -1, HitVerdict.None, FuryEpisodes);
                    break;
                case FightPhase.Recovery:
                    Note(FightNews.FuryEnded, -1, HitVerdict.None, Score.EndFury());
                    break;
                default:
                    recoveredOpening = recoveryOpening; // the next cycle may be planned before this phrase is over
                    Score.Recover();
                    Note(FightNews.Recovered, -1, HitVerdict.None, 0);
                    break;
            }
        }

        /// <summary>The oldest thing that happened and was not taken yet.</summary>
        public bool TryTakeNote(out FightNote note)
        {
            if (noteCount == 0)
            {
                note = default;
                return false;
            }

            note = notes[noteHead];
            noteHead = (noteHead + 1) % NoteCapacity;
            noteCount--;
            return true;
        }

        private void Apply(int index)
        {
            FightKind kind = KindOf(index);
            if (outcomes[index] == Outcome.Skipped)
            {
                return; // never thrown
            }

            if (kind == FightKind.Feint)
            {
                // Left alone it tires the opponent like a dodge; bitten it costs no heart, only the strike it opens.
                if (outcomes[index] == Outcome.Defended)
                {
                    Score.Defend(kind, false);
                    Note(FightNews.Resisted, index, HitVerdict.Good, 0);
                }
                else
                {
                    Note(FightNews.Bitten, index, HitVerdict.Miss, 0);
                }
            }
            else if (outcomes[index] == Outcome.Defended)
            {
                Score.Defend(kind, verdicts[index] == HitVerdict.Perfect);
                if (FightKinds.IsParry(kind))
                {
                    counterEvents[(counterHead + counterCount) % counterEvents.Length] = index;
                    counterCount++;
                }

                Note(FightNews.Defended, index, verdicts[index], 0);
            }
            else
            {
                int taken = Score.Take();
                Note(FightNews.Taken, index, HitVerdict.Miss, taken);
            }
        }

        /// <summary>A wrong answer spoils the nearest open strike whose good window holds it; otherwise it is a stray.</summary>
        private FightReply Wrong(double songSeconds)
        {
            int best = -1;
            double bestDistance = double.MaxValue;
            for (int i = judge.FirstOpenEvent; i < outcomes.Length; i++)
            {
                double error = songSeconds - map.Seconds(i);
                if (error < -maxGood)
                {
                    break;
                }

                double distance = Math.Abs(error);
                if (outcomes[i] == Outcome.Pending && distance <= rules.Rule(map.Kind(i)).Windows.Good && distance < bestDistance)
                {
                    best = i;
                    bestDistance = distance;
                }
            }

            if (best < 0)
            {
                return new FightReply(ReplyKind.Stray, HitVerdict.None, -1, 0d, 0);
            }

            outcomes[best] = Outcome.Taken;
            if (KindOf(best) == FightKind.Feint)
            {
                OpenNextStrike(best);
                return new FightReply(ReplyKind.Bitten, HitVerdict.None, best, songSeconds - map.Seconds(best), 0);
            }

            return new FightReply(ReplyKind.Wrong, HitVerdict.None, best, songSeconds - map.Seconds(best), 0);
        }

        // Whoever fell for a feint is open: the next strike within FightKinds.OpenBeats lands whatever the player does.
        private void OpenNextStrike(int feint)
        {
            double limit = map.Beat(feint) + FightKinds.OpenBeats;
            for (int i = feint + 1; i < outcomes.Length && map.Beat(i) <= limit; i++)
            {
                if (KindOf(i) != FightKind.Feint)
                {
                    if (outcomes[i] == Outcome.Pending)
                    {
                        outcomes[i] = Outcome.Taken;
                    }

                    return;
                }
            }
        }

        /// <summary>
        /// Free-tap fury: every tap in the fury is a blow. One that meets an unused beat or half beat inside the tight window
        /// lands "em cheio" (timed, twice the damage, feeds the calibration); the others are loose blows. Past the per-beat
        /// cap a blow takes no life but still sounds and shows.
        /// </summary>
        private FightReply FuryTap(double songSeconds, double beat)
        {
            long half = (long)Math.Floor(beat * 2d + 0.5d);
            double error = songSeconds - half * 0.5d * secondsPerBeat;
            long slot = half - 2L * flow.FuryStart;
            long beatSlot = slot >> 1;
            bool inFury = beatSlot >= 0 && beatSlot < furyBlows.Length;
            if (inFury && !furyUsed[slot] && Math.Abs(error) <= furyTight)
            {
                furyUsed[slot] = true;
                if (furyBlows[beatSlot] < byte.MaxValue)
                {
                    furyBlows[beatSlot]++;
                }

                AddError(error);
                return Blown(ReplyKind.Fury, HitVerdict.Perfect, error, Score.Fury(true));
            }

            int damage = 0;
            if (inFury && furyBlows[beatSlot] < furyMaxBlows)
            {
                furyBlows[beatSlot]++;
                damage = Score.Fury(false);
            }

            return Blown(ReplyKind.Blow, HitVerdict.None, error, damage);
        }

        private FightReply Blown(ReplyKind kind, HitVerdict verdict, double error, int damage)
        {
            if (Score.IsOver && !endNoted)
            {
                endNoted = true;
                Note(FightNews.Ended, -1, HitVerdict.None, (int)Score.End);
            }

            return new FightReply(kind, verdict, -1, error, damage);
        }

        private void AddError(double errorSeconds)
        {
            Histogram.Add(errorSeconds);
            if (errorCount < errors.Length)
            {
                errors[errorCount++] = errorSeconds;
            }
        }

        private void Note(FightNews news, int eventIndex, HitVerdict verdict, int amount)
        {
            if (noteCount == NoteCapacity)
            {
                return;
            }

            FightKind kind = eventIndex >= 0 ? KindOf(eventIndex) : FightKind.Straight;
            notes[(noteHead + noteCount) % NoteCapacity] = new FightNote(news, eventIndex, kind, verdict, amount);
            noteCount++;
        }
    }
}
