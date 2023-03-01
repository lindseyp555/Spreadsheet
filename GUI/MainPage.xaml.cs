using SS;
using System.Data.Common;
using System.Diagnostics;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace GUI
{
    public partial class MainPage : ContentPage
    {
        private readonly char[] columns = "AB".ToArray();
        private readonly int rows = 2;
        private Spreadsheet sheet = new();
        private CellEntry[,] cells = new CellEntry[2, 2];

        private delegate void Clear();

        public delegate void ActionOnCompleted(char column, int row);

        public MainPage()
        {
            InitializeComponent();
            cells[0, 0] = new CellEntry('A', 1, handleCellChanged);
            cells[1, 0] = new CellEntry('A', 2, handleCellChanged);
            cells[0, 1] = new CellEntry('B', 1, handleCellChanged);
            cells[1, 1] = new CellEntry('B', 2, handleCellChanged);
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
            if (row < 99)
            {
                cells[0, 0].Focus();
            }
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
                    var entry = new CellEntry(label, row, handleCellChanged)
                    {
                        Text = $"",
                        WidthRequest = 75,
                        StyleId = $"{label}{row}"
                    };
                    sheet.SetContentsOfCell(entry.StyleId, entry.Text);
                    /*cells.Add(entry.StyleId, entry.Text);

                    entry.Completed += CellChangedValue;
                    entry.Focused += CellFocused;*/
                    horiz.Add(entry);
                }

                Grid.Children.Add(horiz);
            }
            ;
        }
    }
}