using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MtgApiManager.Lib.Model;

namespace CardInventoryUI
{
    public class Card
    {
        public string Name { get; set; }
        public string ManaCost { get; set; }
        public string TypeLine { get; set; }
        public string OracleText { get; set; }
        public string Layout { get; set; }
        public string Set { get; set; }
        public string Rarity { get; set; }
        public string PT { get; set; }
        public string[] Colors { get; set; }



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


        public static Card FromICard(ICard icard)
        {
            return new Card
            {
                Name = icard.Name,
                ManaCost = icard.ManaCost ?? "",
                TypeLine = icard.Type ?? "",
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
                ManaCost = cardDesign.ManaCost ?? "",
                TypeLine = cardDesign.Type ?? "",
                OracleText = cardDesign.Text ?? cardDesign.Notes ?? "Blank",
                Layout = "normal",
                Set = "",
                PT = cardDesign.PowerToughness ?? "",
                Rarity = cardDesign.Rarity ?? "common"
            };
        }
    }

    public class RenderOptions
    {
        public int Margin { get; set; } = 3;
        public bool Upscale { get; set; } = false;
        public string UpscalerModel { get; set; } = "div2k/rdn-C3-D10-G64-G064-x2";
    }
    
}
