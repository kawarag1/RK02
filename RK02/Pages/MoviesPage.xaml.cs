using MovieCatalogApp.Data;
using RK02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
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

namespace RK02.Pages
{
    /// <summary>
    /// Логика взаимодействия для MoviesPage.xaml
    /// </summary>
    public partial class MoviesPage : Page
    {
        public MoviesPage(User user)
        {
            InitializeComponent();
            CheckUser(user);
            InitializeFilters();
            InitializeMovies();

        }

        private void CheckUser(User user)
        {
            if (user.Username == "Guest")
            {
                PanelForUser.Visibility = Visibility.Hidden;
                MessageBox.Show("Вы вошли как гость!");
            }
            else if(user.RoleId == 2)
            {
                FIO.Text = user.Username;
                PanelForUser.Visibility = Visibility.Visible;
                AddBtn.Visibility = Visibility.Hidden;
                DeleteBtn.Visibility = Visibility.Hidden;
            }
            else
            {
                FIO.Text = user.Username;
                PanelForUser.Visibility= Visibility.Visible;
                AddBtn.Visibility = Visibility.Visible;
                DeleteBtn.Visibility = Visibility.Visible;
            }
        }

        private void InitializeFilters()
        {
            var context = FakeDatabase.GetContext();
            FIlters.ItemsSource = context.Genres.ToList();
        }

        private void InitializeMovies()
        {
            var context = FakeDatabase.GetContext();
            LViewMovies.ItemsSource = context.Movies.ToList();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var context = FakeDatabase.GetContext();
            LViewMovies.ItemsSource = context.Movies.Where(x => x.Title.Contains(SearchBox.Text)).ToList();
        }
    }
}
