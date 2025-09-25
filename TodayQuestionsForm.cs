#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using KelimeOgrenme.Models;
using KelimeOgrenme.Services;

namespace KelimeOgrenme
{
    public partial class TodayQuestionsForm : Form
    {
        private WordService _wordService;
        private List<Word> _todayWords;
        private int _currentWordIndex;
        private Word _currentWord;
        private int _correctAnswers;
        private int _wrongAnswers;
        
        // UI Controls
        private Label lblEnglish;
        private Label lblTurkish;
        private Label lblProgress;
        private Label lblStats;
        private Button btnNext;
        private Button btnBack;
        private Button btnMainMenu;
        private Button btnStartGame;
        private ListBox lstTodayHistory;
        
        public TodayQuestionsForm()
        {
            InitializeComponent();
            _wordService = new WordService();
            _todayWords = new List<Word>();
            _currentWordIndex = 0;
            _correctAnswers = 0;
            _wrongAnswers = 0;
            
            LoadTodayWords();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form ayarları
            this.Text = "📚 Bugünkü Sorulara Çalış";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);
            
            // Gradient arka plan için
            this.Paint += TodayQuestionsForm_Paint;
            
            // Başlık
            var lblTitle = new Label
            {
                Text = "📚 Bugünkü Sorulara Çalış",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(500, 40),
                Location = new Point(250, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblTitle);
            
            // Ana panel
            var mainPanel = new Panel
            {
                Size = new Size(600, 400),
                Location = new Point(200, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(mainPanel);
            
            // İngilizce kelime
            lblEnglish = new Label
            {
                Text = "🎯 Kelime yükleniyor...",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(156, 39, 176),
                Size = new Size(550, 60),
                Location = new Point(25, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };
            mainPanel.Controls.Add(lblEnglish);
            
            // Türkçe çeviri
            lblTurkish = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(550, 60),
                Location = new Point(25, 120),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };
            mainPanel.Controls.Add(lblTurkish);
            
            // Buton paneli
            var buttonPanel = new Panel
            {
                Size = new Size(550, 60),
                Location = new Point(25, 200),
                BackColor = Color.Transparent
            };
            mainPanel.Controls.Add(buttonPanel);
            
            // Geri butonu
            btnBack = new Button
            {
                Text = "⬅️ Geri",
                Size = new Size(120, 50),
                Location = new Point(0, 5),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Click += BtnBack_Click;
            buttonPanel.Controls.Add(btnBack);
            
            // İleri butonu
            btnNext = new Button
            {
                Text = "İleri ➡️",
                Size = new Size(120, 50),
                Location = new Point(430, 5),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.Click += BtnNext_Click;
            buttonPanel.Controls.Add(btnNext);
            
            // İlerleme
            lblProgress = new Label
            {
                Text = "0 / 0",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(150, 30),
                Location = new Point(225, 280),
                TextAlign = ContentAlignment.MiddleCenter
            };
            mainPanel.Controls.Add(lblProgress);
            
            // İstatistikler
            lblStats = new Label
            {
                Text = "✅ Doğru: 0 | ❌ Yanlış: 0",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(100, 100, 100),
                Size = new Size(300, 30),
                Location = new Point(150, 320),
                TextAlign = ContentAlignment.MiddleCenter
            };
            mainPanel.Controls.Add(lblStats);
            
            // Sağ panel - Çalışma geçmişi
            var rightPanel = new Panel
            {
                Size = new Size(200, 500),
                Location = new Point(980, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(rightPanel);
            
            var lblHistory = new Label
            {
                Text = "📚 Çalışma Geçmişi",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(180, 30),
                Location = new Point(10, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            rightPanel.Controls.Add(lblHistory);
            
            lstTodayHistory = new ListBox
            {
                Size = new Size(180, 400),
                Location = new Point(10, 60),
                Font = new Font("Segoe UI", 9),
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };
            rightPanel.Controls.Add(lstTodayHistory);
            
            // Oyunu başlat butonu
            btnStartGame = new Button
            {
                Text = "🎮 Oyunu Başlat",
                Size = new Size(150, 40),
                Location = new Point(350, 550),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnStartGame.FlatAppearance.BorderSize = 0;
            btnStartGame.Click += BtnStartGame_Click;
            this.Controls.Add(btnStartGame);
            
            // Ana menü butonu
            btnMainMenu = new Button
            {
                Text = "🏠 Ana Menü",
                Size = new Size(120, 40),
                Location = new Point(520, 550),
                BackColor = Color.FromArgb(156, 39, 176),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnMainMenu.FlatAppearance.BorderSize = 0;
            btnMainMenu.Click += BtnMainMenu_Click;
            this.Controls.Add(btnMainMenu);
            
            this.ResumeLayout(false);
        }
        
        private void TodayQuestionsForm_Paint(object sender, PaintEventArgs e)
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
        
        private void LoadTodayWords()
        {
            // Bugünkü sorular için kelime sayısını al
            var wordCountForm = new WordCountForm();
            if (wordCountForm.ShowDialog() == DialogResult.OK)
            {
                int wordCount = wordCountForm.WordCount;
                _todayWords = _wordService.GetWordsForToday(wordCount, 1); // Sadece 1. kutu
                _currentWordIndex = 0;
                _correctAnswers = 0;
                _wrongAnswers = 0;
                
                if (_todayWords.Count > 0)
                {
                    ShowCurrentWord();
                }
                else
                {
                    lblEnglish.Text = "📚 Bugün için kelime bulunamadı!";
                    btnNext.Enabled = false;
                    btnBack.Enabled = false;
                }
                
                UpdateProgress();
            }
            else
            {
                // İptal edildi, ana menüye dön
                BtnMainMenu_Click(null, null);
            }
        }
        
        private void ShowCurrentWord()
        {
            if (_currentWordIndex < _todayWords.Count)
            {
                _currentWord = _todayWords[_currentWordIndex];
                lblEnglish.Text = $"🎯 {_currentWord.English}";
                lblTurkish.Text = $"📖 {_currentWord.Turkish}";
                
                btnBack.Enabled = _currentWordIndex > 0;
                btnNext.Enabled = _currentWordIndex < _todayWords.Count - 1;
                
                UpdateProgress();
            }
        }
        
        private void UpdateProgress()
        {
            lblProgress.Text = $"📊 {_currentWordIndex + 1} / {_todayWords.Count}";
            lblStats.Text = $"✅ Doğru: {_correctAnswers} | ❌ Yanlış: {_wrongAnswers}";
        }
        
        private void BtnNext_Click(object sender, EventArgs e)
        {
            if (_currentWordIndex < _todayWords.Count - 1)
            {
                _currentWordIndex++;
                ShowCurrentWord();
            }
        }
        
        private void BtnBack_Click(object sender, EventArgs e)
        {
            if (_currentWordIndex > 0)
            {
                _currentWordIndex--;
                ShowCurrentWord();
            }
        }
        
        private void BtnStartGame_Click(object sender, EventArgs e)
        {
            // Ana oyun formunu aç - çalışılan kelimeleri geç
            var gameForm = new AnaForm(_todayWords);
            gameForm.Show();
            this.Close();
        }
        
        private void BtnMainMenu_Click(object sender, EventArgs e)
        {
            var mainMenu = new MainMenuForm();
            mainMenu.Show();
            this.Close();
        }
    }
    
    // Kelime sayısı formu
    public partial class WordCountForm : Form
    {
        public int WordCount { get; private set; }
        private TextBox txtWordCount;
        
        public WordCountForm()
        {
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form ayarları
            this.Text = "📚 Kelime Sayısı";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);
            
            // Başlık
            var lblTitle = new Label
            {
                Text = "📚 Kaç kelime çalışmak istiyorsunuz?",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(350, 30),
                Location = new Point(25, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);
            
            // Kelime sayısı girişi
            txtWordCount = new TextBox
            {
                Size = new Size(100, 30),
                Location = new Point(150, 70),
                Font = new Font("Segoe UI", 14),
                TextAlign = HorizontalAlignment.Center,
                Text = "20"
            };
            this.Controls.Add(txtWordCount);
            
            // Butonlar
            var btnOK = new Button
            {
                Text = "✅ Tamam",
                Size = new Size(100, 35),
                Location = new Point(100, 120),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Click += BtnOK_Click;
            this.Controls.Add(btnOK);
            
            var btnCancel = new Button
            {
                Text = "❌ İptal",
                Size = new Size(100, 35),
                Location = new Point(220, 120),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            this.Controls.Add(btnCancel);
            
            this.ResumeLayout(false);
        }
        
        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtWordCount.Text, out int count) && count > 0)
            {
                WordCount = count;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Lütfen geçerli bir sayı girin!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
