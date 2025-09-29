using System.Collections.ObjectModel;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;
//using CommunityToolkit.Maui.Alerts;
//using CommunityToolkit.Maui.Storage;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using MtgApiManager.Lib.Core;
using MtgApiManager.Lib.Model;
using MtgApiManager.Lib.Service;
using SkiaSharp.Views.Maui;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CardInventoryUI
{
    public partial class SetCreator : ContentPage
    {
        //private Card? _card;
        int mode = 0;
        List<CardDesign> cardDesigns = new List<CardDesign>();
        Inventory _inventory => InventoryPage.Inventory;
        IMtgServiceProvider _serviceProvider;

        private readonly CardViewModel _vm;
        public ICommand DrawCardCommand { get; }
        //public ObservableCollection<Card> Cards { get; set; } = new();
        public SetCreator()
        {
            InitializeComponent();

            //DrawCardCommand = new Command<Card>(OnDrawCard);
            //BindingContext = this; // 👈 Needed
            //_serviceProvider = new MtgServiceProvider();
            //CardDrawRequested += (s, e) =>
            //{
            //    CardCanvas.InvalidateSurface();
            //};
            _vm = new CardViewModel();
            BindingContext = _vm;

            // whenever selection or button sets a card, refresh canvas
            _vm.CardDrawRequested += (s, e) =>
            {
                CardCanvas.InvalidateSurface();
            };
        }

        private void MTGSearch(object sender, EventArgs e)
        {


        }
        private void OnPaintSurface(object sender, SKPaintSurfaceEventArgs e)
        {
            var renderer = new CardRenderer();
            renderer.OnPaintSurface(sender, e, _vm.SelectedCard);
        }
        //private Card _card;
        //public Card SelectedCard
        //{
        //    get => _card;
        //    set { _card = value; OnPropertyChanged(); OnDrawCard(_card); }
        //}

        private void OnDrawCard(Card selectedCard)
        {
            _vm.SelectedCard = selectedCard;
            // Then call InvalidateSurface on your SKCanvasView to redraw
            CardCanvas.InvalidateSurface();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // event you can listen to in code-behind if you want to force canvas redraw
        public event EventHandler CardDrawRequested;

        private void PickCSV(object sender, EventArgs e)
        {
            try
            {
                //DisplayAlert("File Picker Result", "hELLO", "OK");
                PickOptions options = PickOptions.Default;// new()
                                                          //{
                                                          //    PickerTitle = "Please select a CSV file",
                                                          //    FileTypes = customFileType,
                                                          //};

                FileResult myFileResult = null;
                Task.Run(async () =>
                {
                    myFileResult = await FilePicker.PickAsync();
                }).Wait();


                //var result = FilePicker.Default.PickAsync(options);
                if (myFileResult != null)
                {
                    Console.WriteLine($"File Name: {myFileResult.FileName}");
                    PopulateList(myFileResult);
                }

                //return result;
            }
            catch (Exception ex)
            {
                // The user canceled or something went wrong
            }

            //return null;
        }
        private void SaveCSV(object sender, EventArgs e)
        {
            try
            {
                int i = 0;
                string file = "";
                foreach (Grid grid in CardList.Children)
                {
                    string s1 = ((Entry)grid.Children[1]).Text;
                    string s2 = ((Entry)grid.Children[2]).Text; 
                    string s3 = ((Entry)grid.Children[3]).Text;
                    string s4 = ((Entry)grid.Children[4]).Text;
                    string s5 = ((Entry)grid.Children[5]).Text;
                    string s6 = ((Entry)grid.Children[6]).Text;
                    string s7 = ((Entry)grid.Children[7]).Text;
                    string s8 = ((Entry)grid.Children[8]).Text;

                    string csvRow = $"{s1},{s2},{s3},{s4},{s5},{s6},{s7},{s8}";




                    i++;
                    file += csvRow + "\n";
                }

                //Task.Run(async () =>
                //{
                //    await SaveFile(file, CancellationToken.None);
                //}).Wait();
                string SaveName = $"C:\\Users\\Talen\\Downloads\\AlienMTGWork\\{SetNameEntry.Text}";
                //if (File.Exists(SaveName))
                //{
                //    DisplayAlert("File Picker Result", "FileExists", "OK");
                //    //var task = DisplayAlert("File Picker Result", "File Exists, would you like to overwrite it?", "OK", "Cancel", FlowDirection.MatchParent);
                //    //task.Wait();
                //    //if  (task.Result)
                //    //{
                //    //    DisplayAlert("File Picker Result", "Accept", "OK");
                //    //}
                //    //else
                //    //{
                //    //    DisplayAlert("File Picker Result", "Reject", "OK");
                //    //}
                //}


                File.WriteAllText(SaveName, file);

                DisplayAlert("File Picker Result", "Save Complete", "OK");
                
            }
            catch (Exception ex)
            {
                // The user canceled or something went wrong
            }

        }
        async Task SaveFile(string file, CancellationToken cancellationToken)
        {
            //using var stream = new MemoryStream(Encoding.Default.GetBytes(file));
            //var fileSaverResult = await FileSaver.Default.SaveAsync("test.csv", stream, cancellationToken);
            //if (fileSaverResult.IsSuccessful)
            //{
            //    await Toast.Make($"The file was saved successfully to location: {fileSaverResult.FilePath}").Show(cancellationToken);
            //}
            //else
            //{
            //    await Toast.Make($"The file was not saved successfully with error: {fileSaverResult.Exception.Message}").Show(cancellationToken);
            //}



        }


        public void LoadCsv(string filePath)
        {
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines.Skip(1)) // skip header
            {
                string[] fields = Regex.Split(line, @",(?=(?:[^""]*""[^""]*"")*[^""]*$)");
                //var fields = line.Split(',');
                var card = new Card
                {
                    Number = fields[0],
                    Name = fields[1],
                    Slot = fields[2],
                    Rarity = fields[3],
                    ManaCost = fields[4],
                    Type = fields[5],
                    PT = fields[6],
                    Notes = fields[7]
                };


                card.CalcCard();
                _vm.Cards.Add(card);
            }
        }

        private void PopulateList(FileResult csv)
        {
            CardList.Clear();
            try
            {
                LoadCsv(csv.FullPath);
                //string[] lines = File.ReadAllLines(csv.FullPath);
                

                foreach (Card card in _vm.Cards)
                {


                    int j = 0;
                    if (mode == 0)
                    {
                        //Grid grid = new Grid
                        //{
                        //    ColumnDefinitions =
                        //    {
                        //        new ColumnDefinition { Width = new GridLength(75) },    //Button
                        //        new ColumnDefinition { Width = new GridLength(40) },    //Number
                        //        new ColumnDefinition { Width = new GridLength(240) },   //Name
                        //        new ColumnDefinition { Width = new GridLength(90) },   //Slot
                        //        new ColumnDefinition { Width = new GridLength(65) },    //Rarity
                        //        new ColumnDefinition { Width = new GridLength(90) },   //Manacost
                        //        new ColumnDefinition { Width = new GridLength(250) },   //Type
                        //        new ColumnDefinition { Width = new GridLength(50) },    //PT
                        //        new ColumnDefinition { Width = new GridLength(600) },   //Notes
                        //        new ColumnDefinition { Width = new GridLength(200) },   //Tags
                        //        new ColumnDefinition { Width = new GridLength(150) },   //Tags
                        //    }
                        //};
                        int i = 0;
                        
                        //Button button = new Button
                        //{
                        //    Text = "Open",
                        //    HorizontalOptions = LayoutOptions.Fill,
                        //    VerticalOptions = LayoutOptions.Center
                        //};
                        ////button.Clicked += (object? sender, EventArgs e) => OnLoadCardClicked(sender, e, card);
                        //grid.Add(button, i, j);
                        i++;

                        //grid.Add(new Entry
                        //{
                        //    Text = card.Number,
                        //    HorizontalOptions = LayoutOptions.Fill,
                        //    VerticalOptions = LayoutOptions.Center
                        //}, 1, j);
                        //grid.Add(new Entry
                        //{
                        //    Text = card.Name,
                        //    HorizontalOptions = LayoutOptions.Fill,
                        //    VerticalOptions = LayoutOptions.Center
                        //}, 2, j);
                        //grid.Add(new Entry
                        //{
                        //    Text = card.Slot,
                        //    HorizontalOptions = LayoutOptions.Fill,
                        //    VerticalOptions = LayoutOptions.Center
                        //}, 3, j);
                        //grid.Add(new Entry
                        //{
                        //    Text = card.Rarity,
                        //    HorizontalOptions = LayoutOptions.Fill,
                        //    VerticalOptions = LayoutOptions.Center
                        //}, 4, j);
                        //grid.Add(new Entry
                        //{
                        //    Text = card.ManaCost,
                        //    HorizontalOptions = LayoutOptions.Fill,
                        //    VerticalOptions = LayoutOptions.Center
                        //}, 5, j);
                        //grid.Add(new Entry
                        //{
                        //    Text = card.Type,
                        //    HorizontalOptions = LayoutOptions.Fill,
                        //    VerticalOptions = LayoutOptions.Center
                        //}, 6, j);
                        //grid.Add(new Entry
                        //{
                        //    Text = card.PT,
                        //    HorizontalOptions = LayoutOptions.Fill,
                        //    VerticalOptions = LayoutOptions.Center
                        //}, 7, j);
                        //grid.Add(new Entry
                        //{
                        //    Text = card.Notes,
                        //    HorizontalOptions = LayoutOptions.Fill,
                        //    VerticalOptions = LayoutOptions.Center
                        //}, 8, j);
                        //grid.Add(new Entry
                        //{
                        //    Text = string.Join(",", card.Tags),
                        //    HorizontalOptions = LayoutOptions.Fill,
                        //    VerticalOptions = LayoutOptions.Center
                        //}, 9, j);
                        //grid.Add(new Entry
                        //{
                        //    Text = string.Join(",", card.Colours),
                        //    HorizontalOptions = LayoutOptions.Fill,
                        //    VerticalOptions = LayoutOptions.Center
                        //}, 10, j);



                        //foreach (string col in columns)
                        //{
                        //    //grid.Add(new BoxView
                        //    //{
                        //    //    Color = Colors.DarkGray,
                        //    //},i,j);

                        //    grid.Add(new Entry
                        //    {
                        //        Text = col,
                        //        HorizontalOptions = LayoutOptions.Fill,
                        //        VerticalOptions = LayoutOptions.Center
                        //    }, i, j);
                        //    i++;
                        //}


                        //Label image = new Label
                        //{
                        //    Text = line,
                        //    WidthRequest = 1200
                        //};

                        //CardList.Add(grid);
                    }
                }
                CalculateStats();

                Random random = new Random();
                int randomNumber = random.Next(1, _vm.Cards.Count);
                _vm.SelectedCard = _vm.Cards[randomNumber];
                CardCanvas.InvalidateSurface();


            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex);
            }

        }
        private async void OnLoadCardClicked(object sender, EventArgs e, Card cardDesign)
        {
            _vm.SelectedCard = cardDesign;// Card.FromCardDesign(cardDesign);
            CardCanvas.InvalidateSurface();
        }

        private void CalculateStats()
        {
            //Count each of the colours
            Dictionary<string, int> colourCounts = new Dictionary<string, int>();
            foreach (var cd in _vm.Cards)
            {
                foreach (var colour in cd.Colours)
                {
                    if (colourCounts.ContainsKey(colour))
                    {
                        colourCounts[colour]++;
                    }
                    else
                    {
                        colourCounts[colour] = 1;
                    }
                }
            }

            //Count each of the rarities
            Dictionary<string, int> rarityCounts = new Dictionary<string, int>();
            foreach (var cd in _vm.Cards)
            {
                var rarity = cd.Rarity;
                if (rarityCounts.ContainsKey(rarity))
                {
                    rarityCounts[rarity]++;
                }
                else
                {
                    rarityCounts[rarity] = 1;
                }
            }
            //Count each of the types
            Dictionary<string, int> tagCounts = new Dictionary<string, int>();
            foreach (var cd in _vm.Cards)
            {
                foreach (var tag in cd.Tags)
                {
                    if (tagCounts.ContainsKey(tag))
                    {
                        tagCounts[tag]++;
                    }
                    else
                    {
                        tagCounts[tag] = 1;
                    }
                }
            }



            StringBuilder sb1 = new StringBuilder();
            foreach (var kvp in colourCounts)
            {
                sb1.AppendLine($"{kvp.Key}: {kvp.Value}");
            }
            StringBuilder sb2 = new StringBuilder();
            foreach (var kvp in rarityCounts)
            {
                sb2.AppendLine($"{kvp.Key}: {kvp.Value}");
            }
            StringBuilder sb3 = new StringBuilder();
            foreach (var kvp in tagCounts)
            {
                sb3.AppendLine($"{kvp.Key}: {kvp.Value}");
            }
            StatsLabel1.Text = sb1.ToString();
            StatsLabel2.Text = sb2.ToString();
            StatsLabel3.Text = sb3.ToString();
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
