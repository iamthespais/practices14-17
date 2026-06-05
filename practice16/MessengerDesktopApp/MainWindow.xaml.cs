using MessengerApiClient;
using MessengerApiClient.Models;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace MessengerDesktopApp
{
    public partial class MainWindow : Window
    {
        private readonly MessageApiService _apiService;

        private readonly DispatcherTimer _timer;

        private const string USER_FILE = "username.txt";

        public MainWindow()
        {
            InitializeComponent();

            _apiService = new MessageApiService();

            LoadUserName();

            LoadMessages();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(3);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            await LoadMessages();
        }

        private async Task LoadMessages()
        {
            try
            {
                var messages = await _apiService.GetMessagesAsync();

                MessagesListBox.Items.Clear();

                foreach (var message in messages)
                {
                    MessagesListBox.Items.Add(
                        $"[{message.CreatedAt:HH:mm}] {message.UserName}: {message.Text}"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void SendButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(UserNameTextBox.Text))
                {
                    MessageBox.Show("Введите имя пользователя");
                    return;
                }

                if (string.IsNullOrWhiteSpace(MessageTextBox.Text))
                {
                    MessageBox.Show("Введите сообщение");
                    return;
                }

                var message = new MessageModel
                {
                    UserName = UserNameTextBox.Text,
                    Text = MessageTextBox.Text,
                    CreatedAt = DateTime.Now
                };

                await _apiService.SendMessageAsync(message);

                MessageTextBox.Clear();

                await LoadMessages();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SaveUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UserNameTextBox.Text))
            {
                MessageBox.Show("Введите имя пользователя");
                return;
            }

            File.WriteAllText(USER_FILE, UserNameTextBox.Text);

            UserNameTextBox.IsEnabled = false;

            MessageBox.Show("Имя пользователя сохранено");
        }

        private void LoadUserName()
        {
            if (File.Exists(USER_FILE))
            {
                UserNameTextBox.Text = File.ReadAllText(USER_FILE);
                UserNameTextBox.IsEnabled = false;
            }
        }
    }
}
/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>