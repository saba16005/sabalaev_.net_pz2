using System.Windows;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using EPLPlayersApp.Tables; 
using System.Collections.Generic;
using System;
using System.Windows.Controls; 

namespace EPLPlayersApp
{
    public partial class MainWindow : Window // Головне вікно додатку
    {
        private AppDbContext _context; // Зв'язок з базою даних
        private int? _selectedPlayerId = null; // Обраний гравець для редагування/видалення

        public MainWindow() // Конструктор головного вікна
        {
            InitializeComponent();
            
            _context = new AppDbContext(); // Ініціалізація контексту бази даних
            _context.Database.EnsureCreated(); // Створення бази даних, якщо її немає

            SeedDatabase(); // Заповнення бази даних початковими даними
            LoadData(); // Завантаження даних    
        }

        private void SeedDatabase() // Метод заповнення бази даних початковими даними
        {
            if (!_context.Clubs.Any()) // Перевірка наявності клубів
            {
                _context.Clubs.AddRange(new List<Club> // Додавання клубів
                {
                    new Club { Name = "Арсенал" },
                    new Club { Name = "Манчестер Сіті" },
                    new Club { Name = "Манчестер Юнайтед" },
                    new Club { Name = "Ліверпуль" },
                    new Club { Name = "Челсі" }
                });
                _context.SaveChanges();
            }

            if (!_context.Positions.Any()) // Перевірка наявності позицій
            {
                _context.Positions.AddRange(new List<Position> // Додавання позицій
                {
                    new Position { Name = "Воротар" },
                    new Position { Name = "Захисник" },
                    new Position { Name = "Півзахисник" },
                    new Position { Name = "Нападник" }
                });
                _context.SaveChanges();
            }
        }

        private void LoadData() // Метод завантаження даних з бази даних
        {
            CmbClub.ItemsSource = _context.Clubs.ToList(); // Клуби
            CmbPosition.ItemsSource = _context.Positions.ToList(); // Позиції
            CmbFilterClub.ItemsSource = _context.Clubs.ToList(); // Клуби для фільтрації
            CmbFilterPosition.ItemsSource = _context.Positions.ToList(); // Позиції для фільтрації

            ApplyFilters();
        }

        private void ApplyFilters() // Метод застосування фільтрів до списку гравців
        {
            var query = _context.Players // Запит до таблиці гравців
                .Include(p => p.Club) 
                .Include(p => p.Position)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(TxtSearch.Text)) // Пошук за іменем або прізвищем
            {
                query = query.Where(p => p.LastName.Contains(TxtSearch.Text) || p.FirstName.Contains(TxtSearch.Text));
            }

            if (CmbFilterClub.SelectedValue != null) // Фільтр за клубом
            {
                int id = (int)CmbFilterClub.SelectedValue;
                query = query.Where(p => p.ClubId == id);
            }

            if (CmbFilterPosition.SelectedValue != null) // Фільтр за позицією
            {
                int id = (int)CmbFilterPosition.SelectedValue;
                query = query.Where(p => p.PositionId == id);
            }

            if (ChkTopPlayers.IsChecked == true) // Фільтр за дорогими гравцями (вартість > 50 млн)
            {
                query = query.Where(p => p.MarketValue > 50000000);
            }

            query = query.OrderByDescending(p => p.Titles); // Сортування за кількістю титулів

            var result = query.ToList(); // Виконання запиту та отримання результату
            GridPlayers.ItemsSource = result;
            TxtCountInfo.Text = $"(Всього: {result.Count})"; // Відображення кількості гравців
        }

        private void Filter_Changed(object sender, RoutedEventArgs e) => ApplyFilters(); // Метод обробки змін фільтрів
        
        private void ButtonReset_Click(object sender, RoutedEventArgs e) // Метод скидання фільтрів
        {
            TxtSearch.Text = "";
            CmbFilterClub.SelectedItem = null;
            CmbFilterPosition.SelectedItem = null;
            ChkTopPlayers.IsChecked = false;
            ApplyFilters();
        }

