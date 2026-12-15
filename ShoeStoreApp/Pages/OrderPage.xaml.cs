using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ShoeStoreApp.Classes;
using ShoeStoreApp.Windows;

namespace ShoeStoreApp.Pages
{
    public partial class OrderPage : Page
    {
        public bool IsAdmin => Core.CurrentUser != null && Core.CurrentUser.RoleID == 1;

        public OrderPage()
        {
            InitializeComponent();
            DataContext = this;
            txtUserName.Text = Core.CurrentUser != null ? Core.CurrentUser.FullName : "Гость";
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var list = new List<OrderModel>();

                var orders = Core.Context.Orders.ToList();
                foreach (var o in orders)
                {
                    var firstItem = Core.Context.OrderItems.FirstOrDefault(i => i.OrderID == o.OrderID);

                    list.Add(new OrderModel
                    {
                        OrderID = o.OrderID,
                        ProductArticle = firstItem != null ? firstItem.Article : "—",
                        OrderDate = o.OrderDate,
                        DeliveryDate = o.DeliveryDate,
                        StatusName = o.OrderStatuses != null ? o.OrderStatuses.StatusName : "",
                        PickupAddress = o.PickupPoints != null ? o.PickupPoints.Address : "",
                        ClientName = o.Users != null ? o.Users.FullName : ""
                    });
                }

                DgOrders.ItemsSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message, "Ошибка");
            }
        }

        // Двойной клик по строке заказа — открытие редактирования (для Админа)
        private void Row_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!IsAdmin) return;

            var row = sender as DataGridRow;
            var order = row?.Item as OrderModel;
            if (order == null) return;

            CrudOrder window = new CrudOrder(order.OrderID);
            if (window.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            CrudOrder window = new CrudOrder();
            if (window.ShowDialog() == true)
                LoadOrders();
        }

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var selected = DgOrders.SelectedItem as OrderModel;
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите заказ в таблице.");
                return;
            }

            if (MessageBox.Show($"Удалить заказ №{selected.OrderID}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var items = Core.Context.OrderItems.Where(i => i.OrderID == selected.OrderID).ToList();
                    if (items.Any())
                        Core.Context.OrderItems.RemoveRange(items);

                    var order = Core.Context.Orders.FirstOrDefault(o => o.OrderID == selected.OrderID);
                    if (order != null)
                        Core.Context.Orders.Remove(order);

                    Core.Context.SaveChanges();
                    LoadOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления: " + ex.Message, "Ошибка");
                }
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}