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

namespace jozsibanakfodrasz
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Foglal_Click(object sender, RoutedEventArgs e)
        {
            // Létrehozzuk és megjelenítjük a Foglalás ablakot felugró ablakként
            FoglalWindow foglalWindow = new FoglalWindow();
            foglalWindow.ShowDialog();
        }

        private void Lekerdez_Click(object sender, RoutedEventArgs e)
        {
            // Ide jön majd a 2. alablak (Lekérdezés) megnyitása
            MessageBox.Show("A Lekérdezés ablak hamarosan elkészül!", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Kilep_Click(object sender, RoutedEventArgs e)
        {
            // Bezárja az alkalmazást
            Application.Current.Shutdown();
        }
    }
}