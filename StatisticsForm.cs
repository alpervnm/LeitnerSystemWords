#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace KelimeOgrenme
{
    public partial class StatisticsForm : Form
    {
        public StatisticsForm(int totalWords, int totalReviews, int totalCorrect, int totalWrong, double successRate)
        {
            InitializeComponent(totalWords, totalReviews, totalCorrect, totalWrong, successRate);
        }
        
        private void InitializeComponent(int totalWords, int totalReviews, int totalCorrect, int totalWrong, double successRate)
        {
            this.SuspendLayout();
            
            // Form ayarları
            this.Text = "📊 Detaylı İstatistikler";
            this.Size = new Size(700, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);
            
            // Başlık
            var lblTitle = new Label
            {
                Text = "📊 Genel İstatistikler",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(500, 40),
                Location = new Point(100, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);
            
            // Ana panel
            var mainPanel = new Panel
            {
                Size = new Size(600, 400),
                Location = new Point(50, 80),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(mainPanel);
            
            // İstatistik kartları
            var cards = new[]
            {
                new { Icon = "📚", Title = "Toplam Kelime", Value = totalWords.ToString(), Color = Color.FromArgb(33, 150, 243) },
                new { Icon = "🔄", Title = "Toplam Tekrar", Value = totalReviews.ToString(), Color = Color.FromArgb(156, 39, 176) },
                new { Icon = "✅", Title = "Doğru Cevap", Value = totalCorrect.ToString(), Color = Color.FromArgb(76, 175, 80) },
                new { Icon = "❌", Title = "Yanlış Cevap", Value = totalWrong.ToString(), Color = Color.FromArgb(244, 67, 54) },
                new { Icon = "📈", Title = "Başarı Oranı", Value = $"{successRate:F1}%", Color = Color.FromArgb(255, 152, 0) }
            };
            
            for (int i = 0; i < cards.Length; i++)
            {
                var card = cards[i];
                var cardPanel = new Panel
                {
                    Size = new Size(250, 80),
                    Location = new Point(20 + (i % 2) * 270, 20 + (i / 2) * 100),
                    BackColor = card.Color,
                    BorderStyle = BorderStyle.FixedSingle
                };
                mainPanel.Controls.Add(cardPanel);
                
                var iconLabel = new Label
                {
                    Text = card.Icon,
                    Font = new Font("Segoe UI", 24),
                    ForeColor = Color.White,
                    Size = new Size(50, 40),
                    Location = new Point(10, 20),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                cardPanel.Controls.Add(iconLabel);
                
                var titleLabel = new Label
                {
                    Text = card.Title,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.White,
                    Size = new Size(180, 20),
                    Location = new Point(70, 15),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                cardPanel.Controls.Add(titleLabel);
                
                var valueLabel = new Label
                {
                    Text = card.Value,
                    Font = new Font("Segoe UI", 18, FontStyle.Bold),
                    ForeColor = Color.White,
                    Size = new Size(180, 30),
                    Location = new Point(70, 35),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                cardPanel.Controls.Add(valueLabel);
            }
            
            // Başarı durumu
            var statusPanel = new Panel
            {
                Size = new Size(560, 60),
                Location = new Point(20, 320),
                BackColor = successRate >= 80 ? Color.FromArgb(76, 175, 80) : 
                           successRate >= 60 ? Color.FromArgb(255, 152, 0) : Color.FromArgb(244, 67, 54),
                BorderStyle = BorderStyle.FixedSingle
            };
            mainPanel.Controls.Add(statusPanel);
            
            var statusText = successRate >= 80 ? "🏆 Mükemmel Performans!" :
                           successRate >= 60 ? "👍 İyi Gidiyorsunuz!" : "💪 Daha Fazla Çalışın!";
            
            var statusLabel = new Label
            {
                Text = statusText,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(540, 40),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleCenter
            };
            statusPanel.Controls.Add(statusLabel);
            
            // Kapat butonu
            var btnClose = new Button
            {
                Text = "❌ Kapat",
                Size = new Size(120, 40),
                Location = new Point(290, 500),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
            
            this.ResumeLayout(false);
        }
    }
}
