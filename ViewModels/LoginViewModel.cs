using System;
using System.Linq;
using System.Windows;
using ConcertManagementApp.Data;
using ConcertManagementApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ConcertManagementApp.ViewModels
{
    public class LoginViewModel : ViewModelBase
    {
        private string _login = string.Empty;
        private string _password = string.Empty;
        private User? _currentUser;

        private readonly AppDbContext _context;

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public User? CurrentUser
        {
            get => _currentUser;
            set => SetProperty(ref _currentUser, value);
        }

        public LoginViewModel(AppDbContext context)
        {
            _context = context;
        }

        public bool Authenticate()
        {
            try
            {
                var user = _context.Users
                    .FirstOrDefault(u => u.Login == Login && u.Password == Password);

                if (user != null)
                {
                    CurrentUser = user;
                    return true;
                }

                MessageBox.Show("Неверный логин или пароль", "Ошибка авторизации", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при авторизации: {ex.Message}", "Ошибка", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public bool LoginAsGuest()
        {
            CurrentUser = new User
            {
                UserId = 0,
                Login = "guest",
                Password = "",
                FirstName = "Гость",
                LastName = "",
                MiddleName = "",
                Role = "Guest"
            };
            return true;
        }
    }
}
