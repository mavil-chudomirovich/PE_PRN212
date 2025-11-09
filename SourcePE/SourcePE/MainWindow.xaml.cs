using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SourcePE
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            string text = TxtText.Text.Trim();
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Please enter Text.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            if (!int.TryParse(TxtNumber.Text.Trim(), out int number))
            {
                MessageBox.Show("Number must be a valid integer.");
                return;
            }


            if (dpDate.SelectedDate == null)
            {
                MessageBox.Show("Please select a Date.");
                return;
            }
            DateTime date = dpDate.SelectedDate.Value;


            string timeText = TxtTime.Text.Trim();
            if (!TimeSpan.TryParse(timeText, out TimeSpan time))
            {
                MessageBox.Show("Invalid Time format. Use HH:mm (e.g., 14:30).");
                return;
            }


            DateTime finalDateTime = date.Date + time;

            int isActiveValue = ChkIsActive.IsChecked == true ? 1 : 0;

            if (CbxIsActiveInteger.SelectedItem == null)
            {
                MessageBox.Show("Please select True or False for integer select.");
                return;
            }
            var item = CbxIsActiveInteger.SelectedItem as ComboBoxItem;
            int isActiveInt = int.Parse(item!.Tag.ToString()!);


            if (CbxIsActiveBool.SelectedItem == null)
            {
                MessageBox.Show("Please select True or False for boolean select.");
                return;
            }
            var boolItem = CbxIsActiveBool.SelectedItem as ComboBoxItem;
            bool isActiveBool = bool.Parse(boolItem!.Tag.ToString()!);


            var yes = MessageBox.Show("Choose yes now", "Info", MessageBoxButton.YesNo, MessageBoxImage.Information);
            if (yes == MessageBoxResult.Yes)
            {
                MessageBox.Show("You clicked Yes!");
            }
            else
            {
                MessageBox.Show("You clicked No!");
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            TxtText.Text = "Haha";

            TxtNumber.Text = "10";

            dpDate.SelectedDate = DateTime.Today;

            TxtTime.Text = "00:00";

            ChkIsActive.IsChecked = true;

            if (CbxIsActiveInteger.Items.Count > 0)
                CbxIsActiveInteger.SelectedIndex = 0;

            if (CbxIsActiveBool.Items.Count > 0)
                CbxIsActiveBool.SelectedIndex = 0;

        }
    }
}