using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
//using CommunityToolkit.Maui.Alerts;
//using CommunityToolkit.Maui.Storage;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using MtgApiManager.Lib.Core;
using MtgApiManager.Lib.Model;
using MtgApiManager.Lib.Service;

namespace CardInventoryUI
{
    public partial class SetCreator : ContentPage
    {
        int mode = 0;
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



        private void PickCSV(object sender, EventArgs e)
        {
            try
            {
                //var customFileType = new FilePickerFileType(
                //new Dictionary<DevicePlatform, IEnumerable<string>>
                //{
                //        { DevicePlatform.iOS, new[] { "public.my.comic.extension" } }, // UTType values
                //        { DevicePlatform.Android, new[] { "application/comics" } }, // MIME type
                //        { DevicePlatform.WinUI, new[] { ".csv", ".csv" } }, // file extension
                //        { DevicePlatform.Tizen, new[] { "*/*" } },
                //        { DevicePlatform.macOS, new[] { "csv", "csv" } }, // UTType values
                //});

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


                    if(i<5)
                    {
                        DisplayAlert("File Picker Result", csvRow, "OK");
                    }


                    
                    

                    i++;
                    file += csvRow + "\n";
                }

                Task.Run(async () =>
                {
                    await SaveFile(file, CancellationToken.None);
                }).Wait();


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


        private void PopulateList(FileResult csv)
        {
            CardList.Clear();
            try
            {
                string[] lines = File.ReadAllLines(csv.FullPath);
                

                foreach (string line in lines)
                {


                    int j = 0;
                    if (mode == 0)
                    {
                        Grid grid = new Grid
                        {
                            ColumnDefinitions =
                            {
                                new ColumnDefinition { Width = new GridLength(80) },
                                new ColumnDefinition { Width = new GridLength(40) },
                                new ColumnDefinition { Width = new GridLength(250) },
                                new ColumnDefinition { Width = new GridLength(100) },
                                new ColumnDefinition { Width = new GridLength(80) },
                                new ColumnDefinition { Width = new GridLength(100) },
                                new ColumnDefinition { Width = new GridLength(250) },
                                new ColumnDefinition { Width = new GridLength(60) },
                                new ColumnDefinition { Width = new GridLength(800) },
                            }
                        };
                        string[] columns = Regex.Split(line, @",(?=(?:[^""]*""[^""]*"")*[^""]*$)");
                        int i = 0;
                        grid.Add(new Button
                        {
                            Text = "Open",
                            HorizontalOptions = LayoutOptions.Fill,
                            VerticalOptions = LayoutOptions.Center
                        }, i, j);
                        i++;
                        foreach (string col in columns)
                        {
                            //grid.Add(new BoxView
                            //{
                            //    Color = Colors.DarkGray,

                            //},i,j);
                            grid.Add(new Entry
                            {
                                Text = col,
                                HorizontalOptions = LayoutOptions.Fill,
                                VerticalOptions = LayoutOptions.Center
                            }, i, j);
                            i++;
                        }


                        //Label image = new Label
                        //{
                        //    Text = line,
                        //    WidthRequest = 1200
                        //};
                        CardList.Add(grid);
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
