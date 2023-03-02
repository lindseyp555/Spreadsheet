using SS;
using System.Data.Common;
using System.Diagnostics;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace GUI
{
    public partial class MainPage : ContentPage
    {
        private readonly char[] columns = "ABCDEFGHIJ".ToArray();
        private readonly int rows = 15;
        private Spreadsheet sheet = new();
        private Entry[,] cells = new Entry[10, 15];
        private Dictionary<string, Entry> entries = new Dictionary<string, Entry>();

        private delegate void Clear();

        public delegate void ActionOnCompleted(char column, int row, string contents);

        public delegate void ActionOnFocused(char column, int row, string contents);

        public MainPage()
        {
            InitializeComponent();
            /*for (int i = 0; i < columns.Length; i++)
            {
                for (int j = 0; j < rows; j++)
                {
                    cells[i, j] = new Entry(columns[i], j + 1, handleCellChanged, handleCellFocused);
                }
            }*/
            InitializeGrid();
            //cells[0, 0].Focus();
        }

        /// <summary>
        /// Creates a new, empty spreadsheet in place of the one that was open before.
        /// </summary>
        private void FileMenuNew(object sender, EventArgs e)
        {
            Grid.Clear();
            TopLabels.Clear();
            InitializeGrid();
        }

        /// <summary>
        /// Opens a new spreadsheet from a saved file on top of the one that was there before.
        /// </summary>
        private async void FileMenuOpenAsync(object sender, EventArgs e)
        {
            FileResult? file = await FilePicker.Default.PickAsync();
            if (file != null)
            {
                string fileContents = File.ReadAllText(file.FullPath);
                
            }
            else
            {
                throw new Exception(); //replace with the right thing later
            }
        }

        private void OnCompleted(object sender, EventArgs e)
        {
            // setcontents of cell using selectedCell.name and sender.text as params
            // get return of that method, loop over it, index entry dic with those names and set each entries text to ss.getcellvalue(s)
        }

        private void OnFocus(object sender, EventArgs e)
        {
            Entry temp = (Entry)sender;

            string name = temp.StyleId;

            selectedCell.Text = name;
            
        }

        private int ChangeColumnToNumber(char column)
        {
            int i = 0;
            Dictionary<char, int> alphabet = new();
            foreach (var letter in columns)
            {
                alphabet.Add(letter, i++);
            }
            return alphabet[column];
        }

        void handleCellFocused(char column, int row, string contents)
        {
            selectedCell.Text = column + (row+1).ToString();
            selectedCellEntry.Text = contents;
        }

        /// <summary>
        /// Creates an empty spreadsheet grid.
        /// </summary>
        public void InitializeGrid()
        {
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

                foreach (var label in columns)
                {
                    var entry = new Entry
                    {
                        Text = $"",
                        WidthRequest = 75,
                        StyleId = $"{label}{row}"
                    };

                    entry.Completed += OnCompleted;
                    entry.Focused += OnFocus;

                    entries.Add(entry.StyleId, entry);

                    horiz.Add(new Border
                    {
                        Stroke = Color.FromRgb(0, 0, 0),
                        StrokeThickness = 1,
                        HeightRequest = 30,
                        WidthRequest = 75,
                        Content = entry
                    });
            //sheet.SetContentsOfCell(entry.StyleId, entry.Text);
            
                }

                Grid.Add(horiz);
            }
            ;
        }
    }
}