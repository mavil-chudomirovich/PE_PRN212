using BLL.Role;
using BLL.Service;
using System.Windows;

namespace JLPTMockTestManagement_SE192427
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {

        private readonly JlptAccountService _service;

        public LoginWindow()
        {
            InitializeComponent();
            _service = new JlptAccountService();
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = TxtEmail.Text.Trim();
            string password = TxtPassword.Password.Trim();

            try
            {
                var user = await _service.LoginAsync(email, password);
                if (user.Role == (int)Role.Member)
                {
                    throw new Exception("You do not have permission to access the function.");
                }

                var mainWindow = new MainWindow(user);
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
