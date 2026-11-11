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
    }
}
