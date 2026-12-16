using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The visual shop (L.8, GDD 6.1): two shelves, the hand wraps and Bibopzi's hats, in a grid of buttons (a name and the
    /// price, or "USANDO" on the worn one and "SEU" on one owned). A tap buys what the purse affords and wears it, or wears
    /// what is owned. Looks only: nothing here touches the fight. The screen reads and changes the profile it is shown with and
    /// reports <see cref="Changed"/> so the director saves it and paints the hands.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ShopScreen : MonoBehaviour
    {
        public const int Slots = 8;

        [SerializeField] private GameObject page;
        [SerializeField] private TMP_Text coins;
        [SerializeField] private TMP_Text message;
        [SerializeField] private Image portrait;
        [SerializeField] private Button wrapsTab;
        [SerializeField] private Button hatsTab;
        [SerializeField] private Button[] slots = Array.Empty<Button>();
        [SerializeField] private TMP_Text[] slotNames = Array.Empty<TMP_Text>();
        [SerializeField] private TMP_Text[] slotStates = Array.Empty<TMP_Text>();
        [Tooltip("The wrap's colour on each slot (the wraps tab); hidden on the hats tab.")]
        [SerializeField] private Image[] swatches = Array.Empty<Image>();
        [Tooltip("Bibopzi's portrait in each hat, in the order of ShopCatalog.Hats.")]
        [SerializeField] private Sprite[] hatPortraits = Array.Empty<Sprite>();
        [SerializeField] private Button backButton;
        [SerializeField] private string wornWord = "USANDO";
        [SerializeField] private string ownedWord = "SEU";
        [SerializeField] private string boughtLine = "COMPRADO!";
        [SerializeField] private string brokeLine = "FALTAM {0} MOEDAS";

        private bool ready;
        private PlayerProfile profile;
        private ShopKind shelf;

        public event Action Changed;

        public event Action Back;

        public bool IsShowing => page != null && page.activeSelf;

        /// <summary>Bibopzi's portrait in the hat he wears (null when the portraits are not there).</summary>
        public Sprite HatPortrait(int hat) => hat >= 0 && hat < hatPortraits.Length ? hatPortraits[hat] : null;

        private void Awake()
        {
            ready = page != null && coins != null && message != null && portrait != null && wrapsTab != null && hatsTab != null
                && backButton != null && slots.Length == Slots && slotNames.Length == Slots && slotStates.Length == Slots
                && swatches.Length == Slots && hatPortraits.Length == ShopCatalog.Hats.Length;
            if (!ready)
            {
                Debug.LogError("[Shop] missing pieces", this);
                enabled = false;
                return;
            }

            wrapsTab.onClick.AddListener(() => Open(ShopKind.Wrap));
            hatsTab.onClick.AddListener(() => Open(ShopKind.Hat));
            backButton.onClick.AddListener(() => Back?.Invoke());
            for (int i = 0; i < slots.Length; i++)
            {
                int index = i;
                slots[i].onClick.AddListener(() => Tap(index));
            }

            page.SetActive(false);
        }

        public void Show(PlayerProfile player)
        {
            if (!ready)
            {
                return;
            }

            profile = player;
            page.SetActive(true);
            Open(shelf);
        }

        public void Hide()
        {
            if (ready)
            {
                page.SetActive(false);
            }
        }

        private void Open(ShopKind kind)
        {
            shelf = kind;
            message.text = string.Empty;
            Refresh();
        }

        private void Refresh()
        {
            ShopItem[] items = ShopCatalog.Of(shelf);
            coins.text = profile.Coins.ToString(CultureInfo.InvariantCulture);
            portrait.sprite = hatPortraits[profile.Worn(ShopKind.Hat)];
            for (int i = 0; i < Slots; i++)
            {
                bool exists = i < items.Length;
                slots[i].gameObject.SetActive(exists);
                if (!exists)
                {
                    continue;
                }

                slotNames[i].text = items[i].Name;
                bool owned = profile.Owns(shelf, i);
                slotStates[i].text = profile.Worn(shelf) == i ? wornWord : owned ? ownedWord : items[i].Price.ToString(CultureInfo.InvariantCulture);
                swatches[i].gameObject.SetActive(shelf == ShopKind.Wrap);
                if (shelf == ShopKind.Wrap)
                {
                    swatches[i].color = ShopCatalog.WrapColors[i];
                }
            }
        }

        private void Tap(int item)
        {
            if (profile == null)
            {
                return;
            }

            ShopItem[] items = ShopCatalog.Of(shelf);
            message.text = string.Empty;
            if (!profile.Owns(shelf, item))
            {
                BuyResult result = profile.TryBuy(shelf, item);
                if (result == BuyResult.NotEnoughCoins)
                {
                    message.text = string.Format(CultureInfo.InvariantCulture, brokeLine, items[item].Price - profile.Coins);
                }
                else if (result == BuyResult.Bought)
                {
                    message.text = boughtLine;
                }
            }

            if (profile.TryWear(shelf, item))
            {
                Changed?.Invoke();
            }

            Refresh();
        }
    }
}
