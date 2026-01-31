using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WPF_ToDoList__prax_du_
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Btn_Login_Click(object sender, RoutedEventArgs e)
        {
            string meno = Txt_Meno.Text;
            string heslo = Box_Heslo.Password;

            if (meno == "user" && heslo == "heslo123")
            {
                MessageBox.Show("Prihlasený");
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                Close();
            }
            else
            {
                MessageBox.Show("Nesprávne prihlasovacé udaje");
            }
        }
    }
}
