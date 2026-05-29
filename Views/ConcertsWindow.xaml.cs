using System.Windows;
using ConcertManagementApp.Data;
using ConcertManagementApp.Models;
using ConcertManagementApp.ViewModels;

namespace ConcertManagementApp.Views
{
    public partial class ConcertsWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;
        private ConcertListViewModel _viewModel;

        public ConcertsWindow(AppDbContext context, User currentUser)
        {
            InitializeComponent();
            _context = context;
            _currentUser = currentUser;
            
            _viewModel = new ConcertListViewModel(context, currentUser);
            DataContext = _viewModel;

            InitializeUI();
        }

        private void InitializeUI()
        {
            txtUserName.Text = _currentUser.FullName;

            // Show/hide buttons based on user role
            btnBuyTicket.Visibility = Visibility.Visible;
            btnAddConcert.Visibility = _viewModel.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            btnEditConcert.Visibility = _viewModel.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            btnDeleteConcert.Visibility = _viewModel.CanDelete ? Visibility.Visible : Visibility.Collapsed;
            btnBands.Visibility = _viewModel.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            btnVenues.Visibility = _viewModel.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            btnEquipment.Visibility = _viewModel.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            btnHotels.Visibility = _viewModel.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            btnFlights.Visibility = _viewModel.CanEdit ? Visibility.Visible : Visibility.Collapsed;

            // Load cities into combo box
            cmbCity.ItemsSource = _viewModel.Cities;
            cmbCity.SelectedIndex = 0;

            // Load concerts into ListView
            lvConcerts.ItemsSource = _viewModel.Concerts;
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите выйти из системы?", 
                "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                Close();
            }
        }

        private void TxtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            _viewModel.SearchText = txtSearch.Text;
        }

        private void CmbCity_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _viewModel.SelectedCity = cmbCity.SelectedItem as string;
        }

        private void DpDate_SelectedDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            _viewModel.SelectedDate = dpDate.SelectedDate;
        }

        private void LvConcerts_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var selectedConcert = lvConcerts.SelectedItem as Concert;
            if (selectedConcert != null)
            {
                // Open ticket purchase window
                MessageBox.Show("Функция покупки билетов будет реализована в следующем шаге.", 
                    "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnBuyTicket_Click(object sender, RoutedEventArgs e)
        {
            var selectedConcert = lvConcerts.SelectedItem as Concert;
            if (selectedConcert == null)
            {
                MessageBox.Show("Выберите концерт для покупки билета.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selectedConcert.AvailableTickets == 0)
            {
                MessageBox.Show("На этот концерт билеты закончились.", 
                    "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MessageBox.Show("Функция покупки билетов будет реализована в следующем шаге.", 
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnAddConcert_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления концерта будет реализована в следующем шаге.", 
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnEditConcert_Click(object sender, RoutedEventArgs e)
        {
            var selectedConcert = lvConcerts.SelectedItem as Concert;
            if (selectedConcert == null)
            {
                MessageBox.Show("Выберите концерт для редактирования.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show("Функция редактирования концерта будет реализована в следующем шаге.", 
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnDeleteConcert_Click(object sender, RoutedEventArgs e)
        {
            var selectedConcert = lvConcerts.SelectedItem as Concert;
            if (selectedConcert == null)
            {
                MessageBox.Show("Выберите концерт для удаления.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _viewModel.DeleteConcert(selectedConcert);
        }

        private void BtnBands_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция управления музыкальными группами будет реализована в следующем шаге.", 
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnVenues_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция управления концертными площадками будет реализована в следующем шаге.", 
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnEquipment_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция управления оборудованием будет реализована в следующем шаге.", 
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnHotels_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция управления гостиницами будет реализована в следующем шаге.", 
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnFlights_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция управления перелетами будет реализована в следующем шаге.", 
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
