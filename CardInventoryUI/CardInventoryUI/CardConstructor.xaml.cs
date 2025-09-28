using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
//using CommunityToolkit.Maui.Alerts;
//using CommunityToolkit.Maui.Storage;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using MtgApiManager.Lib.Core;
using MtgApiManager.Lib.Model;
using MtgApiManager.Lib.Service;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;
using Windows.System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CardInventoryUI
{
    public partial class CardConstructor : ContentPage
    {
        public Card Card { get; set; } = new();
        private Card? _card;
       // public string CardJson => JsonSerializer.Serialize(Card, new JsonSerializerOptions { WriteIndented = true });

        IMtgServiceProvider _serviceProvider;

        public CardConstructor()
        {
            InitializeComponent();
            BindingContext = this;
            //_serviceProvider = new MtgServiceProvider();
        }

        //private void OnSaveClicked(object sender, EventArgs e)
        //{
        //    // Example: save to local file
        //    var path = Path.Combine(FileSystem.AppDataDirectory, "card.json");
        //    File.WriteAllText(path, CardJson);
        //}
        private async void OnLoadCardClicked(object sender, EventArgs e)
        {
            // For testing, load from embedded JSON or local file
            var json = """
        {
            "Name": "Test Knight",
            "ManaCost": "{2}{U}",
            "TypeLine": "Creature — Human Knight",
            "PT": "2/2",
            "OracleText": "First strike\nWhenever Test Knight attacks, draw a card.",
            "ArtFile": "Resources/Images/test_art.png",
            "FrameFile": "Resources/Images/frame_normal.png",
            "SetSymbolFile": "Resources/Images/set_symbol.png"
        }
        """;

            _card = JsonSerializer.Deserialize<Card>(json);
            CardCanvas.InvalidateSurface();
        }
        //private async void OnLoadCardClicked(object sender, EventArgs e)
        //{
        //    using var http = new HttpClient();

        //    ICardService service = _serviceProvider.GetCardService();
        //    try
        //    {
        //        IOperationResult<ICard> result = await service.FindAsync("black lotus");


        //        if (result.IsSuccess)
        //        {
        //            ICard card = result.Value;
        //            // Example: Black Lotus
        //            //var card = await http.GetFromJsonAsync<Card>(
        //            //    "https://api.scryfall.com/cards/named?fuzzy=smallpox");

        //            if (card == null) return;
        //            CardDrawable cd = new CardDrawable();
        //            cd.Card = Card.FromICard(card);

        //            // Use Scryfall art image + your local frame assets
        //            cd.ArtUrl = card.ImageUrl.ToString();
        //            cd.FrameUrl = "https://i.pinimg.com/736x/ad/21/db/ad21db2b9deff462fff2636440140cc8.jpg";// "https://example.com/frames/black-border.png";
        //            cd.SetSymbolUrl = "https://www.clipartmax.com/png/middle/132-1327289_released-mtg-mirage-set-symbol.png";// "https://example.com/symbols/lea.png";

        //            await cd.LoadAssetsAsync();

        //            CardCanvas.Invalidate(); // redraw
        //        }
        //        else
        //        {
        //            var exception = result.Exception;
        //            Console.WriteLine("ErrorSpecial" + exception);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error" + ex);
        //    }


        //}
        private void OnPaintSurface(object sender, SKPaintSurfaceEventArgs e)
        {
            var renderer = new CardRenderer();
            renderer.OnPaintSurface(sender, e, _card);
        }
        private void DrawImageIfExists(SKPaintSurfaceEventArgs e, string? path, SKRect rect)
        {
            var canvas = e.Surface.Canvas;
            if (string.IsNullOrWhiteSpace(path)) return;
            if (!File.Exists(path)) return;
            using var bitmap = SKBitmap.Decode(path);
            if (bitmap != null)
                canvas.DrawBitmap(bitmap, rect);
        }
        private void DrawImageIfExists(SKPaintSurfaceEventArgs e, string? path, double percentOffsetX, double percentOffsetY, double xScale, double yScale)
        {
            var canvas = e.Surface.Canvas;

            if (string.IsNullOrWhiteSpace(path)) return;
            if (!File.Exists(path)) return;


            using var bitmap = SKBitmap.Decode(path);
            
            int canvasWidth = e.Info.Width;
            int canvasHeight = e.Info.Height;
            int scaledImageWidth = (int)(bitmap.Width * xScale);
            int scaledImageHeight = (int)(bitmap.Height * yScale);
            int xCenteringOffset = (canvasWidth - scaledImageWidth) / 2;
            int yCenteringOffset = (canvasHeight - scaledImageHeight) / 2;
            int xOffset = xCenteringOffset + (int)(percentOffsetX* scaledImageWidth);
            int yOffset = yCenteringOffset + (int)(percentOffsetY * scaledImageHeight);


            SKRect rect = new SKRect(xOffset, yOffset, xOffset+scaledImageWidth, yOffset + scaledImageHeight);
            


            if (bitmap != null)
                canvas.DrawBitmap(bitmap, rect);
        }
        string GetFramePath(Card card)
        {
            if (card.TypeLine.Contains("Artifact"))
                return "frames/Artifact.png";
            //if (card.TypeLine.Contains("Land"))
            //    return "frames/land.png";
            //if (card.TypeLine.Contains("Planeswalker"))
            //    return "frames/planeswalker.png";

            if (card.Colors == null || card.Colors.Length == 0)
                return "frames/Colourless.png";
            if (card.Colors.Length > 1)
                return "frames/Gold.png";

            return card.Colors[0] switch
            {
                "W" => "frames/W.png",
                "U" => "frames/U.png",
                "B" => "frames/B.png",
                "R" => "frames/R.png",
                "G" => "frames/G.png",
                _ => "frames/Colourless.png"
            };
        }
        string GetManaPath(Card card)
        {
            //if (card.TypeLine.Contains("Artifact"))
            //    return "color_indicators/Artifact.png";
            //if (card.TypeLine.Contains("Land"))
            //    return "frames/land.png";
            //if (card.TypeLine.Contains("Planeswalker"))
            //    return "frames/planeswalker.png";

            //if (card.Colors == null || card.Colors.Length == 0)
            //    return "color_indicators/Colourless.png";
            //if (card.Colors.Length > 1)
            //    return "color_indicators/Gold.png";

            return card.Colors[0] switch
            {
                "W" => "symbols/W.svg",
                "U" => "symbols/U.svg",
                "B" => "symbols/B.svg",
                "R" => "symbols/R.svg",
                "G" => "symbols/G.svg",
                _ => "symbols/W.svg"
            };
        }
        string GetPTPath(Card card)
        {
            if (card.TypeLine.Contains("Artifact"))
                return "color_indicators/Artifact.png";
            //if (card.TypeLine.Contains("Land"))
            //    return "frames/land.png";
            //if (card.TypeLine.Contains("Planeswalker"))
            //    return "frames/planeswalker.png";

            if (card.Colors == null || card.Colors.Length == 0)
                return "color_indicators/Colourless.png";
            if (card.Colors.Length > 1)
                return "color_indicators/Gold.png";

            return card.Colors[0] switch
            {
                "W" => "pt_boxes/W.png",
                "U" => "pt_boxes/U.png",
                "B" => "pt_boxes/B.png",
                "R" => "pt_boxes/R.png",
                "G" => "pt_boxes/G.png",
                _ => "pt_boxes/Colourless.png"
            };
        }
        string GetBoxesPath(Card card)
        {
            if (card.TypeLine.Contains("Artifact"))
                return "boxes/Artifact.png";
            //if (card.TypeLine.Contains("Land"))
            //    return "frames/land.png";
            //if (card.TypeLine.Contains("Planeswalker"))
            //    return "frames/planeswalker.png";

            if (card.Colors == null || card.Colors.Length == 0)
                return "boxes/Colourless.png";
            if (card.Colors.Length > 1)
                return "boxes/Gold.png";

            return card.Colors[0] switch
            {
                "W" => "boxes/W.png",
                "U" => "boxes/U.png",
                "B" => "boxes/B.png",
                "R" => "boxes/R.png",
                "G" => "boxes/G.png",
                _ => "boxes/Colourless.png"
            };
        }
        string GetBgPath(Card card)
        {
            if (card.TypeLine.Contains("Artifact"))
                return "bg/Artifact.png";
            //if (card.TypeLine.Contains("Land"))
            //    return "frames/land.png";
            //if (card.TypeLine.Contains("Planeswalker"))
            //    return "frames/planeswalker.png";

            if (card.Colors == null || card.Colors.Length == 0)
                return "bg/Colourless.png";
            if (card.Colors.Length > 1)
                return "bg/Gold.png";

            return card.Colors[0] switch
            {
                "W" => "bg/W.png",
                "U" => "bg/U.png",
                "B" => "bg/B.png",
                "R" => "bg/R.png",
                "G" => "bg/G.png",
                _ => "bg/Colourless.png"
            };
        }

        string GetSetSymbolPath(string setCode)
            => $"set_symbols/{setCode.ToLower()}.png";

        string GetRarityPath(string rarity)
            => rarity.ToLower() switch
            {
                "common" => "rarity/common.png",
                "uncommon" => "rarity/uncommon.png",
                "rare" => "rarity/rare.png",
                "mythic" => "rarity/mythic.png",
                _ => "rarity/common.png"
            };

        bool NeedsHolofoil(string rarity)
            => rarity == "rare" || rarity == "mythic";

    }

}