        private void GridPlayers_SelectionChanged(object sender, SelectionChangedEventArgs e) // Метод обробки вибору гравця в таблиці
        {
            if (GridPlayers.SelectedItem is Player selectedPlayer) // Перевірка чи вибрано гравця
            {
                _selectedPlayerId = selectedPlayer.Id; // Збереження ID вибраного гравця

                TxtFirstName.Text = selectedPlayer.FirstName; // Заповнення форми даними гравця
                TxtLastName.Text = selectedPlayer.LastName;
                TxtAge.Text = selectedPlayer.Age.ToString();
                TxtMarketValue.Text = selectedPlayer.MarketValue.ToString();
                TxtTitles.Text = selectedPlayer.Titles.ToString();
                CmbClub.SelectedValue = selectedPlayer.ClubId;
                CmbPosition.SelectedValue = selectedPlayer.PositionId;
            }
        }

        private void ButtonAdd_Click(object sender, RoutedEventArgs e) // Метод додавання нового гравця
            {
            if (CmbClub.SelectedValue == null || CmbPosition.SelectedValue == null) return; // Перевірка вибору клубу та позиції

            Player newPlayer = new Player() // Створення нового гравця 
            {
                FirstName = TxtFirstName.Text,
                LastName = TxtLastName.Text,
                Age = int.Parse(TxtAge.Text),
                MarketValue = int.Parse(TxtMarketValue.Text),
                Titles = int.Parse(TxtTitles.Text),
                ClubId = (int)CmbClub.SelectedValue,
                PositionId = (int)CmbPosition.SelectedValue
            };

            _context.Players.Add(newPlayer); // Додавання нового гравця до БД
            _context.SaveChanges(); // Збереження змін

            ClearForm();
            ApplyFilters(); 
        }

        private void ButtonUpdate_Click(object sender, RoutedEventArgs e) // Метод оновлення інформації про гравця
        {
            if (_selectedPlayerId == null) return; // Перевірка чи вибрано гравця

            var player = _context.Players.Find(_selectedPlayerId); // Пошук гравця в БД за ID та оновлення його даних
            if (player != null)
            {
                player.FirstName = TxtFirstName.Text; 
                player.LastName = TxtLastName.Text;
                player.Age = int.Parse(TxtAge.Text);
                player.MarketValue = int.Parse(TxtMarketValue.Text);
                player.Titles = int.Parse(TxtTitles.Text);
                player.ClubId = (int)CmbClub.SelectedValue;
                player.PositionId = (int)CmbPosition.SelectedValue;

                _context.SaveChanges(); // Збереження змін 
                
                ClearForm();
                ApplyFilters();
            }
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e) // Метод видалення гравця
        {
            if (_selectedPlayerId == null) return; // Перевірка чи вибрано гравця

            if (MessageBox.Show("Видалити?", "Підтвердження", MessageBoxButton.YesNo) == MessageBoxResult.Yes) // Підтвердження видалення
            {
                var player = _context.Players.Find(_selectedPlayerId); // Пошук гравця в БД за ID та його видалення
                if (player != null)
                {
                    _context.Players.Remove(player); 
                    _context.SaveChanges(); // Збереження змін

                    ClearForm();
                    ApplyFilters();
                }
            }
        }

        private void ButtonClear_Click(object sender, RoutedEventArgs e) => ClearForm(); // Метод очищення форми

        private void ClearForm() // Метод очищення форми введення даних
        {
            TxtFirstName.Text = "";
            TxtLastName.Text = "";
            TxtAge.Text = "";
            TxtMarketValue.Text = "";
            TxtTitles.Text = "";
            CmbClub.SelectedItem = null;
            CmbPosition.SelectedItem = null;
            _selectedPlayerId = null; 
            GridPlayers.SelectedItem = null;
        }
    }
}