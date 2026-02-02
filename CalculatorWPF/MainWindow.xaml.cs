using System.Windows;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using System;

namespace CalculatorWPF
{
    public partial class MainWindow : Window
    {
        private readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7200/")
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            var request = new { A = double.Parse(TextBoxA.Text), B = double.Parse(TextBoxB.Text) };
            var response = await _client.PostAsJsonAsync("api/calculator/calculate", request);
            var result = await response.Content.ReadAsStringAsync();
            ResultTextBox.Text = result;
        }

        private async void ShowHistoryButton_Click(object sender, RoutedEventArgs e)
        {
            var history = await _client.GetFromJsonAsync<List<Calculation>>("api/calculator/history");
            HistoryDataGrid.ItemsSource = history;
        }
    }

    public class Calculation
    {
        public int Id { get; set; }
        public double A { get; set; }
        public double B { get; set; }
        public double Result { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}