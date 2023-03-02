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
        private CellEntry[,] cells = new CellEntry[10, 15];

        private delegate void Clear();

        public delegate void ActionOnCompleted(char column, int row);

        public delegate void ActionOnFocused(char column, int row);

        public MainPage()
        {
            InitializeComponent();
            for (int i = 0; i < columns.Length; i++)
            {
                for (int j = 0; j < rows; j++)
                {
                    cells[i, j] = new CellEntry(columns[i], j + 1, handleCellChanged, handleCellFocused);
                }
            }
            InitializeGrid();
            cells[0, 0].Focus();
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
        private void FileMenuOpenAsync(object sender, EventArgs e)
        {
            
        }

        void handleCellChanged(char column, int row)
        {
            sheet.SetContentsOfCell(column.ToString() + row.ToString(), ); //access new entry?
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

        void handleCellFocused(char column, int row)
        {
            selectedCell.Text = column + (row+1).ToString();
            selectedCellEntry.Text = sheet.GetCellContents(column.ToString() + row.ToString()).ToString();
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
                    var entry = new CellEntry(label, row, handleCellChanged, handleCellFocused)
                    {
                        Text = $"",
                        WidthRequest = 75,
                        StyleId = $"{label}{row}"
                    };

                    sheet.SetContentsOfCell(entry.StyleId, entry.Text);
                    horiz.Add(entry);
                }

                Grid.Children.Add(horiz);
            }
            ;
        }
    }
}