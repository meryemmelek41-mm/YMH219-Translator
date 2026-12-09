using System;
using System.Collections.Generic;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace Translator
{
    public partial class FormMain : Form
    {
        private readonly CeviriServisi _servis;
        private readonly SpeechSynthesizer _tts;
        private readonly List<CeviriSonucuModel> _gecmis = new();

        public FormMain()
        {
            InitializeComponent();
            _servis = new CeviriServisi();
            _tts    = new SpeechSynthesizer();

            _servis.OnDurumDegisti += (msg) => SafeInvoke(() => lblStatus.Text = msg);
            _servis.OnHata         += (msg) => SafeInvoke(() =>
            {
                lblStatus.Text = "⚠ " + msg;
                MessageBox.Show(msg, "Çeviri Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            });

            DilleriYukle();
            WireEvents();
        }

        private void DilleriYukle()
        {
            var diller = CeviriServisi.HazirDilleriGetir();
            foreach (var d in diller)
            {
                cmbKaynakDil.Items.Add(d);
                cmbHedefDil.Items.Add(d);
            }

            if (cmbKaynakDil.Items.Count > 0) cmbKaynakDil.SelectedIndex = 0; // Türkçe
            if (cmbHedefDil.Items.Count > 1)  cmbHedefDil.SelectedIndex  = 1; // İngilizce
        }

        private void WireEvents()
        {
            btnCevir.Click     += async (s, e) => await CevirAsync();
            btnTakas.Click     += BtnTakas_Click;
            btnSeslendir.Click += BtnSeslendir_Click;
            btnKopyala.Click   += BtnKopyala_Click;
            btnKaydet.Click    += BtnKaydet_Click;
            btnTemizle.Click   += (s, e) =>
            {
                _gecmis.Clear();
                lstGecmis.Items.Clear();
                lblStatus.Text = "Çeviri geçmişi temizlendi.";
            };
            lstGecmis.SelectedIndexChanged += LstGecmis_SelectedIndexChanged;

            this.FormClosing += (s, e) =>
            {
                _servis.Dispose();
                _tts.Dispose();
            };
        }

        // ==================== Asenkron Çeviri ====================

        private async System.Threading.Tasks.Task CevirAsync()
        {
            if (cmbKaynakDil.SelectedItem is not DilSecenegi kaynak ||
                cmbHedefDil.SelectedItem is not DilSecenegi hedef)
                return;

            btnCevir.Enabled = false;
            btnCevir.Text    = "⏳ Çevriliyor...";

            try
            {
                var sonuc = await _servis.CevirAsync(txtKaynak.Text, kaynak.Kod, hedef.Kod);
                if (sonuc != null)
                {
                    txtHedef.Text = sonuc.CevrilenMetin;
                    _gecmis.Insert(0, sonuc);
                    lstGecmis.Items.Insert(0, sonuc.GetOzet());
                }
            }
            finally
            {
                btnCevir.Enabled = true;
                btnCevir.Text    = "🌐 Çevir";
            }
        }

        // ==================== Eylemler ====================

        private void BtnTakas_Click(object? sender, EventArgs e)
        {
            int kIdx = cmbKaynakDil.SelectedIndex;
            int hIdx = cmbHedefDil.SelectedIndex;
            cmbKaynakDil.SelectedIndex = hIdx;
            cmbHedefDil.SelectedIndex  = kIdx;

            if (!string.IsNullOrWhiteSpace(txtHedef.Text))
            {
                string temp = txtKaynak.Text;
                txtKaynak.Text = txtHedef.Text;
                txtHedef.Text  = temp;
            }
        }

        private void BtnSeslendir_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHedef.Text))
            {
                MessageBox.Show("Seslendirilecek çeviri metni yok.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _tts.SpeakAsyncCancelAll();
                _tts.SpeakAsync(txtHedef.Text);
                lblStatus.Text = "🔊 Çeviri seslendiriliyor...";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Seslendirme hatası: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKopyala_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtHedef.Text))
            {
                Clipboard.SetText(txtHedef.Text);
                lblStatus.Text = "📋 Çeviri panoya kopyalandı.";
            }
        }

        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            if (_gecmis.Count == 0)
            {
                MessageBox.Show("Kaydedilecek çeviri geçmişi bulunmuyor.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dlg = new SaveFileDialog
            {
                Filter   = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmmss}.txt",
                Title    = "Çeviri Geçmişini Kaydet"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _servis.GecmisiKaydet(_gecmis, dlg.FileName);
            }
        }

        private void LstGecmis_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int idx = lstGecmis.SelectedIndex;
            if (idx >= 0 && idx < _gecmis.Count)
            {
                var secili = _gecmis[idx];
                txtKaynak.Text = secili.KaynakMetin;
                txtHedef.Text  = secili.CevrilenMetin;
            }
        }

        private void SafeInvoke(Action action)
        {
            if (InvokeRequired) Invoke(action);
            else action();
        }
    }
}
