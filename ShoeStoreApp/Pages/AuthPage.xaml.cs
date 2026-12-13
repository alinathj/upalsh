using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShoeStoreApp.Classes;

namespace ShoeStoreApp.Pages
{
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var user = Core.Context.Users.FirstOrDefault(u => u.Login == txtLogin.Text && u.Password == txtPassword.Password);

            if (user != null)
            {
                Core.CurrentUser = user;
                NavigationService.Navigate(new CatalogPage());
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка");
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            NavigationService.Navigate(new CatalogPage());
        }
    }
}