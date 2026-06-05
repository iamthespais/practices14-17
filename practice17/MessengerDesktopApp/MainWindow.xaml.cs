using MessengerApiClient;
using System.Windows;
using System.Windows.Threading;

namespace MessengerDesktopApp
{
    public partial class MainWindow : Window
    {
        private readonly MessageApiService _apiService;

        private readonly DispatcherTimer _timer;

        public MainWindow()
        {
            InitializeComponent();

            _apiService =
                new MessageApiService();

            LoadMessages();

            _timer =
                new DispatcherTimer();

            _timer.Interval =
                TimeSpan.FromSeconds(3);

            _timer.Tick += Timer_Tick;

            _timer.Start();
        }

        private async void Timer_Tick(
            object sender,
            EventArgs e)
        {
            await LoadMessages();
        }

        private async Task LoadMessages()
        {
            try
            {
                var messages =
                    await _apiService.GetMessagesAsync();

                MessagesListBox.Items.Clear();

                foreach (var message in messages)
                {
                    MessagesListBox.Items.Add(
                        $"[{message.CreatedAt:HH:mm}] " +
                        $"{message.UserName}: " +
                        $"{message.Text}"
                    );
                }
            }
            catch
            {
            }
        }

        private async void SendButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(
                    MessageTextBox.Text))
                {
                    return;
                }

                await _apiService.SendMessageAsync(
                    MessageTextBox.Text
                );

                MessageTextBox.Clear();

                await LoadMessages();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>