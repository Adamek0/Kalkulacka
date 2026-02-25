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

namespace Kalkulacka_Adam_Slacalek
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Operace_Click(object sender, RoutedEventArgs e)
        {
        
            bool jeCislo1 = double.TryParse(input1.Text, out double c1);
            bool jeCislo2 = double.TryParse(input2.Text, out double c2);

            if (!jeCislo1 || !jeCislo2)
            {
                MessageBox.Show("Zadejte prosím platná čísla!", "Chyba vstupu", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (c1 < 0 || c2 < 0)
            {
                Vysledek.Text = "Neplatný vstup: Záporná čísla nejsou povolena!";
                return;
            }

            string operace = (sender as Button).Content.ToString();
            double vysledekVypoctu = 0;

            if (operace == "+")
            {
                vysledekVypoctu = c1 + c2;
            }
            else if (operace == "-")
            {
                vysledekVypoctu = c1 - c2;
            }
            else if (operace == "*")
            {
                vysledekVypoctu = c1 * c2;
            }
            else if (operace == "/")
            {
                if (c2 == 0)
                {
                    MessageBox.Show("Dělení nulou není povoleno!", "Kritická chyba", MessageBoxButton.OK, MessageBoxImage.Error);
                    MyWindow.Background = Brushes.Orange; 
                    Vysledek.Text = "Chyba: Dělení nulou";
                    return; 
                }
                vysledekVypoctu = c1 / c2;
            }

            Vysledek.Text = vysledekVypoctu.ToString();
        }
        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            input1.Clear();
            input2.Clear();
            Vysledek.Text = "";
            MyWindow.Background = Brushes.White; 
        }
    }
}