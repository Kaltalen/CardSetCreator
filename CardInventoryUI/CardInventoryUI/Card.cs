using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public Dictionary<string, string> ImageUris { get; set; } = new();
        public List<string> FrameEffects { get; set; } = new();
    }

    public class RenderOptions
    {
        public int Margin { get; set; } = 3;
        public bool Upscale { get; set; } = false;
        public string UpscalerModel { get; set; } = "div2k/rdn-C3-D10-G64-G064-x2";
    }
}
