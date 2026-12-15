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
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private BOOTSHOPEntities2 db = new BOOTSHOPEntities2();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            lblError.Text = "";
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Заполните все поля!";
                return;
            }

            var user = db.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
            if (user == null)
            {
                lblError.Text = "Неверный логин или пароль!";
                return;
            }

            CurrentUser.Id = user.UserId;
            CurrentUser.FullName = user.FIO;
            CurrentUser.Login = user.Login;
            CurrentUser.RoleId = user.RolesId;
            CurrentUser.RoleName = user.Roles.RoleName;

            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}