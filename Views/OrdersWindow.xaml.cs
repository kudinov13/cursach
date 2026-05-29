using System.Windows;
using ConcertManagementApp.Data;
using ConcertManagementApp.Models;
using ConcertManagementApp.ViewModels;

namespace ConcertManagementApp.Views
{
    public partial class OrdersWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;
        private OrdersViewModel _viewModel;
        private OrderEditWindow? _editWindow;

        public OrdersWindow(AppDbContext context, User currentUser)
        {
            InitializeComponent();
            _context = context;
            _currentUser = currentUser;
            
            _viewModel = new OrdersViewModel(context, currentUser);
            DataContext = _viewModel;

            InitializeUI();
        }

        private void InitializeUI()
        {
            // Set user name in header
            txtUserName.Text = _currentUser.FullName;

            // Show/hide buttons based on user role
            btnAddOrder.Visibility = _viewModel.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            btnEditOrder.Visibility = _viewModel.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            btnDeleteOrder.Visibility = _viewModel.CanDelete ? Visibility.Visible : Visibility.Collapsed;

            // Load orders into DataGrid
            dgOrders.ItemsSource = _viewModel.Orders;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void DgOrders_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_viewModel.CanEdit && _viewModel.SelectedOrder != null)
            {
                OpenEditWindow(_viewModel.SelectedOrder);
            }
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_editWindow != null)
            {
                MessageBox.Show("Уже открыто окно редактирования. Закройте его перед открытием нового.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _editWindow = new OrderEditWindow(_context, null);
            _editWindow.Closed += (s, args) =>
            {
                _editWindow = null;
                _viewModel.RefreshOrders();
            };
            _editWindow.Show();
        }

        private void BtnEditOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedOrder == null)
            {
                MessageBox.Show("Выберите заказ для редактирования.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OpenEditWindow(_viewModel.SelectedOrder);
        }

        private void OpenEditWindow(Order order)
        {
            if (_editWindow != null)
            {
                MessageBox.Show("Уже открыто окно редактирования. Закройте его перед открытием нового.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _editWindow = new OrderEditWindow(_context, order);
            _editWindow.Closed += (s, args) =>
            {
                _editWindow = null;
                _viewModel.RefreshOrders();
            };
            _editWindow.Show();
        }

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.SelectedOrder == null)
            {
                MessageBox.Show("Выберите заказ для удаления.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _viewModel.DeleteOrder(_viewModel.SelectedOrder);
        }
    }
}
