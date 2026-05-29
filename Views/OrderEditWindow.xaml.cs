using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ConcertManagementApp.Data;
using ConcertManagementApp.Models;

namespace ConcertManagementApp.Views
{
    public partial class OrderEditWindow : Window
    {
        private readonly AppDbContext _context;
        private readonly Order? _order;

        public OrderEditWindow(AppDbContext context, Order? order)
        {
            InitializeComponent();
            _context = context;
            _order = order;

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                if (_order != null)
                {
                    // Edit mode
                    Title = "Редактирование заказа";
                    idPanel.Visibility = Visibility.Visible;
                    txtOrderId.Text = _order.OrderId.ToString();
                    txtArticle.Text = _order.Article;
                    dpOrderDate.SelectedDate = _order.OrderDate;
                    dpDeliveryDate.SelectedDate = _order.DeliveryDate;
                    txtDeliveryPoint.Text = _order.DeliveryPoint;

                    // Select status
                    foreach (ComboBoxItem item in cmbStatus.Items)
                    {
                        if (item.Content?.ToString() == _order.Status)
                        {
                            cmbStatus.SelectedItem = item;
                            break;
                        }
                    }
                }
                else
                {
                    // Add mode
                    Title = "Добавление заказа";
                    idPanel.Visibility = Visibility.Collapsed;
                    dpOrderDate.SelectedDate = DateTime.Now;
                    cmbStatus.SelectedIndex = 0; // New

                    // Generate next article
                    var maxId = _context.Orders.Any() ? _context.Orders.Max(o => o.OrderId) : 0;
                    txtArticle.Text = $"ORD-{(maxId + 1):D3}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                var selectedStatus = cmbStatus.SelectedItem as ComboBoxItem;
                if (selectedStatus == null)
                {
                    MessageBox.Show("Выберите статус заказа.", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (_order != null)
                {
                    // Edit existing order
                    _order.Article = txtArticle.Text;
                    _order.OrderDate = dpOrderDate.SelectedDate ?? DateTime.Now;
                    _order.DeliveryDate = dpDeliveryDate.SelectedDate;
                    _order.Status = selectedStatus.Content?.ToString() ?? "New";
                    _order.DeliveryPoint = txtDeliveryPoint.Text;

                    _context.Orders.Update(_order);
                    _context.SaveChanges();

                    MessageBox.Show("Заказ успешно обновлен.", "Успешно", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Add new order
                    var newOrder = new Order
                    {
                        Article = txtArticle.Text,
                        OrderDate = dpOrderDate.SelectedDate ?? DateTime.Now,
                        DeliveryDate = dpDeliveryDate.SelectedDate,
                        Status = selectedStatus.Content?.ToString() ?? "New",
                        DeliveryPoint = txtDeliveryPoint.Text
                    };

                    // Get next ID
                    var maxId = _context.Orders.Any() ? _context.Orders.Max(o => o.OrderId) : 0;
                    newOrder.OrderId = maxId + 1;

                    _context.Orders.Add(newOrder);
                    _context.SaveChanges();

                    MessageBox.Show("Заказ успешно добавлен.", "Успешно", 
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
            if (string.IsNullOrWhiteSpace(txtArticle.Text))
            {
                MessageBox.Show("Введите артикул заказа.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                txtArticle.Focus();
                return false;
            }

            if (dpOrderDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату заказа.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                dpOrderDate.Focus();
                return false;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус заказа.", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                cmbStatus.Focus();
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
