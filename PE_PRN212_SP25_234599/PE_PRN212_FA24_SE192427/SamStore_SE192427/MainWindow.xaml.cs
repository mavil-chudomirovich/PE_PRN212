using BLL.Abstraction;
using BLL.Constant;
using BLL.Service;
using DAL.Entities;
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

namespace SamStore_SE192427
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {


        // ========= Window Fields =========

        private readonly Member _user;
        private readonly ISamPreOrderService _mainService;
        private readonly ISamProductService _subService;

        // ========= Constructor =========

        public MainWindow(Member user)
        {
            InitializeComponent();
            _user = user;
            _mainService = new SamPreOrderService();
            _subService = new SamProductService();
        }

        // ========= Window Loaded =========

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                DgPreOrder.ItemsSource = await _mainService.GetAllAsync();
                cbxProduct.ItemsSource = await _subService.GetAllAsync();

                if (_user.RoleId != (int)Role.Admin)
                {
                    BtnCreate.IsEnabled = false;
                    BtnUpdate.IsEnabled = false;
                    BtnDelete.IsEnabled = false;
                    BtnSearch.IsEnabled = false;
                }
            }
            catch
            {
                MessageBox.Show("Can not load information",
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ========= SEARCH =========

        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var key = TxtSearch.Text;
                DgPreOrder.ItemsSource = await _mainService.SearchAsync(key);
            }
            catch
            {
                MessageBox.Show("Error when search",
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ========= DELETE =========

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (DgPreOrder.SelectedItem is SamPreOrder samPreOrder)
                {
                    var choose = MessageBox.Show("Are you sure to delete this item?",
                                                 "Warning",
                                                 MessageBoxButton.YesNo,
                                                 MessageBoxImage.Warning);

                    if (choose == MessageBoxResult.Yes)
                    {
                        await _mainService.DeleteAsync(samPreOrder.PreOrderId);
                        await LoadAsync();
                    }
                }
            }
            catch
            {
                MessageBox.Show("Error when delete",
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //// ========= SELECTION CHANGED =========
        private void DgPreOrder_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (DgPreOrder.SelectedItem is SamPreOrder samPreOrder)
                {
                    txtNo.Text = samPreOrder.PreOrderNo;
                    TxtDepositAmount.Text = samPreOrder.DepositAmount.ToString();
                    TxtTotalAmount.Text = samPreOrder.TotalAmount.ToString();
                    TxtCustomerName.Text = samPreOrder.CustomerName;
                    TxtCustomerAddress.Text = samPreOrder.CustomerAddress;
                    TxtCustomerPhone.Text = samPreOrder.CustomerPhone;
                    TxtStatus.Text = samPreOrder.Status;
                    DpCreatedAt.SelectedDate = samPreOrder.CreatedAt;
                    DpUpdatedAt.SelectedDate = samPreOrder.UpdatedAt;
                    cbxProduct.SelectedValue = samPreOrder.Product.ProductId;
                }
            }
            catch
            {
                MessageBox.Show("Error when load data",
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //// ========= CREATE =========

        private async void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await _mainService.AddAsync(cbxProduct.SelectedValue.ToString(), txtNo.Text, TxtDepositAmount.Text, TxtTotalAmount.Text, TxtCustomerName.Text, TxtCustomerAddress.Text, TxtCustomerPhone.Text, TxtStatus.Text, DpCreatedAt.SelectedDate.ToString(), DpUpdatedAt.SelectedDate.ToString());

                await LoadAsync();

                MessageBox.Show("Create Successfully",
                                "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //// ========= UPDATE =========

        private async void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
               if(DgPreOrder.SelectedItem is SamPreOrder samPreOrder)
                {
                    await _mainService.UpdateAsync(samPreOrder.PreOrderId.ToString(),cbxProduct.SelectedValue.ToString(), txtNo.Text, TxtDepositAmount.Text, TxtTotalAmount.Text, TxtCustomerName.Text, TxtCustomerAddress.Text, TxtCustomerPhone.Text, TxtStatus.Text, DpCreatedAt.SelectedDate.ToString(), DpUpdatedAt.SelectedDate.ToString());

                    await LoadAsync();
                    MessageBox.Show("Update Successfully",
                                    "Success",
                                    MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private async Task LoadAsync()
        {
            var key = TxtSearch.Text;
            DgPreOrder.ItemsSource = await _mainService.SearchAsync(key);
        }

        
    }
}