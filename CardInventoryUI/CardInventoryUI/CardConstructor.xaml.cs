using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

//using CommunityToolkit.Maui.Alerts;
//using CommunityToolkit.Maui.Storage;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using MtgApiManager.Lib.Core;
using MtgApiManager.Lib.Model;
using MtgApiManager.Lib.Service;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CardInventoryUI
{
    public partial class CardConstructor : ContentPage
    {
        public Card Card { get; set; } = new();
        public RenderOptions RenderOptions { get; set; } = new();
        public string[] Rarities { get; set; } = { "common", "uncommon", "rare", "mythic", "special" };

        public string CardJson => JsonSerializer.Serialize(Card, new JsonSerializerOptions { WriteIndented = true });

        private bool _rendering;
        public bool IsNotRendering => !_rendering;

        public CardConstructor()
        {
            InitializeComponent();
            BindingContext = this;
        }

        private void OnNewCardClicked(object sender, EventArgs e)
        {
            Card = new Card
            {
                Name = "Card Name",
                ManaCost = "{1}{R}{G}{B}",
                TypeLine = "Supertype — Subtype(s)",
                OracleText = "{T}: Does something."
            };
            OnPropertyChanged(nameof(Card));
            OnPropertyChanged(nameof(CardJson));
        }

        private void OnSaveClicked(object sender, EventArgs e)
        {
            // Example: save to local file
            var path = Path.Combine(FileSystem.AppDataDirectory, "card.json");
            File.WriteAllText(path, CardJson);
        }

        private async void OnLoadCardClicked(object sender, EventArgs e)
        {
            var name = SearchCardEntry.Text;
            if (string.IsNullOrWhiteSpace(name)) return;

            using var http = new HttpClient();
            var result = await http.GetFromJsonAsync<Card>(
                $"https://api.scryfall.com/cards/named?fuzzy={name}");

            if (result != null)
            {
                Card = result;
                OnPropertyChanged(nameof(Card));
                OnPropertyChanged(nameof(CardJson));
            }
        }

        private void OnRenderClicked(object sender, EventArgs e)
        {
            _rendering = true;
            OnPropertyChanged(nameof(IsNotRendering));

            // TODO: Implement PNG rendering logic

            _rendering = false;
            OnPropertyChanged(nameof(IsNotRendering));
        }
    }

}
