using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace HeftePlani
{
    public partial class Form1 : Form
    {
        private List<Tapsiriq> tapsiriqlar = new List<Tapsiriq>();
        private readonly XmlSerializer xml = new XmlSerializer(typeof(List<Tapsiriq>));
        private readonly string fayl = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "HeftePlaniBasic", "tapsiriqlar.xml");

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            prioritet.SelectedIndex = 1;
            try
            {
                if (File.Exists(fayl))
                    using (var axin = File.OpenRead(fayl))
                        tapsiriqlar = (List<Tapsiriq>)xml.Deserialize(axin);
            }
            catch (Exception)
            {
                MessageBox.Show("Yadda saxlanmış siyahını açmaq mümkün olmadı.");
                elave.Enabled = deyis.Enabled = sil.Enabled = tamamla.Enabled = false;
            }
            SiyahiniGoster();
        }

        private void SiyahiniGoster()
        {
            var gun = hefte.Value.Date;
            var bazarErtesi = gun.AddDays(-((int)gun.DayOfWeek + 6) % 7);
            var novbetiHefte = bazarErtesi.AddDays(7);
            var soz = axtaris.Text.Trim();
            int say = 0, biten = 0;

            cedvel.Rows.Clear();
            foreach (var t in tapsiriqlar)
            {
                if (t.Tarix < bazarErtesi || t.Tarix >= novbetiHefte)
                    continue;

                say++;
                if (t.Bitib) biten++;
                if (t.Ad.IndexOf(soz, StringComparison.CurrentCultureIgnoreCase) < 0)
                    continue;

                int setir = cedvel.Rows.Add(t.Ad, t.Tarix.ToString("dd.MM.yyyy HH:mm"),
                    t.Prioritet, t.Bitib ? "Bitib" : "Gözləyir");
                cedvel.Rows[setir].Tag = t;
            }
            cedvel.ClearSelection();
            netice.Text = string.Format("{0:dd.MM}–{1:dd.MM}  |  Tamamlanıb: {2}/{3} ({4}%)",
                bazarErtesi, novbetiHefte.AddDays(-1), biten, say, say == 0 ? 0 : biten * 100 / say);
        }

        private Tapsiriq Secilmis()
        {
            if (cedvel.SelectedRows.Count == 0)
                return null;
            return (Tapsiriq)cedvel.SelectedRows[0].Tag;
        }

        private void Cedvel_Click(object sender, DataGridViewCellEventArgs e)
        {
            var t = Secilmis();
            if (e.RowIndex < 0 || t == null) return;

            ad.Text = t.Ad;
            tarix.Value = t.Tarix;
            prioritet.SelectedItem = t.Prioritet;
        }

        private void Saxla()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(fayl));
                using (var axin = File.Create(fayl + ".tmp"))
                    xml.Serialize(axin, tapsiriqlar);

                if (File.Exists(fayl))
                    File.Replace(fayl + ".tmp", fayl, null);
                else
                    File.Move(fayl + ".tmp", fayl);
            }
            catch (Exception)
            {
                MessageBox.Show("Dəyişikliklər fayla yazılmadı.");
            }
            SiyahiniGoster();
        }

        private void Elave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ad.Text))
            {
                MessageBox.Show("Tapşırığın adını yaz.");
                ad.Focus();
                return;
            }

            tapsiriqlar.Add(new Tapsiriq { Ad = ad.Text.Trim(), Tarix = tarix.Value,
                Prioritet = prioritet.Text });
            hefte.Value = tarix.Value.Date;
            ad.Clear();
            Saxla();
        }

        private void Deyis_Click(object sender, EventArgs e)
        {
            var t = Secilmis();
            if (t == null || string.IsNullOrWhiteSpace(ad.Text)) return;

            t.Ad = ad.Text.Trim();
            t.Tarix = tarix.Value;
            t.Prioritet = prioritet.Text;
            hefte.Value = tarix.Value.Date;
            Saxla();
        }

        private void Sil_Click(object sender, EventArgs e)
        {
            var t = Secilmis();
            if (t == null) return;
            if (MessageBox.Show("Tapşırıq silinsin?", "Təsdiq", MessageBoxButtons.YesNo)
                != DialogResult.Yes) return;
            tapsiriqlar.Remove(t);
            ad.Clear();
            Saxla();
        }

        private void Tamamla_Click(object sender, EventArgs e)
        {
            var t = Secilmis();
            if (t == null) return;
            t.Bitib = !t.Bitib;
            Saxla();
        }

        private void Hefte_ValueChanged(object sender, EventArgs e)
        {
            SiyahiniGoster();
        }

        private void Axtaris_TextChanged(object sender, EventArgs e)
        {
            SiyahiniGoster();
        }
    }
}
