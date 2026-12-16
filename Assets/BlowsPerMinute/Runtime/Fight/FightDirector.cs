using System;
using JungleDegree.StudioCast;
using JungleDegree.StudioKit.Core;
using JungleDegree.StudioKit.DeviceRun;
using JungleDegree.StudioKit.Rhythm;
using JungleDegree.StudioKit.RhythmInput;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>The fight's sounds besides the music (Tools/audio/faixa_rebite.py).</summary>
    [Serializable]
    public struct FightSounds
    {
        public AudioClip parry;
        public AudioClip dodge;
        public AudioClip hit;
        public AudioClip counter;
        public AudioClip fury;
        public AudioClip gong;
        public AudioClip knockOut;
        public AudioClip victory;
        public AudioClip defeat;
        [Tooltip("The rehearsal's sound of each kind (D9), in the order of FightKind.")]
        public AudioClip[] rehearsal;

        public bool IsComplete => parry != null && dodge != null && hit != null && counter != null && fury != null && gong != null
            && knockOut != null && victory != null && defeat != null && rehearsal != null && rehearsal.Length == FightKinds.Count
            && Array.IndexOf(rehearsal, null) < 0;
    }

    /// <summary>
    /// Runs the playable slice (L.3): the guide (L.4d, <see cref="WarmUpFlow"/>): the warm-up on the bag with the kit's
    /// calibration, required while the output has no valid saved calibration and done again until a round is taken, then
    /// the rules page (also the way to do the warm-up again), then one fight against the opponent on its song, then the result. Every frame it reads the
    /// beat heard now from <see cref="StageBeat"/>, hands the gestures to the <see cref="FightReferee"/> at the song time of
    /// their touch, shows what the referee's notes say (moves, flash, sounds, vibration, HUD) and the opponent's strikes
    /// from the chart (<see cref="StrikeTimeline"/>). Sounds on the beat are scheduled on the song; replies to a touch play
    /// at once. A development launch argument plays the fight by itself (<c>-bpmAutoplay</c>: every strike answered perfect,
    /// for the device gate) and <c>-bpmMoment</c> freezes one of the capture shots. Since L.4a (decisions T15–T17) the
    /// rules run on the song heard now and the picture on the song heard when the frame reaches the glass; the hero shows a
    /// parry or a dodge only when the referee took it; each strike's wind-up carries its sign, a new strike its card; the
    /// opponent shows its damage as its life falls; the lethargy turns the screen to the fury; and after a fight the
    /// player's taps re-centre the latency. Opened by the device farm (the kit's <see cref="DeviceRunRecorder"/> with
    /// its launch extras, development builds only), it plays one fight by itself like the autoplay, leaves the
    /// player's saves untouched and ends the measure when the result shows. Nothing allocates per frame.
    /// </summary>
    [DefaultExecutionOrder(200)]
    [DisallowMultipleComponent]
    public sealed class FightDirector : MonoBehaviour
    {
        public const string AutoplayArgument = "-bpmAutoplay";

        /// <summary>The warm-up song's first counted beat (after its count-in bar).</summary>
        public const int WarmUpFirstBeat = 4;

        private const double WarmUpOutcomeSeconds = 2.2d;
        private const double ResultDelaySeconds = 2.5d;
        private const int LethargyPart = 5;
        private int stageLayers = ~0;

        private enum Phase
        {
            Idle,
            Guide,
            Menu,
            Fight,
            Ending,
            Result,
        }

        [SerializeField] private StageBeat beat;
        [SerializeField] private GestureInput gestures;
        [Tooltip("The opponents the player picks from, in order (the first is the default).")]
        [SerializeField] private OpponentRig[] roster = Array.Empty<OpponentRig>();
        [SerializeField] private HeroHands hands;
        [SerializeField] private BagRig bag;
        [SerializeField] private RingLights lights;
        [SerializeField] private CrowdBeat crowd;
        [SerializeField] private BeatTrailView trailView;
        [Tooltip("The parry's flash (a star with ink), scaled from nothing to full.")]
        [SerializeField] private Renderer flash;
        [SerializeField] private Camera eyeCamera;
        [SerializeField] private Camera wideCamera;
        [SerializeField] private FightHud hud;
        [SerializeField] private ResultScreen result;
        [SerializeField] private GuideScreen guide;
        [SerializeField] private MenuScreen menu;
        [SerializeField] private SettingsScreen settingsScreen;
        [SerializeField] private ShopScreen shop;
        [Tooltip("The UI's event system: on for the guide's and the result's buttons, off during the fight.")]
        [SerializeField] private GameObject uiInput;
        [SerializeField] private SongDefinition warmUpSong;
        [SerializeField] private FightSounds sounds;
        [Tooltip("How far the view shakes on a hit (metres).")]
        [SerializeField, Range(0f, 0.03f)] private float shake = 0.008f;
        [SerializeField] private Color perfectColor = new Color(1f, 0.85f, 0.3f);
        [SerializeField] private Color goodColor = Color.white;
        [SerializeField] private Color missColor = new Color(1f, 0.45f, 0.45f);
        [SerializeField] private Color counterColor = new Color(1f, 0.7f, 0.25f);
        [Tooltip("The moment shown when the launch arguments ask for none (the Editor's captures set it).")]
        [SerializeField] private StageMoment moment = StageMoment.Live;
        [Tooltip("The kit's device-run recorder: when the farm opens the app with its extras, one fight plays by itself and is measured.")]
        [SerializeField] private DeviceRunRecorder deviceRun;
        [Tooltip("The rewarded ad's continue and doubling and the interstitial between fights (L.7); empty: no ads.")]
        [SerializeField] private AdsFlow ads;
        [Tooltip("The opponent the farm fights (its definition's name): the farm cannot pass launch arguments, and the boss is the heaviest fight.")]
        [SerializeField] private string deviceRunOpponent = "Rei";

        private OpponentRig opponent;
        private int chosen;
        private int rung;
        private PlayerProfile save;
        private LatencyProfile profile;
        private LatencyCalibration calibration;
        private readonly WarmUpFlow flow = new WarmUpFlow();
        private FightReferee referee;
        private StrikeTimeline timeline;
        private RehearsalPlan rehearsal;
        private BeatTrail fightTrail;
        private BeatTrail warmUpTrail;
        private int cueNext;
        private readonly FightMotion motion = new FightMotion();
        private SongDefinition song;
        private BeatMap map;
        private int[] hudParts;
        private Phase phase;
        private bool defeatHeld;
        private double defeatBeat;
        private FightPayout lastPaid;
        private string lastPayoutText = string.Empty;
        private bool autoplay;
        private bool farmRun;
        private int autoNext;
        private int furyNext;
        private int lastWindEvent = -1;
        private int warmUpTouches;
        private double lastWarmUpBeat;
        private double phaseSince;
        private bool gongScheduled;
        private bool frozen;
        private double freezeBeat = -1d;
        private Vector3 flashScale;
        private double[] tapErrors;
        private readonly double[] firstCardBeats = new double[StrikeCards.Count];
        private int seenCards;
        private int lastRecentreMs;
        private OpenTouch openTouch;

        public StageMoment Moment => moment;

        public FightReferee Referee => referee;

        private void Start()
        {
            if (beat == null || gestures == null || !RosterProblemFree() || hands == null || bag == null || lights == null
                || crowd == null || trailView == null || flash == null || hud == null || result == null || guide == null || menu == null || settingsScreen == null || shop == null || uiInput == null || warmUpSong == null
                || !sounds.IsComplete)
            {
                Debug.LogError("[Fight] director: missing pieces", this);
                enabled = false;
                return;
            }

            string problem = roster.Length != Ladder.FighterCount ? "the roster must have one rig per fighter of the ladder" : Ladder.Validate() ?? ShopCatalog.Validate();
            problem = problem ?? warmUpSong.Validate();
            for (int i = 0; problem == null && i < roster.Length; i++)
            {
                problem = roster[i].Definition.Validate();
            }

            if (problem != null)
            {
                Debug.LogError("[Fight] " + problem, this);
                enabled = false;
                return;
            }

            profile = new LatencyProfile();
            bool saved = LatencyStore.Load(profile);
            beat.UseLatency(profile);
            calibration = new LatencyCalibration(profile);
            seenCards = StrikeCards.LoadSeen();
            int warmUpBeats = warmUpSong.Bars * warmUpSong.BeatsPerBar - WarmUpFirstBeat;
            warmUpTrail = BeatTrail.Taps(WarmUpFirstBeat, Math.Max(warmUpBeats, 0));
            flashScale = flash.transform.localScale;
            result.FightAgain += FightAgainRequested;
            result.MenuChosen += MenuRequested;
            result.OpponentChange += OpponentChangeRequested;
            result.ContinueRequested += ContinueRequested;
            result.DoubleRequested += DoubleRequested;
            result.PrivacyRequested += PrivacyRequested;
            guide.Started += StartRound;
            guide.Retried += StartRound;
            guide.FightChosen += ChooseFight;
            guide.RedoChosen += RedoWarmUp;
            guide.OpponentChange += NextOpponent;
            settings = GameSettings.Load();
            beat.SetMix(settings.Music, settings.Sound);
            AttachMenus();

            string[] arguments = Environment.GetCommandLineArgs();
            int askedId = Debug.isDebugBuild ? OpponentChoice.FromArguments(arguments, Array.ConvertAll(roster, rig => rig.Definition.name)) : -1;
            bool onFarm = deviceRun != null && deviceRun.IsDeviceRun;
            int farmId = onFarm ? Array.FindIndex(roster, rig => string.Equals(rig.Definition.name, deviceRunOpponent, StringComparison.OrdinalIgnoreCase)) : -1;
            save = ProfileStore.Load();
            int fighterId = askedId >= 0 ? askedId : farmId;
            Prepare(fighterId >= 0 ? Ladder.FirstRungOf(fighterId) : save.FrontierRung);
            hands.SetWrapColor(ShopCatalog.WrapColors[save.Worn(ShopKind.Wrap)]);
            StageMoment asked = StageMoments.FromArguments(arguments, out string error);
            if (error != null)
            {
                Debug.LogWarning("[Stage] " + error);
            }

            moment = asked != StageMoment.Live ? asked : moment;
            freezeBeat = Debug.isDebugBuild ? StageMoments.FreezeBeatFrom(arguments) : -1d;
            farmRun = deviceRun != null && deviceRun.IsDeviceRun;
            autoplay = farmRun || moment != StageMoment.Live || freezeBeat >= 0d || (Debug.isDebugBuild && StageMoments.HasFlag(arguments, AutoplayArgument));
            bool wide = moment == StageMoment.Ring;
            eyeCamera.enabled = !wide;
            wideCamera.enabled = wide;
            stageLayers = eyeCamera.cullingMask;
            hands.gameObject.SetActive(!wide);
            Debug.Log($"[Fight] on: moment {StageMoments.NameOf(moment)}, autoplay {autoplay}, device run {farmRun}, latency saved {saved}, " +
                $"output {beat.Output} {profile.LatencyMs(beat.Output)} ms");

            if (moment == StageMoment.GuideIntro || moment == StageMoment.GuideRules)
            {
                OpenGuide(moment == StageMoment.GuideIntro);
            }
            else if (StageMoments.InWarmUp(moment))
            {
                OpenGuide(true);
                StartRound();
            }
            else if (moment == StageMoment.Menu || moment == StageMoment.Settings || moment == StageMoment.Shop)
            {
                EnterMenu();
                if (moment == StageMoment.Settings)
                {
                    OpenSettings();
                }
                else if (moment == StageMoment.Shop)
                {
                    OpenShop();
                }
            }
            else if (moment == StageMoment.Live && !autoplay)
            {
                bool needsWarmUp = WarmUpFlow.NeedsWarmUp(profile, beat.Output, saved);
                if (needsWarmUp)
                {
                    OpenGuide(true);
                }
                else
                {
                    flow.Open(false); // the rules page is one tap away in the settings
                    EnterMenu();
                }
            }
            else
            {
                StartFight();
            }
        }

        private bool RosterProblemFree()
        {
            return roster.Length > 0 && Array.TrueForAll(roster, rig => rig != null && rig.Definition != null);
        }

        // Everything a fight of one rung of the ladder reads, made outside the fight (no allocation while it runs).
        private void Prepare(int ladderRung)
        {
            rung = ladderRung;
            LadderRung fight = Ladder.At(ladderRung);
            int index = fight.Fighter;
            chosen = index;
            opponent = roster[index];
            for (int i = 0; i < roster.Length; i++)
            {
                if (i != index)
                {
                    roster[i].gameObject.SetActive(false);
                }
            }

            OpponentDefinition definition = opponent.Definition;
            song = definition.Song;
            map = song.ReadChart();
            GestureSettings settings = gestures.Recognizer != null ? gestures.Recognizer.Settings : GestureSettings.Default;
            ChartRules rules = FightKinds.Rules(definition.Parry.ToHitWindows(), definition.Dodge.ToHitWindows(), settings);
            song.TryGetPart(SongRole.Pause, out int pauseFirst, out int pauseEnd);
            song.TryGetPart(SongRole.End, out int endBeat, out _);
            referee = new FightReferee(map, rules, definition.Tuning.WithLifePercent(fight.LifePercent), pauseFirst, pauseEnd, endBeat, definition.AnswerRules);
            timeline = new StrikeTimeline(map, definition.WindUpBeats);
            rehearsal = new RehearsalPlan(map, Rehearsals(song), song.BeatsPerBar, definition.Rehearsal);
            tapErrors = new double[map.EventCount + (pauseEnd - pauseFirst)];
            StrikeCards.FirstBeats(map, firstCardBeats);
            hudParts = HudParts(song);
            fightTrail = BeatTrail.FromChart(map);
            ShowWindows(song);
            string foe = fight.Tier == 1 ? definition.DisplayName : definition.DisplayName + " " + fight.Tier;
            hud.ShowFoeName(foe);
            guide.ShowOpponent(foe);
            result.ShowOpponent(foe);
        }

        // The button of the rules page and of the result: the next open fight of the ladder (the first after the last), never
        // during a fight.
        private void NextOpponent()
        {
            if (phase != Phase.Guide && phase != Phase.Menu && phase != Phase.Result)
            {
                return;
            }

            Prepare(Ladder.NextUnlocked(rung, save.Fights.UnlockedCount));
        }

        private void OnDestroy()
        {
            if (result != null)
            {
                result.FightAgain -= FightAgainRequested;
                result.MenuChosen -= MenuRequested;
                DetachMenus();
                result.OpponentChange -= OpponentChangeRequested;
                result.ContinueRequested -= ContinueRequested;
                result.DoubleRequested -= DoubleRequested;
                result.PrivacyRequested -= PrivacyRequested;
            }

            if (guide != null)
            {
                guide.Started -= StartRound;
                guide.Retried -= StartRound;
                guide.FightChosen -= ChooseFight;
                guide.RedoChosen -= RedoWarmUp;
                guide.OpponentChange -= NextOpponent;
            }
        }

        // ---- phases ---------------------------------------------------------------------------------------------------
        // The guide (L.4d, T24): the warm-up page, the bag until a round is taken, the rules; the fight only from the rules.
        private void OpenGuide(bool needsWarmUp)
        {
            flow.Open(needsWarmUp);
            EnterGuide();
        }

        private void RedoWarmUp()
        {
            if (flow.Redo())
            {
                EnterGuide();
            }
        }

        private void EnterGuide()
        {
            phase = Phase.Guide;
            phaseSince = Now;
            frozen = false;
            ShowFighters(false);
            uiInput.SetActive(true);
            result.Hide();
            hud.ShowPlates(false);
            if (flow.Step == GuideStep.Intro)
            {
                guide.ShowIntro();
            }
            else
            {
                guide.ShowRules();
            }
        }

        // ---- the menu (L.8): the menu, the shop and the settings are pages of one phase over the bag and the hands -------------
        private GameSettings settings;

        private void AttachMenus()
        {
            menu.FightChosen += MenuFight;
            menu.OpponentChange += NextOpponent;
            menu.ShopChosen += OpenShop;
            menu.SettingsChosen += OpenSettings;
            shop.Changed += ShopChanged;
            shop.Back += ShowMenu;
            settingsScreen.Changed += SettingsChanged;
            settingsScreen.CalibrateChosen += CalibrateFromSettings;
            settingsScreen.PrivacyChosen += PrivacyRequested;
            settingsScreen.Back += ShowMenu;
        }

        private void DetachMenus()
        {
            if (menu == null || shop == null || settingsScreen == null)
            {
                return;
            }

            menu.FightChosen -= MenuFight;
            menu.OpponentChange -= NextOpponent;
            menu.ShopChosen -= OpenShop;
            menu.SettingsChosen -= OpenSettings;
            shop.Changed -= ShopChanged;
            shop.Back -= ShowMenu;
            settingsScreen.Changed -= SettingsChanged;
            settingsScreen.CalibrateChosen -= CalibrateFromSettings;
            settingsScreen.PrivacyChosen -= PrivacyRequested;
            settingsScreen.Back -= ShowMenu;
        }

        private void EnterMenu()
        {
            phase = Phase.Menu;
            phaseSince = Now;
            frozen = false;
            ShowFighters(false);
            uiInput.SetActive(true);
            result.Hide();
            guide.Hide();
            hud.ShowPlates(false);
            ShowMenu();
        }

        private void ShowMenu()
        {
            shop.Hide();
            settingsScreen.Hide();
            menu.Show(save.Coins, shop.HatPortrait(save.Worn(ShopKind.Hat)));
        }

        private void OpenShop()
        {
            menu.Hide();
            shop.Show(save);
        }

        private void OpenSettings()
        {
            menu.Hide();
            settingsScreen.Show(settings.Music, settings.Sound, GameHaptics.Enabled, ads != null && ads.PrivacyOptionsRequired);
        }

        private void MenuFight()
        {
            if (phase != Phase.Menu)
            {
                return;
            }

            menu.Hide();
            if (ads == null || autoplay)
            {
                StartFight();
                return;
            }

            ads.ShowBetweenFights(StartFight); // between fights, never over the music; it always calls back
        }

        private void ShopChanged()
        {
            ProfileStore.Save(save);
            hands.SetWrapColor(ShopCatalog.WrapColors[save.Worn(ShopKind.Wrap)]);
        }

        private void SettingsChanged(bool music, bool sound, bool vibration)
        {
            settings.Music = music;
            settings.Sound = sound;
            settings.Save();
            beat.SetMix(music, sound);
            if (vibration != GameHaptics.Enabled)
            {
                GameHaptics.SetEnabled(vibration);
            }
        }

        private void CalibrateFromSettings()
        {
            settingsScreen.Hide();
            OpenGuide(true);
        }

        // From the warm-up page, or again after a refused round: the kit's second round, or a new first one.
        private void StartRound()
        {
            if (phase != Phase.Guide || !flow.StartRound())
            {
                return;
            }

            guide.ShowBag();
            ShowWindows(warmUpSong);
            warmUpTouches = 0;
            lastWarmUpBeat = WarmUpFirstBeat - 1;
            bool second = calibration.State == CalibrationState.RetryOffered;
            beat.Play(warmUpSong, musicAlways: true); // the beat the player taps to
            if (second)
            {
                calibration.Retry(WarmUpFirstBeat);
            }
            else
            {
                calibration.Begin(beat.Output, WarmUpFirstBeat);
            }
        }

        private void FinishRound()
        {
            CalibrationState state = calibration.Finish();
            Debug.Log($"[Fight] warm-up round: {calibration.LastVerdict}, {calibration.LastCountedTouches} touches, " +
                $"median {calibration.LastMedianMs:0} ms, spread {calibration.LastSpreadMs:0} ms -> {state}, {calibration.ResultMs} ms");
            flow.RoundFinished(state, calibration.LastVerdict);
            if (flow.Step == GuideStep.Refused)
            {
                guide.ShowRefused(flow.Refusal);
                return;
            }

            LatencyStore.Save(profile);
            guide.ShowCalibrated(calibration.ResultMs);
            phaseSince = Now;
        }

        private void ChooseFight()
        {
            if (phase == Phase.Guide && flow.StartFight())
            {
                StartFight();
            }
        }

        private void StartFight()
        {
            phase = Phase.Fight;
            phaseSince = Now;
            frozen = false;
            defeatHeld = false;
            if (!autoplay && ads != null)
            {
                ads.FightStarted(song.SongName, rung);
            }

            referee.Restart();
            motion.Clear();
            autoNext = 0;
            furyNext = 2 * referee.PauseFirstBeat;
            lastWindEvent = -1;
            cueNext = 0;
            gongScheduled = false;
            openTouch.Clear();
            ShowFighters(true);
            uiInput.SetActive(false);
            guide.Hide();
            result.Hide();
            hud.ShowPlates(true);
            ShowWindows(song);
            beat.Play(song);
            if (!beat.PlayAt(sounds.gong, 0d))
            {
                beat.PlayNow(sounds.gong);
            }
        }

        private void ShowResult()
        {
            phase = Phase.Result;
            FightScore score = referee.Score;
            int stars = score.Stars(map.EventCount);
            if (!autoplay)
            {
                LatencyStore.Save(profile); // the fine tune of the fight (the autoplay's touches are not the player's)
            }

            lastRecentreMs = 0;
            if (!autoplay)
            {
                // The fight's taps re-centre the latency when they agree on an offset the warm-up did not see (T15).
                int taps = referee.TapErrors(tapErrors);
                if (FightSync.TryRecentre(tapErrors, taps, out int shiftMs) && FightSync.Recentre(profile, shiftMs))
                {
                    lastRecentreMs = shiftMs;
                    LatencyStore.Save(profile);
                    Debug.Log($"[Fight] latency re-centred by {shiftMs} ms on {taps} taps: now {profile.LatencyMs(profile.Current)} ms");
                }

                StrikeCards.SaveSeen(seenCards);
            }

            FightLog.Write(FightLog.Line(DateTime.UtcNow, song.SongName, referee, stars, profile, lastRecentreMs));
            // A defeat that may be continued (L.7) is paid only when the player gives it up (SettleDefeat).
            defeatHeld = defeatHeld && ads != null && ads.ContinueReady;
            if (!defeatHeld && beat.IsHeld)
            {
                beat.Freeze(defeatBeat); // the ad went away meanwhile: the held song stops for good
            }

            lastPaid = default;
            lastPayoutText = defeatHeld ? string.Empty : Settle(score, stars);
            hud.ShowPlates(false);
            uiInput.SetActive(true);
            DrawStage(false);
            result.Show(referee, stars, profile.LatencyMs(profile.Current), lastPayoutText);
            RefreshOffers();
            if (!defeatHeld)
            {
                beat.PlayNow(score.End == FightEnd.Defeat ? sounds.defeat : sounds.victory);
            }

            if (farmRun)
            {
                farmRun = false; // one fight per run: the result screen stays, the measure ends here
                deviceRun.Finish();
            }
        }

        // The fight is over for good: what it paid (the player's own fights only; the autoplay's captures and the farm pay
        // nothing and open nothing) and what the measure notes. Returns the coin line.
        private string Settle(FightScore score, int stars)
        {
            if (autoplay)
            {
                return string.Empty;
            }

            lastPaid = save.Record(rung, score, map.EventCount, false);
            ProfileStore.Save(save);
            if (ads != null)
            {
                ads.FightEnded(song.SongName, rung, score.End != FightEnd.Defeat);
            }

            return GuideWords.Payout(lastPaid, save.Coins);
        }

        // The player gave the held defeat up (any button but the continue): it is paid now and the music stops for good.
        private void SettleDefeat()
        {
            if (!defeatHeld)
            {
                return;
            }

            defeatHeld = false;
            beat.Freeze(defeatBeat);
            Settle(referee.Score, referee.Score.Stars(map.EventCount));
        }

        private void RefreshOffers()
        {
            bool paid = !autoplay && !defeatHeld && lastPaid.Coins > 0;
            result.SetOffers(defeatHeld && ads != null && ads.ContinueReady, paid && ads != null && ads.DoubleReady,
                ads != null && ads.PrivacyOptionsRequired);
            if (defeatHeld)
            {
                ads.Offered(AdsFlow.ContinuePlacement);
            }
            else if (paid && ads != null && ads.DoubleReady)
            {
                ads.Offered(AdsFlow.DoublePlacement);
            }
        }

        private void FightAgainRequested()
        {
            SettleDefeat();
            if (ads == null || autoplay)
            {
                StartFight();
                return;
            }

            ads.ShowBetweenFights(StartFight); // between fights, never over the music; it always calls back
        }

        private void MenuRequested()
        {
            SettleDefeat();
            EnterMenu();
        }

        private void OpponentChangeRequested()
        {
            SettleDefeat();
            NextOpponent();
        }

        private void ContinueRequested()
        {
            if (!defeatHeld || ads == null)
            {
                return;
            }

            ads.Ask(AdsFlow.ContinuePlacement, earned =>
            {
                if (!earned || !defeatHeld)
                {
                    RefreshOffers();
                    return;
                }

                ResumeFight();
            });
        }

        // The ad was watched: the hero is back at full life and the music comes back from the start of the bar it stopped in,
        // after its lead, with the strikes from there pending again (the part's count-in is that lead).
        private void ResumeFight()
        {
            double from = beat.HeldBarStartSeconds;
            if (double.IsNaN(from) || !referee.ContinueFrom(from))
            {
                defeatHeld = false;
                beat.Freeze(defeatBeat);
                Settle(referee.Score, referee.Score.Stars(map.EventCount));
                RefreshOffers();
                return;
            }

            defeatHeld = false;
            phase = Phase.Fight;
            phaseSince = Now;
            frozen = false;
            motion.Clear();
            autoNext = map.FirstAtOrAfter(from);
            furyNext = Math.Max(2 * referee.PauseFirstBeat, (int)Math.Ceiling(2d * from / referee.SecondsPerBeat));
            lastWindEvent = -1;
            cueNext = 0;
            gongScheduled = false;
            openTouch.Clear();
            ShowFighters(true);
            uiInput.SetActive(false);
            result.Hide();
            hud.ShowPlates(true);
            beat.Continue();
        }

        private void DoubleRequested()
        {
            if (ads == null || defeatHeld || lastPaid.Coins <= 0)
            {
                return;
            }

            ads.Ask(AdsFlow.DoublePlacement, earned =>
            {
                if (earned)
                {
                    int added = save.AddDoubling(lastPaid);
                    ProfileStore.Save(save);
                    lastPaid = default; // doubled once
                    lastPayoutText += "\nDOBRO: +" + added + " moedas (total " + save.Coins + ")";
                    result.SetPayout(lastPayoutText);
                }

                RefreshOffers();
            });
        }

        private void PrivacyRequested()
        {
            ads?.ShowPrivacyOptions();
        }

        // Behind the result card the eye only clears to its background color: the stage under the veil costs the GPU
        // more than the fight itself (5.4 against 2.6 ms p95 on the OPPO) and nothing on it moves the player.
        private void DrawStage(bool draw)
        {
            eyeCamera.cullingMask = draw ? stageLayers : 0;
        }

        private void ShowFighters(bool fight)
        {
            DrawStage(true);
            opponent.gameObject.SetActive(fight);
            bag.gameObject.SetActive(!fight);
        }

        // ---- frames ---------------------------------------------------------------------------------------------------
        private void Update()
        {
            double now = Now;
            switch (phase)
            {
                case Phase.Guide:
                    UpdateGuide(now);
                    break;
                case Phase.Menu:
                    while (gestures.TryTake(out _))
                    {
                    }

                    break;
                case Phase.Fight:
                case Phase.Ending:
                case Phase.Result:
                    UpdateFight(now);
                    break;
            }

            FreezeAtMoment();
            ShowStage(now);
        }

        private void UpdateGuide(double now)
        {
            BeatClock clock = beat.Clock;
            bool listening = flow.Step == GuideStep.Bag;
            while (gestures.TryTake(out GestureEvent gesture))
            {
                if (gesture.Kind != GestureKind.Press || !listening)
                {
                    continue;
                }

                bag.Hit(now);
                if (clock != null && calibration.Touch(clock, gesture.Time))
                {
                    guide.ShowCount(++warmUpTouches);
                    long answered = clock.AnsweredBeat(gesture.Time, profile.FactoryMs(calibration.Output) / 1000d);
                    guide.WarnOffBeat(flow.JudgeTouch(clock.MeasuredLatencySeconds(gesture.Time, answered) * 1000d));
                }
            }

            if (listening && autoplay && beat.Beat >= lastWarmUpBeat + 1d)
            {
                lastWarmUpBeat = Math.Floor(beat.Beat);
                bag.Hit(now);
            }

            if (listening && clock != null && !frozen
                && (calibration.IsRoundOver(clock, now) || beat.HasEnded) && calibration.State == CalibrationState.Listening)
            {
                FinishRound();
            }
            else if (flow.Step == GuideStep.Calibrated && now - phaseSince >= WarmUpOutcomeSeconds && flow.OutcomeShown())
            {
                guide.ShowRules();
            }
        }

        private void UpdateFight(double now)
        {
            // The rules run on the song heard now; the picture (ShowStage) on the song heard when the frame is seen.
            double songSeconds = beat.HeardSeconds;
            double songBeat = songSeconds >= 0d ? songSeconds / referee.SecondsPerBeat : -1d;
            if (phase == Phase.Fight && !frozen)
            {
                while (gestures.TryTake(out GestureEvent gesture))
                {
                    openTouch.Take(gesture);
                    if (gesture.Kind == GestureKind.Press || gesture.Kind == GestureKind.HoldEnd)
                    {
                        continue;
                    }

                    double at = beat.SongSecondsAt(gesture.Time);
                    if (!double.IsNaN(at))
                    {
                        Answered(referee.Answer(gesture, at), MoveOf(gesture), at / referee.SecondsPerBeat, gesture.Kind == GestureKind.Tap);
                    }
                }

                if (autoplay && songSeconds >= 0d)
                {
                    Autoplay(songSeconds, songBeat);
                }

                if (gestures.Recognizer == null || !gestures.Recognizer.IsDown)
                {
                    openTouch.Clear(); // lost without a gesture (the app paused)
                }

                if (songSeconds >= 0d)
                {
                    referee.Update(songSeconds, openTouch.IsOpen ? beat.SongSecondsAt(openTouch.DownTime) : double.NaN);
                }

                while (referee.TryTakeNote(out FightNote note))
                {
                    Noted(note, songBeat);
                }

                ScheduleRehearsal(songBeat);
                if (!gongScheduled && songBeat >= referee.EndBeat - 2d && !referee.Score.IsOver)
                {
                    gongScheduled = beat.PlayAt(sounds.gong, referee.EndBeat);
                }

                if (!autoplay && songBeat >= 0d)
                {
                    seenCards = StrikeCards.SeenBy(songBeat, firstCardBeats, seenCards);
                }
            }
            else
            {
                // Out of the fight the touches are the buttons' (the event system reads them); the gestures are dropped.
                while (gestures.TryTake(out _))
                {
                }
            }

            if (phase == Phase.Ending && now - phaseSince >= ResultDelaySeconds)
            {
                ShowResult();
            }
        }

        private void Autoplay(double songSeconds, double songBeat)
        {
            while (autoNext < map.EventCount && map.Seconds(autoNext) <= songSeconds)
            {
                if (moment == StageMoment.Hit && autoNext == 0)
                {
                    autoNext++; // the hit's shot lets the first strike through
                    continue;
                }

                int kind = map.Kind(autoNext);
                if (kind == (int)FightKind.Feint)
                {
                    autoNext++; // the robot never falls for a feint: it leaves it alone
                    continue;
                }

                double at = map.Seconds(autoNext);
                Answered(referee.Answer(kind, at), MoveOf((FightKind)kind), at / referee.SecondsPerBeat, FightKinds.IsParry((FightKind)kind));
                autoNext++;
            }

            // The robot's fury: a blow on every beat and half beat (twice the "em cheio" of the one-a-beat days).
            while (referee.Score.Lethargic && furyNext < 2 * referee.PauseEndBeat && 0.5d * furyNext <= songBeat)
            {
                double blowBeat = 0.5d * furyNext;
                Answered(referee.Answer((int)FightKind.Straight, blowBeat * referee.SecondsPerBeat), Move.Parry, blowBeat, true);
                furyNext++;
            }
        }

        private enum Move
        {
            None,
            Parry,
            DodgeLeft,
            DodgeRight,
            Duck,
            Hop,
        }

        private static Move MoveOf(GestureEvent gesture)
        {
            if (gesture.Kind == GestureKind.Tap)
            {
                return Move.Parry;
            }

            if (gesture.Kind != GestureKind.Swipe)
            {
                return Move.None;
            }

            switch (gesture.Direction)
            {
                case SwipeDirection.Right:
                    return Move.DodgeRight;
                case SwipeDirection.Left:
                    return Move.DodgeLeft;
                case SwipeDirection.Down:
                    return Move.Duck;
                case SwipeDirection.Up:
                    return Move.Hop;
                default:
                    return Move.None;
            }
        }

        private static Move MoveOf(FightKind kind)
        {
            if (FightKinds.IsParry(kind))
            {
                return Move.Parry;
            }

            int side = FightKinds.DodgeSide(kind);
            if (side != 0)
            {
                return side > 0 ? Move.DodgeRight : Move.DodgeLeft;
            }

            return kind == FightKind.Low ? Move.Hop : Move.Duck;
        }

        /// <summary>
        /// What a gesture (or the autoplay) did. The picture follows the referee (T17): the hero parries or dodges only when
        /// the answer was taken; an early, late or wrong one shows its word and the strike lands on its beat.
        /// </summary>
        private void Answered(FightReply reply, Move move, double touchBeat, bool tap)
        {
            // Only taps tune the latency: a swipe is judged with its own lead (T16), not at the moment the sound asks.
            if (reply.IsTimed && tap && !autoplay)
            {
                profile.ReportHitError(reply.ErrorSeconds);
            }

            if (reply.Kind == ReplyKind.Fury || reply.Kind == ReplyKind.Blow)
            {
                // Every tap in the fury is a blow: it sounds and the head kicks; only the one on the beat is named.
                motion.Jab(touchBeat);
                beat.PlayNow(sounds.fury);
                GameHaptics.Pulse(25, 200);
                if (reply.Kind == ReplyKind.Fury)
                {
                    hud.Pop("EM CHEIO!", reply.Damage, counterColor);
                }

                return;
            }

            switch (reply.Kind)
            {
                case ReplyKind.Defence:
                    double hitBeat = referee.BeatOf(reply.EventIndex);
                    switch (move)
                    {
                        case Move.Parry:
                            motion.Parry(touchBeat, hitBeat);
                            break;
                        case Move.DodgeLeft:
                            motion.Dodge(touchBeat, -1, hitBeat);
                            break;
                        case Move.DodgeRight:
                            motion.Dodge(touchBeat, 1, hitBeat);
                            break;
                        case Move.Duck:
                            motion.Dodge(touchBeat, 0, hitBeat);
                            break;
                        case Move.Hop:
                            motion.Hop(touchBeat, hitBeat);
                            break;
                    }

                    bool parried = FightKinds.IsParry(referee.KindOf(reply.EventIndex));
                    beat.PlayNow(parried ? sounds.parry : sounds.dodge);
                    if (parried)
                    {
                        GameHaptics.Pulse(25, 200);
                    }

                    bool perfect = reply.Verdict == HitVerdict.Perfect;
                    hud.Pop(perfect ? "PERFEITO!" : "BOM!", 0, perfect ? perfectColor : goodColor);
                    break;
                case ReplyKind.Off:
                    hud.Pop(reply.Verdict == HitVerdict.Early ? "CEDO!" : "TARDE!", 0, missColor);
                    break;
                case ReplyKind.Wrong:
                    // Say what the strike wanted, so the next one is read right.
                    hud.Pop(FightKinds.IsParry(referee.KindOf(reply.EventIndex)) ? "ERA TOQUE!" : "ERA DESLIZE!", 0, missColor);
                    break;
                case ReplyKind.Bitten:
                    hud.Pop("CAIU NA FINTA!", 0, missColor);
                    break;
                case ReplyKind.Stray:
                case ReplyKind.Uncounted:
                    SayUncounted(reply, touchBeat);
                    break;
            }
        }

        // No touch goes without a word near a strike or in a rehearsal (T25): too late or already spent by the nearest
        // strike; else, in the rehearsal's bar, that there is nothing to answer yet; else too early.
        private void SayUncounted(FightReply reply, double touchBeat)
        {
            bool uncounted = reply.Kind == ReplyKind.Uncounted;
            if (uncounted && reply.Verdict != HitVerdict.Early)
            {
                hud.Pop(reply.Verdict == HitVerdict.Late ? "TARDE!" : "JÁ FOI!", 0, missColor);
            }
            else if (rehearsal.IsRehearsing(touchBeat))
            {
                hud.Pop("É ENSAIO!", 0, goodColor);
            }
            else if (uncounted)
            {
                hud.Pop("CEDO!", 0, missColor);
            }
        }

        /// <summary>What happened on the song's beats: the flash, the strike taken, the counter, the pause, the end.</summary>
        private void Noted(FightNote note, double songBeat)
        {
            switch (note.News)
            {
                case FightNews.Defended:
                    if (FightKinds.IsParry(note.Kind))
                    {
                        double hit = referee.BeatOf(note.EventIndex);
                        motion.Flash(hit);
                        beat.PlayAt(sounds.counter, hit + 1d);
                    }

                    break;
                case FightNews.Resisted:
                    hud.Pop("NÃO CAIU!", 0, goodColor);
                    break;
                case FightNews.Taken:
                    motion.Recoil(songBeat);
                    beat.PlayNow(sounds.hit);
                    GameHaptics.Pulse(70, 255);
                    break;
                case FightNews.Counter:
                    motion.Jab(referee.BeatOf(note.EventIndex) + 1d);
                    hud.Pop("CONTRA!", note.Amount, counterColor);
                    break;
                case FightNews.PauseBegan:
                    if (note.Amount == 1)
                    {
                        motion.Daze(songBeat);
                        hud.Pop("ELE CANSOU!", 0, counterColor);
                    }
                    else if (opponent.HasArmor)
                    {
                        hud.Pop("ARMADURA CAIU!", 0, counterColor);
                    }

                    if (opponent.HasArmor)
                    {
                        GameHaptics.Pulse(120, 255);
                    }

                    break;
                case FightNews.PauseEnded:
                    motion.WakeUp(songBeat);
                    break;
                case FightNews.Ended:
                    phase = Phase.Ending;
                    phaseSince = Now;
                    if (referee.Score.End == FightEnd.KnockOut)
                    {
                        motion.Daze(songBeat);
                        beat.Freeze(songBeat);
                        beat.PlayNow(sounds.knockOut);
                    }
                    else if (referee.Score.End == FightEnd.Defeat)
                    {
                        defeatBeat = songBeat;
                        if (!autoplay && ads != null && ads.ContinueReady)
                        {
                            defeatHeld = true;
                            beat.Hold(songBeat); // held, not stopped: the continue brings it back from the start of the bar
                        }
                        else
                        {
                            beat.Freeze(songBeat);
                        }
                    }

                    break;
            }
        }

        private void FreezeAtMoment()
        {
            double at = freezeBeat >= 0d ? freezeBeat : StageMoments.BeatOf(moment);
            if (!frozen && at >= 0d && beat.Beat >= at)
            {
                frozen = true;
                beat.Freeze(at);
                hud.Hold(true);
                Debug.Log("[Stage] moment " + StageMoments.NameOf(moment) + " frozen at beat " + at);
            }
        }

        // ---- the stage ------------------------------------------------------------------------------------------------
        /// <summary>
        /// D12 B stage 2: the fury layer (the pause's drums, doubled; silent outside the pause) is heard while the opponent
        /// is lethargic, and from one beat before the pause when the stamina is already gone, so the pause's first hit is
        /// not cut by the frame that starts the pause.
        /// </summary>
        private bool FuryMusicWanted(double songBeat, bool fury)
        {
            if (fury)
            {
                return true;
            }

            return phase == Phase.Fight && !frozen && referee.Score.OpponentStamina == 0
                && songBeat >= referee.PauseFirstBeat - 1 && songBeat < referee.PauseFirstBeat;
        }

        private void ShowStage(double now)
        {
            double songBeat = beat.Beat;
            float pulse = beat.Pulse;
            bool fury = phase == Phase.Fight && referee.Score.Lethargic;
            beat.SetFuryMusic(FuryMusicWanted(songBeat, fury));
            lights.Show(pulse);
            crowd.Show(songBeat, beat.BeatsPerBar, fury);
            if (phase == Phase.Guide || phase == Phase.Menu)
            {
                bag.Show(now);
                hands.Show(default, pulse);
                ShowFlash(0f);
                ShowWarmUpTrail(songBeat, pulse);
                return;
            }

            StrikeMotion strike = songBeat >= 0d ? timeline.At(songBeat) : default;
            if (strike.WindEvent >= 0 && strike.WindEvent != lastWindEvent && phase == Phase.Fight)
            {
                lastWindEvent = strike.WindEvent;
                GameHaptics.Pulse(15, 60);
            }

            ShowCard(songBeat, fury);
            bool guiding = phase == Phase.Fight && !fury && songBeat >= 0d;
            FightKind cueKind = FightKind.Straight;
            float glow = guiding ? rehearsal.GlowAt(songBeat, out cueKind, out _) : 0f;
            opponent.ShowRehearsal(glow, cueKind);
            opponent.ShowDamage(opponent.Definition.DamageReached(referee.Score.LifeFraction));
            if (opponent.HasArmor)
            {
                opponent.ShowArmor(songBeat < referee.PauseFirstBeat);
            }

            opponent.Show(strike, motion.HurtAt(songBeat), motion.DazedAt(songBeat), pulse, songBeat,
                referee.Score.Lethargic ? motion.BlowSide : 0);
            trailView.Show(guiding ? fightTrail : null, songBeat, beat.BeatsPerBar, pulse);
            hud.ShowFury(fury, pulse);
            var weights = new HeroHands.Weights
            {
                Dodge = motion.DodgeAt(songBeat),
                DodgeSide = motion.DodgeSide,
                Hop = motion.Hopping,
                Parry = motion.ParryAt(songBeat),
                Jab = motion.JabAt(songBeat),
                Recoil = motion.RecoilAt(songBeat),
            };
            float wobble = (float)songBeat * 40f;
            hands.Shake(new Vector3(Mathf.Sin(wobble), Mathf.Cos(wobble * 1.3f), 0f) * (shake * motion.ShakeAt(songBeat)));
            hands.Show(weights, pulse);
            ShowFlash(motion.FlashAt(songBeat));

            FightScore score = referee.Score;
            hud.ShowHearts(score.HeroLife);
            hud.ShowLife(score.LifeFraction);
            hud.ShowStamina(score.StaminaFraction);
            int part = songBeat >= 0d ? song.PartAtBeat(songBeat) : 0;
            hud.ShowPart(score.Lethargic ? LethargyPart : part >= 0 ? hudParts[part] : 0);
            hud.ShowEdge(0.7f * weights.Recoil);
            hud.ShowFace(weights.Recoil > 0.2f ? BibopziFace.Ouch
                : score.End == FightEnd.KnockOut || score.Lethargic ? BibopziFace.Happy
                : score.End == FightEnd.Defeat ? BibopziFace.Defeat
                : BibopziFace.Effort);
        }

        // The rehearsal's sounds (D9), scheduled on the song a beat ahead; a cue already past is skipped.
        private void ScheduleRehearsal(double songBeat)
        {
            while (cueNext < rehearsal.Count && rehearsal.Beat(cueNext) <= songBeat + 1d && !referee.Score.IsOver)
            {
                double cue = rehearsal.Beat(cueNext);
                if (cue >= songBeat)
                {
                    beat.PlayAt(sounds.rehearsal[(int)rehearsal.Kind(cueNext)], cue, essential: true); // the cue that teaches a new strike
                }

                cueNext++;
            }
        }

        private static SongDefinition.Rehearsal[] Rehearsals(SongDefinition fightSong)
        {
            var all = new SongDefinition.Rehearsal[fightSong.RehearsalCount];
            for (int i = 0; i < all.Length; i++)
            {
                all[i] = fightSong.RehearsalAt(i);
            }

            return all;
        }

        // The warm-up's trail over the bag: a tap on every counted beat, only while the bag listens.
        private void ShowWarmUpTrail(double songBeat, float pulse)
        {
            bool listening = flow.Step == GuideStep.Bag && calibration.State == CalibrationState.Listening;
            trailView.Show(listening ? warmUpTrail : null, songBeat, beat.BeatsPerBar, pulse);
        }

        // The window on the trail's target: the parry's perfect and good half-widths, in beats of the song being played.
        private void ShowWindows(SongDefinition playing)
        {
            OpponentDefinition.Windows windows = opponent.Definition.Parry;
            double secondsPerBeat = 60d / playing.BeatsPerMinute;
            trailView.UseWindows((float)(windows.perfectMs / 1000d / secondsPerBeat), (float)(windows.goodMs / 1000d / secondsPerBeat));
        }

        // A new strike's card, on the picture's beat (the autoplay shows every card; a player sees each one until it was
        // shown in full once).
        private void ShowCard(double songBeat, bool fury)
        {
            bool fighting = phase == Phase.Fight && !fury && songBeat >= 0d;
            hud.ShowCard(fighting ? StrikeCards.CardAt(songBeat, firstCardBeats, autoplay ? 0 : seenCards) : -1);
        }

        private void ShowFlash(float amount)
        {
            bool visible = amount > 0.01f;
            if (flash.enabled != visible)
            {
                flash.enabled = visible;
            }

            if (visible)
            {
                float pop = 0.6f + 0.4f * Mathf.Sin(Mathf.PI * 0.5f * (1f - amount)) + 0.4f * amount;
                flash.transform.localScale = flashScale * pop;
            }
        }

        /// <summary>The HUD's part (0 round 1, 1 round 2, 2 pause, 3 final, 4 end) of each part of the song.</summary>
        public static int[] HudParts(SongDefinition fightSong)
        {
            var parts = new int[fightSong.PartCount];
            int fights = 0;
            for (int i = 0; i < parts.Length; i++)
            {
                switch (fightSong.PartAt(i).role)
                {
                    case SongRole.Fight:
                        parts[i] = fights == 0 ? 0 : fights == 1 ? 1 : 3;
                        fights++;
                        break;
                    case SongRole.Pause:
                        parts[i] = 2;
                        break;
                    case SongRole.End:
                        parts[i] = 4;
                        break;
                    default:
                        parts[i] = 0;
                        break;
                }
            }

            return parts;
        }

        private static double Now => Time.realtimeSinceStartupAsDouble;
    }
}
