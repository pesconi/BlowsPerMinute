using System;
using JungleDegree.StudioCast;
using UnityEngine;

namespace JungleDegree.BlowsPerMinute
{
    /// <summary>What the shop sells (GDD 6.1): hand-wrap colours and Bibopzi's hats, looks only; the first of each is free.</summary>
    public enum ShopKind : byte
    {
        Wrap = 0,
        Hat = 1,
    }

    public readonly struct ShopItem
    {
        public ShopItem(string id, string name, int price)
        {
            Id = id;
            Name = name;
            Price = price;
        }

        public string Id { get; }

        /// <summary>The name on the shelf (Portuguese).</summary>
        public string Name { get; }

        public int Price { get; }
    }

    /// <summary>The catalogue as data. An item's place in its list is its bit in the save: new items only go at the end (T43).</summary>
    public static class ShopCatalog
    {
        public const int MaxItemsPerKind = 30;

        /// <summary>Wrap colours (the shader's _WrapColor); the first is the one the hands have from the start.</summary>
        public static readonly ShopItem[] Wraps =
        {
            new ShopItem("turquesa", "TURQUESA", 0),
            new ShopItem("vermelha", "VERMELHA", 80),
            new ShopItem("amarela", "AMARELA", 120),
            new ShopItem("roxa", "ROXA", 160),
            new ShopItem("laranja", "LARANJA", 200),
            new ShopItem("branca", "BRANCA", 260),
        };

        /// <summary>The shader's _WrapColor of each of <see cref="Wraps"/>, in the same order (the first is the one the hands start with).</summary>
        public static readonly Color32[] WrapColors =
        {
            new Color32(0x27, 0xB3, 0x9E, 0xFF),
            new Color32(0xD8, 0x36, 0x2F, 0xFF),
            new Color32(0xF2, 0xC2, 0x30, 0xFF),
            new Color32(0x8A, 0x4F, 0xD6, 0xFF),
            new Color32(0xF2, 0x8A, 0x2E, 0xFF),
            new Color32(0xF1, 0xEC, 0xE0, 0xFF),
        };

        /// <summary>Hats, in the order of the studio cast's (the first, "base", is no hat).</summary>
        public static readonly ShopItem[] Hats =
        {
            new ShopItem("base", "SEM CHAPÉU", 0),
            new ShopItem("chef", "COZINHEIRO", 150),
            new ShopItem("cap", "BONÉ", 200),
            new ShopItem("straw", "PALHA", 250),
            new ShopItem("hardhat", "CAPACETE", 300),
            new ShopItem("miner", "MINEIRO", 350),
            new ShopItem("fire", "BOMBEIRO", 400),
            new ShopItem("heli", "PILOTO", 500),
        };

        public static ShopItem[] Of(ShopKind kind) => kind == ShopKind.Wrap ? Wraps : Hats;

        public static int TotalPrice
        {
            get
            {
                int total = 0;
                foreach (ShopItem item in Wraps)
                {
                    total += item.Price;
                }

                foreach (ShopItem item in Hats)
                {
                    total += item.Price;
                }

                return total;
            }
        }

        /// <summary>Null when the shelves are sound: the first of each free, ids unique, hats known to the cast, prices rising.</summary>
        public static string Validate()
        {
            foreach (ShopKind kind in new[] { ShopKind.Wrap, ShopKind.Hat })
            {
                ShopItem[] items = Of(kind);
                if (items.Length < 1 || items.Length > MaxItemsPerKind || items[0].Price != 0)
                {
                    return kind + ": the first item must exist and be free, and there are at most " + MaxItemsPerKind;
                }

                for (int i = 0; i < items.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(items[i].Id) || string.IsNullOrWhiteSpace(items[i].Name) || (i > 0 && items[i].Price <= 0)
                        || Array.FindIndex(items, other => other.Id == items[i].Id) != i)
                    {
                        return kind + ": item " + i + " has no id or name, a repeated id or a price that is not positive";
                    }
                }
            }

            if (WrapColors.Length != Wraps.Length)
            {
                return "every wrap needs its colour";
            }

            foreach (ShopItem hat in Hats)
            {
                if (Array.FindIndex(BibopziHats.All, known => known.Id == hat.Id) < 0)
                {
                    return "the cast has no hat '" + hat.Id + "'";
                }
            }

            return null;
        }
    }
}
