using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq.Expressions;
using System.Windows;
using Microsoft.Data.Sqlite;


namespace LABA17_18
{
    public partial class MainWindow : Window
    {
        private const string ConnectionString = @"Data Source=D:\исрпо\students.db";
        public MainWindow()
        {
            InitializeComponent();
            try
            {
                LoadData();
            } catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var name = InputName.Text?.Trim();
                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show(
                        "Введите имя перед добавлением.",
                        "Внимание",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    return;
                }
            try
            {
                using var connection = new SqliteConnection(ConnectionString);
                connection.Open();
                using var command = new SqliteCommand($"INSERT INTO Students (Name) VALUES ($name);", connection);
                command.Parameters.AddWithValue("$name", name);
                command.ExecuteNonQuery();
                LoadData();
                InputName.Clear();
            }catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при добавлении: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }

        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridPeople.SelectedItems is not DataRowView row)
            {
                MessageBox.Show(
                    "Выберите запись для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                return;
            }
            long idLong;
            try
            {
                idLong = Convert.ToInt64(row["Id"]);
            } catch
            {
                MessageBox.Show(
                    "Не удалось прочитать Id выбранной записи.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                return;
            }
            var answer = MessageBox.Show(
                $"Удалить записи с Id = {idLong}?",
                "Подтверидте удаление",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (answer != MessageBoxResult.Yes) return;
            try
            {
                //var row = (DataRowView)DataGridPeople.SelectedItem;
                //long id = Convert.ToInt64(row["Id"]);
                using var connection = new SqliteConnection(ConnectionString);
                connection.Open();

                using var command = new SqliteCommand($"DELETE FROM Students WHERE Id = $id;", connection);
                command.Parameters.AddWithValue("$id", idLong);

                //command.ExecuteNonQuery();
                var affected = command.ExecuteNonQuery();
                if(affected == 0)
                {
                    MessageBox.Show(
                        "Ничего не удалено (запись не найдена).",
                        "Информация",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                LoadData();
            } catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка при удалении: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        private void LoadData()
        {
            using var connectoin = new SqliteConnection(ConnectionString);
            connectoin.Open();
            using var command = new SqliteCommand("SELECT Id, Name FROM Students ORDER BY Id", connectoin);
           
            using var reader = command.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);
            DataGridPeople.ItemsSource = dt.DefaultView;
        }
    }
}