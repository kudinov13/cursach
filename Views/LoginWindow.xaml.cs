using System.Windows;
using Microsoft.EntityFrameworkCore;
using ConcertManagementApp.Data;
using ConcertManagementApp.ViewModels;

namespace ConcertManagementApp.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AppDbContext _context;
        private LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();
            
            // Initialize database context (connection string is in AppDbContext)
            _context = new AppDbContext();
            
            _viewModel = new LoginViewModel(_context);
            DataContext = _viewModel;
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.Login = txtLogin.Text;
            _viewModel.Password = txtPassword.Password;

            if (_viewModel.Authenticate())
            {
                OpenMainWindow();
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            if (_viewModel.LoginAsGuest())
            {
                OpenMainWindow();
            }
        }

        private void OpenMainWindow()
        {
            var concertsWindow = new ConcertsWindow(_context, _viewModel.CurrentUser);
            concertsWindow.Show();
            Close();
        }
    }
}
