using BLL.Service;
using DAL.Entities;
using Microsoft.Identity.Client;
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

namespace PlantNurseryManagement_SE192427
{
    /// <summary>
    /// Interaction logic for PlantNurseryInventoryManagementWindow.xaml
    /// </summary>
    public partial class PlantNurseryInventoryManagementWindow : Window
    {
        private readonly SystemUser systemUser;
        private readonly InventoryService _inventoryService;
        private readonly PlantService _plantService;
        public PlantNurseryInventoryManagementWindow(SystemUser user)
        {
            InitializeComponent();
            systemUser = user;
            _inventoryService = new InventoryService();
            _plantService = new PlantService();
            
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (systemUser.UserRole == 4)
                {
                    return;
                }

                dgInventory.ItemsSource = await _inventoryService.GetAllAsync();
                CbxPlant.ItemsSource = await _plantService.GetAllAsync();
                if (systemUser.UserRole != 2)
                {
                    BtnCreate.IsEnabled = false;
                    BtnUpdate.IsEnabled = false;
                    BtnDelete.IsEnabled = false;
                    BtnSearch.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Can not load infomation",
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var key = TxtSearch.Text;
                dgInventory.ItemsSource = await _inventoryService.SearchAsync(key);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error when search",
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgInventory.SelectedItem is Inventory inventory)
                {
                    var choose = MessageBox.Show("Are you sure to delete this inventory", "Info", MessageBoxButton.YesNo, MessageBoxImage.Information);
                    if (choose == MessageBoxResult.Yes)
                    {
                        await _inventoryService.DeleteAsync(inventory.InventoryId);
                        dgInventory.ItemsSource = await _inventoryService.GetAllAsync();
                    }
                }
            }catch(Exception ex)
            {
                MessageBox.Show("Error when delete",
                               "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgInventory_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dgInventory.SelectedItem is Inventory inventory)
                {
                    TxtId.Text = inventory.InventoryId.ToString();
                    TxtQuantity.Text = inventory.Quantity.ToString();
                    TxtPrice.Text = inventory.Price.ToString();
                    dpArivalDate.SelectedDate = inventory.ArrivalDate.ToDateTime(TimeOnly.MinValue);
                    TxtShelfLife.Text = inventory.ShelfLife.ToString();
                    TxtSupplier.Text = inventory.Supplier.ToString();
                    CbxPlant.SelectedValue = inventory.PlantId.ToString();
                }
            }catch(Exception ex)
            {
                MessageBox.Show("Error when load data",
                               "Error",
                               MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var quantity = TxtQuantity.Text;
                var price = TxtPrice.Text;
                var arrivalDate = dpArivalDate.SelectedDate != null ? dpArivalDate.SelectedDate.Value.ToString("yyyy-MM-dd") : null;
                var shelfLife = TxtShelfLife.Text;
                var supplier = TxtSupplier.Text;
                var plantId = CbxPlant.SelectedValue != null ? CbxPlant.SelectedValue.ToString() : null;

                await _inventoryService.AddAsync(plantId, quantity, arrivalDate, price, shelfLife, supplier);
                dgInventory.ItemsSource = await _inventoryService.GetAllAsync();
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

        private async void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var id = TxtId.Text;
                var quantity = TxtQuantity.Text;
                var price = TxtPrice.Text;
                var arrivalDate = dpArivalDate.SelectedDate != null ? dpArivalDate.SelectedDate.Value.ToString("yyyy-MM-dd") : null;
                var shelfLife = TxtShelfLife.Text;
                var supplier = TxtSupplier.Text;
                var plantId = CbxPlant.SelectedValue != null ? CbxPlant.SelectedValue.ToString() : null;

                await _inventoryService.UpdateAsync(id, plantId, quantity, arrivalDate, price, shelfLife, supplier);
                dgInventory.ItemsSource = await _inventoryService.GetAllAsync();
                MessageBox.Show("Update Successfully",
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
    }   
}
