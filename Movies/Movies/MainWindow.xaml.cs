using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Movies
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<Movie> movies;
        private Random random = new Random();

        public MainWindow()
        {
            InitializeComponent();
            LoadMovies();
            UpdateMovieList(movies);
        }

        private void LoadMovies()
        {
            movies = new List<Movie>
            {
                new Movie("Бегущий по лезвию 2049", "Фантастика", 9),
                new Movie("Начало", "Фантастика", 8),
                new Movie("Матрица", "Фантастика", 10),
                new Movie("Терминатор", "Боевик", 8),
                new Movie("Тёмный рыцарь", "Криминал", 9),
                new Movie("1+1", "Драма", 9),
                new Movie("Ла-Ла Ленд", "Романтика", 8),
                new Movie("Головоломка", "Анимация", 8),
                new Movie("Шрек", "Анимация", 9),
                new Movie("Оно", "Ужасы", 7),
                new Movie("Прочь", "Ужасы", 8),
                new Movie("Семь", "Криминал", 9),
                new Movie("Джокер", "Драма", 9),
                new Movie("Зелёная миля", "Драма", 10),
                new Movie("Титаник", "Романтика", 9),
                new Movie("Брат", "Криминал", 9),
                new Movie("Мажор", "Криминал", 8),
                new Movie("Паразиты", "Драма", 9),
                new Movie("Форсаж", "Боевик", 7),
                new Movie("Кингсман", "Боевик", 8),
                new Movie("Гарри Поттер", "Фантастика", 9),
                new Movie("Человек-паук", "Фантастика", 8),
                new Movie("Коко", "Анимация", 9),
                new Movie("Корпорация монстров", "Анимация", 8),
                new Movie("Пункт назначения", "Ужасы", 7),
                new Movie("Звонок", "Ужасы", 8),
                new Movie("Достучаться до небес", "Драма", 9),
                new Movie("Такси", "Комедия", 8),
                new Movie("Маска", "Комедия", 8),
                new Movie("Полицейская академия", "Комедия", 7),
                new Movie("Вспомнить всё", "Фантастика", 7),
                new Movie("Элизиум: Рай не на Земле", "Фантастика", 6),
                new Movie("Послезавтра", "Фантастика", 6),
                new Movie("Я — легенда", "Фантастика", 7),
                new Movie("Пятый элемент", "Фантастика", 4),
                new Movie("Славные парни", "Криминал", 7),
                new Movie("Лицо со шрамом", "Криминал", 7),
                new Movie("Донни Браско", "Криминал", 4),
                new Movie("Криминальное чтиво", "Криминал", 7),
                new Movie("Драйв", "Криминал", 7),
                new Movie("Мальчишник в Вегасе", "Комедия", 7),
                new Movie("День сурка", "Комедия", 7),
                new Movie("Одноклассники", "Комедия", 6),
                new Movie("Суперперцы", "Комедия", 5),
                new Movie("Американский пирог", "Комедия", 7)

            };
        }

        private void UpdateMovieList(IEnumerable<Movie> list)
        {
            MovieList.ItemsSource = list.Select(m => $"{m.Title} ({m.Genre}) — Рейтинг: {m.Rating}");
        }

        private void RecommendButton_Click(object sender, RoutedEventArgs e)
        {
            string selectedGenre = (GenreBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (string.IsNullOrEmpty(selectedGenre))
            {
                MessageBox.Show("Выберите жанр!");
                return;
            }

            var filtered = movies.Where(m => m.Genre == selectedGenre).ToList();

            if (!filtered.Any())
            {
                MessageBox.Show("Фильмы не найдены.");
                return;
            }

            // Вероятностная рекомендация: чем выше рейтинг, тем больше шанс выбора
            double totalWeight = filtered.Sum(m => m.Rating);
            double randomValue = random.NextDouble() * totalWeight;

            double cumulative = 0;
            foreach (var movie in filtered)
            {
                cumulative += movie.Rating;
                if (randomValue <= cumulative)
                {
                    RecommendedMovie.Text = $"🎬 Рекомендую: {movie.Title}\n" +
                                            $"Жанр: {movie.Genre}\n" +
                                            $"Рейтинг: {movie.Rating:F1}";
                    return;
                }
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            GenreBox.SelectedIndex = -1;
            RecommendedMovie.Text = "Выберите жанр и нажмите «Рекомендовать»";
            UpdateMovieList(movies);
        }
    }

    public class Movie
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public double Rating { get; set; }

        public Movie(string title, string genre, double rating)
        {
            Title = title;
            Genre = genre;
            Rating = rating;
        }
    }
}