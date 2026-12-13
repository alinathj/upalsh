using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShoeStoreApp.Classes;

namespace ShoeStoreApp.Pages
{
    public partial class OrderPage : Page
    {
        public OrderPage()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            var orders = Core.Context.Orders.ToList();
            DgOrders.ItemsSource = orders;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}