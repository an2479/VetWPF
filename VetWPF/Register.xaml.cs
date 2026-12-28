using Model;
using ApiInterface;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VetWPF
{
    /// <summary>
    /// Interaction logic for Register.xaml
    /// </summary>
    public partial class Register : Page
    {
        CityTblList cities = new CityTblList();
        Apiservice service = new Apiservice();
        public Register()
        {
            InitializeComponent();
            GetAllCities();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            bool valid = CheckFirstName()&&CheckFamilyName()&&CheckPhone()&&CheckEmail()&&CheckCity();

            if (!valid)
            {
                MessageBox.Show("Please fill all fields!");
            }
            else
            {
                GetAllPersons();
            }

        }
        public async void GetAllPersons()
        {
            PersonTblList perl = await service.GetAllPersons();
            PersonTbl p = perl.Find(x => x.Tel == phonetxt.Text && x.Email == emailtxt.Text );
            if (p == null)
            {
                MessageBox.Show("Registered");
                PersonTbl person = new PersonTbl()
                {
                    FirstName = firstNametxt.Text,
                    FamilyName = familyNametxt.Text,
                    Tel = phonetxt.Text,
                    City = cities[citytxt.SelectedIndex],
                    Email = emailtxt.Text
                };
                service.InsertAPerson(person);

                MainWindow main = (MainWindow)Application.Current.MainWindow;
                Home home = new Home();
                home.FoundAccount();
                main.MainFrame.Navigate(home);
            }
            else
            {
                MessageBox.Show("Account already exists");
            }
        }

        private async void GetAllCities()
        {
            cities = await service.GetAllCities();
            List<string> strcity = cities.Select(x => x.CityName).ToList();
            citytxt.ItemsSource = strcity;
        }



        private void CheckFisrtNameLF(object sender, RoutedEventArgs e)
        {
            if (!CheckFirstName())
            {
                firstNametxt.BorderBrush = new SolidColorBrush(Colors.Red);
            }
            else
                firstNametxt.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCE6E1"));
        }

        private void CheckFamilyNameLF(object sender, RoutedEventArgs e)
        {
            if (!CheckFamilyName())
            {
                familyNametxt.BorderBrush = new SolidColorBrush(Colors.Red);         
            }
            else
                familyNametxt.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCE6E1"));
        }

        private void CheckPhoneLF(object sender, RoutedEventArgs e)
        {
            if (!CheckPhone())
                phonetxt.BorderBrush = new SolidColorBrush(Colors.Red);
            else
                phonetxt.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCE6E1"));
        }

        private void CheckEmailLF(object sender, RoutedEventArgs e)
        {
            if (!CheckEmail())
                emailtxt.BorderBrush = new SolidColorBrush(Colors.Red);
            else
                emailtxt.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCE6E1"));
        }

        private void CheckCityLF(object sender, RoutedEventArgs e)
        {
            if(!CheckCity())
                citytxt.BorderBrush = new SolidColorBrush(Colors.Red);
            else
                citytxt.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCE6E1"));
        }



        private bool CheckFirstName()
        {
            if (firstNametxt.Text == null || firstNametxt.Text.Length < 2)
            {
                return false;
            }
            return true;
        }
        private bool CheckFamilyName()
        {
            if (familyNametxt.Text == null || familyNametxt.Text.Length < 2)
            {
                return false;
            }
            return true;
        }
        private bool CheckPhone()
        {
            if (phonetxt.Text == null || phonetxt.Text.Length != 10)
            {
                return false;
            }
            return true;
        }
        private bool CheckEmail()
        {
            if (emailtxt.Text == null || !emailtxt.Text.Contains("@"))
                return false;
            return true;
        }
        private bool CheckCity()
        {
            if (citytxt.Text == null)
                return false;
            return true;
        }
    }
    
}
