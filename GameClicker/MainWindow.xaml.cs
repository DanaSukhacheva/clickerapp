using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using ClickerLibrary;
using Microsoft.Win32;

namespace GameClicker
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        (string name, string iconName, int baseLife, double lifeModifier, int baseGold, double goldModifier, double spawnChance) enemy;
        string enemiesFolderPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Enemies");
        CEnemyTemplateList enemyTemplateList = new CEnemyTemplateList();

        public MainWindow()
        {
            InitializeComponent();
            LoadEnemyIcons();
        }

        private void LoadEnemyIcons()
        {
            try
            {
                if (!Directory.Exists(enemiesFolderPath))
                {
                    MessageBox.Show($"Ошибка папки");
                    return;
                }
                    

                var imagePaths = Directory.GetFiles(enemiesFolderPath, "*.*")
                    .Where(file => IsImageFile(file))
                    .Select(path => new BitmapImage(new Uri(path)))
                    .ToList();

                EnemiesItemsControl.ItemsSource = imagePaths;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке иконок: {ex.Message}");
            }
        }

        private bool IsImageFile(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLower();
            return extension == ".png" || extension == ".jpg" || extension == ".jpeg" ||
                   extension == ".bmp" || extension == ".gif";
        }

        private void LoadEnemies()
        {
            lbListOfEnemies.Items.Clear();
            List<string> enemiesName = enemyTemplateList.GetListOfEnemyNames();
            foreach (string enemyName in enemiesName)
            {
                lbListOfEnemies.Items.Add(enemyName);
            }
        }

        private void ClearData()
        {
            imgEnemyIcon.Source = null;
            tbIconName.Clear();
            tbBaseLife.Clear();
            tbLifeModifier.Clear();
            tbSpawnChance.Clear();
            tbEnemyName.Clear();
            tbBaseGold.Clear();
            tbGoldModifier.Clear();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            enemyTemplateList.SaveToJson();
            MessageBox.Show("Успешно сохранено в файл", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            fileDialog.ShowDialog();

            fileDialog.Filter = "Файлы json: (*.json)| *.json";
            fileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";

            try
            {
                if (fileDialog.FileName != null)
                {
                    enemyTemplateList.LoadToJson(fileDialog.FileName);
                    LoadEnemies();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tbEnemyName.Text) ||
                    string.IsNullOrWhiteSpace(tbIconName.Text) ||
                    string.IsNullOrWhiteSpace(tbBaseLife.Text) ||
                    string.IsNullOrWhiteSpace(tbLifeModifier.Text) ||
                    string.IsNullOrWhiteSpace(tbBaseGold.Text) ||
                    string.IsNullOrWhiteSpace(tbGoldModifier.Text) ||
                    string.IsNullOrWhiteSpace(tbSpawnChance.Text))
                {
                    MessageBox.Show("Заполните все поля перед добавлением врага.",
                                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(tbBaseLife.Text, out int baseLife) || baseLife <= 0)
                {
                    MessageBox.Show("Некорректное значение для 'Базовое здоровье' (должно быть положительным числом).",
                                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!double.TryParse(tbLifeModifier.Text, out double lifeModifier) || lifeModifier < 0)
                {
                    MessageBox.Show("Некорректное значение для 'Модификатор здоровья' (должно быть числом ≥ 0).",
                                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(tbBaseGold.Text, out int baseGold) || baseGold < 0)
                {
                    MessageBox.Show("Некорректное значение для 'Базовое золото' (должно быть ≥ 0).",
                                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!double.TryParse(tbGoldModifier.Text, out double goldModifier) || goldModifier < 0)
                {
                    MessageBox.Show("Некорректное значение для 'Модификатор золота' (должно быть ≥ 0).",
                                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!double.TryParse(tbSpawnChance.Text, out double spawnChance) || spawnChance < 1 || spawnChance > 100)
                {
                    MessageBox.Show("Некорректное значение для 'Шанс появления' (должно быть числом от 0 до 1).",
                                    "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                enemy = (tbEnemyName.Text, tbIconName.Text, baseLife, lifeModifier, baseGold, goldModifier, spawnChance);

                enemyTemplateList.AddEnemy(enemy.name, enemy.iconName, enemy.baseLife,
                                           enemy.lifeModifier, enemy.baseGold,
                                           enemy.goldModifier, enemy.spawnChance);

                LoadEnemies();
                ClearData();

                MessageBox.Show("Враг успешно добавлен!",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (lbListOfEnemies.SelectedItem != null)
                {
                    enemyTemplateList.DeleteEnemyByName(lbListOfEnemies.SelectedItem.ToString());
                    LoadEnemies();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearData();
        }

        private void EnemyIcon_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is Image clickedImage && clickedImage.Source is BitmapImage selectedImage)
            {
                if (MessageBox.Show("Выбрать данную иконку врага?", "Выбор иконки", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    imgEnemyIcon.Source = selectedImage;
                    enemy.iconName = selectedImage.UriSource.LocalPath;
                    string fileName = Path.GetFileName(selectedImage.UriSource.LocalPath);
                    tbIconName.Text = fileName;
                }
            }
        }

        private void btnClearList_Click(object sender, RoutedEventArgs e)
        {
            enemyTemplateList.ClearList();
            LoadEnemies();
        }
    }
}