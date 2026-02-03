using futoverseny.Models;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Serialization;

namespace futoverseny
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        static ObservableCollection<Futo> futok = new ObservableCollection<Futo>();
        static int index = -1;
        public MainWindow()
        {
            InitializeComponent();
            lbResztvevok.ItemsSource = futok;
            lbResztvevok.DisplayMemberPath = "Nev";
            lbResztvevok.SelectionChanged += LbResztvevok_SelectionChanged;
        }

        private void LbResztvevok_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbResztvevok.SelectedIndex >= 0)
            {
                Futo kivalasztottFuto = (Futo)lbResztvevok.SelectedItem;
                tbRajtszam.Text = kivalasztottFuto.Rajtszam.ToString("000");
                tbOrszag.Text = kivalasztottFuto.Orszag;
                tbIdoeredmeny.Text = kivalasztottFuto.Idoeredmeny.ToString(@"mm\:ss\.ff");

                int eletkor = DateTime.Now.Year - kivalasztottFuto.SzuletesiDatum.Year;
                if (DateTime.Now < kivalasztottFuto.SzuletesiDatum.AddYears(eletkor))
                {
                    eletkor--;
                }
                tbEletkor.Text = eletkor.ToString();
            }
            else
            {
                tbRajtszam.Clear();
                tbOrszag.Clear();
                tbIdoeredmeny.Clear();
                tbEletkor.Clear();
            }
        }

        private void btnAdatbe_Click(object sender, RoutedEventArgs e)
        {
            //TODO: Adatbeviteli ablak megnyitása
        }

        private void miOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter =
                "Szöveges (*.txt)|*.txt|" +
                "Json (*.json)|*.json|" +
                "Xml (*.xml)|*.xml|" +
                "Minden (*.*)|*.*";
            if (ofd.ShowDialog() == true)
            {
                try
                {
                    if (ofd.FilterIndex == 1)
                    {
                        StreamReader sr = new StreamReader(ofd.FileName, Encoding.UTF8);
                        futok.Clear();
                        while (!sr.EndOfStream)
                        {
                            string[] adatok = sr.ReadLine().Split(';');

                            // Parse time in format mm:ss.ff
                            string[] idoReszek = adatok[4].Split(':');
                            int percek = int.Parse(idoReszek[0]);
                            string[] masodpercReszek = idoReszek[1].Split('.');
                            int masodpercek = int.Parse(masodpercReszek[0]);
                            int milliszekundumok = int.Parse(masodpercReszek[1]) * 10; // .18 -> 180 ms

                            futok.Add(new Futo(
                                int.Parse(adatok[0]),
                                adatok[1],
                                DateTime.Parse(adatok[2], CultureInfo.CreateSpecificCulture("hu-HU")),
                                adatok[3],
                                new TimeSpan(0, 0, percek, masodpercek, milliszekundumok)
                            ));
                        }
                        sr.Close();
                    }
                    if (ofd.FilterIndex == 2)
                    {
                        var options = new JsonSerializerOptions
                        {
                            WriteIndented = true,
                            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                        };
                        string json = File.ReadAllText(ofd.FileName);
                        var betoltottFutok = JsonSerializer.Deserialize<ObservableCollection<Futo>>(json, options);
                        futok.Clear();
                        foreach (var item in betoltottFutok)
                        {
                            futok.Add(item);
                        }
                    }
                    if (ofd.FilterIndex == 3)
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(ObservableCollection<Futo>));
                        StreamReader sr = new StreamReader(ofd.FileName);
                        var betoltottFutok = (ObservableCollection<Futo>)serializer.Deserialize(sr);
                        futok.Clear();
                        foreach (var item in betoltottFutok)
                        {
                            futok.Add(item);
                        }
                        sr.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hiba a fájl betöltése során:\n{ex.Message}");
                }
            }
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.FileName = "futok.txt";
            saveFileDialog.Filter =
                "Szöveges (*.txt)|*.txt|" +
                "Json (*.json)|*.json|" +
                "Xml (*.xml)|*.xml|" +
                "Minden (*.*)|*.*";
            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    if (saveFileDialog.FilterIndex == 1)
                    {
                        StreamWriter sw = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8);
                        foreach (var item in futok)
                        {
                            sw.WriteLine($"{item.Rajtszam:000};{item.Nev};{item.SzuletesiDatum:yyyy.MM.dd};{item.Orszag};{item.Idoeredmeny:mm\\:ss\\.ff}");
                        }
                        sw.Close();
                    }
                    if (saveFileDialog.FilterIndex == 2)
                    {
                        var options = new JsonSerializerOptions
                        {
                            WriteIndented = true,
                            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                        };
                        File.WriteAllText(saveFileDialog.FileName, JsonSerializer.Serialize(futok, options));
                    }
                    if (saveFileDialog.FilterIndex == 3)
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(ObservableCollection<Futo>));
                        StreamWriter sw = new StreamWriter(saveFileDialog.FileName);
                        serializer.Serialize(sw, futok);
                        sw.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Hiba a fájl mentése során:\n{ex.Message}");
                }
            }
        }

        private void miEredmenylista_Click(object sender, RoutedEventArgs e)
        {
            if (futok.Count == 0)
            {
                MessageBox.Show("Nincs megjeleníthető adat! Először töltsön be egy fájlt.",
                    "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            EredmenylistaWindow eredmenylistaWindow = new EredmenylistaWindow(futok);
            eredmenylistaWindow.ShowDialog();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control && e.Key == Key.O)
            {
                miOpen_Click(sender, e);
                e.Handled = true;
            }
            if (e.Key == Key.Escape)
            {
                Application.Current.Shutdown();
                e.Handled = true;
            }
        }

        private void btnBezar_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}