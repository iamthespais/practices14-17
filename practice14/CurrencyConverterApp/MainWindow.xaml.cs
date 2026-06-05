using Newtonsoft.Json;
using System.Net.Http;
using System.Windows;

namespace CurrencyConverterApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly HttpClient _httpClient;

        public MainWindow()
        {
            InitializeComponent();

            _httpClient = new HttpClient();

            LoadCurrencies();
        }

        // Загрузка списка валют
        private void LoadCurrencies()
        {
            string[] currencies =
            {
                "USD",
                "EUR",
                "RUB",
                "GBP",
                "JPY",
                "TRY",
                "KZT"
            };

            BaseCurrencyComboBox.ItemsSource = currencies;
            TargetCurrencyComboBox.ItemsSource = currencies;

            BaseCurrencyComboBox.SelectedIndex = 0;
            TargetCurrencyComboBox.SelectedIndex = 1;
        }

        // Конвертация валют
        private async void ConvertButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка суммы
                if (string.IsNullOrWhiteSpace(AmountTextBox.Text))
                {
                    MessageBox.Show("Введите сумму");
                    return;
                }

                bool isCorrect =
                    decimal.TryParse(
                        AmountTextBox.Text,
                        out decimal amount
                    );

                if (!isCorrect)
                {
                    MessageBox.Show("Введите корректное число");
                    return;
                }

                // Получение выбранных валют
                string baseCurrency =
                    BaseCurrencyComboBox.SelectedItem?.ToString()
                    ?? string.Empty;

                string targetCurrency =
                    TargetCurrencyComboBox.SelectedItem?.ToString()
                    ?? string.Empty;

                // Проверка выбора валют
                if (string.IsNullOrWhiteSpace(baseCurrency) ||
                    string.IsNullOrWhiteSpace(targetCurrency))
                {
                    MessageBox.Show("Выберите валюты");
                    return;
                }

                // URL API
                string url =
                    $"https://api.exchangerate-api.com/v4/latest/{baseCurrency}";

                // GET запрос
                HttpResponseMessage response =
                    await _httpClient.GetAsync(url);

                response.EnsureSuccessStatusCode();

                // Получение JSON
                string json =
                    await response.Content.ReadAsStringAsync();

                // Десериализация
                ExchangeRates? exchangeRates =
                    JsonConvert.DeserializeObject<ExchangeRates>(json);

                if (exchangeRates == null)
                {
                    MessageBox.Show("Ошибка обработки данных");
                    return;
                }

                // Проверка существования валюты
                if (!exchangeRates.Rates.ContainsKey(targetCurrency))
                {
                    MessageBox.Show("Валюта не найдена");
                    return;
                }

                decimal exchangeRate =
                    exchangeRates.Rates[targetCurrency];

                decimal convertedAmount =
                    amount * exchangeRate;

                // Вывод результата
                ResultTextBlock.Text =
                    $"{amount} {baseCurrency} = " +
                    $"{convertedAmount:F2} {targetCurrency}";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка: {ex.Message}"
                );
            }
        }
    }
}

