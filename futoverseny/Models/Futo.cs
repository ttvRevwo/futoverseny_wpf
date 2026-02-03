using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace futoverseny.Models
{
    public class Futo
    {
        public Futo(int rajtszam, string nev, DateTime szuletesiDatum, string orszag, TimeSpan idoeredmeny)
        {
            Rajtszam = rajtszam;
            Nev = nev;
            SzuletesiDatum = szuletesiDatum;
            Orszag = orszag;
            Idoeredmeny = idoeredmeny;
        }

        public int Rajtszam { get; private set; }
        public string Nev { get; private set; }
        public DateTime SzuletesiDatum { get; private set; }
        public string Orszag { get; private set; }
        public TimeSpan Idoeredmeny { get; private set; }
    }
}
