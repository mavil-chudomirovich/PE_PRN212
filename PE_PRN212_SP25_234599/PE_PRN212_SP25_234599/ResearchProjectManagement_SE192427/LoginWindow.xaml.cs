using BLL.Abtraction;
using BLL.Constant;
using BLL.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ResearchProjectManagement_SE192427
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>

    public partial class LoginWindow : Window
    {
        private readonly IUserAccountService _accountService;

        public LoginWindow()
        {
            InitializeComponent();
            _accountService = new UserAccountService();
        }

        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password.Trim();

            //if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            //{
            //    MessageBox.Show("Please enter both email and password.",
            //                    "Missing Information",
            //                    MessageBoxButton.OK, MessageBoxImage.Warning);
            //    return;
            //}

            try
            {
                var account = await _accountService.LoginAsync(email, password);

                if (account == null)
                {
                    MessageBox.Show("Invalid Email or Password!",
                                    "Login Failed",
                                    MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                if (account.Role != (int)Role.Staff && account.Role != (int)Role.Manager) throw new Exception();
                var mainWindow = new MainWindow(account);
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("You have no permission to access this function",
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
        
}
