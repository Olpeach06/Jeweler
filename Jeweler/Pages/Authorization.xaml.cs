using Jeweler.AppData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Jeweler.Pages
{
    /// <summary>
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Page
    {
        public Authorization()
        {
            InitializeComponent();
            btnLogin.Click += BtnLogin_Click;
            btnGuest.Click += BtnGuest_Click;
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = txtLogin.Text;
                string password = txtPassword.Password;
                var currentUser = AppConnect.modeldb.User
                    .FirstOrDefault(x => x.Login == login && x.Password == password);
                if (currentUser != null)
                {
                   
                    MessageBox.Show($"Добро пожаловать, {currentUser.Name}!",
                        "Успешный вход", MessageBoxButton.OK, MessageBoxImage.Information);

                  
                    AppFrame.frameMain.Navigate(new Product());
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!",
                        "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при авторизации: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Добро пожаловать, Гость!",
                "Гостевой вход", MessageBoxButton.OK, MessageBoxImage.Information);
            AppFrame.frameMain.Navigate(new Product());
        }

    }
}
