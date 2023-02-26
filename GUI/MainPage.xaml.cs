using System.Diagnostics;
using System.Text.RegularExpressions;

namespace GUI
{
    public partial class MainPage : ContentPage
    {
        private readonly char[] columns = "ABCDEF".ToArray();
        private readonly int rows = 10;

        public MainPage()
        {
            InitializeComponent();
            InitializeGrid();
        }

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
                        StyleId = $""
                    };

                    /*cells.Add(entry.StyleId, entry);
                    entry.Completed += CellChangedValue;
                    entry.Focused += CellFocused;
*/
                    horiz.Add(entry);
                }

                Grid.Children.Add(horiz);
            }
            ;
        }
    }
}