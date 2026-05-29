using System.Windows;
using Microsoft.EntityFrameworkCore;
using ConcertManagementApp.Data;
using ConcertManagementApp.Models;
using ConcertManagementApp.ViewModels;

namespace ConcertManagementApp.Views
{
    public partial class MainWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;
        private ProductListViewModel _viewModel;
        private ProductEditWindow? _editWindow;

        public MainWindow(AppDbContext context, User currentUser)
        {
            InitializeComponent();
            _context = context;
            _currentUser = currentUser;
            
            _viewModel = new ProductListViewModel(context, currentUser);
            DataContext = _viewModel;

            InitializeUI();
        }

        private void InitializeUI()
        {
            // Set user name in header
            txtUserName.Text = _currentUser.FullName;

            // Show/hide filter panel based on user role
            filterPanel.Visibility = _viewModel.CanFilter ? Visibility.Visible : Visibility.Collapsed;

            // Show/hide buttons based on user role
            btnAddProduct.Visibility = _viewModel.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            btnEditProduct.Visibility = _viewModel.CanEdit ? Visibility.Visible : Visibility.Collapsed;
            btnDeleteProduct.Visibility = _viewModel.CanDelete ? Visibility.Visible : Visibility.Collapsed;
            btnOrders.Visibility = (_currentUser.Role == "Manager" || _currentUser.Role == "Admin") 
                ? Visibility.Visible : Visibility.Collapsed;

            // Load manufacturers into combo box
            cmbManufacturer.Items.Clear();
            cmbManufacturer.Items.Add("Все производители");
            foreach (var manufacturer in _viewModel.Manufacturers)
            {
                cmbManufacturer.Items.Add(manufacturer.ManufacturerName);
            }
            cmbManufacturer.SelectedIndex = 0;

            // Set default sort order
            cmbSortOrder.SelectedIndex = 0;

            // Load products into ListView
            lvProducts.ItemsSource = _viewModel.Products;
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

        private void CmbManufacturer_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbManufacturer.SelectedIndex == 0)
            {
                _viewModel.SelectedManufacturerId = null;
            }
            else if (cmbManufacturer.SelectedIndex > 0)
            {
                var manufacturer = _viewModel.Manufacturers[cmbManufacturer.SelectedIndex - 1];
                _viewModel.SelectedManufacturerId = manufacturer.ManufacturerId;
            }
        }

        private void CmbSortOrder_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbSortOrder.SelectedItem is System.Windows.Controls.ComboBoxItem item)
            {
                _viewModel.SortOrder = item.Tag?.ToString() ?? "asc";
            }
        }

        private void DgProducts_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var selectedProduct = lvProducts.SelectedItem as Product;
            if (_viewModel.CanEdit && selectedProduct != null)
            {
                OpenEditWindow(selectedProduct);
            }
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (_editWindow != null)
            {
                MessageBox.Show("Уже открыто окно редактирования. Закройте его перед открытием нового.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _editWindow = new ProductEditWindow(_context, null);
            _editWindow.Closed += (s, args) =>
            {
                _editWindow = null;
                _viewModel.RefreshProducts();
            };
            _editWindow.Show();
        }

        private void BtnEditProduct_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = lvProducts.SelectedItem as Product;
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для редактирования.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OpenEditWindow(selectedProduct);
        }

        private void OpenEditWindow(Product product)
        {
            if (_editWindow != null)
            {
                MessageBox.Show("Уже открыто окно редактирования. Закройте его перед открытием нового.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _editWindow = new ProductEditWindow(_context, product);
            _editWindow.Closed += (s, args) =>
            {
                _editWindow = null;
                _viewModel.RefreshProducts();
            };
            _editWindow.Show();
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = lvProducts.SelectedItem as Product;
            if (selectedProduct == null)
            {
                MessageBox.Show("Выберите товар для удаления.", 
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _viewModel.DeleteProduct(selectedProduct);
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            var ordersWindow = new OrdersWindow(_context, _currentUser);
            ordersWindow.Show();
        }
    }
}
