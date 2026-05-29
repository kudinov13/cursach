using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using ConcertManagementApp.Data;
using ConcertManagementApp.Models;

namespace ConcertManagementApp.Views
{
    public partial class ProductEditWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly Product? _product;
        private string? _selectedImagePath;
        private string? _oldImagePath;

        public ProductEditWindow(AppDbContext context, Product? product)
        {
            InitializeComponent();
            _context = context;
            _product = product;

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Load categories
                var categories = _context.Categories.ToList();
                cmbCategory.ItemsSource = categories;
                cmbCategory.DisplayMemberPath = "CategoryName";
                cmbCategory.SelectedValuePath = "CategoryId";

                // Load manufacturers
                var manufacturers = _context.Manufacturers.ToList();
                cmbManufacturer.ItemsSource = manufacturers;
                cmbManufacturer.DisplayMemberPath = "ManufacturerName";
                cmbManufacturer.SelectedValuePath = "ManufacturerId";

                if (_product != null)
                {
                    // Edit mode
                    Title = "Редактирование товара";
                    idPanel.Visibility = Visibility.Visible;
                    txtProductId.Text = _product.ProductId.ToString();
                    txtProductName.Text = _product.ProductName;
                    txtDescription.Text = _product.Description;
                    txtPrice.Text = _product.Price.ToString("F2");
                    txtUnit.Text = _product.Unit;
                    txtStockQuantity.Text = _product.StockQuantity.ToString();
                    txtDiscount.Text = _product.Discount.ToString("F2");
                    
                    cmbCategory.SelectedValue = _product.CategoryId;
                    cmbManufacturer.SelectedValue = _product.ManufacturerId;

                    _oldImagePath = _product.ImagePath;
                    _selectedImagePath = _product.ImagePath;

                    // Load image
                    LoadProductImage(_product.ImagePath);
                }
                else
                {
                    // Add mode
                    Title = "Добавление товара";
                    idPanel.Visibility = Visibility.Collapsed;
                    txtUnit.Text = "шт";
                    txtDiscount.Text = "0";
                    txtStockQuantity.Text = "0";

                    // Select first category and manufacturer
                    if (categories.Any())
                        cmbCategory.SelectedIndex = 0;
                    if (manufacturers.Any())
                        cmbManufacturer.SelectedIndex = 0;

                    // Load placeholder image
                    LoadPlaceholderImage();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadProductImage(string? imagePath)
        {
            if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
            {
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
                    bitmap.EndInit();
                    bitmap.Freeze();
                    imgProduct.Source = bitmap;
                }
                catch
                {
                    LoadPlaceholderImage();
                }
            }
            else
            {
                LoadPlaceholderImage();
            }
        }

        private void LoadPlaceholderImage()
        {
            var placeholderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "picture.png");
            if (File.Exists(placeholderPath))
            {
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(placeholderPath, UriKind.Absolute);
                    bitmap.EndInit();
                    bitmap.Freeze();
                    imgProduct.Source = bitmap;
                }
                catch
                {
                    imgProduct.Source = null;
                }
            }
            else
            {
                imgProduct.Source = null;
            }
        }

        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Все файлы (*.*)|*.*",
                Title = "Выберите изображение товара"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    _selectedImagePath = openFileDialog.FileName;
                    
                    // Load and display the selected image
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.UriSource = new Uri(_selectedImagePath, UriKind.Absolute);
                    bitmap.EndInit();
                    bitmap.Freeze();
                    imgProduct.Source = bitmap;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var categoryName = cmbCategory.SelectedItem as Category;
                var manufacturerName = cmbManufacturer.SelectedItem as Manufacturer;

                if (categoryName == null || manufacturerName == null)
                {
                    MessageBox.Show("Выберите категорию и производителя.", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_product != null)
                {
                    // Edit existing product
                    _product.ProductName = txtProductName.Text;
                    _product.Description = txtDescription.Text;
                    _product.CategoryId = categoryName.CategoryId;
                    _product.ManufacturerId = manufacturerName.ManufacturerId;
                    _product.Price = decimal.Parse(txtPrice.Text);
                    _product.Unit = txtUnit.Text;
                    _product.StockQuantity = int.Parse(txtStockQuantity.Text);
                    _product.Discount = decimal.Parse(txtDiscount.Text);
                    _product.UpdatedDate = DateTime.Now;

                    // Handle image
                    if (!string.IsNullOrEmpty(_selectedImagePath) && _selectedImagePath != _oldImagePath)
                    {
                        // Delete old image if it exists
                        if (!string.IsNullOrEmpty(_oldImagePath) && File.Exists(_oldImagePath))
                        {
                            File.Delete(_oldImagePath);
                        }

                        // Save new image
                        var imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                        if (!Directory.Exists(imagesDir))
                            Directory.CreateDirectory(imagesDir);

                        var newFileName = $"product_{_product.ProductId}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                        var newImagePath = Path.Combine(imagesDir, newFileName);
                        
                        ResizeAndSaveImage(_selectedImagePath, newImagePath, 300, 200);
                        _product.ImagePath = newImagePath;
                    }

                    _context.Products.Update(_product);
                    _context.SaveChanges();

                    MessageBox.Show("Товар успешно обновлен.", "Успешно", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Add new product
                    var newProduct = new Product
                    {
                        ProductName = txtProductName.Text,
                        Description = txtDescription.Text,
                        CategoryId = categoryName.CategoryId,
                        ManufacturerId = manufacturerName.ManufacturerId,
                        Price = decimal.Parse(txtPrice.Text),
                        Unit = txtUnit.Text,
                        StockQuantity = int.Parse(txtStockQuantity.Text),
                        Discount = decimal.Parse(txtDiscount.Text),
                        CreatedDate = DateTime.Now,
                        UpdatedDate = DateTime.Now
                    };

                    // Get next ID
                    var maxId = _context.Products.Any() ? _context.Products.Max(p => p.ProductId) : 0;
                    newProduct.ProductId = maxId + 1;

                    // Handle image
                    if (!string.IsNullOrEmpty(_selectedImagePath))
                    {
                        var imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                        if (!Directory.Exists(imagesDir))
                            Directory.CreateDirectory(imagesDir);

                        var newFileName = $"product_{newProduct.ProductId}_{DateTime.Now:yyyyMMddHHmmss}.jpg";
                        var newImagePath = Path.Combine(imagesDir, newFileName);
                        
                        ResizeAndSaveImage(_selectedImagePath, newImagePath, 300, 200);
                        newProduct.ImagePath = newImagePath;
                    }

                    _context.Products.Add(newProduct);
                    _context.SaveChanges();

                    MessageBox.Show("Товар успешно добавлен.", "Успешно", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Введите наименование товара.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtProductName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out var price) || price < 0)
            {
                MessageBox.Show("Введите корректную цену (неотрицательное число).", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPrice.Focus();
                return false;
            }

            if (!int.TryParse(txtStockQuantity.Text, out var quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество на складе (неотрицательное число).", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtStockQuantity.Focus();
                return false;
            }

            if (!decimal.TryParse(txtDiscount.Text, out var discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show("Введите корректную скидку (от 0 до 100).", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtDiscount.Focus();
                return false;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbCategory.Focus();
                return false;
            }

            if (cmbManufacturer.SelectedItem == null)
            {
                MessageBox.Show("Выберите производителя.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbManufacturer.Focus();
                return false;
            }

            return true;
        }

        private void ResizeAndSaveImage(string sourcePath, string destPath, int width, int height)
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(sourcePath, UriKind.Absolute);
                bitmap.EndInit();

                var scaledBitmap = new TransformedBitmap(bitmap, new System.Windows.Media.ScaleTransform(
                    width / bitmap.PixelWidth,
                    height / bitmap.PixelHeight,
                    0, 0));

                var encoder = new JpegBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(scaledBitmap));

                using (var fileStream = new FileStream(destPath, FileMode.Create))
                {
                    encoder.Save(fileStream);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обработке изображения: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
