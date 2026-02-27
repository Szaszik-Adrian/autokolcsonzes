using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace autokolcsonzés_gui
{
    public class Kolcsonzes
    {
        public int KolcsonzesSzama { get; set; }
        public string Ugyfel { get; set; }
        public string Rendszam { get; set; }
        public string Automarka { get; set; }
        public string Automodell { get; set; }
        public int NapiDij { get; set; }
        public DateTime Mettol { get; set; }
        public DateTime Meddig { get; set; }

        public int Napok
        {
            get
            {
                int n = (int)(Meddig.Date - Mettol.Date).TotalDays;
                if (n < 1) n = 1;
                return n;
            }
        }

        public int Fizetendo => NapiDij * Napok;

        // mentéshez is idézőjelezzük, hogy ugyanolyan legyen mint a fájl
        public string ToCsvLine()
        {
            return $"\"{KolcsonzesSzama}\";\"{Ugyfel}\";\"{Rendszam}\";\"{Automarka}\";\"{Automodell}\";\"{NapiDij}\";\"{Mettol:yyyy-MM-dd}\";\"{Meddig:yyyy-MM-dd}\"";
        }

        private static string Clean(string s)
        {
            return s.Trim().Trim('"');
        }

        public static Kolcsonzes FromCsv(string line)
        {
            string[] p = line.Split(';');

            // idézőjelek leszedése
            string szamTxt = Clean(p[0]);
            string ugyfel = Clean(p[1]);
            string rendszam = Clean(p[2]);
            string marka = Clean(p[3]);
            string modell = Clean(p[4]);
            string napiTxt = Clean(p[5]);
            string mettolTxt = Clean(p[6]);
            string meddigTxt = Clean(p[7]);

            // dátum lehet yyyy-MM-dd vagy yyyy.MM.dd (biztos ami biztos)
            string[] df = { "yyyy-MM-dd", "yyyy.MM.dd" };

            return new Kolcsonzes
            {
                KolcsonzesSzama = int.Parse(szamTxt),
                Ugyfel = ugyfel,
                Rendszam = rendszam,
                Automarka = marka,
                Automodell = modell,
                NapiDij = int.Parse(napiTxt),
                Mettol = DateTime.ParseExact(mettolTxt, df, CultureInfo.InvariantCulture, DateTimeStyles.None),
                Meddig = DateTime.ParseExact(meddigTxt, df, CultureInfo.InvariantCulture, DateTimeStyles.None)
            };
        }
    }
}
