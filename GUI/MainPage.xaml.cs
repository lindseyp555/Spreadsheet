/// <summary>
/// Author:    Lindsey Peterson
/// Partner:   None
/// Date:      3/2/2023
/// Course:    CS 3500, University of Utah, School of Computing
/// Copyright: CS 3500 and Lindsey Peterson - This work may not 
///            be copied for use in Academic Coursework.
///
/// I, Lindsey Peterson, certify that I wrote this code from scratch and
/// did not copy it in part or whole from another source.  All 
/// references used in the completion of the assignments are cited 
/// in my README file.
///
/// File Contents
///
///    A GUI that uses the Spreadsheet class to simulate a spreadsheet. 
/// </summary>

using SpreadsheetUtilities;
using SS;
using System.Data.Common;
using System.Diagnostics;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace GUI
{
    /// <summary>
    /// A GUI class for the spreadsheet functionality in the rest of the spreadsheet project.
    /// </summary>
    public partial class MainPage : ContentPage
    {
        private readonly char[] columns = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToArray();
        private readonly int rows = 99;
        private Spreadsheet sheet = new(s => true, s => s.ToUpper(), "six");
        private Dictionary<string, Entry> entries = new Dictionary<string, Entry>();
        private string lastSavedLocation = null;

        public object FileSaver { get; private set; }

        private delegate void Clear();

        public delegate void ActionOnCompleted(char column, int row, string contents);

        public delegate void ActionOnFocused(char column, int row, string contents);

        /// <summary>
        /// Sets up the spreadsheet window.
        /// </summary>
        public MainPage()
        {
            InitializeComponent();
            InitializeGrid();
        }

        /// <summary>
        /// Creates a new, empty spreadsheet in place of the one that was open before.
        /// </summary>
        private async void FileMenuNew(object sender, EventArgs e)
        {
            if (sheet.Changed)
            {
                bool userContinue = await DisplayAlert(
                    "warning",
                    "This action will get rid of your current data, do you want to continue?",
                    "yes",
                    "no");
                if (userContinue)
                {
                    ClearAllData();
                }
            }
            else
            {
                ClearAllData();
            }
        }

        /// <summary>
        /// A helper method for creating a new, blank spreadsheet. Gets rid of all pre-existing data.
        /// </summary>
        private void ClearAllData()
        {
            entries = new();
            sheet = new(s => true, s => s.ToUpper(), "six");
            Grid.Clear();
            TopLabels.Clear();
            InitializeGrid();
        }

        /// <summary>
        /// An event handler for saving the current state of the spreadsheet object.
        /// </summary>
        private async void FileMenuSave(object sender, EventArgs e)
        {
            var file = await DisplayPromptAsync("Enter file location", "give a location to save", "OK", "Cancel", default, -1, 
                default, "");
            if (file != null)
            {
                if (file.ToString().EndsWith(".sprd"))
                {
                    if (file.ToString() != lastSavedLocation)
                    {
                        bool userContinue = await DisplayAlert("warning",
                        "This action may overwrite an existing file, do you want to continue?",
                        "yes",
                        "no");
                        if (userContinue)
                        {
                            string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\";
                            sheet.Save(path + file.ToString());
                        }
                    }
                    else
                    {
                        string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\";
                        sheet.Save(path + file.ToString());
                    }
                }
                else
                {
                    await DisplayAlert("Warning", "File type was not valid. Select a file with the extension .sprd.", "OK");
                }
            }
        }

        /// <summary>
        /// Opens a new spreadsheet from a saved file on top of the one that was there before.
        /// </summary>
        private async void FileMenuOpenAsync(object sender, EventArgs e)
        {
            if (sheet.Changed)
            {
                bool userContinue = await DisplayAlert(
                    "warning",
                    "This action will get rid of your current data, do you want to continue?",
                    "yes",
                    "no");
                if (userContinue)
                {
                    LoadNewFile();
                }
            }
            else
            {
                LoadNewFile();
            }
        }

        /// <summary>
        /// A helper method for opening a saved file. Gives a message to the user if the file selected is not 
        /// the right type.
        /// </summary>
        private async void LoadNewFile()
        {
            FileResult? file = await FilePicker.Default.PickAsync();
            if (file != null)
            {
                if (file.FileName.EndsWith(".sprd"))
                {
                    sheet = new Spreadsheet(file.FullPath, s => true, s => s.ToUpper(), "six");
                    foreach (var cell in sheet.GetNamesOfAllNonemptyCells())
                    {
                        entries[cell].Text = sheet.GetCellValue(cell).ToString();
                    }
                }
                else
                {
                    await DisplayAlert("Warning",
                    "File is not of the correct type",
                    "OK");
                }
            }
        }

        /// <summary>
        /// An event handler for the opening of a spreadsheet. Focuses cell A1.
        /// </summary>
        private void HandleLoaded(object sender, EventArgs e)
        {
            entries["A1"].Focus();
        }

        /// <summary>
        /// An event handler for when a cell's contents are entered. Resets any cells whose values
        /// depend on the value of the reentered cell and finally, switches focus to the cell below.
        /// </summary>
        private async void OnCompleted(object sender, EventArgs e)
        {
            List<string> cellsToRecalc = new();
            Entry temp = (Entry)sender;
            string contents = temp.Text;
            string currentCell = selectedCell.Text;
            try
            {
                cellsToRecalc = sheet.SetContentsOfCell(currentCell, contents).ToList();
                foreach (string cell in cellsToRecalc)
                {
                    entries[cell].Text = sheet.GetCellValue(cell).ToString();
                }
                int nextRow = int.Parse(currentCell[1..]) + 1;
                if (nextRow <= rows)
                {
                    entries[currentCell[0].ToString() + nextRow.ToString()].Focus();
                }
            }
            catch
            {
                await DisplayAlert(
                    "Warning",
                    "Inserted an invalid equation to the spreadsheet",
                    "OK");
                sheet.SetContentsOfCell(currentCell, "");
                entries[currentCell].Text = "";
                
            }
            
        }

        /// <summary>
        /// An event handler for when a new cell is focused. Changes the header at the top to the
        /// contents and name of the new selected cell.
        /// </summary>
        private void OnFocus(object sender, EventArgs e)
        {
            Entry temp = (Entry)sender;

            string name = temp.StyleId;
            selectedCell.Text = name;
            selectedCellValue.Text = sheet.GetCellValue(name).ToString();
            var contents = sheet.GetCellContents(name);
            if (contents is Formula)
            {
                selectedCellEntry.Text = "=" + contents.ToString();
            }
            else
            {
                selectedCellEntry.Text = contents.ToString();
            }
        }

        /// <summary>
        /// Creates an empty spreadsheet grid.
        /// </summary>
        private void InitializeGrid()
        {
            ///create header at the top with the currently selected cell and contents.
            TopLabels.Add(
                new Border
                {
                    Stroke = Color.FromRgb(0, 0, 0),
                    StrokeThickness = 1,
                    Content = new Label
                    {
                        Text = $" - ",
                        WidthRequest = 25
                    }
                }
                );

            ///create letter headers at the tops of the columns
            foreach (var label in columns)
            {
                TopLabels.Add(
                    new Border
                    {
                        Stroke = Color.FromRgb(0, 0, 0),
                        StrokeThickness = 1,
                        HeightRequest = 20,
                        WidthRequest = 75,
                        HorizontalOptions = LayoutOptions.Center,
                        Content =
                            new Label
                            {
                                Text = $"{label}",
                                BackgroundColor = Color.FromRgb(200, 200, 250),
                                HorizontalTextAlignment = TextAlignment.Center
                            }
                    }); ;
            }

            ///creates the row labels on the side of the sheet
            for (int row = 0; row < rows; row++)
            {
                var horiz = new HorizontalStackLayout();
                horiz.Add(
                    new Border
                    {
                        Stroke = Color.FromRgb(0, 0, 0),
                        StrokeThickness = 1,
                        HeightRequest = 30,
                        WidthRequest = 30,
                        Content =
                        new Label
                        {
                            Text = $"{row+1}",
                            VerticalTextAlignment = TextAlignment.Center,
                            HorizontalTextAlignment = TextAlignment.Center,
                            BackgroundColor = Color.FromRgb(200, 200, 250),
                        }
                    });

                ///Creates the inside grid of editable blocks
                foreach (var label in columns)
                {
                    var entry = new Entry
                    {
                        Text = $"",
                        WidthRequest = 75,
                        StyleId = $"{label}{row+1}"
                    };

                    entry.Completed += OnCompleted;
                    entry.Focused += OnFocus;

                    entries.Add(entry.StyleId, entry);
                    horiz.Add(entry);
                }
                Grid.Add(horiz);
            }
            ;
        }

        /// <summary>
        /// an event handler for when the user clicks the help menu for navigating the spreadsheet.
        /// </summary>
        private async void NavigatingSpreadsheetHelp(object sender, EventArgs e)
        {
            await DisplayAlert("Navigating the spreadsheet", "To select different cells, you can click on them. To properly change" +
                "the value of the cell, hit enter when you are done typing. Enter will take you to the cell below the one you just edited." +
                "Hit tab to go to the cell to the right of the currently selected cell.", "OK");
        }

        /// <summary>
        /// an event handler for when the user clicks the help menu for saving spreadsheets.
        /// </summary>
        private async void SavingSpreadsheetHelp(object sender, EventArgs e)
        {
            await DisplayAlert("Saving spreadsheets", "To save a spreadsheet, click the save option under the file dropdown. Enter the name" +
                "of the file where you want to save, and make sure it ends with .sprd. File will automatically save to your desktop folder. " +
                "Do not enter the full path, just the name of the file itself. You can also open a file with the open button under the file dropdown." +
                "This option will trigger the file explorer, and you can select it that way. To make a new empty spreadsheet, click new.", "OK");
        }
        
    }
}