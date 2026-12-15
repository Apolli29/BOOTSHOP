using BOOTSHOP.Windows;
using System;
using System.Collections.Generic;
using System.Data.Entity;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BOOTSHOP
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private BOOTSHOPEntities2 db = new BOOTSHOPEntities2();
        private List<Products> allProducts;
        private ProductEditWindow _editWindow;

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
            ApplyRolePermissions();
        }

        private void LoadData()
        {
            lblFio.Text = CurrentUser.FullName + " (" + CurrentUser.RoleName + ")";

            allProducts = db.Products
                .Include("Category")
                .Include("ProductInfo")
                .Include("Discounts")
                .Include("Size")
                .ToList();

            LoadSupplierFilter();
            ApplyFiltersAndSort();
        }

        private void LoadSupplierFilter()
        {
            cmbFilterSupplier.Items.Clear();
            cmbFilterSupplier.Items.Add(new ComboBoxItem { Content = "Все поставщики", IsSelected = true });

            var suppliers = db.ProductInfo
                .Select(p => p.ProviderName)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            foreach (var s in suppliers)
            {
                if (!string.IsNullOrEmpty(s))
                    cmbFilterSupplier.Items.Add(new ComboBoxItem { Content = s });
            }
        }

        private void ApplyRolePermissions()
        {
            if (CurrentUser.IsManager || CurrentUser.IsAdmin)
            {
                btnOrders.Visibility = Visibility.Visible;
                pnlControls.Visibility = Visibility.Visible;
            }

            if (CurrentUser.IsAdmin)
            {
                btnAdd.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
            }
        }

        private void ApplyFiltersAndSort()
        {
            if (allProducts == null) return;

            IEnumerable<Products> query = allProducts;

            string searchText = txtSearch.Text.Trim().ToLower();

            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(p =>
                    (p.ProductName != null && p.ProductName.ToLower().Contains(searchText)) ||
                    (p.Articul != null && p.Articul.ToLower().Contains(searchText)) ||
                    (p.Info != null && p.Info.ToLower().Contains(searchText)) ||
                    (p.Unit != null && p.Unit.ToLower().Contains(searchText)) ||
                    (p.Category != null && p.Category.CategoryType != null && p.Category.CategoryType.ToLower().Contains(searchText)) ||
                    (p.ProductInfo != null && p.ProductInfo.ManufacturerName != null && p.ProductInfo.ManufacturerName.ToLower().Contains(searchText)) ||
                    (p.ProductInfo != null && p.ProductInfo.ProviderName != null && p.ProductInfo.ProviderName.ToLower().Contains(searchText))
                );
            }

            if (cmbFilterSupplier.SelectedItem is ComboBoxItem selectedSupplier)
            {
                string supplierName = selectedSupplier.Content.ToString();

                if (supplierName != "Все поставщики")
                {
                    query = query.Where(p =>
                        p.ProductInfo != null &&
                        p.ProductInfo.ProviderName == supplierName);
                }
            }

            bool isAscending = true;

            if (cmbSortDir.SelectedItem is ComboBoxItem dirItem)
            {
                if (dirItem.Content.ToString() == "По убыванию")
                    isAscending = false;
            }

            string sortBy = "По цене";

            if (cmbSortBy.SelectedItem is ComboBoxItem sortItem)
            {
                sortBy = sortItem.Content.ToString();
            }

            if (sortBy == "По цене")
                query = isAscending
                    ? query.OrderBy(p => p.Price)
                    : query.OrderByDescending(p => p.Price);

            else if (sortBy == "По скидке")
                query = isAscending
                    ? query.OrderBy(p => p.Discounts != null ? p.Discounts.DiscountPrice : 0)
                    : query.OrderByDescending(p => p.Discounts != null ? p.Discounts.DiscountPrice : 0);

            else if (sortBy == "По остатку")
                query = isAscending
                    ? query.OrderBy(p => p.StockQuantity)
                    : query.OrderByDescending(p => p.StockQuantity);

            icProducts.ItemsSource = query.ToList();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void CmbFilterSupplier_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void IcProducts_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (!CurrentUser.IsAdmin) return;

            var selected = icProducts.SelectedItem as Products;

            if (selected == null) return;

            OpenEditWindow(selected);
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow(null);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = icProducts.SelectedItem as Products;

            if (selectedProduct == null)
            {
                MessageBox.Show(
                    "Пожалуйста, выберите товар для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            bool isInOrder = db.OrderItems.Any(
                oi => oi.ProductsId == selectedProduct.ProductsId);

            if (isInOrder)
            {
                MessageBox.Show(
                    $"Нельзя удалить товар \"{selectedProduct.ProductName}\", так как он уже присутствует в оформленных заказах.",
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Вы действительно хотите безвозвратно удалить товар \"{selectedProduct.ProductName}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    if (!string.IsNullOrEmpty(selectedProduct.Photo))
                    {
                        string fullPath = System.IO.Path.Combine(
                            AppDomain.CurrentDomain.BaseDirectory,
                            "images",
                            selectedProduct.Photo);

                        if (System.IO.File.Exists(fullPath))
                            System.IO.File.Delete(fullPath);
                    }

                    db.Products.Remove(selectedProduct);
                    db.SaveChanges();

                    MessageBox.Show(
                        "Товар успешно удален из базы данных.",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Произошла ошибка при удалении товара: " + ex.Message,
                        "Ошибка базы данных",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.Clear();

            LoginWindow login = new LoginWindow();
            login.Show();

            this.Close();
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            OrderListWindow ordersWin = new OrderListWindow();
            ordersWin.Show();
        }

        private void OpenEditWindow(Products product)
        {
            if (_editWindow != null && _editWindow.IsVisible)
            {
                MessageBox.Show(
                    "Окно редактирования уже открыто! Закройте его, чтобы продолжить.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                _editWindow.Activate();
                return;
            }

            _editWindow = new ProductEditWindow(product);
            _editWindow.Owner = this;

            _editWindow.Closed += (s, args) =>
            {
                _editWindow = null;
                LoadData();
            };

            _editWindow.Show();
        }
    }
}