using System;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>An opponent's fight numbers (GDD 3.5 and 4.2), copied out of its definition for the pure logic.</summary>
    public readonly struct FightTuning
    {
        public FightTuning(int strikeDamage, int life, int stamina, int staminaPerDodge, int staminaPerParry, int counterDamage,
            int counterDamagePerfect, int furyDamage, int furyDamagePerfect, int furyTightMs = 60, int furyMaxBlowsPerBeat = 4, int furyExhaustion = DefaultFuryExhaustion,
            int slumpBeats = DefaultSlumpBeats, int recoveryBeats = DefaultRecoveryBeats)
        {
            StrikeDamage = strikeDamage;
            Life = life;
            Stamina = stamina;
            StaminaPerDodge = staminaPerDodge;
            StaminaPerParry = staminaPerParry;
            CounterDamage = counterDamage;
            CounterDamagePerfect = counterDamagePerfect;
            FuryDamage = furyDamage;
            FuryDamagePerfect = furyDamagePerfect;
            FuryTightMs = furyTightMs;
            FuryMaxBlowsPerBeat = furyMaxBlowsPerBeat;
            FuryExhaustion = furyExhaustion;
            SlumpBeats = slumpBeats;
            RecoveryBeats = recoveryBeats;
        }

        /// <summary>The exhaustion an old definition (without the number) gets, life.</summary>
        public const int DefaultFuryExhaustion = 6;

        /// <summary>The exhaustion before the fury and the recovery after it when nothing says otherwise (T51), beats: a bar each.</summary>
        public const int DefaultSlumpBeats = 4;
        public const int DefaultRecoveryBeats = 4;
        public const int MaxTransitionBeats = 8;

        /// <summary>Half hearts a strike that lands takes from the hero.</summary>
        public int StrikeDamage { get; }

        public int Life { get; }

        public int Stamina { get; }

        public int StaminaPerDodge { get; }

        public int StaminaPerParry { get; }

        public int CounterDamage { get; }

        public int CounterDamagePerfect { get; }

        public int FuryDamage { get; }

        public int FuryDamagePerfect { get; }

        /// <summary>Half window, milliseconds, around a beat or half beat inside which a fury blow lands "em cheio".</summary>
        public int FuryTightMs { get; }

        /// <summary>Most blows per beat that still take life; the ones past it only sound and show.</summary>
        public int FuryMaxBlowsPerBeat { get; }

        /// <summary>
        /// Life the opponent loses when its fury ends, whatever the player did in it (T46): it is what makes a fight that only
        /// defends end too, in a number of passes the data bounds.
        /// </summary>
        public int FuryExhaustion { get; }

        /// <summary>Beats it takes to get its breath back after the fury (T51); no strike is warned or thrown until they are over.</summary>
        public int RecoveryBeats { get; }

        /// <summary>Beats the opponent takes to fall from its guard into the fury: time to see the first blows come up the trail.</summary>
        public int SlumpBeats { get; }

        /// <summary>The same fight with the opponent's life at <paramref name="percent"/> of it (the ladder's tiers, T43).</summary>
        public FightTuning WithLifePercent(int percent) => new FightTuning(StrikeDamage, Math.Max(1, Life * percent / 100), Stamina,
            StaminaPerDodge, StaminaPerParry, CounterDamage, CounterDamagePerfect, FuryDamage, FuryDamagePerfect, FuryTightMs,
            FuryMaxBlowsPerBeat, FuryExhaustion, SlumpBeats, RecoveryBeats);

        /// <summary>Null when the numbers make a fight, otherwise what is wrong.</summary>
        public string Validate()
        {
            if (StrikeDamage < 1 || StrikeDamage > FightScore.HeroHalfHearts)
            {
                return "a strike must take 1 to 8 half hearts";
            }

            if (Life < 1 || Stamina < 1)
            {
                return "life and stamina must be positive";
            }

            if (StaminaPerDodge < 0 || StaminaPerParry < 0 || CounterDamage < 0 || FuryDamage < 0
                || CounterDamagePerfect < CounterDamage || FuryDamagePerfect < FuryDamage || FuryTightMs < 1 || FuryMaxBlowsPerBeat < 1 || FuryExhaustion < 1)
            {
                return "costs and damages must be positive, the perfect ones at least the good ones, the fury's exhaustion at least 1";
            }

            if (SlumpBeats < 1 || SlumpBeats > MaxTransitionBeats || RecoveryBeats < 1 || RecoveryBeats > MaxTransitionBeats)
            {
                return "the exhaustion and the recovery must be 1 to 8 beats";
            }

            return null;
        }
    }

    /// <summary>How a fight ended (GDD 3.6).</summary>
    public enum FightEnd : byte
    {
        None = 0,

        /// <summary>The opponent's life reached zero: victory, one to three stars by the hearts left (T46: the only victory).</summary>
        KnockOut = 1,

        /// <summary>The hero's hearts reached zero.</summary>
        Defeat = 3,
    }

    /// <summary>
    /// The fight's score (GDD 3.5 and 3.6, T46): the hero's hearts, the opponent's life and stamina, fury and how it ends
    /// (only a knock-out or a defeat). Every defence tires the opponent; a parry's counter and every fury blow take its life;
    /// a strike that lands takes the hero's hearts. Stamina spent makes the opponent lethargic, in its fury (the hero strikes
    /// on every beat); the stamina comes back with the recovery after it (<see cref="Recover"/>). Pure arithmetic, no allocation.
    /// </summary>
    public sealed class FightScore
    {
        /// <summary>Four hearts on the HUD, in halves.</summary>
        public const int HeroHalfHearts = 8;

        /// <summary>Hearts left (in halves) at the knock-out for the third star, and for the second.</summary>
        public const int ThreeStarHearts = 6;
        public const int TwoStarHearts = 3;

        private readonly FightTuning tuning;

        public FightScore(FightTuning tuning)
        {
            string problem = tuning.Validate();
            if (problem != null)
            {
                throw new ArgumentException(problem, nameof(tuning));
            }

            this.tuning = tuning;
            Reset();
        }

        public FightTuning Tuning => tuning;

        public int HeroLife { get; private set; }

        public int OpponentLife { get; private set; }

        public int OpponentStamina { get; private set; }

        public bool Lethargic { get; private set; }

        public FightEnd End { get; private set; }

        public bool IsOver => End != FightEnd.None;

        public int Defences { get; private set; }

        public int PerfectDefences { get; private set; }

        public int StrikesTaken { get; private set; }

        public int Counters { get; private set; }

        public int FuryBlows { get; private set; }

        public float HeroFraction => (float)HeroLife / HeroHalfHearts;

        public float LifeFraction => (float)OpponentLife / tuning.Life;

        public float StaminaFraction => (float)OpponentStamina / tuning.Stamina;

        public void Reset()
        {
            HeroLife = HeroHalfHearts;
            OpponentLife = tuning.Life;
            OpponentStamina = tuning.Stamina;
            Lethargic = false;
            End = FightEnd.None;
            Defences = PerfectDefences = StrikesTaken = Counters = FuryBlows = 0;
        }

        /// <summary>A strike dodged or parried in time: the opponent tires.</summary>
        public void Defend(FightKind kind, bool perfect)
        {
            if (IsOver)
            {
                return;
            }

            Defences++;
            if (perfect)
            {
                PerfectDefences++;
            }

            int cost = FightKinds.IsParry(kind) ? tuning.StaminaPerParry : tuning.StaminaPerDodge;
            OpponentStamina = Math.Max(0, OpponentStamina - cost);
        }

        /// <summary>A strike landed on the hero; returns the half hearts it took.</summary>
        public int Take()
        {
            if (IsOver)
            {
                return 0;
            }

            StrikesTaken++;
            int taken = Math.Min(HeroLife, tuning.StrikeDamage);
            HeroLife -= taken;
            if (HeroLife == 0)
            {
                End = FightEnd.Defeat;
            }

            return taken;
        }

        /// <summary>The counter of a parry lands; returns the life it took.</summary>
        public int Counter(bool perfect)
        {
            if (IsOver)
            {
                return 0;
            }

            Counters++;
            return Hurt(perfect ? tuning.CounterDamagePerfect : tuning.CounterDamage);
        }

        /// <summary>A fury blow in the lethargy ("em cheio" when <paramref name="perfect"/>); returns the life it took (0 when the opponent is not lethargic).</summary>
        public int Fury(bool perfect)
        {
            if (IsOver || !Lethargic)
            {
                return 0;
            }

            FuryBlows++;
            return Hurt(perfect ? tuning.FuryDamagePerfect : tuning.FuryDamage);
        }

        /// <summary>The stamina is spent: the opponent falls into its fury (nothing when the fight is over or it is there already).</summary>
        public void BeginFury()
        {
            Lethargic = !IsOver;
        }

        /// <summary>The opponent has its breath back: the stamina is whole again.</summary>
        public void Recover() => OpponentStamina = tuning.Stamina;

        /// <summary>
        /// The fury ends: the opponent loses the exhaustion's life (it can be the knock-out).
        /// Returns that life; 0 when the opponent was not in its fury.
        /// </summary>
        public int EndFury()
        {
            if (!Lethargic)
            {
                return 0;
            }

            Lethargic = false;
            return IsOver ? 0 : Hurt(tuning.FuryExhaustion);
        }

        /// <summary>Stars of the fight (GDD 3.6, T46): none for a defeat, by the hearts left for a knock-out.</summary>
        public int Stars()
        {
            if (End != FightEnd.KnockOut)
            {
                return 0;
            }

            return HeroLife >= ThreeStarHearts ? 3 : HeroLife >= TwoStarHearts ? 2 : 1;
        }

        private int Hurt(int damage)
        {
            int taken = Math.Min(OpponentLife, damage);
            OpponentLife -= taken;
            if (OpponentLife == 0)
            {
                End = FightEnd.KnockOut;
            }

            return taken;
        }
    }
}
