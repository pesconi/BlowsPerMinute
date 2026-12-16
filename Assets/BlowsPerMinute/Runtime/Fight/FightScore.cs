using System;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>An opponent's fight numbers (GDD 3.5 and 4.2), copied out of its definition for the pure logic.</summary>
    public readonly struct FightTuning
    {
        public FightTuning(int strikeDamage, int life, int stamina, int staminaPerDodge, int staminaPerParry, int counterDamage,
            int counterDamagePerfect, int furyDamage, int furyDamagePerfect, int furyTightMs = 60, int furyMaxBlowsPerBeat = 4)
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
        }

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

        /// <summary>The same fight with the opponent's life at <paramref name="percent"/> of it (the ladder's tiers, T43).</summary>
        public FightTuning WithLifePercent(int percent) => new FightTuning(StrikeDamage, Math.Max(1, Life * percent / 100), Stamina,
            StaminaPerDodge, StaminaPerParry, CounterDamage, CounterDamagePerfect, FuryDamage, FuryDamagePerfect, FuryTightMs,
            FuryMaxBlowsPerBeat);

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
                || CounterDamagePerfect < CounterDamage || FuryDamagePerfect < FuryDamage || FuryTightMs < 1 || FuryMaxBlowsPerBeat < 1)
            {
                return "costs and damages must be positive, the perfect ones at least the good ones";
            }

            return null;
        }
    }

    /// <summary>How a fight ended (GDD 3.6).</summary>
    public enum FightEnd : byte
    {
        None = 0,

        /// <summary>The opponent's life reached zero: victory, three stars.</summary>
        KnockOut = 1,

        /// <summary>The song ended with the hero standing: victory by points, one or two stars by accuracy.</summary>
        Decision = 2,

        /// <summary>The hero's hearts reached zero.</summary>
        Defeat = 3,
    }

    /// <summary>
    /// The fight's score (GDD 3.5 and 3.6): the hero's hearts, the opponent's life and stamina, lethargy and how it ends.
    /// Every defence tires the opponent; a parry's counter and every fury blow take its life; a strike that lands takes the
    /// hero's hearts. Stamina spent before the pause makes the opponent lethargic through it (the hero strikes on every
    /// beat) and comes back when it ends. Pure arithmetic, no allocation.
    /// </summary>
    public sealed class FightScore
    {
        /// <summary>Four hearts on the HUD, in halves.</summary>
        public const int HeroHalfHearts = 8;

        /// <summary>Accuracy (defences over strikes) that earns the second star of a decision.</summary>
        public const double TwoStarAccuracy = 0.8d;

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

        /// <summary>
        /// The rewarded ad's continue (L.7): a defeat is undone and the hero is back at full life; everything else the
        /// fight counted stays. Nothing changes for a fight that did not end in a defeat.
        /// </summary>
        public void Revive()
        {
            if (End != FightEnd.Defeat)
            {
                return;
            }

            HeroLife = HeroHalfHearts;
            End = FightEnd.None;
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

        /// <summary>The pause starts: lethargic if the stamina is spent.</summary>
        public void BeginPause()
        {
            Lethargic = !IsOver && OpponentStamina == 0;
        }

        /// <summary>The pause ends: the lethargy is over and the stamina comes back.</summary>
        public void EndPause()
        {
            Lethargic = false;
            OpponentStamina = tuning.Stamina;
        }

        /// <summary>The song ended: a decision, if nothing ended the fight before.</summary>
        public void SongEnded()
        {
            if (!IsOver)
            {
                End = FightEnd.Decision;
            }
        }

        /// <summary>Stars of the fight against a chart of <paramref name="strikes"/> strikes (GDD 3.6).</summary>
        public int Stars(int strikes)
        {
            switch (End)
            {
                case FightEnd.KnockOut:
                    return 3;
                case FightEnd.Decision:
                    return strikes > 0 && (double)Defences / strikes >= TwoStarAccuracy ? 2 : 1;
                default:
                    return 0;
            }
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
