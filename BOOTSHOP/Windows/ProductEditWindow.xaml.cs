using System;
using System.Collections.Generic;
using System.IO;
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
using Microsoft.Win32;
using Path = System.IO.Path;

namespace BOOTSHOP.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private BOOTSHOPEntities2 db = new BOOTSHOPEntities2();
        private Products _currentProduct;
        private string _newPhotoPath;
        private string _oldPhotoFileName;

        public ProductEditWindow(Products product)
        {
            InitializeComponent();
            _currentProduct = product;
            LoadComboBoxes();

            if (_currentProduct != null)
            {
                Title = "Редактирование товара";
                LoadProductData();
            }
            else
            {
                Title = "Добавление нового товара";
                txtId.Text = "будет назначен автоматически";
                imgProduct.Source = new BitmapImage(new Uri("/images/picture.png", UriKind.Relative));
            }
        }

        private void LoadComboBoxes()
        {
            cmbCategory.ItemsSource = db.Category.ToList();
            cmbProductInfo.ItemsSource = db.ProductInfo.ToList();
            cmbDiscount.ItemsSource = db.Discounts.ToList();
            cmbSize.ItemsSource = db.Size.ToList();
        }

        private void LoadProductData()
        {
            txtId.Text = _currentProduct.ProductsId.ToString();
            txtArticul.Text = _currentProduct.Articul;
            txtName.Text = _currentProduct.ProductName;
            txtPrice.Text = _currentProduct.Price.ToString();
            txtStock.Text = _currentProduct.StockQuantity.ToString();
            txtUnit.Text = _currentProduct.Unit;
            txtInfo.Text = _currentProduct.Info;

            cmbCategory.SelectedValue = _currentProduct.CategoryId;
            cmbProductInfo.SelectedValue = _currentProduct.ProductInfoId;
            cmbDiscount.SelectedValue = _currentProduct.DiscountId;
            cmbSize.SelectedValue = _currentProduct.SizeId;

            _oldPhotoFileName = _currentProduct.Photo;
            if (!string.IsNullOrEmpty(_currentProduct.Photo))
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", _currentProduct.Photo);
                if (File.Exists(fullPath))
                    imgProduct.Source = new BitmapImage(new Uri(fullPath, UriKind.Absolute));
                else
                    imgProduct.Source = new BitmapImage(new Uri("/images/picture.png", UriKind.Relative));
            }
            else
            {
                imgProduct.Source = new BitmapImage(new Uri("/images/picture.png", UriKind.Relative));
            }
        }

        private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Изображения|*.jpg;*.jpeg;*.png";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    BitmapImage resized = ResizeImage(dlg.FileName, 300, 200);
                    imgProduct.Source = resized;

                    string newFileName = "img_" + Guid.NewGuid().ToString().Substring(0, 8) + ".png";
                    string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", newFileName);

                    PngBitmapEncoder encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(resized));
                    using (FileStream stream = new FileStream(savePath, FileMode.Create))
                    {
                        encoder.Save(stream);
                    }
                    _newPhotoPath = newFileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при обработке изображения: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private BitmapImage ResizeImage(string filePath, int width, int height)
        {
            BitmapImage original = new BitmapImage(new Uri(filePath));
            RenderTargetBitmap renderBitmap = new RenderTargetBitmap(width, height, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            DrawingVisual drawingVisual = new DrawingVisual();
            using (DrawingContext context = drawingVisual.RenderOpen())
            {
                context.DrawImage(original, new System.Windows.Rect(0, 0, width, height));
            }
            renderBitmap.Render(drawingVisual);
            BitmapImage result = new BitmapImage();
            using (MemoryStream stream = new MemoryStream())
            {
                PngBitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(renderBitmap));
                encoder.Save(stream);
                stream.Position = 0;
                result.BeginInit();
                result.CacheOption = BitmapCacheOption.OnLoad;
                result.StreamSource = stream;
                result.EndInit();
            }
            return result;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArticul.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Артикул и Наименование обязательны для заполнения!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!decimal.TryParse(txtPrice.Text.Replace('.', ','), out decimal price) || price < 0)
            {
                MessageBox.Show("Цена должна быть числом и не может быть отрицательной!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Количество на складе не может быть отрицательным!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_currentProduct == null)
                {
                    _currentProduct = new Products();
                    db.Products.Add(_currentProduct);
                }

                _currentProduct.Articul = txtArticul.Text.Trim();
                _currentProduct.ProductName = txtName.Text.Trim();
                _currentProduct.Price = price;
                _currentProduct.StockQuantity = stock;
                _currentProduct.Unit = txtUnit.Text.Trim();
                _currentProduct.Info = txtInfo.Text.Trim();
                _currentProduct.CategoryId = cmbCategory.SelectedValue as int? ?? 0;
                _currentProduct.ProductInfoId = cmbProductInfo.SelectedValue as int? ?? 0;
                _currentProduct.DiscountId = cmbDiscount.SelectedValue as int? ?? 0;
                _currentProduct.SizeId = cmbSize.SelectedValue as int? ?? 0;

                if (_newPhotoPath != null)
                {
                    if (!string.IsNullOrEmpty(_oldPhotoFileName) && _oldPhotoFileName != _newPhotoPath)
                    {
                        string oldFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", _oldPhotoFileName);
                        if (File.Exists(oldFullPath)) File.Delete(oldFullPath);
                    }
                    _currentProduct.Photo = _newPhotoPath;
                }

                db.SaveChanges();
                MessageBox.Show("Товар успешно сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message + "\nПроверьте правильность введенных данных.", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) { this.Close(); }
    }
}