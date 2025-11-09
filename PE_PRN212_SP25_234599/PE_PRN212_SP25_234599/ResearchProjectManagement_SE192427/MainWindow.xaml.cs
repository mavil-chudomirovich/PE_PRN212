using BLL.Abtraction;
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

namespace ResearchProjectManagement_SE192427
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly UserAccount _user;
        private readonly IResearchProjectService _researchProjectService;
        private readonly IResearcherService _researcherService;
        public MainWindow(UserAccount user)
        {
            InitializeComponent();
            _user = user;
            _researchProjectService = new ResearchProjectService();
            _researcherService = new ResearcherService();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                dgReserchProject.ItemsSource = await _researchProjectService.GetAllAsync();
                CbxResearcher.ItemsSource = await _researcherService.GetAllAsync();

                if (_user.Role != (int)Role.Manager)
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

        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var key = TxtSearch.Text;
                dgReserchProject.ItemsSource = await _researchProjectService.SearchAsync(key);
            }
            catch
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
                if (dgReserchProject.SelectedItem is ResearchProject researchProject)
                {
                    var choose = MessageBox.Show("Are you sure to delete this item?",
                                                 "Info",
                                                 MessageBoxButton.YesNo,
                                                 MessageBoxImage.Information);

                    if (choose == MessageBoxResult.Yes)
                    {
                        await _researchProjectService.DeleteAsync(researchProject.ProjectId);
                        await ReloadDataGrid();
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

         //========= SELECTION CHANGED =========

        private void dgReserchProject_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dgReserchProject.SelectedItem is ResearchProject researchProject)
                {
                    TxtId.Text = researchProject.ProjectId.ToString();
                    TxtTile.Text = researchProject.ProjectTitle;
                    TxtResearchField.Text = researchProject.ResearchField;
                    dpStartDate.SelectedDate = researchProject.StartDate.ToDateTime(TimeOnly.MinValue);
                    dpEndDate.SelectedDate = researchProject.EndDate.ToDateTime(TimeOnly.MinValue);
                    CbxResearcher.SelectedValue = researchProject.LeadResearcherId;
                    TxtBudget.Text = researchProject.Budget.ToString();
                }
            }
            catch
            {
                MessageBox.Show("Error when load data",
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ========= CREATE =========

        private async void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var projectTile = TxtTile.Text;
                var researchField = TxtResearchField.Text;
                var startDate = dpStartDate.SelectedDate?.ToString("yyyy-MM-dd");
                var endDate = dpEndDate.SelectedDate?.ToString("yyyy-MM-dd");
                var loadResercherId = CbxResearcher.SelectedValue?.ToString();
                var budget = TxtBudget.Text;

                await _researchProjectService.AddAsync(loadResercherId, projectTile, researchField, startDate, endDate, budget);

                await ReloadDataGrid();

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

        // ========= UPDATE =========

        private async void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var id = TxtId.Text;
                var projectTile = TxtTile.Text;
                var researchField = TxtResearchField.Text;
                var startDate = dpStartDate.SelectedDate?.ToString("yyyy-MM-dd");
                var endDate = dpEndDate.SelectedDate?.ToString("yyyy-MM-dd");
                var loadResercherId = CbxResearcher.SelectedValue?.ToString();
                var budget = TxtBudget.Text;

                await _researchProjectService.UpdateAsync(id, loadResercherId, projectTile, researchField, startDate, endDate, budget);

                await ReloadDataGrid();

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

        private async Task ReloadDataGrid()
        {
            var key = TxtSearch.Text;
            dgReserchProject.ItemsSource = await _researchProjectService.SearchAsync(key);
        }
    }

}