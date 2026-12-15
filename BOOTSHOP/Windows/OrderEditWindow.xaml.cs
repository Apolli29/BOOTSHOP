using System;
using System.Collections.Generic;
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
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace BOOTSHOP.Windows
{
    /// <summary>
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private BOOTSHOPEntities2 db = new BOOTSHOPEntities2();
        private OrderDisplay _currentOrder;

        public OrderEditWindow(OrderDisplay order)
        {
            InitializeComponent();
            _currentOrder = order;
            LoadComboBoxes();

            if (_currentOrder != null)
            {
                Title = "Редактирование заказа №" + _currentOrder.Code;
                LoadOrderData();
            }
            else
            {
                Title = "Добавление нового заказа";
                dpDateF.SelectedDate = DateTime.Today;
            }
        }

        private void LoadComboBoxes()
        {
            cmbProduct.ItemsSource = db.Products.ToList();
            cmbStatus.ItemsSource = db.Status.ToList();
            cmbAddress.ItemsSource = db.Address.ToList();
        }

        private void LoadOrderData()
        {
            var order = db.Orders.FirstOrDefault(o => o.OrderId == _currentOrder.OrderId);
            if (order == null) return;

            var item = db.OrderItems.FirstOrDefault(i => i.OrderId == order.OrderId);
            if (item != null) cmbProduct.SelectedValue = item.ProductsId;

            cmbStatus.SelectedValue = order.StatusId;
            cmbAddress.SelectedValue = order.AddressId;
            dpDateF.SelectedDate = order.DateF;
            dpDateL.SelectedDate = order.DateL;
            txtCode.Text = order.Code.ToString();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbProduct.SelectedItem == null)
            {
                MessageBox.Show("Выберите артикул товара!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Выберите статус заказа!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (cmbAddress.SelectedItem == null)
            {
                MessageBox.Show("Выберите адрес пункта выдачи!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dpDateF.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату заказа!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtCode.Text.Trim(), out int code))
            {
                MessageBox.Show("Код получения должен быть числом!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (dpDateL.SelectedDate != null && dpDateL.SelectedDate < dpDateF.SelectedDate)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var product = cmbProduct.SelectedItem as Products;
                int productId = product.ProductsId;
                int statusId = (int)cmbStatus.SelectedValue;
                int addressId = (int)cmbAddress.SelectedValue;
                DateTime dateF = dpDateF.SelectedDate.Value;
                DateTime? dateL = dpDateL.SelectedDate;

                if (_currentOrder == null)
                {
                    var newOrder = new Orders
                    {
                        Code = code,
                        DateF = dateF,
                        DateL = dateL,
                        TotalAmount = product.Price,
                        StatusId = statusId,
                        UserId = CurrentUser.Id,
                        AddressId = addressId,
                        SizeId = product.SizeId
                    };
                    db.Orders.Add(newOrder);
                    db.SaveChanges();

                    db.OrderItems.Add(new OrderItems
                    {
                        OrderId = newOrder.OrderId,
                        ProductsId = productId,
                        Quantity = 1
                    });
                }
                else
                {
                    var order = db.Orders.FirstOrDefault(o => o.OrderId == _currentOrder.OrderId);
                    if (order == null) return;

                    order.Code = code;
                    order.DateF = dateF;
                    order.DateL = dateL;
                    order.TotalAmount = product.Price;
                    order.StatusId = statusId;
                    order.AddressId = addressId;
                    order.SizeId = product.SizeId;

                    var oldItem = db.OrderItems.FirstOrDefault(i => i.OrderId == order.OrderId);
                    if (oldItem != null)
                    {
                        oldItem.ProductsId = productId;
                    }
                    else
                    {
                        db.OrderItems.Add(new OrderItems { OrderId = order.OrderId, ProductsId = productId, Quantity = 1 });
                    }
                }

                db.SaveChanges();
                MessageBox.Show("Заказ успешно сохранен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении заказа: " + ex.Message, "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) { this.Close(); }
    }
}