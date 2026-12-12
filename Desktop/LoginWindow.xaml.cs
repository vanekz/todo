using Application.Auth;
using Domain;
using Infrastructure.Mysql;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;
using System.Windows;

namespace Desktop
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
  
        IAuthService _authService = null!;

        public LoginWindow(IAuthService authService)
        {
            _authService = authService;
            InitializeComponent();
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrEmpty(UsernameTextBox.Text) || string.IsNullOrEmpty(PasswordTextBox.Text))
            {
                MessageBox.Show("Поля логин/пароль не должны быть пустыми", "Ошибка");
                return;
            }
            if(!await _authService.AuthorizeUser(UsernameTextBox.Text, PasswordTextBox.Text))
            {
                MessageBox.Show("Неверный логин/пароль!");
                return;
            }

            MainWindow mainWindow = App.Current.serviceProvider.GetRequiredService<MainWindow>();

            this.Hide();
            mainWindow.Show();
            this.Close();

        }
    }
}
