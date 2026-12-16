using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The main menu (L.8): the coin purse, the portrait of Bibopzi in the hat he wears, the opponent of the next fight and
    /// the buttons that fight, step through the 18 fights of the ladder (the ones not yet won are shown locked and cannot be
    /// fought, L.7d) and open the shop and the settings. Written once when shown.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MenuScreen : MonoBehaviour
    {
        [SerializeField] private GameObject page;
        [SerializeField] private TMP_Text coins;
        [SerializeField] private Image portrait;
        [SerializeField] private Button fightButton;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button opponentButton;
        [SerializeField] private Button nextButton;
        [SerializeField] private Color openColor = Color.black;
        [SerializeField] private Color lockedColor = Color.gray;
        [SerializeField] private Button shopButton;
        [SerializeField] private Button settingsButton;

        public const string LockedCaption = "TRANCADO";

        private bool ready;
        private TMP_Text fightLabel;
        private TMP_Text opponentLabel;
        private string fightCaption;

        public event Action FightChosen;

        /// <summary>The player stepped the opponent: -1 the one before, +1 the one after (over the whole ladder).</summary>
        public event Action<int> OpponentStep;

        public event Action ShopChosen;

        public event Action SettingsChosen;

        public bool IsShowing => page != null && page.activeSelf;

        private void Awake()
        {
            ready = page != null && coins != null && portrait != null && fightButton != null && previousButton != null
                && opponentButton != null && nextButton != null && shopButton != null && settingsButton != null;
            if (!ready)
            {
                Debug.LogError("[Menu] missing pieces", this);
                enabled = false;
                return;
            }

            fightButton.onClick.AddListener(() => FightChosen?.Invoke());
            fightLabel = fightButton.GetComponentInChildren<TMP_Text>(true);
            opponentLabel = opponentButton.GetComponentInChildren<TMP_Text>(true);
            ready = fightLabel != null && opponentLabel != null;
            if (!ready)
            {
                Debug.LogError("[Menu] the buttons have no text", this);
                enabled = false;
                return;
            }

            fightCaption = fightLabel.text;
            previousButton.onClick.AddListener(() => OpponentStep?.Invoke(-1));
            opponentButton.onClick.AddListener(() => OpponentStep?.Invoke(1));
            nextButton.onClick.AddListener(() => OpponentStep?.Invoke(1));
            shopButton.onClick.AddListener(() => ShopChosen?.Invoke());
            settingsButton.onClick.AddListener(() => SettingsChosen?.Invoke());
            page.SetActive(false);
        }

        /// <summary>Shows the menu with the purse and Bibopzi's portrait (his hat).</summary>
        public void Show(int purse, Sprite hat)
        {
            if (!ready)
            {
                return;
            }

            coins.text = purse.ToString(System.Globalization.CultureInfo.InvariantCulture);
            portrait.sprite = hat;
            portrait.enabled = hat != null;
            page.SetActive(true);
        }

        /// <summary>
        /// Shows the fight of the ladder the arrows stopped on; one not yet won is drawn in the unavailable colour and its
        /// fight button says <see cref="LockedCaption"/> and does nothing.
        /// </summary>
        public void ShowOpponent(string opponentName, bool open)
        {
            if (!ready)
            {
                return;
            }

            opponentLabel.text = opponentName;
            opponentButton.image.color = open ? openColor : lockedColor;
            fightButton.interactable = open;
            fightLabel.text = open ? fightCaption : LockedCaption;
        }

        public void Hide()
        {
            if (ready)
            {
                page.SetActive(false);
            }
        }
    }
}
