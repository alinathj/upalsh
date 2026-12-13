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
using System.Windows.Shapes;

namespace ShoeStoreApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Ищем пользователя в БД через Entity Framework
            var user = Core.Context.Users.FirstOrDefault(u => u.Login == txtLogin.Text && u.Password == txtPassword.Password);

            if (user != null)
            {
                Core.CurrentUser = user;
                MainWindow main = new MainWindow();
                main.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка");
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null; // Гость
            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}