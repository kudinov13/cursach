using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using ConcertManagementApp.Models;

namespace ConcertManagementApp.Data
{
    public class AppDbContext : DbContext
    {
        private const string ConnectionString = "Server=localhost;Database=ConcertManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public AppDbContext()
        {
            Database.EnsureCreated();
            SeedData();
        }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            Database.EnsureCreated();
            SeedData();
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Band> Bands { get; set; }
        public DbSet<Venue> Venues { get; set; }
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Concert> Concerts { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<ConcertEquipment> ConcertEquipments { get; set; }
        public DbSet<ConcertFlight> ConcertFlights { get; set; }
        public DbSet<Accommodation> Accommodations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(ConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.HasIndex(e => e.Login).IsUnique();
                entity.Property(e => e.Login).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Password).IsRequired();
                entity.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.LastName).HasMaxLength(50).IsRequired();
                entity.Property(e => e.MiddleName).HasMaxLength(50);
                entity.Property(e => e.Role).HasMaxLength(20).IsRequired();
            });

            // Band
            modelBuilder.Entity<Band>(entity =>
            {
                entity.HasKey(e => e.BandId);
                entity.Property(e => e.BandName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Genre).HasMaxLength(100);
                entity.Property(e => e.ContactPerson).HasMaxLength(50);
                entity.Property(e => e.ContactPhone).HasMaxLength(20);
                entity.Property(e => e.Email).HasMaxLength(200);
                entity.Property(e => e.PhotoPath).HasMaxLength(500);
            });

            // Venue
            modelBuilder.Entity<Venue>(entity =>
            {
                entity.HasKey(e => e.VenueId);
                entity.Property(e => e.VenueName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Address).HasMaxLength(200).IsRequired();
                entity.Property(e => e.City).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.ContactPhone).HasMaxLength(20);
                entity.Property(e => e.PhotoPath).HasMaxLength(500);
            });

            // Equipment
            modelBuilder.Entity<Equipment>(entity =>
            {
                entity.HasKey(e => e.EquipmentId);
                entity.Property(e => e.EquipmentName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.Category).HasMaxLength(100);
                entity.Property(e => e.DailyRate).HasPrecision(10, 2).IsRequired();
                entity.Property(e => e.PhotoPath).HasMaxLength(500);
            });

            // Hotel
            modelBuilder.Entity<Hotel>(entity =>
            {
                entity.HasKey(e => e.HotelId);
                entity.Property(e => e.HotelName).HasMaxLength(200).IsRequired();
                entity.Property(e => e.Address).HasMaxLength(200).IsRequired();
                entity.Property(e => e.City).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Rating).HasMaxLength(20);
                entity.Property(e => e.PricePerNight).HasPrecision(10, 2).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);
                entity.Property(e => e.ContactPhone).HasMaxLength(20);
                entity.Property(e => e.PhotoPath).HasMaxLength(500);
            });

            // Flight
            modelBuilder.Entity<Flight>(entity =>
            {
                entity.HasKey(e => e.FlightId);
                entity.Property(e => e.FlightNumber).HasMaxLength(100).IsRequired();
                entity.Property(e => e.DepartureCity).HasMaxLength(100).IsRequired();
                entity.Property(e => e.ArrivalCity).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Airline).HasMaxLength(200);
                entity.Property(e => e.Price).HasPrecision(10, 2).IsRequired();
            });

            // Concert
            modelBuilder.Entity<Concert>(entity =>
            {
                entity.HasKey(e => e.ConcertId);
                entity.HasIndex(e => e.ConcertCode).IsUnique();
                entity.Property(e => e.ConcertCode).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
                entity.Property(e => e.TicketPrice).HasPrecision(10, 2).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(500);

                entity.HasOne(e => e.Band)
                    .WithMany(b => b.Concerts)
                    .HasForeignKey(e => e.BandId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Venue)
                    .WithMany(v => v.Concerts)
                    .HasForeignKey(e => e.VenueId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Ticket
            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.HasKey(e => e.TicketId);
                entity.HasIndex(e => e.TicketNumber).IsUnique();
                entity.Property(e => e.TicketNumber).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Price).HasPrecision(10, 2).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(50).IsRequired();
                entity.Property(e => e.CustomerName).HasMaxLength(200);
                entity.Property(e => e.CustomerPhone).HasMaxLength(20);
                entity.Property(e => e.CustomerEmail).HasMaxLength(200);

                entity.HasOne(e => e.Concert)
                    .WithMany(c => c.Tickets)
                    .HasForeignKey(e => e.ConcertId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Tickets)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ConcertEquipment
            modelBuilder.Entity<ConcertEquipment>(entity =>
            {
                entity.HasKey(e => e.ConcertEquipmentId);

                entity.HasOne(e => e.Concert)
                    .WithMany(c => c.ConcertEquipments)
                    .HasForeignKey(e => e.ConcertId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Equipment)
                    .WithMany(eq => eq.ConcertEquipments)
                    .HasForeignKey(e => e.EquipmentId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ConcertFlight
            modelBuilder.Entity<ConcertFlight>(entity =>
            {
                entity.HasKey(e => e.ConcertFlightId);

                entity.HasOne(e => e.Concert)
                    .WithMany(c => c.ConcertFlights)
                    .HasForeignKey(e => e.ConcertId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Flight)
                    .WithMany(f => f.ConcertFlights)
                    .HasForeignKey(e => e.FlightId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Accommodation
            modelBuilder.Entity<Accommodation>(entity =>
            {
                entity.HasKey(e => e.AccommodationId);

                entity.HasOne(e => e.Concert)
                    .WithMany(c => c.Accommodations)
                    .HasForeignKey(e => e.ConcertId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Hotel)
                    .WithMany(h => h.Accommodations)
                    .HasForeignKey(e => e.HotelId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        // Метод для заполнения начальными данными
        private void SeedData()
        {
            if (Users.Any())
                return;

            // Пользователи
            var users = new[]
            {
                new User { Login = "admin", Password = "admin123", FirstName = "Иван", LastName = "Иванов", MiddleName = "Иванович", Role = "Admin" },
                new User { Login = "manager", Password = "manager123", FirstName = "Петр", LastName = "Петров", MiddleName = "Петрович", Role = "Manager" },
                new User { Login = "client", Password = "client123", FirstName = "Сергей", LastName = "Сидоров", MiddleName = "Сергеевич", Role = "Client" }
            };
            Users.AddRange(users);
            SaveChanges();

            // Музыкальные группы
            var bands = new[]
            {
                new Band { BandName = "Машина Времени", Description = "Легендарная рок-группа", Genre = "Рок", ContactPerson = "Андрей Макаревич", ContactPhone = "+79001234567", Email = "info@mv.ru" },
                new Band { BandName = "ДДТ", Description = "Русская рок-группа", Genre = "Рок", ContactPerson = "Юрий Шевчук", ContactPhone = "+79002345678", Email = "info@ddt.ru" },
                new Band { BandName = "Bi-2", Description = "Рок-группа", Genre = "Рок", ContactPerson = "Шура Би-2", ContactPhone = "+79003456789", Email = "info@bi2.ru" },
                new Band { BandName = "Lumen", Description = "Панк-рок группа", Genre = "Панк-рок", ContactPerson = "Тиль", ContactPhone = "+79004567890", Email = "info@lumen.ru" },
                new Band { BandName = "Звери", Description = "Поп-рок группа", Genre = "Поп-рок", ContactPerson = "Роман Билык", ContactPhone = "+79005678901", Email = "info@zveri.ru" }
            };
            Bands.AddRange(bands);
            SaveChanges();

            // Концертные площадки
            var venues = new[]
            {
                new Venue { VenueName = "Красная площадь", Address = "Красная площадь, д. 1", City = "Москва", Capacity = 50000, ContactPhone = "+74951234567" },
                new Venue { VenueName = "Дворец спорта", Address = "Ленинградский пр., д. 36", City = "Москва", Capacity = 12000, ContactPhone = "+74952345678" },
                new Venue { VenueName = "СКК Петербургский", Address = "ул. Гаванская, д. 1", City = "Санкт-Петербург", Capacity = 25000, ContactPhone = "+78123456789" },
                new Venue { VenueName = "Казань Арена", Address = "ул. Челюскинцев, д. 2", City = "Казань", Capacity = 45000, ContactPhone = "+78434567890" },
                new Venue { VenueName = "Ледовый дворец", Address = "ул. Карла Маркса, д. 22", City = "Екатеринбург", Capacity = 15000, ContactPhone = "+73435678901" }
            };
            Venues.AddRange(venues);
            SaveChanges();

            // Оборудование
            var equipment = new[]
            {
                new Equipment { EquipmentName = "Звуковая система JBL", Description = "Профессиональная звуковая система", Category = "Звук", DailyRate = 5000m, AvailableQuantity = 10 },
                new Equipment { EquipmentName = "Световое оборудование Martin", Description = "Профессиональное освещение", Category = "Свет", DailyRate = 3000m, AvailableQuantity = 15 },
                new Equipment { EquipmentName = "Сцена портативная", Description = "Разборная сцена 10x8м", Category = "Сцена", DailyRate = 8000m, AvailableQuantity = 5 },
                new Equipment { EquipmentName = "Микрофоны Shure", Description = "Набор из 10 микрофонов", Category = "Звук", DailyRate = 2000m, AvailableQuantity = 20 },
                new Equipment { EquipmentName = "Генератор 50 кВт", Description = "Электрогенератор", Category = "Электрика", DailyRate = 4000m, AvailableQuantity = 8 }
            };
            Equipment.AddRange(equipment);
            SaveChanges();

            // Гостиницы
            var hotels = new[]
            {
                new Hotel { HotelName = "Отель Москва", Address = "ул. Тверская, д. 1", City = "Москва", Rating = "5 звезд", PricePerNight = 15000m, AvailableRooms = 50, ContactPhone = "+74956789012" },
                new Hotel { HotelName = "Отель Санкт-Петербург", Address = "Невский пр., д. 1", City = "Санкт-Петербург", Rating = "4 звезды", PricePerNight = 12000m, AvailableRooms = 40, ContactPhone = "+78127890123" },
                new Hotel { HotelName = "Отель Казань", Address = "ул. Баумана, д. 1", City = "Казань", Rating = "4 звезды", PricePerNight = 10000m, AvailableRooms = 30, ContactPhone = "+78438901234" },
                new Hotel { HotelName = "Отель Екатеринбург", Address = "ул. Ленина, д. 1", City = "Екатеринбург", Rating = "3 звезды", PricePerNight = 8000m, AvailableRooms = 25, ContactPhone = "+73439012345" }
            };
            Hotels.AddRange(hotels);
            SaveChanges();

            // Перелеты
            var flights = new[]
            {
                new Flight { FlightNumber = "SU1234", DepartureCity = "Москва", ArrivalCity = "Санкт-Петербург", DepartureTime = DateTime.Parse("2024-06-15 10:00"), ArrivalTime = DateTime.Parse("2024-06-15 11:30"), Airline = "Аэрофлот", Price = 5000m, AvailableSeats = 150 },
                new Flight { FlightNumber = "SU5678", DepartureCity = "Москва", ArrivalCity = "Казань", DepartureTime = DateTime.Parse("2024-06-16 09:00"), ArrivalTime = DateTime.Parse("2024-06-16 11:00"), Airline = "Аэрофлот", Price = 7000m, AvailableSeats = 120 },
                new Flight { FlightNumber = "S79012", DepartureCity = "Москва", ArrivalCity = "Екатеринбург", DepartureTime = DateTime.Parse("2024-06-17 08:00"), ArrivalTime = DateTime.Parse("2024-06-17 11:00"), Airline = "S7 Airlines", Price = 6000m, AvailableSeats = 100 }
            };
            Flights.AddRange(flights);
            SaveChanges();

            // Концерты
            var concerts = new[]
            {
                new Concert { ConcertCode = "CON-001", ConcertDate = DateTime.Parse("2024-07-01"), StartTime = TimeSpan.Parse("19:00"), EndTime = TimeSpan.Parse("22:00"), Status = "Planned", TicketPrice = 3000m, AvailableTickets = 45000, BandId = 1, VenueId = 1, Description = "Грандиозный концерт на Красной площади" },
                new Concert { ConcertCode = "CON-002", ConcertDate = DateTime.Parse("2024-07-15"), StartTime = TimeSpan.Parse("18:00"), EndTime = TimeSpan.Parse("21:00"), Status = "Planned", TicketPrice = 2500m, AvailableTickets = 11000, BandId = 2, VenueId = 2, Description = "Концерт в Дворце спорта" },
                new Concert { ConcertCode = "CON-003", ConcertDate = DateTime.Parse("2024-08-01"), StartTime = TimeSpan.Parse("19:30"), EndTime = TimeSpan.Parse("22:30"), Status = "Planned", TicketPrice = 2800m, AvailableTickets = 24000, BandId = 3, VenueId = 3, Description = "Концерт в СКК Петербургский" },
                new Concert { ConcertCode = "CON-004", ConcertDate = DateTime.Parse("2024-08-15"), StartTime = TimeSpan.Parse("20:00"), EndTime = TimeSpan.Parse("23:00"), Status = "Planned", TicketPrice = 2200m, AvailableTickets = 44000, BandId = 4, VenueId = 4, Description = "Концерт на Казань Арене" }
            };
            Concerts.AddRange(concerts);
            SaveChanges();
        }
    }
}
