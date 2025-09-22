using MtgApiManager.Lib.Core;
using MtgApiManager.Lib.Model;
using MtgApiManager.Lib.Service;
using Microsoft.Maui.Controls;

namespace CardInventoryUI
{
    public partial class DeckPage : ContentPage
    {
        int mode = 1;
        bool displaySets = false;
        Inventory _inventory => InventoryPage.Inventory;
        IMtgServiceProvider _serviceProvider;

        public DeckPage()
        {
            InitializeComponent();

            _serviceProvider = new MtgServiceProvider();
            if(displaySets)
            {
                
            }
        }

        private void MTGSearch(object sender, EventArgs e)
        {
            CardView.Clear();
            ICardService service = _serviceProvider.GetCardService();
            try
            {
                IEnumerable<InventoryEntry> cards = _inventory.Search(SearchNameText.Text, "", SearchCardText.Text);
                TableRoot table = new TableRoot();
                TableSection cells = new TableSection();
                table.Add(cells);

                string text = "";
                int i = 0;

                foreach (InventoryEntry cardEntry in cards)
                {
                    var card = cardEntry.card;
                    //Filter
                    if (ColourSearchStyleCheckbox.IsChecked)
                    {
                        //Give me anything that has all of these colours
                        if (WhiteCheckbox.IsChecked)
                        {
                            if (card.Colors == null || !card.Colors.Contains("W"))
                            {
                                continue;
                            }
                        }
                        if (BlueCheckbox.IsChecked)
                        {
                            if (card.Colors == null || !card.Colors.Contains("U"))
                            {
                                continue;
                            }
                        }
                        if (BlackCheckbox.IsChecked)
                        {
                            if (card.Colors == null || !card.Colors.Contains("B"))
                            {
                                continue;
                            }
                        }
                        if (RedCheckbox.IsChecked)
                        {
                            if (card.Colors == null || !card.Colors.Contains("R"))
                            {
                                continue;
                            }
                        }
                        if (GreenCheckbox.IsChecked)
                        {
                            if (card.Colors == null || !card.Colors.Contains("G"))
                            {
                                continue;
                            }
                        }
                    }
                    else
                    {
                        //Give me anything that has at least one of these colours
                        if (WhiteCheckbox.IsChecked && card.Colors != null && card.Colors.Contains("W"))
                        {
                            //do nothing
                        }
                        else if (BlueCheckbox.IsChecked && card.Colors != null && card.Colors.Contains("U"))
                        {
                            //do nothing
                        }
                        else if (BlackCheckbox.IsChecked && card.Colors != null && card.Colors.Contains("B"))
                        {
                            //do nothing
                        }
                        else if (RedCheckbox.IsChecked && card.Colors != null && card.Colors.Contains("R"))
                        {
                            //do nothing
                        }
                        else if (GreenCheckbox.IsChecked && card.Colors != null && card.Colors.Contains("G"))
                        {
                            //do nothing
                        }
                        else
                        {
                            if (card.Colors != null)
                            {
                                continue;
                            }
                        }
                    }


                    text += $"{card.Name}\n";// - {card.SetName} - {card.Text} - {card.ImageUrl} - {string.Join(",", card.Colors == null ? new string[] { "" } : card.Colors)}\n";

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
                    i++;
                    i++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex);
            }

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

                SearchNameText.Text = card.SetName;
                if (sender is ImageButton)
                {
                    var image = (ImageButton)sender;
                    if(image.CornerRadius == 2)
                    {
                        image.BorderColor = new Color(255, 255, 255);
                        image.CornerRadius = 1;
                    }
                    else
                    {
                        image.BorderColor = new Color(255, 0, 0);
                        image.CornerRadius = 2;
                    }
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex);
            }

        }
    }

}
