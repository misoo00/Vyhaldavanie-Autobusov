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
using System.Linq;
namespace Vyhaldavanie_Autobusov
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        class Najdene
        {
            public int Linka {  get; set; }
            public int Čas { get; set; }
        }
        int zastavkaOd = -1;
        int zastavkaDo = -1;
        bool najdene = false;
        
        string[] zastavky = { "Matice slovenskej", "Fatranska", "Zilinska univerzita", "Pod hajom", "Jasenova", "Limbova", "Smrekova", "Polna", "Hlinska", "Mostna", "Policia", "Hurbanova", "Zeleznicna stanica", "Stefanikovo namestie", "Predmestska", "Kosicka", "Sv. Cyrila a Metoda", "Obchodna", "Solinky", "Vlcince", "Rosinky", "Zavodie", "Bytcica", "Banova", "Brodno", "Vranie", "Budatin", "Povazsky Chlmec", "Zadubnie", "Strazov", "Kamenna", "Tulipanova", "Vysokoskolska", "Nemocnica", "Aupark", "Dolny Val", "Hajik", "Petrovice", "Cintorin", "Rajecka", "Kysucka", "Tajovskeho", "Bajzova", "Nanterska", "Vojtecha Spanyola", "Saleziani", "Sasinkova", "Zvolenska", "Pri Celulozke", "DPMZ" };
        string[] zastavky14 = { "Matice slovenskej", "Fatranska", "Zilinska univerzita", "Pod hajom", "Jasenova", "Limbova", "Smrekova", "Polna", "Hlinska", "Mostna", "Policia", "Hurbanova", "Zeleznicna stanica", "Stefanikovo namestie", "Predmestska", "Kosicka, TESCO hypermarket", "Sv. Cyrila a Metoda", "Obchodna" };
        string[] zastavky5 = { "Fatranska", "Matice slovenskej", "Obchodna", "Sv. Cyrila a Metoda", "Postova", "Plavaren", "Fakultna nemocnica", "Velka okruzna, Aupark", "Komenskeho", "Mostna", "Hlinska", "Polna", "Smrekova", "Limbova", "Jasenova" };
        string[] zastavky4 = { "Fatranska", "Matice slovenskej", "Obchodna", "Sv. Cyrila a Metoda", "Kosicka, TESCO hypermarket", "Predmestska", "Stefanikovo namestie", "Zeleznicna stanica", "Hurbanova", "Policia", "Mostna", "Hlinska", "Polna", "Smrekova", "Limbova", "Jasenova", "Pod hajom", "Zilinska univerzita", "Fatranska", "Matice slovenskej" };
        public string Vypocet(string[] zastavky, int cisloLinky)

        {
            int zastavkaOd = -1;
            int zastavkaDo = -1;
            bool najdene = false;
            List<string> vypis = new List<string>();
            List<Najdene> NajdeneZastavky = new List<Najdene>();
            foreach (string s in zastavky)
            {
                
                
                
                
                
                if (najdene== false)
                {
                    if (s == ZastavkyOdcmb.Text)
                    {
                        zastavkaOd = Array.IndexOf(zastavky, s);
                    }
                    if (s == ZastavkyDocmb.Text)
                    {
                        zastavkaDo = Array.IndexOf(zastavky, s);
                    }
                    if (zastavkaOd < zastavkaDo && zastavkaDo > -1 && zastavkaOd > -1)
                    {
                        NajdeneZastavky.Add(new Najdene { Linka = cisloLinky, Čas = (zastavkaDo - zastavkaOd) * 2 });
                        najdene = true;
                    }
                    
                    
                }
                
                
                
                    
                
            }
            if (NajdeneZastavky.Count > 0)
            {


                foreach (Najdene n in NajdeneZastavky)
                {
                    vypis.Add("Linka:" + n.Linka + "Čas:" + n.Čas + "min\n");
                }


            }
            return string.Join("\n", vypis);
        }
        public MainWindow()
        {
            InitializeComponent();

            ZastavkyOdcmb.ItemsSource = zastavky;
            ZastavkyDocmb.ItemsSource = zastavky;
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            VypisLbl.Content = "";
            List<string> vypisy = new List<string>();
            string vysledok = Vypocet(zastavky14, 14);
            if (vysledok != "")
            {
                vypisy.Add(vysledok);
            }
            vysledok = Vypocet(zastavky5, 5);
            if (vysledok != "")
            {
                vypisy.Add(vysledok);
            }
            vysledok = Vypocet(zastavky4, 4);
            if (vysledok != "")
            {
                vypisy.Add(vysledok);
            }
            VypisLbl.Content = string.Join("\n", vypisy);
            
            
        }
    }
}