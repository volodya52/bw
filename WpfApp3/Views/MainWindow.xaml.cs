using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WpfApp3.Models;
using WpfApp3.Views;

namespace WpfApp3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        ShoesContext db = new ShoesContext();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {           
            if (GuestCB.IsChecked == true)
            {
                var user = db.Users.FirstOrDefault(u => u.Login == LoginTB.Text && u.Password == PasswordPB.Password.ToString());
                MessageBox.Show("Вы зайдете в систему как гость","Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                Tovars t = new Tovars(user);
                t.Show();
                this.Close();
            }
            else
            {
                User user = db.Users.FirstOrDefault(u => u.Login == LoginTB.Text && u.Password == PasswordPB.Password.ToString());
                MessageBox.Show($"Выполнен вход в аккаунт {user.Login.ToString()}", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
                Tovars t = new Tovars(user);
                t.Show();
                this.Close();
            }
        }
    }
}