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
using System.Windows.Shapes;

namespace BOOTSHOP.Windows
{
    /// <summary>
    /// Логика взаимодействия для OrderListWindow.xaml
    /// </summary>
    public class OrderDisplay
    {
        public int OrderId { get; set; }
        public int Code { get; set; }
        public DateTime OrderDate { get; set; }
        public string ClientName { get; set; }
        public string PickupAddress { get; set; }
        public string Status { get; set; }
        public string ProductsList { get; set; }
        public DateTime? DeliveryDate { get; set; }
    }

    public partial class OrderListWindow : Window
    {
        private BOOTSHOPEntities2 db = new BOOTSHOPEntities2();
        private OrderEditWindow _editWindow;
        private List<OrderDisplay> allOrders;

        public OrderListWindow()
        {
            InitializeComponent();
            LoadOrders();
            ApplyRolePermissions();
        }

        private void LoadOrders()
        {
            lblFio.Text = CurrentUser.FullName + " (" + CurrentUser.RoleName + ")";

            var orders = db.Orders
                .Include("Users")
                .Include("Status")
                .Include("Address")
                .Include("OrderItems")
                .Include("OrderItems.Products")
                .ToList();

            allOrders = orders.Select(o => new OrderDisplay
            {
                OrderId = o.OrderId,
                Code = o.Code,
                OrderDate = o.DateF,
                ClientName = o.Users != null ? o.Users.FIO : "Неизвестно",
                PickupAddress = o.Address != null ? o.Address.AddressName : "—",
                Status = o.Status != null ? o.Status.StatusName : "—",
                ProductsList = FormatProducts(o.OrderItems),
                DeliveryDate = o.DateL
            }).ToList();

            icOrders.ItemsSource = allOrders;
        }

        private string FormatProducts(ICollection<OrderItems> items)
        {
            if (items == null || items.Count == 0)
                return "—";

            var parts = items.Select(i => $"{i.Products?.Articul ?? "?"} x{i.Quantity}");

            return string.Join(", ", parts);
        }

        private void ApplyRolePermissions()
        {
            if (CurrentUser.IsAdmin)
            {
                btnAddOrder.Visibility = Visibility.Visible;
                btnDeleteOrder.Visibility = Visibility.Visible;
            }
        }

        private void IcOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!CurrentUser.IsAdmin) return;

            var border = FindParent<Border>(
                e.OriginalSource as DependencyObject);

            if (border == null) return;

            var selected = border.DataContext as OrderDisplay;

            if (selected == null) return;

            OpenEditWindow(selected);
        }

        private T FindParent<T>(DependencyObject child)
            where T : DependencyObject
        {
            if (child == null) return null;

            DependencyObject parentObject = VisualTreeHelper.GetParent(child);

            if (parentObject == null) return null;

            T parent = parentObject as T;

            if (parent != null) return parent;

            return FindParent<T>(parentObject);
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            OpenEditWindow(null);
        }

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            var selected = icOrders.SelectedItem as OrderDisplay;

            if (selected == null)
            {
                MessageBox.Show(
                    "Пожалуйста, выберите заказ для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBoxResult result = MessageBox.Show(
                $"Вы действительно хотите удалить заказ №{selected.Code}?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var items = db.OrderItems
                        .Where(i => i.OrderId == selected.OrderId)
                        .ToList();

                    foreach (var item in items)
                        db.OrderItems.Remove(item);

                    var order = db.Orders.FirstOrDefault(
                        o => o.OrderId == selected.OrderId);

                    if (order != null)
                    {
                        db.Orders.Remove(order);
                        db.SaveChanges();

                        MessageBox.Show(
                            "Заказ успешно удален.",
                            "Успех",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        LoadOrders();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Ошибка при удалении заказа: " + ex.Message,
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void OpenEditWindow(OrderDisplay order)
        {
            if (_editWindow != null && _editWindow.IsVisible)
            {
                MessageBox.Show(
                    "Окно редактирования уже открыто!",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                _editWindow.Activate();
                return;
            }

            _editWindow = new OrderEditWindow(order);
            _editWindow.Owner = this;

            _editWindow.Closed += (s, args) =>
            {
                _editWindow = null;
                LoadOrders();
            };

            _editWindow.Show();
        }
    }
}