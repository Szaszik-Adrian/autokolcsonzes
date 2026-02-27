using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
namespace autokolcsonzes
{
     class Program
    {
        static void Main(string[] args)
        {
            string path = "kolcsonzesek.csv";

            try
            {
                string[] sorok = File.ReadAllLines(path);

                int kolcsonzesDb = sorok.Length - 1;
                Console.WriteLine("Kölcsönzések száma: " + kolcsonzesDb);

                double maxOsszeg = 0;
                string legdragabb = "";

                double osszBevetel = 0;
                double osszNap = 0;

                int dec2025 = 0;

                for (int i = 1; i < sorok.Length; i++)
                {
                    string[] adat = sorok[i].Replace("\"","").Split(';');

                    string ugyfel = adat[1];
                    string marka = adat[3];
                    string modell = adat[4];

                    double napiDij = double.Parse(adat[5].Trim());

                    DateTime mettol = DateTime.ParseExact(adat[6], "yyyy-MM-dd", null);
                    DateTime meddig = DateTime.ParseExact(adat[7], "yyyy-MM-dd", null);

                    double napok = (meddig - mettol).TotalDays;
                    if (napok < 1) napok = 1;

                    double fizetendo = napiDij * napok;

                    osszBevetel += fizetendo;
                    osszNap += napok;

                    if (fizetendo > maxOsszeg)
                    {
                        maxOsszeg = fizetendo;
                        legdragabb = ugyfel + " - " + marka + " " + modell;
                    }

                    if (mettol.Year == 2025 && mettol.Month == 12)
                    {
                        dec2025++;
                    }
                }

                Console.WriteLine("Legdrágább kölcsönzés: " + legdragabb + " (" + maxOsszeg + " Ft)");
                Console.WriteLine("Átlagos időtartam: " + (osszNap / kolcsonzesDb) + " nap");
                Console.WriteLine("Összes bevétel: " + osszBevetel + " Ft");
                Console.WriteLine("2025 decemberi kölcsönzések: " + dec2025);

                // Ügyfél keresés
                Console.WriteLine();
                Console.Write("Adj meg egy ügyfél nevet: ");
                string keresett = Console.ReadLine();

                string ujFajl = keresett + "_kolcsonzesei.csv";
                StreamWriter sw = new StreamWriter(ujFajl);

                sw.WriteLine("automarka;automodell;mettol;meddig;fizetendo");

                for (int i = 1; i < sorok.Length; i++)
                {
                    string[] adat = sorok[i].Split(';');

                    if (adat[1] == keresett)
                    {
                        double napiDij = Convert.ToDouble(adat[5]);
                        DateTime mettol = Convert.ToDateTime(adat[6]);
                        DateTime meddig = Convert.ToDateTime(adat[7]);

                        double napok = (meddig - mettol).TotalDays;
                        if (napok < 1) napok = 1;

                        double fizetendo = napiDij * napok;

                        Console.WriteLine(adat[3] + " " + adat[4] + " - " + fizetendo + " Ft");

                        sw.WriteLine(adat[3] + ";" + adat[4] + ";" + mettol + ";" + meddig + ";" + fizetendo);
                    }
                }

                sw.Close();

                Console.WriteLine("Mentve: " + ujFajl);
            }
            catch (Exception hiba)
            {
                Console.WriteLine("Hiba történt!");
                Console.WriteLine(hiba.Message);
            }

            Console.ReadKey();
        }
    }
}
