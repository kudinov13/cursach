using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using ConcertManagementApp.Data;
using ConcertManagementApp.Models;

namespace ConcertManagementApp.ViewModels
{
    public class ProductListViewModel : ViewModelBase
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;
        private ObservableCollection<Product> _products;
        private Product? _selectedProduct;
        private string _searchText = string.Empty;
        private int? _selectedManufacturerId;
        private string _sortOrder = "asc";

        public ObservableCollection<Product> Products
        {
            get => _products;
            set => SetProperty(ref _products, value);
        }

        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set => SetProperty(ref _selectedProduct, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    ApplyFilters();
                }
            }
        }

        public int? SelectedManufacturerId
        {
            get => _selectedManufacturerId;
            set
            {
                if (SetProperty(ref _selectedManufacturerId, value))
                {
                    ApplyFilters();
                }
            }
        }

        public string SortOrder
        {
            get => _sortOrder;
            set
            {
                if (SetProperty(ref _sortOrder, value))
                {
                    ApplyFilters();
                }
            }
        }

        public ObservableCollection<Manufacturer> Manufacturers { get; set; }
        public bool CanEdit => _currentUser.Role == "Admin";
        public bool CanDelete => _currentUser.Role == "Admin";
        public bool CanSearch => _currentUser.Role == "Manager" || _currentUser.Role == "Admin";
        public bool CanFilter => _currentUser.Role == "Manager" || _currentUser.Role == "Admin";
        public bool CanSort => _currentUser.Role == "Manager" || _currentUser.Role == "Admin";
        public string UserFullName => _currentUser.FullName;

        public ProductListViewModel(AppDbContext context, User currentUser)
        {
            _context = context;
            _currentUser = currentUser;
            _products = new ObservableCollection<Product>();
            Manufacturers = new ObservableCollection<Manufacturer>();

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                _context.Manufacturers.Load();
                foreach (var manufacturer in _context.Manufacturers.ToList())
                {
                    Manufacturers.Add(manufacturer);
                }

                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProducts()
        {
            var products = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Manufacturer)
                .ToList();

            _products.Clear();
            foreach (var product in products)
            {
                _products.Add(product);
            }

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filtered = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Manufacturer)
                .AsQueryable();

            // Apply search (for Manager and Admin)
            if (CanSearch && !string.IsNullOrWhiteSpace(SearchText))
            {
                var searchLower = SearchText.ToLower();
                filtered = filtered.Where(p =>
                    p.ProductName.ToLower().Contains(searchLower) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchLower)) ||
                    p.Category.CategoryName.ToLower().Contains(searchLower) ||
                    p.Manufacturer.ManufacturerName.ToLower().Contains(searchLower));
            }

            // Apply manufacturer filter (for Manager and Admin)
            if (CanFilter && SelectedManufacturerId.HasValue)
            {
                filtered = filtered.Where(p => p.ManufacturerId == SelectedManufacturerId.Value);
            }

            // Apply sorting (for Manager and Admin)
            if (CanSort)
            {
                filtered = SortOrder == "asc"
                    ? filtered.OrderBy(p => p.StockQuantity)
                    : filtered.OrderByDescending(p => p.StockQuantity);
            }

            var result = filtered.ToList();
            _products.Clear();
            foreach (var product in result)
            {
                _products.Add(product);
            }
        }

        public void RefreshProducts()
        {
            LoadProducts();
        }

        public bool CanDeleteProduct(Product product)
        {
            try
            {
                var hasOrders = _context.OrderItems.Any(oi => oi.ProductId == product.ProductId);
                return !hasOrders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при проверке заказов: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public void DeleteProduct(Product product)
        {
            try
            {
                if (!CanDeleteProduct(product))
                {
                    MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах.", 
                        "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show("Вы уверены, что хотите удалить этот товар?", 
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Delete image file if exists
                    if (!string.IsNullOrEmpty(product.ImagePath) && System.IO.File.Exists(product.ImagePath))
                    {
                        System.IO.File.Delete(product.ImagePath);
                    }

                    _context.Products.Remove(product);
                    _context.SaveChanges();
                    RefreshProducts();
                    MessageBox.Show("Товар успешно удален.", "Успешно", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении товара: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
