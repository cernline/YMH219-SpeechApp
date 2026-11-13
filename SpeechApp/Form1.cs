using System.Speech.Synthesis;
using System.Speech.Recognition;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private readonly SpeechSynthesizer okuyucu;
        private SpeechRecognitionEngine? tanima;

        public Form1()
        {
            InitializeComponent();

            // Olaylar arayüz iş parçacığında gelsin diye form oluşturulduktan sonra oluşturuluyor.
            okuyucu = new SpeechSynthesizer();
            okuyucu.SetOutputToDefaultAudioDevice();
            okuyucu.SpeakStarted += Okuyucu_SpeakStarted;
            okuyucu.SpeakCompleted += Okuyucu_SpeakCompleted;
            OkumaDurumu("Hazır");
        }

        // ---- Metni seslendirme (Text-to-Speech) ----

        private void btnOku_Click(object sender, EventArgs e)
        {
            string metin = rtbOkunacak.Text.Trim();
            if (metin == "")
            {
                MessageBox.Show("Okunacak metni yazın.", "Uyarı");
                return;
            }

            okuyucu.SpeakAsync(metin);
        }

        private void btnDuraklat_Click(object sender, EventArgs e)
        {
            if (okuyucu.State == SynthesizerState.Speaking)
            {
                okuyucu.Pause();
                OkumaDurumu("Duraklatıldı");
            }
            else if (okuyucu.State == SynthesizerState.Paused)
            {
                okuyucu.Resume();
                OkumaDurumu("Okunuyor");
            }
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            OkumayiDurdur();
        }

        private void btnTemizleOkuma_Click(object sender, EventArgs e)
        {
            OkumayiDurdur();
            rtbOkunacak.Clear();
        }

        private void OkumayiDurdur()
        {
            // Duraklatılmış okuma iptal edilmeden önce devam ettiriliyor.
            if (okuyucu.State == SynthesizerState.Paused)
            {
                okuyucu.Resume();
            }
            okuyucu.SpeakAsyncCancelAll();
        }

        private void Okuyucu_SpeakStarted(object? sender, SpeakStartedEventArgs e)
        {
            OkumaDurumu("Okunuyor");
        }

        private void Okuyucu_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            OkumaDurumu("Hazır");
        }

        // Okuma durumuna göre etiket ve butonlar güncelleniyor.
        private void OkumaDurumu(string durum)
        {
            bool hazir = durum == "Hazır";
            lblOkumaDurum.Text = "Durum: " + durum;
            lblOkumaDurum.ForeColor = hazir ? SystemColors.ControlText : (durum == "Okunuyor" ? Color.Green : Color.DarkOrange);
            btnOku.Enabled = hazir;
            btnDuraklat.Enabled = !hazir;
            btnDurdur.Enabled = !hazir;
            btnDuraklat.Text = durum == "Duraklatıldı" ? "Devam Et" : "Duraklat";
        }

        // ---- Konuşmayı metne çevirme (Speech-to-Text) ----

        private void btnDinle_Click(object sender, EventArgs e)
        {
            try
            {
                if (tanima == null)
                {
                    tanima = new SpeechRecognitionEngine();
                    tanima.LoadGrammar(new DictationGrammar());
                    tanima.SpeechRecognized += Tanima_SpeechRecognized;
                }

                tanima.SetInputToDefaultAudioDevice();
                tanima.RecognizeAsync(RecognizeMode.Multiple);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Dinleme başlatılamadı: " + ex.Message, "Hata");
                return;
            }
            DinlemeDurumu(true);
        }

        private void Tanima_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            rtbTaninan.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + e.Result.Text + Environment.NewLine);
        }

        private void btnDinlemeDurdur_Click(object sender, EventArgs e)
        {
            tanima?.RecognizeAsyncCancel();
            DinlemeDurumu(false);
        }

        private void btnTemizleDinleme_Click(object sender, EventArgs e)
        {
            rtbTaninan.Clear();
        }

        private void DinlemeDurumu(bool acik)
        {
            btnDinle.Enabled = !acik;
            btnDinlemeDurdur.Enabled = acik;
            lblDinlemeDurum.Text = acik ? "Durum: Dinleniyor, konuşabilirsiniz" : "Durum: Kapalı";
            lblDinlemeDurum.ForeColor = acik ? Color.Green : SystemColors.ControlText;
        }
    }
}
