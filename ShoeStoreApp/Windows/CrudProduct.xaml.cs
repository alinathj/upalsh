using System;
using System.Linq;
using System.Windows;
using ShoeStoreApp.Classes;

namespace ShoeStoreApp.Windows
{
    public partial class CrudProduct : Window
    {
        private string editArticle = null;

        public CrudProduct(string article = null)
        {
            InitializeComponent();
            editArticle = article;
            LoadComboBoxes();

            if (editArticle != null)
            {
                Title = "Редактирование";
                TxtArticle.IsReadOnly = true;
                LoadData();
            }
        }

        private void LoadComboBoxes()
        {
            CmbCategory.ItemsSource = Core.Context.Categories.ToList();
            CmbManufacturer.ItemsSource = Core.Context.Manufacturers.ToList();
            CmbSupplier.ItemsSource = Core.Context.Suppliers.ToList();
            CmbUnit.ItemsSource = Core.Context.Units.ToList();
        }

        private void LoadData()
        {
            var p = Core.Context.Products.FirstOrDefault(x => x.Article == editArticle);
            if (p != null)
            {
                TxtArticle.Text = p.Article;
                TxtName.Text = p.ProductName;
                CmbCategory.SelectedValue = p.CategoryID;
                TxtDescription.Text = p.Description;
                CmbManufacturer.SelectedValue = p.ManufacturerID;
                CmbSupplier.SelectedValue = p.SupplierID;
                TxtPrice.Text = p.Price.ToString();
                TxtDiscount.Text = p.Discount.ToString();
                CmbUnit.SelectedValue = p.UnitID;
                TxtStock.Text = p.StockQuantity.ToString();
                TxtPhoto.Text = p.Photo;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtArticle.Text) || string.IsNullOrWhiteSpace(TxtName.Text))
                {
                    MessageBox.Show("Заполни артикул и название!");
                    return;
                }

                Products p;
                if (editArticle == null)
                {
                    p = new Products();
                    p.Article = TxtArticle.Text;
                    Core.Context.Products.Add(p);
                }
                else
                {
                    p = Core.Context.Products.FirstOrDefault(x => x.Article == editArticle);
                }

                p.ProductName = TxtName.Text;
                p.CategoryID = (int)CmbCategory.SelectedValue;
                p.Description = TxtDescription.Text;
                p.ManufacturerID = (int)CmbManufacturer.SelectedValue;
                p.SupplierID = (int)CmbSupplier.SelectedValue;
                p.Price = decimal.Parse(TxtPrice.Text);
                p.Discount = decimal.Parse(TxtDiscount.Text);
                p.UnitID = (int)CmbUnit.SelectedValue;
                p.StockQuantity = int.Parse(TxtStock.Text);
                p.Photo = TxtPhoto.Text;

                Core.Context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка! Проверь правильность ввода цифр (цена, скидка, кол-во).");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}