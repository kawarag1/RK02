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
using RK02.Models;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MovieCatalogApp.Data;

namespace RK02.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void EnterLikeGuest_MouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                User guest = new User();
                guest.Username = "Guest";
                guest.Password = "123";
                guest.RoleId = 2;
                NavigationService.Navigate(new MoviesPage(guest));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var context = FakeDatabase.GetContext();
                var user = context.Users.Where(x => x.Username == LoginBox.Text && x.Password == PwdBox.Password.ToString()).FirstOrDefault();
                if (user != null)
                {
                    NavigationService.Navigate(new MoviesPage(user));
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль. Попробуйте снова!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
