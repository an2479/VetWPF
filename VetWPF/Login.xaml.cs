using ApiInterface;
using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Net.Http;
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
    /// Interaction logic for Login.xaml
    /// </summary>
    /// 


    //private void Log_in(object sender, RoutedEventArgs e)
    //{
    //    GetAllPersons();
    //}
    //public async void GetAllPersons()
    //{
    //    PersonTblList perl = await service.GetAllPersons();
    //    PersonTbl p = perl.Find(x => x.Tel == phonetxt.Text && x.Email == emailtxt.Text);
    //    if (p == null)
    //    {
    //        MessageBox.Show("Account doesn't exist");
    //    }
    //    else
    //    {
    //        MessageBox.Show("Logged in");
    //    }
    //}

    //private void Register(object sender, RoutedEventArgs e)
    //{
    //    MainWindow main = (MainWindow)Application.Current.MainWindow;

    //    main.MainFrame.Navigate(new Register());
    //}


    public partial class Login : Page
    {
        Apiservice service = new Apiservice();
        public Login()
        {
            InitializeComponent();
        }

        private void Log_in(object sender, RoutedEventArgs e)
        {
            if (phonetxt.Text==null||phonetxt.Text.Length != 10 || emailtxt.Text == null || !emailtxt.Text.Contains("@"))
            {
                MessageBox.Show("Please fill all fields");
            }            
            else
            {
                GetAllPersons();
            }          
        }
        public async void GetAllPersons()
        {
            PersonTblList perl = await service.GetAllPersons();
            PersonTbl p= perl.Find(x=> x.Tel == phonetxt.Text && x.Email == emailtxt.Text);
            if(p==null)
            {
                MessageBox.Show("Account doesn't exist");
            }
            else
            {
                MessageBox.Show("Logged in");
                MainWindow main = (MainWindow)Application.Current.MainWindow;
                Home home = new Home();
                home.FoundAccount();
                main.MainFrame.Navigate(home);
            }
        }

        private void Register(object sender, RoutedEventArgs e)
        {
            MainWindow main = (MainWindow)Application.Current.MainWindow;

            main.MainFrame.Navigate(new Register());
            
        }

        private void CheckPhoneLF(object sender, RoutedEventArgs e)
        {
            if (phonetxt.Text == null || phonetxt.Text.Length != 10)
                phonetxt.BorderBrush = new SolidColorBrush(Colors.Red);
            else
                phonetxt.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCE6E1"));
        }

        private void CheckEmailLF(object sender, RoutedEventArgs e)
        {
            if (emailtxt.Text == null || !emailtxt.Text.Contains("@"))
                emailtxt.BorderBrush = new SolidColorBrush(Colors.Red);
            else
                emailtxt.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCE6E1"));
        }
    }
}
