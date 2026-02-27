using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace autokolcsonzes
{
    public class Kolcsonzes
    {
        public int KolcsonzesSzama { get; set; }
        public string Ugyfel { get; set; }
        public string Rendszam { get; set; }
        public string AutoMarka { get; set; }
        public string AutoModell { get; set; }
        public int NapiDij { get; set; }
        public DateTime Mettol { get; set; }
        public DateTime Meddig { get; set; }

        public int Napok
        {
            get
            {
                int nap = (int)(Meddig.Date - Mettol.Date).TotalDays;
                if (nap < 1) nap = 1; // vizsgás megoldás: minimum 1 nap
                return nap;
            }
        }

        public int Fizetendo => NapiDij * Napok;

        public override string ToString()
        {
            return $"{KolcsonzesSzama};{Ugyfel};{Rendszam};{AutoMarka};{AutoModell};{NapiDij};{Mettol:yyyy.MM.dd};{Meddig:yyyy.MM.dd}";
        }

        public static bool TryParse(string line, out Kolcsonzes k)
        {
            k = null;
            if (string.IsNullOrWhiteSpace(line)) return false;

            string[] p = line.Split(';');
            if (p.Length < 8) return false;

            // Biztosabb parse (HU kultúra, többféle dátumformátum)
            var hu = CultureInfo.GetCultureInfo("hu-HU");
            string[] dateFormats =
            {
                "yyyy.MM.dd", "yyyy-MM-dd", "yyyy/MM/dd",
                "yyyy.MM.dd HH:mm:ss", "yyyy-MM-dd HH:mm:ss",
                "M/d/yyyy", "MM/dd/yyyy",
                "dd.MM.yyyy", "dd-MM-yyyy"
            };

            if (!int.TryParse(p[0].Trim(), out int szam)) return false;

            string ugyfel = p[1].Trim();
            string rendszam = p[2].Trim();
            string marka = p[3].Trim();
            string modell = p[4].Trim();

            if (!int.TryParse(p[5].Trim(), out int napiDij)) return false;

            if (!DateTime.TryParseExact(p[6].Trim(), dateFormats, hu, DateTimeStyles.None, out DateTime mettol)
                && !DateTime.TryParse(p[6].Trim(), hu, DateTimeStyles.None, out mettol))
                return false;

            if (!DateTime.TryParseExact(p[7].Trim(), dateFormats, hu, DateTimeStyles.None, out DateTime meddig)
                && !DateTime.TryParse(p[7].Trim(), hu, DateTimeStyles.None, out meddig))
                return false;

            k = new Kolcsonzes
            {
                KolcsonzesSzama = szam,
                Ugyfel = ugyfel,
                Rendszam = rendszam,
                AutoMarka = marka,
                AutoModell = modell,
                NapiDij = napiDij,
                Mettol = mettol,
                Meddig = meddig
            };

            return true;
        }
    }
}
