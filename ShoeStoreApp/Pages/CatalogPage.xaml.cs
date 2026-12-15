using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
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

        private void LoadFilterComboBox()
        {
            if (CmbFilter == null) return;
            var categories = Core.Context.Categories.ToList();
            categories.Insert(0, new Categories { CategoryID = 0, CategoryName = "Все категории" });
            CmbFilter.ItemsSource = categories;
            CmbFilter.DisplayMemberPath = "CategoryName";
            CmbFilter.SelectedValuePath = "CategoryID";
            CmbFilter.SelectedIndex = 0;
        }

        private void LoadProducts()
        {
            try
            {
                if (Core.Context == null || ProductsList == null) return;

                var query = Core.Context.Products.AsQueryable();

                // 1. Фильтрация
                if (CmbFilter != null && CmbFilter.SelectedValue != null)
                {
                    int catId = (int)CmbFilter.SelectedValue;
                    if (catId > 0)
                        query = query.Where(p => p.CategoryID == catId);
                }

                // 2. Поиск
                string searchText = txtSearch != null ? txtSearch.Text : "";
                if (!string.IsNullOrWhiteSpace(searchText))
                    query = query.Where(p => p.ProductName.Contains(searchText) || p.Description.Contains(searchText));

                // 3. Сортировка
                int sortIndex = CmbSort != null ? CmbSort.SelectedIndex : 0;
                if (sortIndex == 1) query = query.OrderBy(p => p.Price);
                else if (sortIndex == 2) query = query.OrderByDescending(p => p.Price);

                // 4. Выборка + назначение числового ID
                var rawList = query.ToList();
                var products = rawList.Select((p, index) => new ProductModel
                {
                    Id = index + 1, // Числовой ID (1, 2, 3...)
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
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке товаров:\n" + ex.Message, "Ошибка БД");
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) { LoadProducts(); }
        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) { LoadProducts(); }
        private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) { LoadProducts(); }

        // Двойной клик по карточке — редактирование (для Админа)
        private void ProductCard_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!IsAdmin) return;

            var border = sender as FrameworkElement;
            var product = border?.DataContext as ProductModel;
            if (product == null) return;

            CrudProduct window = new CrudProduct(product);
            if (window.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage());
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            CrudProduct window = new CrudProduct();
            if (window.ShowDialog() == true) LoadProducts();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selected = ProductsList.SelectedItem as ProductModel;
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите товар кликом, затем нажмите «Удалить выбранный товар».", "Внимание");
                return;
            }

            string article = selected.Article;
            if (MessageBox.Show($"Удалить товар {article}?", "Вопрос", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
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
                    MessageBox.Show($"Ошибка удаления: {ex.Message}\n(Возможно, товар есть в заказах)", "Ошибка");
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