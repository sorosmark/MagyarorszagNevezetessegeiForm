using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MagyarorszagNevezetessegeiForm
{
    public partial class Form1 : Form
    {
        public static List<Nevezetesseg> lista = new List<Nevezetesseg>();

        public Form1()
        {
            InitializeComponent();
            kep_pcb.SizeMode = PictureBoxSizeMode.Zoom;
            kep_pcb.BackColor = Color.White;

            // ListBox beállításai a többsoros szöveghez
            leiras_lb.HorizontalScrollbar = false; // Nincs vízszintes görgetés
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists("nevezetessegek.txt"))
                {
                    MessageBox.Show("A nevezetessegek.txt fájl nem található!", "Hiba",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string[] sorok = File.ReadAllLines("nevezetessegek.txt", System.Text.Encoding.UTF8);

                foreach (string sor in sorok)
                {
                    lista.Add(new Nevezetesseg(sor));
                }

                foreach (var hely in lista)
                {
                    helyszinek_lb.Items.Add(hely.Nev);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba a fájl betöltésekor: {ex.Message}", "Hiba",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void szuro_cmb_SelectedIndexChanged(object sender, EventArgs e)
        {
            helyszinek_lb.Items.Clear();

            switch (szuro_cmb.SelectedIndex)
            {
                case 0:
                    var rendezett = lista.OrderBy(x => x.Nev);
                    foreach (var hely in rendezett)
                    {
                        helyszinek_lb.Items.Add(hely.Nev);
                    }
                    break;

                case 1:
                    rendezett = lista.OrderBy(x => x.Helyszin);
                    foreach (var hely in rendezett)
                    {
                        helyszinek_lb.Items.Add($"{hely.Nev} ({hely.Helyszin})");
                    }
                    break;

                case 2:
                    rendezett = lista.OrderBy(x => x.TurizmusTipus);
                    foreach (var hely in rendezett)
                    {
                        helyszinek_lb.Items.Add($"{hely.Nev} ({hely.TurizmusTipus})");
                    }
                    break;
            }
        }

        private void helyszinek_lb_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (helyszinek_lb.SelectedItem == null) return;

            string kivalasztott = helyszinek_lb.SelectedItem.ToString();

            if (szuro_cmb.SelectedIndex == 1 || szuro_cmb.SelectedIndex == 2)
            {
                int zarojelIndex = kivalasztott.IndexOf('(');
                if (zarojelIndex > 0)
                {
                    kivalasztott = kivalasztott.Substring(0, zarojelIndex).Trim();
                }
            }

            Nevezetesseg talalat = lista.FirstOrDefault(x => x.Nev == kivalasztott);

            if (talalat != null)
            {
                nevek_lbl.Text = talalat.Nev;
                helyszin_lbl.Text = talalat.Helyszin;
                turizmustipus_lb.Text = talalat.TurizmusTipus;

                // LEÍRÁS megjelenítése ListBox-ban, többsorosként
                leiras_lb.Items.Clear(); // Töröljük a régi tartalmat

                if (!string.IsNullOrEmpty(talalat.Leiras))
                {
                    // A leírást szétdaraboljuk sorokra
                    string leiras = talalat.Leiras;
                    int maxKarakterPerSor = 80; // Mennyi karakter fér egy sorba

                    // Szavakra bontjuk
                    string[] szavak = leiras.Split(' ');
                    string sor = "";

                    foreach (string szo in szavak)
                    {
                        // Ha a sor + új szó túllépné a limitet, új sor
                        if ((sor + " " + szo).Length > maxKarakterPerSor && sor.Length > 0)
                        {
                            leiras_lb.Items.Add(sor);
                            sor = szo;
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(sor))
                                sor = szo;
                            else
                                sor += " " + szo;
                        }
                    }

                    // Az utolsó sort is hozzáadjuk
                    if (!string.IsNullOrEmpty(sor))
                        leiras_lb.Items.Add(sor);
                }
                else
                {
                    leiras_lb.Items.Add("Nincs leírás");
                }

                try
                {
                    string kepUtvonal = talalat.KepFajlNev;

                    if (!Path.IsPathRooted(kepUtvonal))
                    {
                        string teljesUtvonal1 = Path.Combine(Application.StartupPath, kepUtvonal);
                        string teljesUtvonal2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, kepUtvonal);
                        string csakFajlnev = Path.GetFileName(kepUtvonal);
                        string csakFajlUtvonal = Path.Combine(Application.StartupPath, csakFajlnev);

                        if (File.Exists(teljesUtvonal1))
                        {
                            kepUtvonal = teljesUtvonal1;
                        }
                        else if (File.Exists(teljesUtvonal2))
                        {
                            kepUtvonal = teljesUtvonal2;
                        }
                        else if (File.Exists(csakFajlUtvonal))
                        {
                            kepUtvonal = csakFajlUtvonal;
                        }
                        else if (!File.Exists(kepUtvonal))
                        {
                            kepUtvonal = null;
                        }
                    }

                    if (kepUtvonal != null && File.Exists(kepUtvonal))
                    {
                        if (kep_pcb.Image != null)
                        {
                            kep_pcb.Image.Dispose();
                            kep_pcb.Image = null;
                        }

                        using (var tempImage = Image.FromFile(kepUtvonal))
                        {
                            kep_pcb.Image = new Bitmap(tempImage);
                        }
                    }
                    else
                    {
                        kep_pcb.Image = null;
                    }
                }
                catch (Exception)
                {
                    kep_pcb.Image = null;
                }
            }
        }

        private void kereses_tb_TextChanged(object sender, EventArgs e)
        {
            string keresoSzo = kereses_tb.Text.ToLower();

            if (string.IsNullOrEmpty(keresoSzo))
            {
                szuro_cmb_SelectedIndexChanged(null, null);
                return;
            }

            helyszinek_lb.Items.Clear();

            switch (szuro_cmb.SelectedIndex)
            {
                case 0:
                default:
                    var talalatok = lista.Where(x => x.Nev.ToLower().Contains(keresoSzo));
                    foreach (var hely in talalatok)
                    {
                        helyszinek_lb.Items.Add(hely.Nev);
                    }
                    break;

                case 1:
                    talalatok = lista.Where(x => x.Helyszin.ToLower().Contains(keresoSzo));
                    foreach (var hely in talalatok)
                    {
                        helyszinek_lb.Items.Add($"{hely.Nev} ({hely.Helyszin})");
                    }
                    break;

                case 2:
                    talalatok = lista.Where(x => x.TurizmusTipus.ToLower().Contains(keresoSzo));
                    foreach (var hely in talalatok)
                    {
                        helyszinek_lb.Items.Add($"{hely.Nev} ({hely.TurizmusTipus})");
                    }
                    break;
            }
        }

        public class Nevezetesseg
        {
            public string Nev { get; set; }
            public string Leiras { get; set; }
            public string Helyszin { get; set; }
            public string TurizmusTipus { get; set; }
            public string KepFajlNev { get; set; }

            public Nevezetesseg(string sor)
            {
                string[] reszek = sor.Split(';');

                if (reszek.Length >= 5)
                {
                    Nev = reszek[0].Trim();
                    Leiras = reszek[1].Trim();
                    Helyszin = reszek[2].Trim();
                    TurizmusTipus = reszek[3].Trim();
                    KepFajlNev = reszek[4].Trim();
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (kep_pcb.Image != null)
            {
                kep_pcb.Image.Dispose();
                kep_pcb.Image = null;
            }
        }
    }
}