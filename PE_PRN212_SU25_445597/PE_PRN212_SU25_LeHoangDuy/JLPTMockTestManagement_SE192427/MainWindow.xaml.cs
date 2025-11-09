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

namespace JLPTMockTestManagement_SE192427
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>

    public partial class MainWindow : Window
    {


        // ========= Window Fields =========

        private readonly Jlptaccount _user;
        private readonly MockTestService _mainService;
        private readonly CandidateService _subService;

        // ========= Constructor =========

        public MainWindow(Jlptaccount user)
        {
            InitializeComponent();
            _user = user;
            _mainService = new MockTestService();
            _subService = new CandidateService();
        }

         //========= Window Loaded =========

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                dgMockTest.ItemsSource = await _mainService.GetAllAsync();
                CbxCandidate.ItemsSource = await _subService.GetAllAsync();

                if (_user.Role != (int)Role.Admin)
                {
                    BtnCreate.IsEnabled = false;
                    BtnUpdate.IsEnabled = false;
                    BtnDelete.IsEnabled = false;
                }
                if (_user.Role == (int)Role.Manager)
                {
                    BtnCreate.IsEnabled = true;
                    BtnUpdate.IsEnabled = true;
                }
            }
            catch
            {
                MessageBox.Show("Can not load information",
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //// ========= SEARCH =========

        private async void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var key = TxtSearch.Text;
                dgMockTest.ItemsSource = await _mainService.SearchAsync(key);
            }
            catch
            {
                MessageBox.Show("Error when search",
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //// ========= DELETE =========

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgMockTest.SelectedItem is MockTest mocktest)
                {
                    var choose = MessageBox.Show("Are you sure to delete this item?",
                                                 "Warning",
                                                 MessageBoxButton.YesNo,
                                                 MessageBoxImage.Warning);

                    if (choose == MessageBoxResult.Yes)
                    {
                        await _mainService.DeleteAsync(mocktest.TestId);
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

        ////// ========= SELECTION CHANGED =========
        private void dgMockTest_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dgMockTest.SelectedItem is MockTest mockTest)
                {
                    TxtTestTitle.Text = mockTest.TestTitle;
                    TxtSkillArea.Text = mockTest.SkillArea;
                    TxtStartTime.Text = mockTest.StartTime.ToString();
                    TxtEndTime.Text = mockTest.EndTime.ToString();
                    CbxCandidate.SelectedValue = mockTest.CandidateId;
                    TxtScore.Text = mockTest.Score.ToString();
                }
            }
            catch
            {
                MessageBox.Show("Error when load data",
                                "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        ////// ========= CREATE =========

        private async void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string? selectedId = CbxCandidate.SelectedValue == null ? null : CbxCandidate.SelectedValue.ToString();
                await _mainService.AddAsync(TxtTestTitle.Text, TxtSkillArea.Text, TxtStartTime.Text, TxtEndTime.Text, selectedId, TxtScore.Text);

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

        ////// ========= UPDATE =========

        private async void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgMockTest.SelectedItem is MockTest mockTest)
                {
                    await _mainService.UpdateAsync(mockTest.TestId.ToString(),TxtTestTitle.Text, TxtSkillArea.Text, TxtStartTime.Text, TxtEndTime.Text, CbxCandidate.SelectedValue.ToString(), TxtScore.Text);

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
            dgMockTest.ItemsSource = await _mainService.SearchAsync(key);
        }

        
    }

}