using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace autokolcsonzés_gui
{
    public partial class Form1 : Form
    {
        private const string CsvPath = "kolcsonzesek.csv";

        private List<Kolcsonzes> kolcsonzesek = new List<Kolcsonzes>();
        private BindingList<Kolcsonzes> gridData = new BindingList<Kolcsonzes>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                string keres = txtFilterUgyfel.Text.Trim().ToLower();

                if (keres == "")
                {
                    BindGrid(kolcsonzesek);
                    return;
                }

                List<Kolcsonzes> szurt = new List<Kolcsonzes>();
                for (int i = 0; i < kolcsonzesek.Count; i++)
                {
                    if (kolcsonzesek[i].Ugyfel.ToLower().Contains(keres))
                        szurt.Add(kolcsonzesek[i]);
                }

                BindGrid(szurt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtMarka_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // DateTimePicker fix formátum
                dtpMettol.Format = DateTimePickerFormat.Custom;
                dtpMettol.CustomFormat = "yyyy.MM.dd";
                dtpMeddig.Format = DateTimePickerFormat.Custom;
                dtpMeddig.CustomFormat = "yyyy.MM.dd";

                LoadCsv();
                BindGrid(kolcsonzesek);
                RefreshStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadCsv()
        {
            kolcsonzesek.Clear();

            if (!File.Exists(CsvPath))
                throw new FileNotFoundException("Nem található a CSV: " + CsvPath);

            string[] lines = File.ReadAllLines(CsvPath);

            // 0. sor fejléc
            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (line == "") continue;

                kolcsonzesek.Add(Kolcsonzes.FromCsv(line));
            }
        }
        private void SaveCsv()
        {
            // újraírjuk a fájlt fejléc + adatok
            List<string> outLines = new List<string>();
            outLines.Add("\"kolcsonzes_szama\";\"ugyfel\";\"rendszam\";\"automarka\";\"automodell\";\"napi_dij\";\"mettol\";\"meddig\"");

            foreach (var k in kolcsonzesek)
                outLines.Add(k.ToCsvLine());

            File.WriteAllLines(CsvPath, outLines);
        }
        private void BindGrid(List<Kolcsonzes> list)
        {
            gridData = new BindingList<Kolcsonzes>(list);
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = gridData;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string ugyfel = txtUgyfel.Text.Trim();
                string rendszam = txtRendszam.Text.Trim();
                string marka = txtMarka.Text.Trim();
                string modell = txtModell.Text.Trim();
                int napiDij = (int)numNapiDij.Value;

                DateTime mettol = dtpMettol.Value.Date;
                DateTime meddig = dtpMeddig.Value.Date;

                if (ugyfel == "" || rendszam == "" || marka == "" || modell == "")
                {
                    MessageBox.Show("Minden szöveges mezőt tölts ki!", "Hiba");
                    return;
                }

                if (meddig < mettol)
                {
                    MessageBox.Show("A 'meddig' nem lehet korábbi mint a 'mettol'!", "Hiba");
                    return;
                }

                int nextId = GetNextKolcsonzesSzama();

                Kolcsonzes uj = new Kolcsonzes
                {
                    KolcsonzesSzama = nextId,
                    Ugyfel = ugyfel,
                    Rendszam = rendszam,
                    Automarka = marka,
                    Automodell = modell,
                    NapiDij = napiDij,
                    Mettol = mettol,
                    Meddig = meddig
                };

                kolcsonzesek.Add(uj);
                SaveCsv();

                // frissítések
                BindGrid(kolcsonzesek);
                RefreshStats();

                MessageBox.Show("Sikeresen hozzáadva!", "OK");

                // mezők ürítése
                txtRendszam.Clear();
                txtMarka.Clear();
                txtModell.Clear();
                // txtUgyfel maradhat, ha sokat visz fel ugyanazzal
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int GetNextKolcsonzesSzama()
        {
            int max = 0;
            for (int i = 0; i < kolcsonzesek.Count; i++)
            {
                if (kolcsonzesek[i].KolcsonzesSzama > max)
                    max = kolcsonzesek[i].KolcsonzesSzama;
            }
            return max + 1;
        }
        private void btnFilterReset_Click(object sender, EventArgs e)
        {
            txtFilterUgyfel.Clear();
            BindGrid(kolcsonzesek);
        }

        private void mnuKszam_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Kölcsönzések száma: " + kolcsonzesek.Count, "Infó");
        }

        private void mnuLegdragabb_Click(object sender, EventArgs e)
        {
            if (kolcsonzesek.Count == 0) return;

            Kolcsonzes max = kolcsonzesek[0];
            for (int i = 1; i < kolcsonzesek.Count; i++)
            {
                if (kolcsonzesek[i].Fizetendo > max.Fizetendo)
                    max = kolcsonzesek[i];
            }

            MessageBox.Show(
                $"Ügyfél: {max.Ugyfel}\nAutó: {max.Automarka} {max.Automodell}\nFizetendő: {max.Fizetendo} Ft",
                "Legdrágább kölcsönzés");
        }

        private void mnuLegnepszerubb_Click(object sender, EventArgs e)
        {
            if (kolcsonzesek.Count == 0) return;

            // marka -> db (LINQ nélkül)
            List<string> markak = new List<string>();
            List<int> db = new List<int>();

            for (int i = 0; i < kolcsonzesek.Count; i++)
            {
                string m = kolcsonzesek[i].Automarka;
                int idx = markak.IndexOf(m);
                if (idx == -1)
                {
                    markak.Add(m);
                    db.Add(1);
                }
                else db[idx]++;
            }

            string top = markak[0];
            int topDb = db[0];
            for (int i = 1; i < markak.Count; i++)
            {
                if (db[i] > topDb)
                {
                    topDb = db[i];
                    top = markak[i];
                }
            }

            MessageBox.Show($"Legnépszerűbb márka: {top} ({topDb} db)", "Eredmény");
        }

        private void mnuStatisztikaFrissit_Click(object sender, EventArgs e)
        {
            RefreshStats();
            MessageBox.Show("Statisztika frissítve.", "OK");
        }
        private void RefreshStats()
        {
            lblKszam.Text = "Kölcsönzések: " + kolcsonzesek.Count;

            if (kolcsonzesek.Count == 0)
            {
                lblAtlagIdo.Text = "Átlag idő: -";
                lblOsszBevetel.Text = "Összes díj: -";
                lblDec2025.Text = "2025 dec: -";
                lblLegnepszerubbMarka.Text = "Top márka: -";
                return;
            }

            double osszNap = 0;
            int osszBev = 0;
            int dec2025 = 0;

            // márka top
            List<string> markak = new List<string>();
            List<int> db = new List<int>();

            for (int i = 0; i < kolcsonzesek.Count; i++)
            {
                osszNap += kolcsonzesek[i].Napok;
                osszBev += kolcsonzesek[i].Fizetendo;

                if (kolcsonzesek[i].Mettol.Year == 2025 && kolcsonzesek[i].Mettol.Month == 12)
                    dec2025++;

                string m = kolcsonzesek[i].Automarka;
                int idx = markak.IndexOf(m);
                if (idx == -1)
                {
                    markak.Add(m);
                    db.Add(1);
                }
                else db[idx]++;
            }

            string top = markak[0];
            int topDb = db[0];
            for (int i = 1; i < markak.Count; i++)
            {
                if (db[i] > topDb)
                {
                    topDb = db[i];
                    top = markak[i];
                }
            }

            lblAtlagIdo.Text = "Átlag idő: " + (osszNap / kolcsonzesek.Count).ToString("0.00") + " nap";
            lblOsszBevetel.Text = "Összes díj: " + osszBev + " Ft";
            lblDec2025.Text = "2025 december: " + dec2025 + " db";
            lblLegnepszerubbMarka.Text = "Top márka: " + top + " (" + topDb + " db)";
        }
    }
}
