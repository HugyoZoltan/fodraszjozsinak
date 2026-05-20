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
using System.Windows.Shapes;

namespace jozsibanakfodrasz
{
    public partial class FoglalWindow : Window
    {
        public FoglalWindow()
        {
            InitializeComponent();
            // Beállítjuk a mai napot alapértelmezettnek
            dpDatum.SelectedDate = DateTime.Now;
        }

        private void Regisztracio_Click(object sender, RoutedEventArgs e)
        {
            // Ellenőrizzük, hogy ki van-e töltve a név és a telefon
            if (string.IsNullOrWhiteSpace(txtNev.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Kérlek, töltsd ki a Nevet és a Telefonszámot!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBox.Show("Sikeresen rögzítettük az időpontot!", "Siker", MessageBoxButton.OK, MessageBoxImage.Information);

            // Bezárjuk ezt az ablakot, és visszatérünk a főmenübe
            this.Close();
        }

        private void Megse_Click(object sender, RoutedEventArgs e)
        {
            // Csak simán bezárjuk ezt az ablakot, így visszakerülünk a Főablakra
            this.Close();
        }

        private void Kilepes_Click(object sender, RoutedEventArgs e)
        {
            // Teljes kilépés a programból
            Application.Current.Shutdown();
        }
    }
}
