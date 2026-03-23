using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Calculator
{
    public partial class MainWindow : Window
    {
        private double _memory = 0;
        private string _logPath = "history.txt";

        public MainWindow()
        {
            InitializeComponent();
            LoadHistoryFromFile();
        }

        private double Num1 => double.TryParse(FirstNumberTextBox.Text.Replace('.', ','), out double n) ? n : 0;
        private double Num2 => double.TryParse(SecondNumberTextBox.Text.Replace('.', ','), out double n) ? n : 0;

        private void MemoryClear_Click(object sender, RoutedEventArgs e) => _memory = 0;
        private void MemoryRecall_Click(object sender, RoutedEventArgs e) => 
            FirstNumberTextBox.Text = _memory.ToString();
        private void MemoryAdd_Click(object sender, RoutedEventArgs e) => 
            _memory += string.IsNullOrEmpty(ResultTextBox.Text) ? Num1 : double.Parse(ResultTextBox.Text);
        private void MemorySub_Click(object sender, RoutedEventArgs e) => 
            _memory -= string.IsNullOrEmpty(ResultTextBox.Text) ? Num1 : double.Parse(ResultTextBox.Text);

        private void PercentButton_Click(object sender, RoutedEventArgs e) //Процент
        {
            double r = Num1 * (Num2 / 100);
            ResultTextBox.Text = r.ToString("G10");
            AddToHistory($"{Num1} % от {Num2}", r);
        }

        private void AddToHistory(string op, double res)
        {
            string entry = $"{op} = {res:G10}";
            HistoryListBox.Items.Insert(0, entry);
            File.AppendAllText(_logPath, entry + Environment.NewLine);
        }

        private void LoadHistoryFromFile()
        {
            if (File.Exists(_logPath))
            {
                string[] lines = File.ReadAllLines(_logPath);
                foreach (string line in lines) HistoryListBox.Items.Insert(0, line);
            }
        }

        private void ClearHistory_Click(object sender, RoutedEventArgs e)
        {
            HistoryListBox.Items.Clear();
            if (File.Exists(_logPath)) File.Delete(_logPath);
        }


        private void Input_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (FirstNumberTextBox == null || SecondNumberTextBox == null) return;
            bool fValid = double.TryParse(FirstNumberTextBox.Text.Replace('.', ','), out _);
            bool sValid = double.TryParse(SecondNumberTextBox.Text.Replace('.', ','), out _);

            if (sender is TextBox tb)
            {
                bool isValid = double.TryParse(tb.Text.Replace('.', ','), out _) || string.IsNullOrEmpty(tb.Text);
                tb.Background = isValid ? Brushes.White : new SolidColorBrush(Color.FromRgb(255, 220, 220));
            }

            if (AddButton != null)
            {
                AddButton.IsEnabled = SubtractButton.IsEnabled = MultiplyButton.IsEnabled =
                DivideButton.IsEnabled = PowerButton.IsEnabled = PercentButton.IsEnabled = (fValid && sValid);
                RootButton.IsEnabled = fValid;
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e) // Сложение
        { 
            double r = Num1 + Num2; 
            ResultTextBox.Text = r.ToString("G10"); 
            AddToHistory($"{Num1} + {Num2}", r); 
        }

        private void SubtractButton_Click(object sender, RoutedEventArgs e) // Вычитание
        { 
            double r = Num1 - Num2; 
            ResultTextBox.Text = r.ToString("G10"); 
            AddToHistory($"{Num1} - {Num2}", r); 
        }

        private void MultiplyButton_Click(object sender, RoutedEventArgs e) // Умножение
        { 
            double r = Num1 * Num2; 
            ResultTextBox.Text = r.ToString("G10"); 
            AddToHistory($"{Num1} * {Num2}", r); 
        }

        private void DivideButton_Click(object sender, RoutedEventArgs e) // Деление
        { 
            if (Num2 == 0) return; double r = Num1 / Num2; 
            ResultTextBox.Text = r.ToString("G10"); 
            AddToHistory($"{Num1} / {Num2}", r); 
        }

        private void PowerButton_Click(object sender, RoutedEventArgs e) // Степень
        { 
            double r = Math.Pow(Num1, Num2); 
            ResultTextBox.Text = r.ToString("G10"); 
            AddToHistory($"{Num1} ^ {Num2}", r); 
        }
        private void RootButton_Click(object sender, RoutedEventArgs e) // Корень
        { if (Num1 < 0) return; 
            double r = Math.Sqrt(Num1); 
            ResultTextBox.Text = r.ToString("G10"); 
            AddToHistory($"√{Num1}", r); 
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e) 
        { 
            FirstNumberTextBox.Clear(); 
            SecondNumberTextBox.Clear(); 
            ResultTextBox.Clear(); 
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            var args = new RoutedEventArgs();
            if (e.Key == Key.Escape) ClearButton_Click(this, args);
            if (!AddButton.IsEnabled) return;
            switch (e.Key)
            {
                case Key.Add: case Key.OemPlus: AddButton_Click(this, args); break;
                case Key.Subtract: case Key.OemMinus: SubtractButton_Click(this, args); break;
                case Key.Multiply: MultiplyButton_Click(this, args); break;
                case Key.Divide: DivideButton_Click(this, args); break;
                case Key.Enter: AddButton_Click(this, args); break;
            }
        }
    }
} //Это было весело делать, пока не понял, что дошёл но 3 уровня...