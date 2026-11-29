using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        TextToSpeechService tts;
        SpeechToTextService stt = new SpeechToTextService();
        string modelPath = Path.Combine(Application.StartupPath, "model");

        System.Windows.Forms.Timer statusTimer = new System.Windows.Forms.Timer();

        Label lblStatus = new Label();

        GroupBox grpTts = new GroupBox();
        RichTextBox txtTts = new RichTextBox();
        Button btnSpeak = new Button();
        Button btnPause = new Button();
        Button btnStopSpeak = new Button();
        Button btnClearTts = new Button();

        GroupBox grpStt = new GroupBox();
        Button btnListen = new Button();
        Button btnStopListen = new Button();
        Button btnClearStt = new Button();
        RichTextBox txtStt = new RichTextBox();

        public Form1()
        {
            InitializeComponent();

            this.Text = "YMH219 - Speech-to-Text / Text-to-Speech";
            this.ClientSize = new Size(700, 500);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10);

            CreateControls();

            try
            {
                tts = new TextToSpeechService();
            }
            catch (Exception ex)
            {
                ShowError("Ses çıkışı bulunamadı, metin okuma kullanılamaz.\n\n" + ex.Message);
            }

            stt.TextRecognized += Stt_TextRecognized;

            statusTimer.Interval = 200;
            statusTimer.Tick += statusTimer_Tick;
            statusTimer.Start();

            this.FormClosing += Form1_FormClosing;
        }

        private void CreateControls()
        {
            lblStatus.Location = new Point(20, 12);
            lblStatus.Size = new Size(660, 32);
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            lblStatus.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            this.Controls.Add(lblStatus);

            // Metni Sese Çevir
            grpTts.Text = "Metni Sese Çevir";
            grpTts.Location = new Point(20, 52);
            grpTts.Size = new Size(660, 190);
            this.Controls.Add(grpTts);

            txtTts.Location = new Point(15, 25);
            txtTts.Size = new Size(630, 105);
            txtTts.Text = "Merhaba, bu bir metin okuma denemesidir.";
            grpTts.Controls.Add(txtTts);

            btnSpeak.Text = "Oku";
            btnSpeak.Location = new Point(15, 140);
            btnSpeak.Size = new Size(100, 35);
            btnSpeak.Click += btnSpeak_Click;
            grpTts.Controls.Add(btnSpeak);

            btnPause.Text = "Duraklat";
            btnPause.Location = new Point(125, 140);
            btnPause.Size = new Size(100, 35);
            btnPause.Click += btnPause_Click;
            grpTts.Controls.Add(btnPause);

            btnStopSpeak.Text = "Durdur";
            btnStopSpeak.Location = new Point(235, 140);
            btnStopSpeak.Size = new Size(100, 35);
            btnStopSpeak.Click += btnStopSpeak_Click;
            grpTts.Controls.Add(btnStopSpeak);

            btnClearTts.Text = "Temizle";
            btnClearTts.Location = new Point(345, 140);
            btnClearTts.Size = new Size(100, 35);
            btnClearTts.Click += btnClearTts_Click;
            grpTts.Controls.Add(btnClearTts);

            // Sesi Metne Çevir
            grpStt.Text = "Sesi Metne Çevir";
            grpStt.Location = new Point(20, 252);
            grpStt.Size = new Size(660, 235);
            this.Controls.Add(grpStt);

            btnListen.Text = "Dinlemeyi Başlat";
            btnListen.Location = new Point(15, 25);
            btnListen.Size = new Size(140, 35);
            btnListen.Click += btnListen_Click;
            grpStt.Controls.Add(btnListen);

            btnStopListen.Text = "Dinlemeyi Durdur";
            btnStopListen.Location = new Point(165, 25);
            btnStopListen.Size = new Size(140, 35);
            btnStopListen.Click += btnStopListen_Click;
            grpStt.Controls.Add(btnStopListen);

            btnClearStt.Text = "Temizle";
            btnClearStt.Location = new Point(315, 25);
            btnClearStt.Size = new Size(100, 35);
            btnClearStt.Click += btnClearStt_Click;
            grpStt.Controls.Add(btnClearStt);

            txtStt.Location = new Point(15, 70);
            txtStt.Size = new Size(630, 150);
            grpStt.Controls.Add(txtStt);
        }

        // ---------- Metni Sese Çevir ----------

        private void btnSpeak_Click(object sender, EventArgs e)
        {
            if (tts == null)
            {
                ShowError("Metin okuma kullanılamıyor.");
                return;
            }

            if (txtTts.Text.Trim() == "")
            {
                MessageBox.Show("Okunacak bir metin yazın.");
                return;
            }

            tts.Speak(txtTts.Text);
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (tts == null) return;

            if (tts.IsPaused())
            {
                tts.Resume();
            }
            else
            {
                tts.Pause();
            }
        }

        private void btnStopSpeak_Click(object sender, EventArgs e)
        {
            if (tts == null) return;
            tts.Stop();
        }

        private void btnClearTts_Click(object sender, EventArgs e)
        {
            if (tts != null)
            {
                tts.Stop();
            }
            txtTts.Clear();
        }

        // ---------- Sesi Metne Çevir ----------

        private void btnListen_Click(object sender, EventArgs e)
        {
            try
            {
                // Model sadece ilk seferde yüklenir
                if (stt.IsModelLoaded() == false)
                {
                    lblStatus.Text = "Model yükleniyor, lütfen bekleyin...";
                    lblStatus.Refresh();

                    if (stt.LoadModel(modelPath) == false)
                    {
                        ShowError("Konuşma tanıma modeli bulunamadı.\n'model' klasörü programın yanında olmalı.");
                        return;
                    }
                }

                if (stt.HasMicrophone() == false)
                {
                    ShowError("Mikrofon bulunamadı. Lütfen bir mikrofon bağlayın.");
                    return;
                }

                stt.StartListening();
            }
            catch (Exception ex)
            {
                ShowError("Mikrofona erişilemedi.\nAyarlar > Gizlilik ve güvenlik > Mikrofon bölümünden izin verin.\n\n" + ex.Message);
            }
        }

        private void btnStopListen_Click(object sender, EventArgs e)
        {
            stt.StopListening();
        }

        private void btnClearStt_Click(object sender, EventArgs e)
        {
            txtStt.Clear();
        }

        // Bir cümle tanındığında çalışır
        private void Stt_TextRecognized(object sender, string text)
        {
            // Mikrofon verisi arka plandaki başka bir thread'den gelir.
            // Kontrolleri sadece ana thread değiştirebildiği için Invoke ile ana thread'e aktarılır.
            if (txtStt.InvokeRequired)
            {
                txtStt.Invoke(new Action<object, string>(Stt_TextRecognized), sender, text);
                return;
            }

            txtStt.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + text + "\n");
        }

        // ---------- Durum Göstergesi ----------

        private void statusTimer_Tick(object sender, EventArgs e)
        {
            if (stt.IsListening)
            {
                lblStatus.Text = "● Dinleniyor (mikrofon açık)";
                lblStatus.BackColor = Color.LightGreen;
            }
            else if (tts != null && tts.IsSpeaking())
            {
                lblStatus.Text = "● Okunuyor";
                lblStatus.BackColor = Color.LightSkyBlue;
            }
            else if (tts != null && tts.IsPaused())
            {
                lblStatus.Text = "● Okuma duraklatıldı";
                lblStatus.BackColor = Color.Khaki;
            }
            else
            {
                lblStatus.Text = "● Hazır";
                lblStatus.BackColor = Color.LightGray;
            }

            btnListen.Enabled = !stt.IsListening;
            btnStopListen.Enabled = stt.IsListening;

            if (tts != null && tts.IsPaused())
            {
                btnPause.Text = "Devam Et";
            }
            else
            {
                btnPause.Text = "Duraklat";
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            statusTimer.Stop();
            stt.StopListening();
            if (tts != null)
            {
                tts.Stop();
            }
        }
    }
}