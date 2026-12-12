using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Translator.Core;

namespace Translator
{
    public partial class Form1 : Form
    {
        private readonly ITranslationService service;
        private CancellationTokenSource pending;
        private bool closingRequested;
        private double signatureAngle;
        private TranslationResult current;
        private readonly TranslationHistory history = new TranslationHistory();

        public Form1() : this(new CeviriServisi()) { }
        public Form1(ITranslationService service)
        {
            this.service = service ?? throw new ArgumentNullException(nameof(service));
            InitializeComponent();
            DoubleBuffered = true;
            foreach (Language language in Language.All) { cmbKaynak.Items.Add(language); cmbHedef.Items.Add(language); }
            cmbKaynak.SelectedIndex = 1;
            cmbHedef.SelectedIndex = 0;
            txtKaynak.TextChanged += delegate { InvalidateResult(); UpdateByteCount(); };
            cmbKaynak.SelectedIndexChanged += delegate { InvalidateResult(); };
            cmbHedef.SelectedIndexChanged += delegate { InvalidateResult(); };
            btnCevir.Click += async delegate { await TranslateAsync(); };
            btnIptal.Click += delegate { if (pending != null) { pending.Cancel(); SetStatus("İstek iptal ediliyor…", Color.SlateGray); } };
            btnDegistir.Click += delegate
            {
                string text = current?.Text ?? txtKaynak.Text;
                int source = cmbKaynak.SelectedIndex;
                cmbKaynak.SelectedIndex = cmbHedef.SelectedIndex;
                cmbHedef.SelectedIndex = source;
                txtKaynak.Text = text;
                InvalidateResult();
            };
            btnTemizle.Click += delegate { txtKaynak.Clear(); InvalidateResult(); txtKaynak.Focus(); };
            btnKopyala.Click += delegate
            {
                try { if (!string.IsNullOrEmpty(txtSonuc.Text)) { Clipboard.SetText(txtSonuc.Text); SetStatus("Çeviri panoya kopyalandı.", Color.ForestGreen); } }
                catch (ExternalException) { SetStatus("Panoya erişilemedi. Tekrar deneyin.", Color.Firebrick); }
            };
            btnKaydet.Click += delegate { SaveHistory(); };
            lvGecmis.DoubleClick += delegate
            {
                if (pending != null || lvGecmis.SelectedItems.Count != 1) return;
                var result = lvGecmis.SelectedItems[0].Tag as TranslationResult;
                if (result == null) return;
                cmbKaynak.SelectedItem = result.Request.Source;
                cmbHedef.SelectedItem = result.Request.Target;
                txtKaynak.Text = result.Request.Text;
                current = result;
                txtSonuc.Text = result.Text;
                SetStatus("Geçmiş kaydı gösteriliyor · Yeni API isteği gönderilmedi.", Color.ForestGreen);
                UpdateControls();
            };
            tmrImza.Tick += SignatureTick;
            Load += delegate { tmrImza.Start(); txtKaynak.Focus(); };
            FormClosing += delegate(object sender, FormClosingEventArgs e)
            {
                if (pending != null) { closingRequested = true; pending.Cancel(); e.Cancel = true; return; }
                tmrImza.Stop();
                service.Dispose();
            };
            UpdateControls();
        }

        private async Task TranslateAsync()
        {
            if (pending != null) return;
            TranslationRequest request;
            try { request = new TranslationRequest(txtKaynak.Text, (cmbKaynak.SelectedItem as Language)?.Code, (cmbHedef.SelectedItem as Language)?.Code); }
            catch (ArgumentException error) { SetStatus(error.Message, Color.Firebrick); return; }
            current = null;
            txtSonuc.Clear();
            pending = new CancellationTokenSource();
            UpdateControls();
            SetStatus("Çeviri bekleniyor… İstersen isteği iptal edebilirsin.", Color.DarkGoldenrod);
            try
            {
                TranslationResult result = await service.TranslateAsync(request, pending.Token);
                if (closingRequested) return;
                current = result;
                txtSonuc.Text = result.Text;
                history.Add(result);
                RefreshHistory();
                SetStatus("Çeviri tamamlandı · " + result.CreatedAt.ToString("HH:mm:ss"), Color.ForestGreen);
            }
            catch (OperationCanceledException) { if (!closingRequested) SetStatus("Çeviri iptal edildi.", Color.SlateGray); }
            catch (TranslationException error) { if (!closingRequested) SetStatus(error.Message, Color.Firebrick); }
            finally
            {
                pending.Dispose();
                pending = null;
                if (closingRequested) Close();
                else { UpdateControls(); txtKaynak.Focus(); }
            }
        }

