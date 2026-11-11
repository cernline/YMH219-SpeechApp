using System.Speech.Synthesis;

namespace SpeechApp
{
    public partial class Form1 : Form
    {
        private readonly SpeechSynthesizer okuyucu;

        public Form1()
        {
            InitializeComponent();

            // Olaylar arayüz iş parçacığında gelsin diye form oluşturulduktan sonra oluşturuluyor.
            okuyucu = new SpeechSynthesizer();
            okuyucu.SetOutputToDefaultAudioDevice();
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
                btnDuraklat.Text = "Devam Et";
            }
            else if (okuyucu.State == SynthesizerState.Paused)
            {
                okuyucu.Resume();
                btnDuraklat.Text = "Duraklat";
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
            btnDuraklat.Text = "Duraklat";
        }
    }
}
