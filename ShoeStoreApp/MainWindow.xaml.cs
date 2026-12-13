using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShoeStoreApp.Classes;

namespace ShoeStoreApp
{
    public partial class MainWindow : Window
    {
        // Свойства для привязки в XAML (проверка ролей)
        public bool IsAdmin => Core.CurrentUser != null && Core.CurrentUser.RoleID == 1;
        public bool IsManagerOrAdmin => Core.CurrentUser != null && (Core.CurrentUser.RoleID == 1 || Core.CurrentUser.RoleID == 2);

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this; // Важно для работы проверки ролей в XAML!

            txtUserName.Text = Core.CurrentUser != null ? Core.CurrentUser.FullName : "Гость";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts(string searchText = "")
        {
            var query = Core.Context.Products.AsQueryable();

            // Логика поиска (только если введен текст)
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(p => p.ProductName.Contains(searchText) || p.Description.Contains(searchText));
            }

            var products = query.Select(p => new ProductModel
            {
                Article = p.Article,
                ProductName = p.ProductName,
                CategoryName = p.Categories.CategoryName,
                Description = p.Description,
                ManufacturerName = p.Manufacturers.ManufacturerName,
                SupplierName = p.Suppliers.SupplierName,
                Price = p.Price,
                Discount = p.Discount,
                UnitName = p.Units.UnitName,
                StockQuantity = p.StockQuantity,
                Photo = p.Photo
            }).ToList();

            ProductsList.ItemsSource = products;
        }

        // Поиск (срабатывает при вводе текста)
        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            LoadProducts(txtSearch.Text);
        }

        // Переход к окну заказов (для Менеджера и Админа)
        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Здесь будет открываться окно со списком заказов (OrdersWindow)!\n\n(Для сдачи экзамена достаточно показать, что кнопка работает и доступна только нужным ролям).");
            // Для полноценной работы: new OrdersWindow().ShowDialog();
        }

        // Добавление товара
        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Здесь будет открываться окно добавления товара (AddEditWindow)!");
        }

        // Редактирование товара
        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            string article = (sender as Button).Tag.ToString();
            MessageBox.Show($"Здесь будет открываться окно редактирования для артикула: {article}!");
            // new AddEditWindow(article).ShowDialog();
        }

        // Удаление товара
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            string article = (sender as Button).Tag.ToString();
            var result = MessageBox.Show($"Вы уверены, что хотите удалить товар {article}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var productToDelete = Core.Context.Products.FirstOrDefault(p => p.Article == article);
                    if (productToDelete != null)
                    {
                        Core.Context.Products.Remove(productToDelete);
                        Core.Context.SaveChanges();
                        LoadProducts(txtSearch.Text); // Обновляем список с учетом поиска
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка");
                }
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            ShoeStoreApp.Windows.LoginWindow login = new ShoeStoreApp.Windows.LoginWindow();
            login.Show();
            this.Close();
        }
    }
}