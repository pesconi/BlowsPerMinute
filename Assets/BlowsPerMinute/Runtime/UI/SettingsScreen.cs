using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The settings (L.8): music, sound and vibration on or off (each button writes its own state), the calibration (back to
    /// the warm-up) and, where the player's region asks for it, the privacy options. The screen only shows and reports: the
    /// director applies and saves.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class SettingsScreen : MonoBehaviour
    {
        [SerializeField] private GameObject page;
        [SerializeField] private Button musicButton;
        [SerializeField] private Button soundButton;
        [SerializeField] private Button vibrationButton;
        [SerializeField] private Button calibrateButton;
        [SerializeField] private Button privacyButton;
        [SerializeField] private Button backButton;
        [SerializeField] private string musicName = "MÚSICA";
        [SerializeField] private string soundName = "SOM";
        [SerializeField] private string vibrationName = "VIBRAÇÃO";
        [SerializeField] private string onWord = "LIGADA";
        [SerializeField] private string offWord = "DESLIGADA";
        [SerializeField] private Color onColor = Color.green;
        [SerializeField] private Color offColor = Color.gray;

        private bool ready;
        private bool music;
        private bool sound;
        private bool vibration;

        /// <summary>The three switches changed: music, sound, vibration.</summary>
        public event Action<bool, bool, bool> Changed;

        public event Action CalibrateChosen;

        public event Action PrivacyChosen;

        public event Action Back;

        public bool IsShowing => page != null && page.activeSelf;

        private void Awake()
        {
            ready = page != null && musicButton != null && soundButton != null && vibrationButton != null && calibrateButton != null
                && privacyButton != null && backButton != null;
            if (!ready)
            {
                Debug.LogError("[Settings] missing pieces", this);
                enabled = false;
                return;
            }

            musicButton.onClick.AddListener(() => Flip(ref music));
            soundButton.onClick.AddListener(() => Flip(ref sound));
            vibrationButton.onClick.AddListener(() => Flip(ref vibration));
            calibrateButton.onClick.AddListener(() => CalibrateChosen?.Invoke());
            privacyButton.onClick.AddListener(() => PrivacyChosen?.Invoke());
            backButton.onClick.AddListener(() => Back?.Invoke());
            page.SetActive(false);
        }

        public void Show(bool musicOn, bool soundOn, bool vibrationOn, bool offerPrivacy)
        {
            if (!ready)
            {
                return;
            }

            music = musicOn;
            sound = soundOn;
            vibration = vibrationOn;
            privacyButton.gameObject.SetActive(offerPrivacy);
            Paint();
            page.SetActive(true);
        }

        public void Hide()
        {
            if (ready)
            {
                page.SetActive(false);
            }
        }

        private void Flip(ref bool value)
        {
            value = !value;
            Paint();
            Changed?.Invoke(music, sound, vibration);
        }

        private void Paint()
        {
            Paint(musicButton, musicName, music);
            Paint(soundButton, soundName, sound);
            Paint(vibrationButton, vibrationName, vibration);
        }

        private void Paint(Button button, string label, bool on)
        {
            TMP_Text text = button.GetComponentInChildren<TMP_Text>(true);
            if (text != null)
            {
                text.text = label + " " + (on ? onWord : offWord);
            }

            if (button.targetGraphic != null)
            {
                button.targetGraphic.color = on ? onColor : offColor;
            }
        }
    }
}
