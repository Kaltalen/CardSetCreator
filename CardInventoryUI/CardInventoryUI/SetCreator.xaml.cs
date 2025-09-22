using MtgApiManager.Lib.Core;
using MtgApiManager.Lib.Model;
using MtgApiManager.Lib.Service;
using Microsoft.Maui.Controls;

namespace CardInventoryUI
{
    public partial class SetCreator : ContentPage
    {
        int mode = 1;
        bool displaySets = false;
        Inventory _inventory => InventoryPage.Inventory;
        IMtgServiceProvider _serviceProvider;

        public SetCreator()
        {
            InitializeComponent();

            _serviceProvider = new MtgServiceProvider();
            if(displaySets)
            {
                
            }
        }

        private void MTGSearch(object sender, EventArgs e)
        {
            

        }

        private void DrawHand(object sender, EventArgs e)
        {
            CardView.Clear();
            try
            {
                IEnumerable<ICard> cards = _inventory.All();
                var rand = new Random();
                var hand = cards.OrderBy(x => rand.Next()).Take(7);

                foreach (ICard card in hand)
                {
                   
                    var imageUri = new Uri("https://static.wikia.nocookie.net/mtgsalvation_gamepedia/images/0/07/Cardback_yellow.jpg/revision/latest?cb=20130727091021");

                    if (card.ImageUrl != null)
                    {
                        imageUri = card.ImageUrl;
                    }

                    if (mode == 0)
                    {

                        Image image = new Image
                        {
                            Source = ImageSource.FromUri(imageUri),
                            WidthRequest = 200
                        };
                        CardView.Add(image);
                    }
                    else if (mode == 1)
                    {
                        ImageButton imageButton = new ImageButton()
                        {

                            Aspect = Aspect.Fill,
                            Source = ImageSource.FromUri(imageUri),
                            BorderWidth = 3,
                            CornerRadius = 1,
                            BorderColor = new Color(255, 255, 255),
                        };

                        imageButton.Clicked += (object? sender, EventArgs e) => OnCardClick(card, sender, e);
                        CardView.Add(imageButton);
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex);
            }

        }

        private void OnCardClick(ICard card, object sender, EventArgs e)
        {
            try
            {

                
                
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex);
            }

        }
    }

}
