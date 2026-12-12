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

namespace BOOTSHOP.Windows
{
    /// <summary>
    /// Логика взаимодействия для CatalogWindow.xaml
    /// </summary>
    public partial class CatalogWindow : Window
    {
        public CatalogWindow()
        {
            InitializeComponent();
            LoadData();
        }

        public CatalogPage()
        {
            InitializeComponent();
            LoadData();
            UserNameBox.Text = "Гость";
        }

        private void LoadData()
        {
            ProductsList.ItemsSource = products;
            if (_user != null)
            {
                this.DataContext = _user;
                LogoutButton.Visibility = Visibility.Visible;
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginWindow());
        }
    }
}

}
