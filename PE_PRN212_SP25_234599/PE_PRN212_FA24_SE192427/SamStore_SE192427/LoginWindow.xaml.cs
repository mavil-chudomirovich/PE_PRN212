using BLL.Abstraction;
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

namespace SamStore_SE192427
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>

    public partial class LoginWindow : Window
    {
        private readonly IMemberService _service;

        public LoginWindow()
        {
            InitializeComponent();
            _service = new MemberService();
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
                var user  = await _service.LoginAsync(email, password);

                //if (user == null)
                //{
                //    MessageBox.Show("Invalid Email or Password!",
                //                    "Login Failed",
                //                    MessageBoxButton.OK, MessageBoxImage.Error);
                //    return;
                //}
                if(user.RoleId == (int)Role.Member)
                {
                    throw new Exception();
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
