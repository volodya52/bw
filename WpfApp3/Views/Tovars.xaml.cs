using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using WpfApp3.Models;

namespace WpfApp3.Views
{
    /// <summary>
    /// Логика взаимодействия для Tovars.xaml
    /// </summary>
    public partial class Tovars : Window
    {
        public ObservableCollection<Tovar> tovars { get; set; } = new ObservableCollection<Tovar>();
        public Tovar tovar { get; set; }
        public string currentUser { get; set; } 
        public ShoesContext db = new ShoesContext();
        public Tovars(User? user = null)
        {
            tovars = new ObservableCollection<Tovar>(db.Tovars.Include(p=>p.IdCategoryNavigation)
                .Include(p=>p.IdCreatorNavigation)
                .Include(p=>p.IdPhotoNavigation)
                .Include(p=>p.IdSupplierNavigation)
                .Include(p=>p.IdTovarNameNavigation));
            if (user != null)
            {
                currentUser = user.Fio;
            }
            else
            {
                currentUser = "Гость";
            }
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            AddEditWindow aew = new AddEditWindow();
            aew.Show();
            this.Close();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private void ListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            AddEditWindow aew = new AddEditWindow(tovar);
            aew.Show();
            this.Close();
        }
    }
}
