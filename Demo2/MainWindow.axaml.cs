using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Demo2.Context;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using System;
using System.Linq;

namespace Demo2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainImage.Source = new Bitmap(AppDomain.CurrentDomain.BaseDirectory + "/Image/icon.png");
        }

        private async void EnterClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var context = new PostgresContext();

            if(string.IsNullOrWhiteSpace(LoginBox.Text) || string.IsNullOrWhiteSpace(PasswordBox.Text))
            {
                var message = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Проверьте все поля", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await message.ShowAsync();
            }

            if (!string.IsNullOrWhiteSpace(LoginBox.Text) || !string.IsNullOrWhiteSpace(PasswordBox.Text))
            {
                var user = context.Users.Include(x => x.Role).FirstOrDefault(x => x.Login == LoginBox.Text && x.Password == PasswordBox.Text);

                if(user != null)
                {
                    TovarWindow tovarWindow = new TovarWindow(user);
                    tovarWindow.Show();
                    this.Close();
                }
                else
                {
                    var message = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Не правильный логин или пароль", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                    await message.ShowAsync();
                }
            }
        }

        private void GuestClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            TovarWindow tovarWindow = new TovarWindow();
            tovarWindow.Show();
            this.Close();
        }
    }
}