using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using ShoeStoreApp.Classes;

namespace ShoeStoreApp.Windows
{
    public partial class CrudProduct : Window
    {
        private string editArticle = null; // Реальный ключ в БД

        public CrudProduct(ProductModel product = null)
        {
            InitializeComponent();
            LoadComboBoxes();

            if (product != null)
            {
                editArticle = product.Article; // Запоминаем ключ из БД
                Title = "Редактирование товара";
                TxtArticle.Text = product.Id.ToString(); // Показываем числовой ID
                LoadData();
            }
            else
            {
                Title = "Добавление товара";
                // Следующий ID
                int nextId = Core.Context.Products.Count() + 1;
                TxtArticle.Text = nextId.ToString();
                SetPreview("");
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
                SetPreview(p.Photo);
            }
        }

        // Загрузка превью (заглушка, ресурс или файл из папки Images)
        private void SetPreview(string photoName)
        {
            try
            {
                BitmapImage bmp = new BitmapImage();
                bmp.BeginInit();

                if (string.IsNullOrWhiteSpace(photoName))
                {
                    // Заглушка
                    bmp.UriSource = new Uri("pack://application:,,,/Images/picture.png", UriKind.Absolute);
                }
                else if (File.Exists(photoName))
                {
                    bmp.UriSource = new Uri(photoName, UriKind.Absolute);
                }
                else
                {
                    string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", photoName);
                    if (File.Exists(localPath))
                        bmp.UriSource = new Uri(localPath, UriKind.Absolute);
                    else
                        bmp.UriSource = new Uri("pack://application:,,,/Images/" + photoName, UriKind.Absolute);
                }

                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.EndInit();
                ImgPreview.Source = bmp;
            }
            catch
            {
                ImgPreview.Source = new BitmapImage(new Uri("pack://application:,,,/Images/picture.png", UriKind.Absolute));
            }
        }

        // Выбор фото из проводника
        private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберите изображение товара";
            dialog.Filter = "Изображения (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string sourcePath = dialog.FileName;
                    string fileName = Path.GetFileName(sourcePath);

                    string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    string destPath = Path.Combine(imagesFolder, fileName);
                    File.Copy(sourcePath, destPath, true);

                    TxtPhoto.Text = fileName;
                    SetPreview(destPath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось загрузить фото: " + ex.Message, "Ошибка");
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtName.Text))
                {
                    MessageBox.Show("Заполните Название!");
                    return;
                }

                Products p;
                if (editArticle == null)
                {
                    // Добавление нового товара
                    p = new Products();
                    p.Article = TxtArticle.Text; // Сохраняем ID как артикул в БД
                    Core.Context.Products.Add(p);
                }
                else
                {
                    // Редактирование: ищем по старому ключу Article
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
                p.Photo = string.IsNullOrWhiteSpace(TxtPhoto.Text) ? null : TxtPhoto.Text;

                Core.Context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Ошибка! Проверьте правильность ввода цифр (цена, скидка, кол-во).");
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}