using futoverseny.Models;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace futoverseny
{
    /// <summary>
    /// Interaction logic for EredmenylistaWindow.xaml
    /// </summary>
    public partial class EredmenylistaWindow : Window
    {
        private ObservableCollection<Futo> rendezettFutok;

        public EredmenylistaWindow(ObservableCollection<Futo> futok)
        {
            InitializeComponent();
            
            rendezettFutok = new ObservableCollection<Futo>(futok.OrderBy(f => f.Idoeredmeny));
            
            int helyezes = 1;
            foreach (var futo in rendezettFutok)
            {
                lbEredmenyek.Items.Add($"{helyezes}. {futo.Nev} - {futo.Idoeredmeny:mm\\:ss\\.ff}");
                helyezes++;
            }
        }

        private void lbEredmenyek_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            try
            {
                StreamWriter sw = new StreamWriter("EREDMENYEK.txt", false, Encoding.UTF8);
                sw.WriteLine("EREDMÉNYLISTA");
                sw.WriteLine("=============");
                sw.WriteLine();
                
                int helyezes = 1;
                foreach (var futo in rendezettFutok)
                {
                    sw.WriteLine($"{helyezes}. {futo.Nev} - {futo.Idoeredmeny:mm\\:ss\\.ff}");
                    helyezes++;
                }
                
                sw.Close();
                MessageBox.Show("Az eredménylista sikeresen mentésre került az EREDMENYEK.txt fájlba!", 
                    "Mentés sikeres", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba a mentés során:\n{ex.Message}", 
                    "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}