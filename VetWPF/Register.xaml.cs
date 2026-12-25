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
        public Register()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            //bool valid = CheckField(firstNametxt) & CheckField(lastNametxt) &
            //    CheckField(phonetxt) & CheckField(emailtxt) &
            //    CheckField(citytxt) & CheckField(passwordtxt);

            //if (!valid)
            //{
            //    MessageBox.Show("Please fill all fields!");
            //}
            //else
            //{
            //    PersonTbl person = new PersonTbl();

            //    person.Tel = phonetxt.Text;
            //    person.Email = emailtxt.Text;



            //    HttpResponseMessage response = Apiservice.Login(person);

            //    if (response.IsSuccessStatusCode)
            //    {
            //        MessageBox.Show("Successful login");
            //    }
            //    else
            //    {
            //        MessageBox.Show("User not found");
            //    }
            //}

        }

        private bool CheckFisrtName(object sender, RoutedEventArgs e)
        {
            if (firstNametxt.Text == null || firstNametxt.Text.Length != 10)
            {
                firstNametxt.BorderBrush = new SolidColorBrush(Colors.Red);
                return false;
            }
            else
                firstNametxt.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DCE6E1"));
            return true;
        }
    }
    
}
