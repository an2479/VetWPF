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
    public partial class Login : Page
    {
        Apiservice service = new Apiservice();
        public Login()
        {
            InitializeComponent();
        }

        private void Log_in(object sender, RoutedEventArgs e)
        {
            GetAllPersons();
        }
        public async void GetAllPersons()
        {
            PersonTblList perl = await service.GetAllPersons();
            PersonTbl p= perl.Find(x=> x.Tel == phonetxt.Text && x.Email == emailtxt.Text);
            if(p==null)
            {
                err.Visibility = Visibility.Visible;//כעקרון ישאר, אז לעשות משהו עם NAVIGATE או שכשמנסים שוב שיעלם וזההה
                            //יש את אותו הדבר גם בAPI אז מה הפואנטה שפה ושם אותו הדבר?? למחוק???
            }
            else
            {

            }
        }
            
            
            
            
            
            //if(phonetxt.Text==null||=="null")
            //{
            //    MessageBox.Show("Please fill all fields!");
            //}
            //else
            //{
            //    PersonTbl person = new PersonTbl();

            //    person.Tel = phonetxt.Text;
            //    person.Email = emailtxt.Text;

               

            //    HttpResponseMessage response =  Apiservice.Login(person);

            //    if (response.IsSuccessStatusCode)
            //    {
            //        MessageBox.Show("Successful login");
            //    }
            //    else
            //    {
            //        MessageBox.Show("User not found");
            //    }
            //}

        //}
    }
}
