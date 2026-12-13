using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ShoeStoreApp.Classes;
using ShoeStoreApp.Windows;

namespace ShoeStoreApp.Pages
{
    public partial class CatalogPage : Page
    {
        public bool IsAdmin => Core.CurrentUser != null && Core.CurrentUser.RoleID == 1;
        public bool IsManagerOrAdmin => Core.CurrentUser != null && (Core.CurrentUser.RoleID == 1 || Core.CurrentUser.RoleID == 2);

        public CatalogPage()
        {
            InitializeComponent();
            DataContext = this;

            txtUserName.Text = Core.CurrentUser != null ? Core.CurrentUser.FullName : "Гость";
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFilterComboBox();
            LoadProducts();
        }

        // Загружаем категории в ComboBox фильтрации
        private void LoadFilterComboBox()
        {
            if (CmbFilter == null) return;

            // Добавляем пункт "Все категории"
            var categories = Core.Context.Categories.ToList();
            categories.Insert(0, new Categories { CategoryID = 0, CategoryName = "Все категории" });

            CmbFilter.ItemsSource = categories;
            CmbFilter.DisplayMemberPath = "CategoryName";
            CmbFilter.SelectedValuePath = "CategoryID";
            CmbFilter.SelectedIndex = 0; // По умолчанию выбрано "Все категории"
        }

        private void LoadProducts()
        {
            try
            {
                if (Core.Context == null || ProductsList == null) return;

                var query = Core.Context.Products.AsQueryable();

                // 1. Фильтрация по категории
                if (CmbFilter != null && CmbFilter.SelectedValue != null)
                {
                    int catId = (int)CmbFilter.SelectedValue;
                    if (catId > 0) // Если выбрана не "Все категории"
                    {
                        query = query.Where(p => p.CategoryID == catId);
                    }
                }

                // 2. Поиск
                string searchText = txtSearch != null ? txtSearch.Text : "";
                if (!string.IsNullOrWhiteSpace(searchText))
                    query = query.Where(p => p.ProductName.Contains(searchText) || p.Description.Contains(searchText));

                // 3. Сортировка
                int sortIndex = CmbSort != null ? CmbSort.SelectedIndex : 0;
                if (sortIndex == 1) query = query.OrderBy(p => p.Price);
                else if (sortIndex == 2) query = query.OrderByDescending(p => p.Price);

                // 4. Выборка
                var products = query.Select(p => new ProductModel
                {
                    Article = p.Article,
                    ProductName = p.ProductName,
                    CategoryName = p.Categories.CategoryName, // если ошибка, замени на p.Category
                    Description = p.Description,
                    ManufacturerName = p.Manufacturers.ManufacturerName, // если ошибка, p.Manufacturer
                    SupplierName = p.Suppliers.SupplierName, // если ошибка, p.Supplier
                    Price = p.Price,
                    Discount = p.Discount,
                    UnitName = p.Units.UnitName, // если ошибка, p.Unit
                    StockQuantity = p.StockQuantity,
                    Photo = p.Photo
                }).ToList();

                ProductsList.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке товаров:\n" + ex.Message, "Ошибка БД");
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) { LoadProducts(); }
        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) { LoadProducts(); }
        private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) { LoadProducts(); }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage());
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            CrudProduct window = new CrudProduct();
            if (window.ShowDialog() == true) LoadProducts();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            string article = (sender as Button).Tag.ToString();
            CrudProduct window = new CrudProduct(article);
            if (window.ShowDialog() == true) LoadProducts();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            string article = (sender as Button).Tag.ToString();
            if (MessageBox.Show($"Удалить {article}?", "Вопрос", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    var p = Core.Context.Products.FirstOrDefault(x => x.Article == article);
                    if (p != null)
                    {
                        Core.Context.Products.Remove(p);
                        Core.Context.SaveChanges();
                        LoadProducts();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
                }
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            NavigationService.Navigate(new AuthPage());
        }
    }
}