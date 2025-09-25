#nullable disable
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace KelimeOgrenme
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form ayarları
            this.Text = "🌟 İngilizce Kelime Öğrenme Uygulaması";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);
            
            // Gradient arka plan için
            this.Paint += MainMenuForm_Paint;
            
            // Başlık
            var lblTitle = new Label
            {
                Text = "🌟 İngilizce Kelime Öğrenme",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(600, 50),
                Location = new Point(100, 80),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblTitle);
            
            // Alt başlık
            var lblSubtitle = new Label
            {
                Text = "Spaced Repetition ile Etkili Öğrenme",
                Font = new Font("Segoe UI", 16, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 100, 100),
                Size = new Size(500, 30),
                Location = new Point(150, 140),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblSubtitle);
            
            // Ana buton paneli
            var buttonPanel = new Panel
            {
                Size = new Size(400, 180),
                Location = new Point(200, 250),
                BackColor = Color.Transparent
            };
            this.Controls.Add(buttonPanel);
            
            // Kelime dosyası yükle butonu
            var btnLoadWords = new Button
            {
                Text = "📁 Kelime Dosyası Yükle",
                Size = new Size(300, 60),
                Location = new Point(50, 20),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLoadWords.FlatAppearance.BorderSize = 0;
            btnLoadWords.Click += BtnLoadWords_Click;
            buttonPanel.Controls.Add(btnLoadWords);
            
            // Çalışmaya başla butonu
            var btnStartStudy = new Button
            {
                Text = "📚 Çalışmaya Başla",
                Size = new Size(300, 60),
                Location = new Point(50, 100),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnStartStudy.FlatAppearance.BorderSize = 0;
            btnStartStudy.Click += BtnStartStudy_Click;
            buttonPanel.Controls.Add(btnStartStudy);
            
            // Alt bilgi
            var lblInfo = new Label
            {
                Text = "💡 İpucu: Önce kelime dosyası yükleyin, sonra çalışmaya başlayın!",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(100, 100, 100),
                Size = new Size(600, 30),
                Location = new Point(100, 500),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblInfo);
            
            this.ResumeLayout(false);
        }
        
        private void MainMenuForm_Paint(object sender, PaintEventArgs e)
        {
            // Gradient arka plan
            using (var brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(240, 248, 255),
                Color.FromArgb(227, 242, 253),
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
        
        private void BtnLoadWords_Click(object sender, EventArgs e)
        {
            try
            {
                // ornek_kelimeler.txt dosyasını yükle
                var wordService = new KelimeOgrenme.Services.WordService();
                
                // Önce mevcut dizinde ara
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "ornek_kelimeler.txt");
                
                // Eğer bulunamazsa, Application.StartupPath'te ara
                if (!File.Exists(filePath))
                {
                    filePath = Path.Combine(Application.StartupPath, "ornek_kelimeler.txt");
                }
                
                // Hala bulunamazsa, proje kök dizininde ara
                if (!File.Exists(filePath))
                {
                    filePath = "ornek_kelimeler.txt";
                }
                
                if (File.Exists(filePath))
                {
                    wordService.LoadWordsFromFile(filePath);
                    MessageBox.Show($"✅ Kelime dosyası başarıyla yüklendi!\n📁 Dosya yolu: {filePath}", "Başarılı", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"❌ ornek_kelimeler.txt dosyası bulunamadı!\n\nAranan konumlar:\n1. {Directory.GetCurrentDirectory()}\n2. {Application.StartupPath}\n3. Proje kök dizini", "Hata", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Dosya yükleme hatası: {ex.Message}", "Hata", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void BtnStartStudy_Click(object sender, EventArgs e)
        {
            // Bugünkü sorular formunu aç
            var todayForm = new TodayQuestionsForm();
            todayForm.Show();
            this.Hide();
        }
    }
}
