using System.Diagnostics;
using System.Text.RegularExpressions;

namespace GUI
{
    public partial class MainPage : ContentPage
    {
        private readonly char[] rowHeaders = "ABCDEF".ToArray();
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

            foreach (var label in rowHeaders)
            {
                TopLabels.Add(
                    new Border
                    {
                        Stroke = Color.FromRgb(0, 0, 0),
                        StrokeThickness = 1,
                        HeightRequest = 75,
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
            ;
        }

        public void InitializeComponent()
        {

        }
    }
}