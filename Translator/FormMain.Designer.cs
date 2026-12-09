namespace Translator
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblKaynakDil  = new System.Windows.Forms.Label();
            this.cmbKaynakDil  = new System.Windows.Forms.ComboBox();
            this.btnTakas      = new System.Windows.Forms.Button();
            this.lblHedefDil   = new System.Windows.Forms.Label();
            this.cmbHedefDil   = new System.Windows.Forms.ComboBox();
            this.lblKaynak     = new System.Windows.Forms.Label();
            this.txtKaynak     = new System.Windows.Forms.RichTextBox();
            this.lblHedef      = new System.Windows.Forms.Label();
            this.txtHedef      = new System.Windows.Forms.RichTextBox();
            this.btnCevir      = new System.Windows.Forms.Button();
            this.btnSeslendir  = new System.Windows.Forms.Button();
            this.btnKopyala    = new System.Windows.Forms.Button();
            this.grpGecmis     = new System.Windows.Forms.GroupBox();
            this.lstGecmis     = new System.Windows.Forms.ListBox();
            this.btnKaydet     = new System.Windows.Forms.Button();
            this.btnTemizle    = new System.Windows.Forms.Button();
            this.pnlStatus     = new System.Windows.Forms.Panel();
            this.lblStatus     = new System.Windows.Forms.Label();
            this.lblStudent    = new System.Windows.Forms.Label();

            this.SuspendLayout();

            // ===== Dil Seçim Alanı =====
            this.lblKaynakDil.Text     = "Kaynak Dil:";
            this.lblKaynakDil.Font     = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKaynakDil.Location = new System.Drawing.Point(16, 16);
            this.lblKaynakDil.Size     = new System.Drawing.Size(90, 22);

            this.cmbKaynakDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKaynakDil.Font          = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbKaynakDil.Location      = new System.Drawing.Point(16, 40);
            this.cmbKaynakDil.Size          = new System.Drawing.Size(360, 28);

            this.btnTakas.Text      = "⇄";
            this.btnTakas.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnTakas.Location  = new System.Drawing.Point(392, 36);
            this.btnTakas.Size      = new System.Drawing.Size(56, 34);
            this.btnTakas.BackColor = System.Drawing.Color.FromArgb(230, 232, 245);
            this.btnTakas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTakas.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.lblHedefDil.Text     = "Hedef Dil:";
            this.lblHedefDil.Font     = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHedefDil.Location = new System.Drawing.Point(464, 16);
            this.lblHedefDil.Size     = new System.Drawing.Size(90, 22);

            this.cmbHedefDil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHedefDil.Font          = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbHedefDil.Location      = new System.Drawing.Point(464, 40);
            this.cmbHedefDil.Size          = new System.Drawing.Size(360, 28);

            // ===== Metin Alanları =====
            this.lblKaynak.Text     = "Çevrilecek Metin:";
            this.lblKaynak.Font     = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKaynak.Location = new System.Drawing.Point(16, 82);
            this.lblKaynak.Size     = new System.Drawing.Size(200, 22);

            this.txtKaynak.Location    = new System.Drawing.Point(16, 108);
            this.txtKaynak.Size        = new System.Drawing.Size(395, 190);
            this.txtKaynak.Font        = new System.Drawing.Font("Segoe UI", 11F);
            this.txtKaynak.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKaynak.Text        = "Merhaba! Bugün nesne tabanlı programlama dersi için çeviri uygulaması geliştiriyorum.";

            this.lblHedef.Text     = "Çeviri Sonucu:";
            this.lblHedef.Font     = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHedef.Location = new System.Drawing.Point(429, 82);
            this.lblHedef.Size     = new System.Drawing.Size(200, 22);

            this.txtHedef.Location    = new System.Drawing.Point(429, 108);
            this.txtHedef.Size        = new System.Drawing.Size(395, 190);
            this.txtHedef.Font        = new System.Drawing.Font("Segoe UI", 11F);
            this.txtHedef.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHedef.ReadOnly    = true;
            this.txtHedef.BackColor   = System.Drawing.Color.FromArgb(248, 249, 253);

            // ===== Eylem Butonları =====
            this.btnCevir.Text      = "🌐 Çevir";
            this.btnCevir.Location  = new System.Drawing.Point(16, 308);
            this.btnCevir.Size      = new System.Drawing.Size(395, 42);
            this.btnCevir.Font      = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCevir.BackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.btnCevir.ForeColor = System.Drawing.Color.White;
            this.btnCevir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCevir.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.btnSeslendir.Text      = "🔊 Seslendir";
            this.btnSeslendir.Location  = new System.Drawing.Point(429, 308);
            this.btnSeslendir.Size      = new System.Drawing.Size(192, 42);
            this.btnSeslendir.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSeslendir.BackColor = System.Drawing.Color.FromArgb(0, 150, 136);
            this.btnSeslendir.ForeColor = System.Drawing.Color.White;
            this.btnSeslendir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeslendir.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.btnKopyala.Text      = "📋 Kopyala";
            this.btnKopyala.Location  = new System.Drawing.Point(632, 308);
            this.btnKopyala.Size      = new System.Drawing.Size(192, 42);
            this.btnKopyala.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.btnKopyala.BackColor = System.Drawing.Color.FromArgb(230, 232, 245);
            this.btnKopyala.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKopyala.Cursor    = System.Windows.Forms.Cursors.Hand;

            // ===== Çeviri Geçmişi =====
            this.grpGecmis.Text     = "Çeviri Geçmişi";
            this.grpGecmis.Font     = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpGecmis.Location = new System.Drawing.Point(16, 362);
            this.grpGecmis.Size     = new System.Drawing.Size(808, 175);

            this.lstGecmis.Location            = new System.Drawing.Point(10, 24);
            this.lstGecmis.Size                = new System.Drawing.Size(788, 105);
            this.lstGecmis.Font                = new System.Drawing.Font("Consolas", 9F);
            this.lstGecmis.BorderStyle         = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstGecmis.HorizontalScrollbar = true;

            this.btnKaydet.Text      = "💾 Geçmişi Kaydet (.txt)";
            this.btnKaydet.Location  = new System.Drawing.Point(10, 134);
            this.btnKaydet.Size      = new System.Drawing.Size(210, 32);
            this.btnKaydet.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.btnTemizle.Text      = "🗑 Temizle";
            this.btnTemizle.Location  = new System.Drawing.Point(230, 134);
            this.btnTemizle.Size      = new System.Drawing.Size(130, 32);
            this.btnTemizle.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTemizle.Cursor    = System.Windows.Forms.Cursors.Hand;

            this.grpGecmis.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lstGecmis, this.btnKaydet, this.btnTemizle
            });

            // ===== Durum Çubuğu =====
            this.pnlStatus.BackColor = System.Drawing.Color.FromArgb(63, 81, 181);
            this.pnlStatus.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatus.Height    = 28;

            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStatus.Location  = new System.Drawing.Point(8, 5);
            this.lblStatus.Size      = new System.Drawing.Size(500, 18);
            this.lblStatus.Text      = "Hazır — MyMemory API (Ücretsiz / Anahtarsız)";

            this.lblStudent.ForeColor = System.Drawing.Color.White;
            this.lblStudent.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStudent.Dock      = System.Windows.Forms.DockStyle.Right;
            this.lblStudent.Width     = 320;
            this.lblStudent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblStudent.Text      = "Meryem Melek Şimşek | 250541017  ";

            this.pnlStatus.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblStatus, this.lblStudent
            });

            // ===== Form =====
            this.ClientSize    = new System.Drawing.Size(840, 578);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblKaynakDil, this.cmbKaynakDil, this.btnTakas,
                this.lblHedefDil, this.cmbHedefDil,
                this.lblKaynak, this.txtKaynak,
                this.lblHedef, this.txtHedef,
                this.btnCevir, this.btnSeslendir, this.btnKopyala,
                this.grpGecmis, this.pnlStatus
            });
            this.Name          = "FormMain";
            this.Text          = "YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması | Meryem Melek Şimşek";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor     = System.Drawing.Color.WhiteSmoke;
            this.MinimumSize   = new System.Drawing.Size(856, 615);

            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label       lblKaynakDil, lblHedefDil, lblKaynak, lblHedef;
        private System.Windows.Forms.ComboBox    cmbKaynakDil, cmbHedefDil;
        private System.Windows.Forms.Button      btnTakas, btnCevir, btnSeslendir, btnKopyala, btnKaydet, btnTemizle;
        private System.Windows.Forms.RichTextBox txtKaynak, txtHedef;
        private System.Windows.Forms.GroupBox    grpGecmis;
        private System.Windows.Forms.ListBox     lstGecmis;
        private System.Windows.Forms.Panel       pnlStatus;
        private System.Windows.Forms.Label       lblStatus, lblStudent;
    }
}
