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
    /// Логика взаимодействия для AddEditWindow.xaml
    /// </summary>
    public partial class AddEditWindow : Window
    {
        public Tovar tovar = new Tovar();
        ShoesContext db = new ShoesContext();
        public ObservableCollection<Tovar> tovars { get; set; } = new ObservableCollection<Tovar>();
        public ObservableCollection<Supply> suppliers { get; set; } = new ObservableCollection<Supply>();
        public ObservableCollection<Creator> creators { get; set; } = new ObservableCollection<Creator>();
        public ObservableCollection<TovarName> tovarNames { get; set; } = new ObservableCollection<TovarName>();
        public ObservableCollection<Photo> photos { get; set; } = new ObservableCollection<Photo>();
        public ObservableCollection<Category> categories { get; set; } = new ObservableCollection<Category>();
        private bool isEdit;
        public AddEditWindow(Tovar? editTovar = null)
        {
            tovars = new ObservableCollection<Tovar>(db.Tovars.Include(p=>p.IdCategoryNavigation)
                .Include(p=>p.IdCreatorNavigation)
                .Include(p=>p.IdPhotoNavigation)
                .Include(p=>p.IdSupplierNavigation)
                .Include(p=>p.IdTovarNameNavigation));
            creators = new ObservableCollection<Creator>(db.Creators);
            suppliers = new ObservableCollection<Supply>(db.Supplies);
            tovarNames = new ObservableCollection<TovarName>(db.TovarNames);
            photos = new ObservableCollection<Photo>(db.Photos);
            categories = new ObservableCollection<Category>(db.Categories);
            InitializeComponent();
            CreatorCB.ItemsSource = creators;
            SupplierCB.ItemsSource = suppliers;
            NameCB.ItemsSource = tovarNames;
            PhotoCB.ItemsSource = photos;
            CategoryCB.ItemsSource = categories;
            if (editTovar != null)
            {
                tovar = editTovar;
                isEdit = true;
            }
            else
            {
                tovar = new Tovar();
                isEdit = false;
            }
            DataContext = tovar;
            if (isEdit)
            {
                NameCB.SelectedItem = tovarNames.FirstOrDefault(n => n.Id == tovar.IdTovarName);
                CreatorCB.SelectedItem = tovarNames.FirstOrDefault(c => c.Id == tovar.IdCreator);
                SupplierCB.SelectedItem = tovarNames.FirstOrDefault(s => s.Id == tovar.IdSupplier);
                PhotoCB.SelectedItem = tovarNames.FirstOrDefault(p => p.Id == tovar.IdPhoto);
                CategoryCB.SelectedItem = tovarNames.FirstOrDefault(c => c.Id == tovar.IdCategory);
            }
        }

        public int Commit() => db.SaveChanges();

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            tovar.IdCreator = (CreatorCB.SelectedItem as Creator)?.Id ?? 0;
            tovar.IdSupplier = (SupplierCB.SelectedItem as Supply)?.Id ?? 0;
            tovar.IdTovarName = (NameCB.SelectedItem as TovarName)?.Id ?? 0;
            tovar.IdPhoto = (PhotoCB.SelectedItem as Photo)?.Id ?? 0;
            tovar.IdCategory = (CategoryCB.SelectedItem as Category)?.Id ?? 0;

            if (isEdit)
            {
                var existing = db.Tovars.Find(tovar.Id);
                if (existing != null)
                {
                    existing.Articul = tovar.Articul;
                    existing.IdTovarName = tovar.IdTovarName;
                    existing.EdIzm = "шт.";
                    existing.Price = tovar.Price;
                    existing.IdSupplier = tovar.IdSupplier;
                    existing.IdCreator = tovar.IdCreator;
                    existing.IdCategory = tovar.IdCategory;
                    existing.Discount = tovar.Discount;
                    existing.CountInWarehouse = tovar.CountInWarehouse;
                    existing.Discription = tovar.Discription;
                    existing.IdPhoto = tovar.IdPhoto;
                    db.SaveChanges();
                    MessageBox.Show("Товар обновлен");

                }
                else
                {
                    MessageBox.Show("Товара нет в БД");
                    return;
                }
            }
            else
            {
                var newTovar = new Tovar
                {
                    Articul = tovar.Articul,
                    IdTovarName = tovar.IdTovarName,
                    EdIzm = "шт.",
                    Price = tovar.Price,
                    IdSupplier = tovar.IdSupplier,
                    IdCreator = tovar.IdCreator,
                    IdCategory = tovar.IdCategory,
                    Discount = tovar.Discount,
                    CountInWarehouse = tovar.CountInWarehouse,
                    Discription = tovar.Discription,
                    IdPhoto = tovar.IdPhoto,
                };
                db.Add(newTovar);
                db.SaveChanges();
                MessageBox.Show("Товар успешно добавлен", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            // Возврат к списку товаров
            Tovars t = new Tovars();
            t.Show();
            this.Close();
        }
        

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Tovars t = new Tovars();
            t.Show();
            this.Close();
        }
    }
}
