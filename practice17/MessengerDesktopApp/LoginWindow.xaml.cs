using MessengerApiClient;
using System.Windows;

namespace MessengerDesktopApp
{
    public partial class LoginWindow : Window
    {
        private readonly AuthApiService _authService;

        public LoginWindow()
        {
            InitializeComponent();

            _authService = new AuthApiService();
        }

        private async void RegisterButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                await _authService.RegisterAsync(
                    LoginTextBox.Text,
                    PasswordBox.Password
                );

                MessageBox.Show(
                    "Регистрация успешна"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private async void LoginButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            try
            {
                string token =
                    await _authService.LoginAsync(
                        LoginTextBox.Text,
                        PasswordBox.Password
                    );

                UserSession.Token = token;

                MainWindow window =
                    new MainWindow();

                window.Show();

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}