using System;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace CalculatorWpf
{
    public partial class MainWindow : Window
    {
        private const int MaxHistoryCount = 100;

        private ObservableCollection<string> history =
            new ObservableCollection<string>();

        private readonly string historyFilePath;

        public MainWindow()
        {
            InitializeComponent();

            // Путь как у нормальных программ
            string appFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CalculatorWpf");

            Directory.CreateDirectory(appFolder);

            historyFilePath = Path.Combine(appFolder, "history.txt");

            HistoryList.ItemsSource = history;

            LoadHistory();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Display.Text += (sender as Button).Content.ToString();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            Display.Text = "";
        }

        private void Equals_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string expression = Display.Text
                    .Replace("×", "*")
                    .Replace("÷", "/")
                    .Replace("−", "-");

                var result = new DataTable().Compute(expression, null);

                string record = $"{Display.Text} = {result}";

                history.Insert(0, record);

                if (history.Count > MaxHistoryCount)
                    history.RemoveAt(history.Count - 1);

                Display.Text = result.ToString();
            }
            catch
            {
                Display.Text = "Error";
            }
        }

        private void ClearHistory_Click(object sender, RoutedEventArgs e)
        {
            history.Clear();
        }

        private void HistoryList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (HistoryList.SelectedItem != null)
            {
                string item = HistoryList.SelectedItem.ToString();
                string expression = item.Split('=')[0].Trim();
                Display.Text = expression;
            }
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            SaveHistory();
            base.OnClosing(e);
        }

        private void LoadHistory()
        {
            if (File.Exists(historyFilePath))
            {
                var lines = File.ReadAllLines(historyFilePath);

                foreach (var line in lines)
                    history.Add(line);
            }
        }

        private void SaveHistory()
        {
            File.WriteAllLines(historyFilePath, history);
        }
    }
}