        private void InvalidateResult()
        {
            current = null;
            txtSonuc.Clear();
            SetStatus("Hazır · Metin yazıp Çevir düğmesine basın.", Color.ForestGreen);
            UpdateControls();
        }
        private void UpdateByteCount()
        {
            int count = Encoding.UTF8.GetByteCount(txtKaynak.Text.Trim());
            lblBayt.Text = count + " / 500 UTF-8 bayt";
            lblBayt.ForeColor = count > TranslationRequest.MaximumUtf8Bytes ? Color.Firebrick : Color.SlateGray;
        }
        private void SetStatus(string text, Color color) { lblDurum.Text = text; lblDurum.ForeColor = color; }
        private void UpdateControls()
        {
            bool busy = pending != null;
            cmbKaynak.Enabled = cmbHedef.Enabled = btnDegistir.Enabled = btnCevir.Enabled = btnTemizle.Enabled = !busy;
            txtKaynak.ReadOnly = busy;
            btnIptal.Enabled = busy;
            btnKopyala.Enabled = !busy && current != null;
            btnKaydet.Enabled = !busy && history.Snapshot.Count > 0;
            lvGecmis.Enabled = !busy;
            progress.Visible = busy;
            foreach (Button button in new[] { btnDegistir, btnCevir, btnIptal, btnKopyala, btnTemizle, btnKaydet })
            {
                button.BackColor = button.Enabled ? Color.MidnightBlue : Color.Gainsboro;
                button.ForeColor = button.Enabled ? Color.White : Color.DimGray;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Enter)) { btnCevir.PerformClick(); return true; }
            if (keyData == Keys.Escape && pending != null) { btnIptal.PerformClick(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void SignatureTick(object sender, EventArgs e)
        {
            const double turn = 2 * Math.PI;
            signatureAngle = (signatureAngle + 0.035) % turn;
            Color color = Color.FromArgb(Channel(signatureAngle), Channel(signatureAngle + turn / 3), Channel(signatureAngle + 2 * turn / 3));
            lblGitHub.ForeColor = lblImza.ForeColor = color;
        }
        private static int Channel(double angle) { return (int)Math.Round(95 + 55 * Math.Sin(angle)); }

        private void RefreshHistory()
        {
            lvGecmis.BeginUpdate();
            lvGecmis.Items.Clear();
            foreach (TranslationResult item in history.Snapshot)
                lvGecmis.Items.Add(new ListViewItem(new[] { item.CreatedAt.ToString("HH:mm:ss"),
                    item.Request.Source.Name + " → " + item.Request.Target.Name,
                    item.Request.Text.Replace("\r", " ").Replace("\n", " "), item.Text.Replace("\r", " ").Replace("\n", " ") }) { Tag = item });
            lvGecmis.EndUpdate();
            lblGecmis.Text = "Bu oturumun geçmişi · " + history.Snapshot.Count + " kayıt · Açmak için çift tıkla";
        }
        private void SaveHistory()
        {
            using (var dialog = new SaveFileDialog { Title = "Çeviri geçmişini kaydet", Filter = "Metin dosyası (*.txt)|*.txt", DefaultExt = "txt", AddExtension = true, FileName = "ceviri-gecmisi.txt" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try { history.Save(dialog.FileName); SetStatus("Çeviri geçmişi TXT dosyasına kaydedildi.", Color.ForestGreen); }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException || error is NotSupportedException)
                { SetStatus("Geçmiş kaydedilemedi. Başka bir konum seçip tekrar deneyin.", Color.Firebrick); }
            }
        }
    }
}
