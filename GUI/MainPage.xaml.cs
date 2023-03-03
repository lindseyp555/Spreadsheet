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
        private readonly char[] columns = "ABCDEFGHIJ".ToArray();
        private readonly int rows = 10;
        private Spreadsheet sheet = new(s => true, s => s.ToUpper(), "six");
        private Dictionary<string, Entry> entries = new Dictionary<string, Entry>();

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
                    entries = new();
                    Grid.Clear();
                    TopLabels.Clear();
                    InitializeGrid();
                }
            }
            else
            {
                entries = new();
                Grid.Clear();
                TopLabels.Clear();
                InitializeGrid();
            }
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
                string path = Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + @"\";
                sheet.Save(path + file.ToString());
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
                    FileResult? file = await FilePicker.Default.PickAsync();
                    if (file != null && file.FileName.EndsWith(".sprd"))
                    {
                        sheet = new Spreadsheet(file.FileName, s => true, s => s.ToUpper(), "six");
                    }
                }
            }
            else
            {
                FileResult? file = await FilePicker.Default.PickAsync();
                if (file != null && file.FileName.EndsWith(".sprd"))
                {
                    sheet = new Spreadsheet(file.FileName, s => true, s => s.ToUpper(), "six");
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
                bool badInput = await DisplayAlert(
                    "Warning",
                    "Inserted an invalid input to the spreadsheet, would you like to continue?",
                    "Yes",
                    "No");
                if (badInput)
                {
                    sheet.SetContentsOfCell(currentCell, "");
                    entries[currentCell].Text = "";
                }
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
        public void InitializeGrid()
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
    }
}