using System;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The warm-up's words over the bag (GDD 9.4): the title, what to do ("toque no ritmo"), the touches counted so far, a
    /// skip button, and the outcome (calibrated, try again, factory value). The touch count is written from a number cache,
    /// so a tap does not allocate.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class WarmUpScreen : MonoBehaviour
    {
        [SerializeField] private GameObject page;
        [SerializeField] private TMP_Text instruction;
        [SerializeField] private TMP_Text counter;
        [SerializeField] private Button skipButton;

        private readonly NumberCache numbers = new NumberCache(string.Empty, 64);
        private int shownCount = -1;
        private bool ready;

        public event Action Skipped;

        private void Awake()
        {
            ready = page != null && instruction != null && counter != null && skipButton != null;
            if (!ready)
            {
                Debug.LogError("[Fight] warm-up screen: missing pieces", this);
                enabled = false;
                return;
            }

            skipButton.onClick.AddListener(() => Skipped?.Invoke());
            page.SetActive(false);
        }

        public void Show(string words)
        {
            if (!ready)
            {
                return;
            }

            instruction.text = words;
            ShowCount(0);
            skipButton.gameObject.SetActive(true);
            page.SetActive(true);
        }

        /// <summary>The outcome's words; the skip button goes away.</summary>
        public void Say(string words)
        {
            if (ready)
            {
                instruction.text = words;
                skipButton.gameObject.SetActive(false);
            }
        }

        public void ShowCount(int touches)
        {
            if (ready && touches != shownCount)
            {
                shownCount = touches;
                counter.text = numbers.Get(touches);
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
