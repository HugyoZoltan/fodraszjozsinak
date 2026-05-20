using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace FodraszatApp
{
    public partial class StatisztikaWindow : Window
    {
        // Egy egyszerű osztály a foglalások adatainak tárolására
        public class Foglalas
        {
            public string Nev { get; set; }
            public string Idopont { get; set; }
            public string Nem { get; set; } // Ezt nem mutatjuk a táblázatban, de kell a szűréshez
        }

        // Itt tároljuk a tesztadatokat
        private List<Foglalas> osszesFoglalas;

        public StatisztikaWindow()
        {
            InitializeComponent();

            // Pár fiktív adat a teszteléshez
            osszesFoglalas = new List<Foglalas>
            {
                new Foglalas { Nev = "Kovács Péter", Idopont = "2026.05.21. 08:00", Nem = "Fiú" },
                new Foglalas { Nev = "Nagy Anna", Idopont = "2026.05.21. 09:00", Nem = "Lány" },
                new Foglalas { Nev = "Szabó Bence", Idopont = "2026.05.21. 10:00", Nem = "Fiú" },
                new Foglalas { Nev = "Tóth Eszter", Idopont = "2026.05.22. 14:00", Nem = "Lány" },
                new Foglalas { Nev = "Kiss Gábor", Idopont = "2026.05.22. 15:00", Nem = "Fiú" }
            };

            // Alapból legyen a 'Fiú' rádiógomb kiválasztva (ez egyből lefuttatja a Szuro_Checked-et)
            rbFiu.IsChecked = true;
        }

        // Ez a függvény fut le, ha átkattintod a rádiógombot
        private void Szuro_Checked(object sender, RoutedEventArgs e)
        {
            // Biztonsági ellenőrzés: ha még tölt az ablak, ne fusson le
            if (dgFoglalasok == null || osszesFoglalas == null) return;

            if (rbFiu.IsChecked == true)
            {
                // Szűrés a fiúkra és lista frissítése
                dgFoglalasok.ItemsSource = osszesFoglalas.Where(f => f.Nem == "Fiú").ToList();
            }
            else if (rbLany.IsChecked == true)
            {
                // Szűrés a lányokra és lista frissítése
                dgFoglalasok.ItemsSource = osszesFoglalas.Where(f => f.Nem == "Lány").ToList();
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            // Az "Ok" gomb csak bezárja a statisztikát, így visszajutunk a Főablakra
            this.Close();
        }

        private void Kilepes_Click(object sender, RoutedEventArgs e)
        {
            // A "Kilépés" gomb teljesen bezárja a programot
            Application.Current.Shutdown();
        }
    }
}