using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The main menu (L.8): the coin purse, the portrait of Bibopzi in the hat he wears, the opponent of the next fight and
    /// the buttons that fight, change the opponent and open the shop and the settings. Written once when shown.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MenuScreen : MonoBehaviour
    {
        [SerializeField] private GameObject page;
        [SerializeField] private TMP_Text coins;
        [SerializeField] private Image portrait;
        [SerializeField] private Button fightButton;
        [SerializeField] private Button opponentButton;
        [SerializeField] private Button shopButton;
        [SerializeField] private Button settingsButton;

        private bool ready;

        public event Action FightChosen;

        public event Action OpponentChange;

        public event Action ShopChosen;

        public event Action SettingsChosen;

        public bool IsShowing => page != null && page.activeSelf;

        private void Awake()
        {
            ready = page != null && coins != null && portrait != null && fightButton != null && opponentButton != null
                && shopButton != null && settingsButton != null;
            if (!ready)
            {
                Debug.LogError("[Menu] missing pieces", this);
                enabled = false;
                return;
            }

            fightButton.onClick.AddListener(() => FightChosen?.Invoke());
            opponentButton.onClick.AddListener(() => OpponentChange?.Invoke());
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

        public void ShowOpponent(string opponentName)
        {
            TMP_Text label = opponentButton != null ? opponentButton.GetComponentInChildren<TMP_Text>(true) : null;
            if (label != null)
            {
                label.text = GuideWords.OpponentCaption(opponentName);
            }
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
