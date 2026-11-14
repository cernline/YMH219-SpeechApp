using System.Speech.Synthesis;
using System.Speech.Recognition;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private SpeechSynthesizer okuyucu = null!;
        private SpeechRecognitionEngine? tanima;

        public Form1()
        {
            InitializeComponent();

            // Olaylar arayüz iş parçacığında gelsin diye form oluşturulduktan sonra oluşturuluyor.
            OkuyucuOlustur();
            OkumaDurumu("Hazır");
            SesleriYukle();
        }

        // ---- Metni seslendirme (Text-to-Speech) ----

        private void OkuyucuOlustur()
        {
            okuyucu = new SpeechSynthesizer();
            okuyucu.SetOutputToDefaultAudioDevice();
            okuyucu.SpeakStarted += Okuyucu_SpeakStarted;
            okuyucu.SpeakCompleted += Okuyucu_SpeakCompleted;
        }

        private void OkuyucuyuKapat()
        {
            okuyucu.SpeakStarted -= Okuyucu_SpeakStarted;
            okuyucu.SpeakCompleted -= Okuyucu_SpeakCompleted;

            // Duraklatılmış okuma iptal edilmeden önce devam ettiriliyor.
            if (okuyucu.State == SynthesizerState.Paused)
            {
                okuyucu.Resume();
            }
            okuyucu.SpeakAsyncCancelAll();
            okuyucu.Dispose();
        }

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
            if (okuyucu.State == SynthesizerState.Ready)
            {
                return;
            }

            // İptal edilen okuyucu yeni bir okumayı başlatmadığı için yerine yenisi oluşturuluyor.
            string ses = okuyucu.Voice.Name;
            int hiz = okuyucu.Rate;
            OkuyucuyuKapat();
            OkuyucuOlustur();
            okuyucu.SelectVoice(ses);
            okuyucu.Rate = hiz;
            OkumaDurumu("Hazır");
        }

        private void Okuyucu_SpeakStarted(object? sender, SpeakStartedEventArgs e)
        {
            OkumaDurumu("Okunuyor");
        }

        private void Okuyucu_SpeakCompleted(object? sender, SpeakCompletedEventArgs e)
        {
            OkumaDurumu("Hazır");

            if (e.Error != null)
            {
                MessageBox.Show("Metin okunamadı: " + e.Error.Message, "Hata");
            }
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
            cmbSes.Enabled = hazir;
        }

        private void SesleriYukle()
        {
            foreach (InstalledVoice ses in okuyucu.GetInstalledVoices())
            {
                if (ses.Enabled)
                {
                    cmbSes.Items.Add(ses.VoiceInfo.Name);
                }
            }

            if (cmbSes.Items.Count == 0)
            {
                btnOku.Enabled = false;
                cmbSes.Enabled = false;
                lblOkumaDurum.Text = "Durum: Yüklü ses bulunamadı";
                return;
            }

            cmbSes.SelectedItem = okuyucu.Voice.Name;
            if (cmbSes.SelectedIndex < 0)
            {
                cmbSes.SelectedIndex = 0;
            }
        }

        private void cmbSes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbSes.SelectedItem != null)
            {
                okuyucu.SelectVoice(cmbSes.SelectedItem.ToString()!);
            }
        }

        private void trbHiz_ValueChanged(object sender, EventArgs e)
        {
            okuyucu.Rate = trbHiz.Value;
            lblHiz.Text = "Hız: " + trbHiz.Value;
        }

        // ---- Konuşmayı metne çevirme (Speech-to-Text) ----

        private void btnDinle_Click(object sender, EventArgs e)
        {
            if (tanima == null)
            {
                tanima = TanimaMotoruOlustur();
                if (tanima == null)
                {
                    return;
                }
            }

            try
            {
                tanima.SetInputToDefaultAudioDevice();
                tanima.RecognizeAsync(RecognizeMode.Multiple);
            }
            catch (InvalidOperationException)
            {
                MessageBox.Show("Mikrofona erişilemedi. Mikrofonun takılı olduğundan ve Windows gizlilik ayarlarında mikrofon izninin açık olduğundan emin olun.", "Mikrofon Hatası");
                return;
            }
            DinlemeDurumu(true);
        }

        // Türkçe tanıyıcı yüklüyse o, yoksa bilgisayardaki ilk tanıyıcı kullanılıyor.
        private SpeechRecognitionEngine? TanimaMotoruOlustur()
        {
            var taniyicilar = SpeechRecognitionEngine.InstalledRecognizers();
            if (taniyicilar.Count == 0)
            {
                MessageBox.Show("Bilgisayarda yüklü bir konuşma tanıma dili bulunamadı. Windows ayarlarından konuşma tanıma destekli bir dil eklenmesi gerekiyor.", "Konuşma Tanıma Hatası");
                return null;
            }

            RecognizerInfo secilen = taniyicilar.FirstOrDefault(t => t.Culture.Name == "tr-TR") ?? taniyicilar[0];
            SpeechRecognitionEngine motor = new SpeechRecognitionEngine(secilen);
            motor.LoadGrammar(new DictationGrammar());
            motor.SpeechRecognized += Tanima_SpeechRecognized;
            motor.RecognizeCompleted += Tanima_RecognizeCompleted;
            return motor;
        }

        private void Tanima_SpeechRecognized(object? sender, SpeechRecognizedEventArgs e)
        {
            rtbTaninan.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + e.Result.Text + Environment.NewLine);
        }

        // Dinleme bir hatayla biterse (örneğin mikrofon çıkarılırsa) kullanıcıya bildiriliyor.
        private void Tanima_RecognizeCompleted(object? sender, RecognizeCompletedEventArgs e)
        {
            DinlemeDurumu(false);
            if (e.Error != null)
            {
                MessageBox.Show("Dinleme durdu: " + e.Error.Message, "Konuşma Tanıma Hatası");
            }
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

        // Ses ve mikrofon kaynakları form kapanırken serbest bırakılıyor.
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            OkuyucuyuKapat();

            if (tanima != null)
            {
                tanima.RecognizeCompleted -= Tanima_RecognizeCompleted;
                tanima.RecognizeAsyncCancel();
                tanima.Dispose();
            }
        }
    }
}
