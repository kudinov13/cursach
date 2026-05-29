using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using ConcertManagementApp.Data;
using ConcertManagementApp.Models;

namespace ConcertManagementApp.ViewModels
{
    public class ConcertListViewModel : ViewModelBase
    {
        private readonly AppDbContext _context;
        private readonly User _currentUser;
        private ObservableCollection<Concert> _concerts;
        private Concert? _selectedConcert;
        private string _searchText = string.Empty;
        private string? _selectedCity;
        private DateTime? _selectedDate;

        public ConcertListViewModel(AppDbContext context, User currentUser)
        {
            _context = context;
            _currentUser = currentUser;
            _concerts = new ObservableCollection<Concert>();
            LoadConcerts();
            LoadCities();
        }

        public ObservableCollection<Concert> Concerts
        {
            get => _concerts;
            set => SetProperty(ref _concerts, value);
        }

        public Concert? SelectedConcert
        {
            get => _selectedConcert;
            set => SetProperty(ref _selectedConcert, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterConcerts();
                }
            }
        }

        public string? SelectedCity
        {
            get => _selectedCity;
            set
            {
                if (SetProperty(ref _selectedCity, value))
                {
                    FilterConcerts();
                }
            }
        }

        public DateTime? SelectedDate
        {
            get => _selectedDate;
            set
            {
                if (SetProperty(ref _selectedDate, value))
                {
                    FilterConcerts();
                }
            }
        }

        public ObservableCollection<string> Cities { get; } = new ObservableCollection<string>();

        public bool CanEdit => _currentUser.Role == "Admin" || _currentUser.Role == "Manager";
        public bool CanDelete => _currentUser.Role == "Admin";

        private void LoadConcerts()
        {
            var concerts = _context.Concerts
                .Include(c => c.Band)
                .Include(c => c.Venue)
                .OrderBy(c => c.ConcertDate)
                .ToList();
            _concerts = new ObservableCollection<Concert>(concerts);
        }

        private void LoadCities()
        {
            var cities = _context.Venues
                .Select(v => v.City)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
            Cities.Clear();
            Cities.Add("Все города");
            foreach (var city in cities)
            {
                Cities.Add(city);
            }
            SelectedCity = "Все города";
        }

        private void FilterConcerts()
        {
            var query = _context.Concerts
                .Include(c => c.Band)
                .Include(c => c.Venue)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(c =>
                    c.Band.BandName.Contains(SearchText) ||
                    c.Venue.VenueName.Contains(SearchText) ||
                    c.Venue.City.Contains(SearchText));
            }

            if (!string.IsNullOrWhiteSpace(SelectedCity) && SelectedCity != "Все города")
            {
                query = query.Where(c => c.Venue.City == SelectedCity);
            }

            if (SelectedDate.HasValue)
            {
                query = query.Where(c => c.ConcertDate.Date == SelectedDate.Value.Date);
            }

            var filtered = query.OrderBy(c => c.ConcertDate).ToList();
            Concerts = new ObservableCollection<Concert>(filtered);
        }

        public void RefreshConcerts()
        {
            LoadConcerts();
            LoadCities();
        }

        public void DeleteConcert(Concert concert)
        {
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить концерт \"{concert.Band.BandName}\" в {concert.Venue.City}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    _context.Concerts.Remove(concert);
                    _context.SaveChanges();
                    RefreshConcerts();
                    MessageBox.Show("Концерт успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении концерта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
