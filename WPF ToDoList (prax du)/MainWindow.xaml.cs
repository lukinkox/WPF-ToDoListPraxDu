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

namespace WPF_ToDoList__prax_du_
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Btn_Pridatulohu_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(Txt_Pridatulohu.Text))
            {
                Lst_Ulohy.Items.Add(Txt_Pridatulohu.Text);
                Txt_Pridatulohu.Clear();
            }
        }

        private void Btn_Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Lst_Ulohy_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
          
        }
    }
}