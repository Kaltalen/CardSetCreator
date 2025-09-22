using MtgApiManager.Lib.Core;
using MtgApiManager.Lib.Model;
using MtgApiManager.Lib.Service;
using Microsoft.Maui.Controls;
using System.Diagnostics.Metrics;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;

namespace CardInventoryUI
{
    public partial class MainPage : ContentPage
    {
        int mode = 1;
        bool displaySets = true;
        Inventory _inventory => InventoryPage.Inventory;
        IMtgServiceProvider _serviceProvider;

        public MainPage()
        {

            InitializeComponent();
            _serviceProvider = new MtgServiceProvider();
            if(displaySets)
            {
                var setList = new List<SetEntry>();
                //setList.Add("All");
                ISetService service = _serviceProvider.GetSetService();
                IOperationResult<List<ISet>> result = service.AllAsync().Result;
                if (result.IsSuccess)
                {
                    List<ISet> sets = result.Value;

                    var orderedSets = sets.OrderBy(x => x.Name);
                    foreach (ISet set in orderedSets)
                    {
                        setList.Add(new SetEntry(set));
                    }
                }
                else
                {
                    var exception = result.Exception;
                    Console.WriteLine("ErrorSpecial" + exception);
                }
                SetPicker.ItemsSource = setList;
            }
        }

        private async void MTGSearch(object sender, EventArgs e)
        {
            CardView.Clear();
            CardViewTable.Clear();
            ICardService service = _serviceProvider.GetCardService();
            try
            {
                string setcode = "";
                if(SetPicker.SelectedIndex != -1)
                {
                    SetEntry item = (SetEntry)SetPicker.SelectedItem;
                    setcode = item._set.Code;
                }
                List<ICard> cards = new List<ICard>();

                 IOperationResult<List<ICard>> result = await service.Where(x => x.Name, SearchNameText.Text)
                    .Where(x => x.Set, setcode)
                    .Where(x => x.Type, SearchCardType.Text)
                    .Where(x => x.Text, SearchCardText.Text)
                    .Where(x => x.PageSize, 100).AllAsync();

                
                cards.AddRange(result.Value);
                if(result.PagingInfo.TotalPages>1)
                {

                    SearchNameText.Text = $"Pages: {result.PagingInfo.TotalPages}";
                }

                if (result.IsSuccess)
                {
                    TableRoot table = new TableRoot();
                    TableSection cells = new TableSection();
                    table.Add(cells);

                    string text = "";
                    int i = 0;

                    


                    foreach (ICard card in cards)
                    {
                        if(ShouldFilterCard(card, WhiteCheckbox.IsChecked, BlueCheckbox.IsChecked, BlackCheckbox.IsChecked, RedCheckbox.IsChecked, GreenCheckbox.IsChecked, ColourSearchStyleCheckbox.IsChecked))
                        {
                            continue;
                        }




                        text += $"{card.Name} - {string.Join(",", card.Colors == null ? new string[] { "" } : card.Colors)}\n";// - {card.SetName} - {card.Text} - {card.ImageUrl} - {string.Join(",", card.Colors == null ? new string[] { "" } : card.Colors)}\n";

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
                            ImageSource iSource = ImageSource.FromUri(imageUri);
                            ImageButton imageButton = new ImageButton()
                            {
                                Source = ImageSource.FromUri(imageUri),
                                WidthRequest = 200,
                                //HeightRequest = 370,
                                //Aspect = Aspect.Fill,
                            };

                            imageButton.Clicked += (object? sender, EventArgs e) => OnCardClick(card, sender, e);
                            CardView.Add(imageButton);
                        }
                        else if (mode == 2)
                        {
                            Image image = new Image
                            {
                                Source = ImageSource.FromUri(imageUri),
                                WidthRequest = 100,
                            };

                            Label name = new Label();
                            name.Text = card.Name + $"- { string.Join(",", card.Colors == null ? new string[] { "" } : card.Colors)}";
                            Label set = new Label();
                            set.Text = card.SetName;
                            Label cardText = new Label();
                            cardText.Text = card.Text;
                            Label manaCost = new Label();
                            manaCost.Text = card.ManaCost;

                            CardViewGrid.AddWithSpan(image, i, 0, 2, 1);
                            CardViewGrid.AddWithSpan(name, i, 1, 1, 1);
                            CardViewGrid.AddWithSpan(manaCost, i, 2, 1, 1);
                            CardViewGrid.AddWithSpan(set, i, 3, 1, 1);
                            CardViewGrid.AddWithSpan(cardText, i + 1, 1, 1, 3);
                        }
                        else if (mode == 3)
                        {
                            ViewCell viewCell = new ViewCell();
                            Grid grid = new Grid();

                            Image image = new Image
                            {
                                Source = ImageSource.FromUri(imageUri),
                                WidthRequest = 100,
                            };

                            Label name = new Label();
                            name.Text = card.Name;
                            Label set = new Label();
                            set.Text = card.SetName;
                            Label cardText = new Label();
                            cardText.Text = card.Text;
                            Label manaCost = new Label();
                            manaCost.Text = card.ManaCost;

                            grid.AddWithSpan(image, 0, 0, 2, 1);
                            grid.AddWithSpan(name, 0, 1, 1, 1);
                            grid.AddWithSpan(manaCost, 0, 2, 1, 1);
                            grid.AddWithSpan(set, 0, 3, 1, 1);
                            grid.AddWithSpan(cardText, 1, 1, 1, 3);
                            viewCell.AddLogicalChild(grid);
                            CardViewTable.Add(viewCell);
                        }
                        i++;
                        i++;
                    }

                }
                else
                {
                    var exception = result.Exception;
                    Console.WriteLine("ErrorSpecial" + exception);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex);
            }

        }

        private void OnCardSave(ICard card, object sender, EventArgs e)
        {
            try
            {
                _inventory.AddCard(card, int.Parse(CountEntry.Text), Location1Entry.Text, Location2Entry.Text);

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex);
            }

        }

        private bool ShouldFilterCard(ICard card, bool white, bool blue, bool black, bool red, bool green, bool multi)
        {
            //Give me anything that has at least one of these colours
            if (white && card.Colors != null && card.Colors.Contains("W"))
            {
                //do nothing
            }
            else if (blue && card.Colors != null && card.Colors.Contains("U"))
            {
                //do nothing
            }
            else if (black && card.Colors != null && card.Colors.Contains("B"))
            {
                //do nothing
            }
            else if (red && card.Colors != null && card.Colors.Contains("R"))
            {
                //do nothing
            }
            else if (green && card.Colors != null && card.Colors.Contains("G"))
            {
                //do nothing
            }
            else
            {
                if (card.Colors != null)
                {
                    return true;
                }
            }

            return false;
        }

        private void OnCardClick(ICard card, object sender, EventArgs e)
        {
            try
            {
                var imageUri = new Uri("https://static.wikia.nocookie.net/mtgsalvation_gamepedia/images/0/07/Cardback_yellow.jpg/revision/latest?cb=20130727091021");

                if (card.ImageUrl != null)
                {
                    imageUri = card.ImageUrl;
                }
                SelectedCardImage.Source = ImageSource.FromUri(imageUri);

                SelectedCardName.Text = card.Name;
                SelectedCardCmc.Text = card.Cmc.ToString();
                SelectedCardType.Text = card.Type;
                SelectedCardText.Text = card.Text;
                SelectedCardSet.Text = card.Set;
                AddToInventoryBtn.Clicked += (object? sender, EventArgs e) => OnCardSave(card, sender, e);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex);
            }
        }

    }

}
