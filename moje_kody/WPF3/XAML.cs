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

namespace WpfApp1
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

        private void txtJmeno_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtVek_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void rbtnMuz_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void rbtnZena_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void chkHry_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void chkCteni_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void chkCestovani_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void btnRegistrace_Click(object sender, RoutedEventArgs e)
        {
            string vstup1 = txtJmeno.Text;      
            string vstup2 = txtVek.Text;
            string zajmy = "";

            if (vstup1 == "")
            {
                txtVysledek.Text = "Zadejte jméno.\n";
            } else
            {
                txtVysledek.Text = "Jméno: " + vstup1 + "\n";
            }
            if (!int.TryParse(vstup2, out int vek))
            {
                txtVysledek.Text = "Zadejte věk.\n";
            } else if (vek < 0)
            {
                txtVysledek.Text = "Zadejte platný věk.\n";
            }
            else
            {
                txtVysledek.Text += "Věk: " + vstup2 + "\n";
            }
            if (rbtnMuz.IsChecked == true)
            {
                txtVysledek.Text += "Pohlaví: Muž\n";
            }
            else if (rbtnZena.IsChecked == true)
            {
                txtVysledek.Text += "Pohlaví: Žena\n";
            }
            else
            {
                txtVysledek.Text += "Zadejte pohlaví.\n";
            }
            if (chkHry.IsChecked == true)
            {
                zajmy += "Hry, ";
            }
            if(chkCteni.IsChecked == true)
            {
                zajmy += "Čtení, ";
            }
            if(chkCestovani.IsChecked == true)
            {
                zajmy += "Cestování, ";
            }
            if (zajmy != "")
            {
                txtVysledek.Text += "Zájmy: " + zajmy;
            }
        }
    }
}
