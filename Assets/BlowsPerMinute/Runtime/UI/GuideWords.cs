using System;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>
    /// Every word of the guide before a fight (L.4d), in one place as data: the warm-up's page, the bag, the refusals and
    /// the rules. Serialized on the <see cref="GuideScreen"/> (tunable in the scene, checked by <see cref="Validate"/>).
    /// </summary>
    [Serializable]
    public sealed class GuideWords
    {
        public const int MaxLength = 160;

        [Header("Warm-up page")]
        public string introTitle = "AQUECIMENTO";
        public string introBody = "Toque na tela junto com cada batida da música, até ela parar.\nIsso acerta o atraso do som do seu celular.";
        public string introTip = "Use fone com fio ou o som bem alto.";
        public string start = "COMEÇAR";

        /// <summary>The caption of the button that changes the opponent (rules page and result).</summary>
        public static string OpponentCaption(string opponentName) => "ADVERSÁRIO: " + opponentName;

        /// <summary>The result's coin line (L.6): what the fight paid, the purse, and the fight it opened.</summary>
        public static string Payout(FightPayout paid, int purse)
        {
            string line = "+" + paid.Coins + " moedas (total " + purse + ")";
            return paid.Opened ? line + "\nNOVA LUTA LIBERADA" : line;
        }

        [Header("On the bag")]
        public string bagLine = "TOQUE JUNTO COM\nCADA BATIDA";
        public string counterLabel = "TOQUES DE 16";
        public string early = "CEDO DEMAIS! Espere a batida";
        public string late = "ATRASADO! Toque junto com a batida";

        [Header("Refused round")]
        public string tooFewTouches = "FALTARAM TOQUES\nToque em todas as batidas, até o fim.";
        public string tooSpread = "TOQUES IRREGULARES\nSiga a música com calma, sempre no ritmo.";
        public string outOfRange = "NÃO DEU PARA MEDIR\nAumente o som ou use fone com fio.";
        public string retry = "TENTAR DE NOVO";

        [Tooltip("The taken round; {0} is the latency in ms.")]
        public string calibrated = "PRONTO!\nSom ajustado: {0} ms";

        [Header("Rules page")]
        public string rulesTitle = "COMO LUTAR";
        public string rulesLead = "Você só defende. A nota chega ao ALVO na batida.";
        public string ruleParry = "VERDE: toque quando a nota chegar ao alvo, para APARAR.";
        public string ruleDodge = "ROXO, AZUL e ROSA: deslize para onde a seta aponta, no alvo.";
        public string ruleRehearsal = "A TRILHA mostra os golpes vindo. Notas ligadas vêm juntas.";
        public string ruleCounter = "Defendeu? O contra-ataque é automático.";
        public string ruleFury = "Stamina dele no fim: FÚRIA! Toque à vontade; na batida vale dobro.";
        public string fight = "LUTAR!";
        public string redo = "REFAZER AQUECIMENTO";

        /// <summary>The rule lines in the order of the rules page's rows.</summary>
        public string[] RuleLines() => new[] { ruleParry, ruleDodge, ruleRehearsal, ruleCounter, ruleFury };

        /// <summary>Null when every line is there and short enough, else what is wrong.</summary>
        public string Validate()
        {
            string[] all =
            {
                introTitle, introBody, introTip, start, bagLine, counterLabel, early, late, tooFewTouches, tooSpread, outOfRange,
                retry, calibrated, rulesTitle, rulesLead, ruleParry, ruleDodge, ruleRehearsal, ruleCounter, ruleFury,
                fight, redo,
            };
            for (int i = 0; i < all.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(all[i]) || all[i].Length > MaxLength)
                {
                    return $"guide words: line {i} is empty or longer than {MaxLength}";
                }
            }

            return calibrated.Contains("{0}") ? null : "guide words: the calibrated line needs {0} for the ms";
        }
    }
}
