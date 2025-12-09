using System.Diagnostics;
using System.Diagnostics.SymbolStore;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MemoryGame
{
    public partial class MainWindow : Window
    {
        List<Button> loadedButtons = new List<Button>();

        //'A','A'...'H','H'
        List<char> symbols = new List<char>();

        //Random nums 0-15
        List<int> symbolAssignment = new List<int>();

        //Symbols in random order      
        List<char> assignedSymbols = new List<char>();

        //List<char> selectedButtonSymbols = new List<char>();
        //List<int> selectedButtonTags = new List<int>();

        Button? previousButton = null;
        Button currentButton = new Button();

        int score = 0;
        int tries = 0;
        bool cancelAsync = false;

        public MainWindow()
        {
            InitializeComponent();

            GenerateSymbols();
            AssignSymbols();
            GenerateBoard();
            GenerateClickFunctions();
        }

        private void GenerateBoard()
        {
            for (int i = 0; i < 16; i++)
            {
                Button b = new Button();

                b.Tag = i;
                b.Content = "?";
                b.Background = Brushes.LightBlue;
                b.FontSize = 40;
                b.FontWeight = FontWeights.Bold;

                Board.Children.Add(b);
                loadedButtons.Add(b);
            }
        }

        private void GenerateSymbols()
        {
            for (char c = 'A'; c <= 'H'; c++)
            {
                symbols.Add(c);
                symbols.Add(c);
            }
        }

        private void AssignSymbols()
        {
            symbolAssignment = (Enumerable.Range(0, 16).OrderBy(i => Guid.NewGuid())).ToList();

            for (int i = 0; i < symbolAssignment.Count; i++)
            {
                assignedSymbols.Add(symbols[symbolAssignment[i]]);
            }
        }

        private void GenerateClickFunctions()
        {
            foreach (Button b in loadedButtons)
            {
                b.Click += ButtonClick;
            }
        }

        private void ButtonClick(object sender, RoutedEventArgs e)
        {
            if (cancelAsync == false)
            {
                Button b = (Button)sender;
                currentButton = b;
                int buttonTag = (int)currentButton.Tag;

                currentButton.Content = $"{assignedSymbols[buttonTag]}";
                char buttonSymbol = assignedSymbols[buttonTag];

                //StatusText.Text = $"{previousButton}, ${previousButton == null}, {tries}";

                if (previousButton != null)
                {
                    if (previousButton?.Tag != currentButton.Tag)
                    {
                        if (previousButton.Content?.ToString() == currentButton.Content.ToString())
                        {
                            previousButton.Background = Brushes.LightGreen;
                            currentButton.Background = Brushes.LightGreen;

                            previousButton.Click -= ButtonClick;
                            currentButton.Click -= ButtonClick;

                            previousButton = null;

                            score++;
                            if (score == 8)
                            {
                                StatusText.Text = $"Gratulacje! Wygrałeś w {tries} próbach!";
                                foreach (Button btn in loadedButtons)
                                {
                                    btn.IsEnabled = false;
                                }
                                Restart.Visibility = Visibility.Visible;
                            }
                        }
                        else
                        {
                            ButtonResetAfterWait();

                            tries++;
                            StatusText.Text = $"Liczba prób: {tries}";
                        }
                    }
                }
                else
                {
                    previousButton = currentButton;
                }
            }
        }

        private async void ButtonResetAfterWait()
        {
            cancelAsync = true;

            await Task.Delay(1000);

            previousButton.Content = "?";
            currentButton.Content = "?";

            previousButton.Background = Brushes.LightBlue;
            currentButton.Background = Brushes.LightBlue;

            previousButton = null;
            cancelAsync = false;
        }

        private void RestartGame(object sender, RoutedEventArgs e)
        {
            loadedButtons.Clear();
            symbols.Clear();
            symbolAssignment.Clear();
            assignedSymbols.Clear();
            Board.Children.Clear();
            Restart.Visibility = Visibility.Collapsed;

            score = 0;
            tries = 0;

            GenerateSymbols();
            AssignSymbols();
            GenerateBoard();
            GenerateClickFunctions();
        }
    }
}