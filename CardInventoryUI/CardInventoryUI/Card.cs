using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using MtgApiManager.Lib.Model;

namespace CardInventoryUI
{
    public class Card : INotifyPropertyChanged
    {
        public string Number { get; set; }
        public string Name { get; set; }
        public string Slot { get; set; }
        public string Rarity { get; set; }
        public string ManaCost { get; set; }
        public string Type { get; set; }
        public string PT { get; set; }
        public string Notes { get; set; }
        public string OracleText { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public List<string> Colours { get; set; } = new List<string>();
        public List<string> Archetypes { get; set; } = new List<string>();


        public string Layout { get; set; }
        public string Set { get; set; }
        public string[] Colors { get; set; }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));


        public void CalcCard()
        {
            CalcTags();
            CalcColors();
            if(!ManaCost.Contains("{"))
            {
                ManaCost = EncodeManaCost(ManaCost ?? "");
            }
        }

        public void CalcColors()
        {
            //use ManaCost to calculate the colors
            HashSet<string> colors = new HashSet<string>();
            if (string.IsNullOrEmpty(ManaCost))
            {
                Colors = Array.Empty<string>();
                return;
            }
            if (ManaCost.Contains("W")) colors.Add("W");
            if (ManaCost.Contains("U")) colors.Add("U");
            if (ManaCost.Contains("B")) colors.Add("B");
            if (ManaCost.Contains("R")) colors.Add("R");
            if (ManaCost.Contains("G")) colors.Add("G");
            Colors = colors.ToArray();
        }

        public void CalcTags()
        {
            if (Type.Contains("Creature"))
            {
                Tags.Add("Creature");
            }
            else
            {
                Tags.Add("Non-Creature");
            }
            if (Type.Contains("Artifact"))
            {
                Tags.Add("Artifact");
            }
            if (Type.Contains("Predator") || Type.Contains("Yautja"))
            {
                Tags.Add("Predator");
                Archetypes.Add("Predator");
            }
            if (Type.Contains("Alien") || Type.Contains("Xenomorph"))
            {
                Tags.Add("Alien");
            }
            if (Type.Contains("Marine"))
            {
                Tags.Add("Marine");
                Archetypes.Add("Marine");
            }
            if (Type.Contains("Enchantment"))
            {
                Tags.Add("Enchantment");
            }
            if (Type.Contains("Instant"))
            {
                Tags.Add("Instant");
            }
            if (Type.Contains("Sorcery"))
            {
                Tags.Add("Sorcery");
            }
            if (Type.Contains("Planeswalker"))
            {
                Tags.Add("Planeswalker");
            }
            if (Type.Contains("Land"))
            {
                Tags.Add("Land");
            }
            if (ManaCost.Contains("W"))
            {
                Colours.Add("White");
            }
            if (ManaCost.Contains("U"))
            {
                Colours.Add("Blue");
            }
            if (ManaCost.Contains("B"))
            {
                Colours.Add("Black");
            }
            if (ManaCost.Contains("R"))
            {
                Colours.Add("Red");
            }
            if (ManaCost.Contains("G"))
            {
                Colours.Add("Green");
            }
            if (Colours.Count == 0)
            {
                Colours.Add("Colourless");
            }
        }

        public static Card FromICard(ICard icard)
        {
            return new Card
            {
                Name = icard.Name,
                ManaCost = icard.ManaCost ?? "",
                Type = icard.Type ?? "",
                OracleText = icard.Text ?? "",
                Layout = icard.Layout ?? "normal",
                Set = icard.Set ?? "",
                Rarity = icard.Rarity ?? "common"
            };
        }
        public static Card FromCardDesign(CardDesign cardDesign)
        {
            return new Card
            {
                Name = cardDesign.Name,
                ManaCost = EncodeManaCost(cardDesign.ManaCost ?? ""),
                Type = cardDesign.Type ?? "",
                OracleText = cardDesign.Text ?? cardDesign.Notes ?? "Blank",
                Layout = "normal",
                Set = "",
                PT = cardDesign.PowerToughness ?? "",
                Rarity = cardDesign.Rarity ?? "common"
            };
        }
        private static string EncodeManaCost(string manaCost)
        {
            if (string.IsNullOrEmpty(manaCost)) return "";
            StringBuilder sb = new StringBuilder();
            foreach (char c in manaCost)
            {
                if (c == '{' || c == '}') continue;
                sb.Append($"{{{c}}}");
            }
            return sb.ToString();
        }
    }

    public class RenderOptions
    {
        public int Margin { get; set; } = 3;
        public bool Upscale { get; set; } = false;
        public string UpscalerModel { get; set; } = "div2k/rdn-C3-D10-G64-G064-x2";
    }
    
}
