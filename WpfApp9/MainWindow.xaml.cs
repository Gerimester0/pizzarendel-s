using System.Printing;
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

namespace WpfApp9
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

        public class Pizza 
        {
            public string Pizzaadatai { get; set; }

            public int Ar { get; set; }
            public Pizza(string pizzaadata, int ar)
            {
                Pizzaadatai = pizzaadata;
                this.Ar = ar;
            }
        }
        public List<Pizza> pizzak = new List<Pizza>();

        private void hozzaad(object sender, RoutedEventArgs e)
        {
            string tetel = "";
            int ar = 0;
            if (m27.IsChecked == true)
            {
                tetel += "27cm-es pizza";
                ar += 2000;
            }
            else if (m32.IsChecked == true)
            {
                tetel += "32cm-es pizza";
                ar += 3000;
            }

            else if (m50.IsChecked == true)
            {
                tetel += "50cm-es pizza";
                ar += 4600; 
            }

            else { tetel += "Nincs méret kiválasztva"; }
            tetel += " " + alap.Text + (" alap,");

            if (sajt.IsChecked == true) 
            {
                tetel += "extra sajttal,";
                ar += 300;
            }

            pizzak.Add(new Pizza(tetel,ar));

            kosar.ItemsSource = pizzak;
            kosar.Items.Refresh();
        }

        private void rendelesLead(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Rendelés leadva!");
            pizzak.Clear();
            dataGrid.Items.Refresh();
        }
    }
}