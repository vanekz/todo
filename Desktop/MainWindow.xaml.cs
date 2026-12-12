using Application.Auth;
using Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Desktop
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        UserContext _userContext = null!;
        IUserRepository _userRepository = null!;
        ITodoRepository _todoRepository = null!;
        Domain.User? _user;

        public MainWindow(IUserRepository userRepository, ITodoRepository todoRepository, UserContext userContext)
        {
            _userContext = userContext;
            _userRepository = userRepository;
            _todoRepository = todoRepository;
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            _user = await _userRepository.GetUserById(_userContext.Id);
            if (_user == null)
            {
                Close();
                return;
            }

            LabelWelcome.Content = $"Добро пожаловать, {_user.username}!";
            LabelWelcome.Visibility = _user.is_admin ? Visibility.Visible : Visibility.Hidden;

            ClearForm();
            await LoadTodosAsync();
        }

        private async Task LoadTodosAsync()
        {
            try
            {
                List<Domain.Todo> todos = await _todoRepository.GetTodosByUserId(_user!.user_id);
                TodoList.ItemsSource = todos;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось загрузить задачи: {ex.Message}", "Ошибка");
            }
        }

        private void TodoList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TodoList.SelectedItem is not Domain.Todo todo) return;

            TitleTextBox.Text = todo.name;
            BodyTextBox.Text = todo.text;
            TodoDatePicker.SelectedDate = todo.created_at == default ? DateTime.Now : todo.created_at;
        }

        private void ClearForm()
        {
            TodoList.SelectedItem = null;
            TitleTextBox.Clear();
            BodyTextBox.Clear();
            TodoDatePicker.SelectedDate = DateTime.Now;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Заголовок не должен быть пустым", "Ошибка");
                return;
            }

            try
            {
                Domain.Todo todo = new Domain.Todo(
                    0,
                    TitleTextBox.Text.Trim(),
                    BodyTextBox.Text.Trim(),
                    (TodoDatePicker.SelectedDate ?? DateTime.Now).Date,
                    _user!.user_id);

                await _todoRepository.CreateTodo(todo);

                ClearForm();
                await LoadTodosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось добавить задачу: {ex.Message}", "Ошибка");
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (TodoList.SelectedItem is not Domain.Todo selected)
            {
                MessageBox.Show("Выберите задачу для изменения", "Ошибка");
                return;
            }

            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Заголовок не должен быть пустым", "Ошибка");
                return;
            }

            try
            {
                Domain.Todo updated = selected with
                {
                    name = TitleTextBox.Text.Trim(),
                    text = BodyTextBox.Text.Trim(),
                    created_at = (TodoDatePicker.SelectedDate ?? DateTime.Now).Date
                };

                await _todoRepository.UpdateTodo(updated);

                ClearForm();
                await LoadTodosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось сохранить задачу: {ex.Message}", "Ошибка");
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (TodoList.SelectedItem is not Domain.Todo selected)
            {
                MessageBox.Show("Выберите задачу для удаления", "Ошибка");
                return;
            }

            MessageBoxResult confirm = MessageBox.Show(
                $"Удалить задачу \"{selected.name}\"?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                await _todoRepository.DeleteTodo(selected);

                ClearForm();
                await LoadTodosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось удалить задачу: {ex.Message}", "Ошибка");
            }
        }

        private async void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            await LoadTodosAsync();
        }
    }
}
