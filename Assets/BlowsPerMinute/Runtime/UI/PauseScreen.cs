using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// The page over a paused fight (L.7d): "PAUSA" with the buttons to go on and to leave, then the confirmation that leaving
    /// pays nothing. It only shows words and reports the two buttons; <see cref="PauseFlow"/> decides what each one means.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PauseScreen : MonoBehaviour
    {
        public const string PauseTitle = "PAUSA";
        public const string PauseLine = "A luta espera por você.";
        public const string ContinueCaption = "CONTINUAR";
        public const string LeaveCaption = "SAIR";
        public const string ConfirmTitle = "SAIR DA LUTA?";
        public const string ConfirmLine = "Sair agora não rende\nmoedas nem estrelas.";
        public const string StayCaption = "FICAR";

        [SerializeField] private GameObject page;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text line;
        [SerializeField] private Button keepButton;
        [SerializeField] private TMP_Text keepLabel;
        [SerializeField] private Button leaveButton;
        [SerializeField] private TMP_Text leaveLabel;

        private bool ready;

        /// <summary>The top button: go on (pause page) or stay (confirmation).</summary>
        public event Action KeepChosen;

        /// <summary>The bottom button: ask to leave (pause page) or leave for good (confirmation).</summary>
        public event Action LeaveChosen;

        public bool IsShowing => page != null && page.activeSelf;

        private void Awake()
        {
            ready = page != null && title != null && line != null && keepButton != null && keepLabel != null
                && leaveButton != null && leaveLabel != null;
            if (!ready)
            {
                Debug.LogError("[Fight] pause screen: missing pieces", this);
                enabled = false;
                return;
            }

            keepButton.onClick.AddListener(() => KeepChosen?.Invoke());
            leaveButton.onClick.AddListener(() => LeaveChosen?.Invoke());
            page.SetActive(false);
        }

        /// <summary>Shows the pause page, or its confirmation.</summary>
        public void Show(bool confirming)
        {
            if (!ready)
            {
                return;
            }

            title.text = confirming ? ConfirmTitle : PauseTitle;
            line.text = confirming ? ConfirmLine : PauseLine;
            keepLabel.text = confirming ? StayCaption : ContinueCaption;
            leaveLabel.text = LeaveCaption;
            page.SetActive(true);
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
