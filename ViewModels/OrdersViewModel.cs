using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using ConcertManagementApp.Data;
using ConcertManagementApp.Models;

namespace ConcertManagementApp.ViewModels
{
    public class OrdersViewModel : ViewModelBase
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;
        private ObservableCollection<Order> _orders;
        private Order? _selectedOrder;

        public ObservableCollection<Order> Orders
        {
            get => _orders;
            set => SetProperty(ref _orders, value);
        }

        public Order? SelectedOrder
        {
            get => _selectedOrder;
            set => SetProperty(ref _selectedOrder, value);
        }

        public bool CanEdit => _currentUser.Role == "Admin";
        public bool CanDelete => _currentUser.Role == "Admin";
        public string UserFullName => _currentUser.FullName;

        public OrdersViewModel(AppDbContext context, User currentUser)
        {
            _context = context;
            _currentUser = currentUser;
            _orders = new ObservableCollection<Order>();

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var orders = _context.Orders
                    .Include(o => o.User)
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .ToList();

                _orders.Clear();
                foreach (var order in orders)
                {
                    _orders.Add(order);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке заказов: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void RefreshOrders()
        {
            LoadOrders();
        }

        public void DeleteOrder(Order order)
        {
            try
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить этот заказ?", 
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Orders.Remove(order);
                    _context.SaveChanges();
                    RefreshOrders();
                    MessageBox.Show("Заказ успешно удален.", "Успешно", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении заказа: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
