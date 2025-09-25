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
    public partial class AnaForm : Form
    {
        private WordService _wordService;
        private List<Word> _todayWords;
        private List<Word> _originalWords; // Orijinal kelime listesi
        private List<Word> _showAnswerWords; // Cevabı gösterilen kelimeler
        private int _currentWordIndex;
        private Word _currentWord;
        private int _correctAnswers;
        private int _wrongAnswers;
        
        // UI Controls
        private Label lblEnglish;
        private TextBox txtAnswer;
        private Button btnCheck;
        private Button btnShowAnswer;
        private Label lblTurkish;
        private Label lblProgress;
        private Label lblStats;
        private Button btnLoadFile;
        private Button btnStatistics;
        private Panel pnlBoxes;
        private List<BoxCard> boxCards;
        private ComboBox cmbBoxSelection;
        private ListBox lstTodayHistory;
        
        public AnaForm()
        {
            InitializeComponent();
            _wordService = new WordService();
            _todayWords = new List<Word>();
            _originalWords = new List<Word>();
            _showAnswerWords = new List<Word>();
            _currentWordIndex = 0;
            _correctAnswers = 0;
            _wrongAnswers = 0;
            
            LoadTodayWords();
            UpdateBoxCounts();
        }
        
        public AnaForm(List<Word> studyWords)
        {
            InitializeComponent();
            _wordService = new WordService();
            _todayWords = new List<Word>(studyWords);
            _originalWords = new List<Word>(studyWords);
            _showAnswerWords = new List<Word>();
            _currentWordIndex = 0;
            _correctAnswers = 0;
            _wrongAnswers = 0;
            
            if (_todayWords.Count > 0)
            {
                ShowCurrentWord();
            }
            else
            {
                lblEnglish.Text = "📚 Çalışılacak kelime bulunamadı!";
                txtAnswer.Enabled = false;
                btnCheck.Enabled = false;
            }
            
            UpdateProgress();
            UpdateBoxCounts();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form ayarları - Modern tasarım
            this.Text = "🌟 İngilizce Kelime Öğrenme Uygulaması";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.BackColor = Color.FromArgb(240, 248, 255); // Açık mavi arka plan
            
            // Tam ekran özelliği için
            this.KeyPreview = true;
            this.KeyDown += AnaForm_KeyDown;
            this.Resize += AnaForm_Resize;
            
            // Gradient arka plan için
            this.Paint += AnaForm_Paint;
            
            // Başlık - Modern tasarım
            var lblTitle = new Label
            {
                Text = "📚 İngilizce Kelime Öğrenme",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(500, 40),
                Location = new Point(250, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblTitle);
            
            // Alt başlık
            var lblSubtitle = new Label
            {
                Text = "Spaced Repetition ile Etkili Öğrenme",
                Font = new Font("Segoe UI", 12, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 100, 100),
                Size = new Size(400, 25),
                Location = new Point(300, 65),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblSubtitle);
            
            // Sol panel - Kontroller
            var leftPanel = new Panel
            {
                Size = new Size(200, 600),
                Location = new Point(20, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(leftPanel);
            
            // Dosya yükleme butonu - Modern tasarım
            btnLoadFile = new Button
            {
                Text = "📁 Kelime Dosyası Yükle",
                Size = new Size(160, 40),
                Location = new Point(20, 20),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLoadFile.FlatAppearance.BorderSize = 0;
            btnLoadFile.Click += BtnLoadFile_Click;
            leftPanel.Controls.Add(btnLoadFile);
            
            // İstatistik butonu
            btnStatistics = new Button
            {
                Text = "📊 İstatistikler",
                Size = new Size(160, 40),
                Location = new Point(20, 70),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnStatistics.FlatAppearance.BorderSize = 0;
            btnStatistics.Click += BtnStatistics_Click;
            leftPanel.Controls.Add(btnStatistics);
            
            // Kutu seçimi
            var lblBoxSelection = new Label
            {
                Text = "🎯 Çalışılacak Kutu:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(160, 20),
                Location = new Point(20, 120)
            };
            leftPanel.Controls.Add(lblBoxSelection);
            
            cmbBoxSelection = new ComboBox
            {
                Size = new Size(160, 30),
                Location = new Point(20, 145),
                Font = new Font("Segoe UI", 10),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbBoxSelection.Items.Add("Sadece 1. Kutu (Yeni Kelimeler)");
            cmbBoxSelection.Items.Add("Sadece 2. Kutu (2 günde bir)");
            cmbBoxSelection.Items.Add("Sadece 3. Kutu (4 günde bir)");
            cmbBoxSelection.Items.Add("Sadece 4. Kutu (9 günde bir)");
            cmbBoxSelection.Items.Add("Sadece 5. Kutu (14 günde bir)");
            cmbBoxSelection.Items.Add("Tüm Kutular (Karışık)");
            cmbBoxSelection.SelectedIndex = 0; // Varsayılan olarak 1. kutu
            cmbBoxSelection.SelectedIndexChanged += CmbBoxSelection_SelectedIndexChanged;
            leftPanel.Controls.Add(cmbBoxSelection);
            
            // Kutu kartları paneli
            pnlBoxes = new Panel
            {
                Size = new Size(160, 300),
                Location = new Point(20, 190),
                BackColor = Color.Transparent
            };
            leftPanel.Controls.Add(pnlBoxes);
            
            var lblBoxTitle = new Label
            {
                Text = "📦 Kutu Durumları",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(160, 25),
                Location = new Point(0, 0),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlBoxes.Controls.Add(lblBoxTitle);
            
            // Kutu kartları oluştur
            boxCards = new List<BoxCard>();
            for (int i = 0; i < 5; i++)
            {
                var boxCard = new BoxCard(i + 1)
                {
                    Size = new Size(150, 50),
                    Location = new Point(5, 30 + (i * 55))
                };
                boxCard.Click += BoxCard_Click;
                boxCards.Add(boxCard);
                pnlBoxes.Controls.Add(boxCard);
            }
            
            // Ana çalışma alanı - Merkez panel
            var centerPanel = new Panel
            {
                Size = new Size(500, 400),
                Location = new Point(240, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(centerPanel);
            
            // İngilizce kelime - Modern tasarım
            lblEnglish = new Label
            {
                Text = "🎯 Kelime yükleniyor...",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(156, 39, 176),
                Size = new Size(450, 60),
                Location = new Point(25, 30),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };
            centerPanel.Controls.Add(lblEnglish);
            
            // Cevap kutusu - Modern tasarım
            txtAnswer = new TextBox
            {
                Size = new Size(350, 40),
                Location = new Point(75, 140),
                Font = new Font("Segoe UI", 16, FontStyle.Regular),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(25, 118, 210),
                TextAlign = HorizontalAlignment.Center,
                PlaceholderText = "Türkçe karşılığını yazın..."
            };
            txtAnswer.KeyPress += TxtAnswer_KeyPress;
            txtAnswer.TextChanged += TxtAnswer_TextChanged;
            txtAnswer.Enabled = true;
            txtAnswer.ReadOnly = false;
            centerPanel.Controls.Add(txtAnswer);
            
            // Cevap ipucu label'ı
            var lblHint = new Label
            {
                Text = "💡 İpucu: Türkçe karakterler otomatik düzeltilir",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 100, 100),
                Size = new Size(350, 20),
                Location = new Point(75, 185),
                TextAlign = ContentAlignment.MiddleCenter
            };
            centerPanel.Controls.Add(lblHint);
            
            // Buton paneli
            var buttonPanel = new Panel
            {
                Size = new Size(400, 50),
                Location = new Point(50, 220),
                BackColor = Color.Transparent
            };
            centerPanel.Controls.Add(buttonPanel);
            
            // Kontrol et butonu - Modern tasarım
            btnCheck = new Button
            {
                Text = "✅ Kontrol Et",
                Size = new Size(120, 40),
                Location = new Point(0, 5),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCheck.FlatAppearance.BorderSize = 0;
            btnCheck.Click += BtnCheck_Click;
            buttonPanel.Controls.Add(btnCheck);
            
            // Cevabı göster butonu
            btnShowAnswer = new Button
            {
                Text = "👁️ Cevabı Göster",
                Size = new Size(140, 40),
                Location = new Point(130, 5),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnShowAnswer.FlatAppearance.BorderSize = 0;
            btnShowAnswer.Click += BtnShowAnswer_Click;
            buttonPanel.Controls.Add(btnShowAnswer);
            
            // Doğru/Yanlış durumu - Yukarıda
            lblTurkish = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Size = new Size(450, 30),
                Location = new Point(25, 100),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle
            };
            centerPanel.Controls.Add(lblTurkish);
            
            // İlerleme çubuğu
            var progressPanel = new Panel
            {
                Size = new Size(450, 50),
                Location = new Point(25, 310),
                BackColor = Color.Transparent
            };
            centerPanel.Controls.Add(progressPanel);
            
            // Progress bar
            var progressBar = new ProgressBar
            {
                Size = new Size(400, 20),
                Location = new Point(25, 5),
                Style = ProgressBarStyle.Continuous,
                ForeColor = Color.FromArgb(76, 175, 80)
            };
            progressPanel.Controls.Add(progressBar);
            
            lblProgress = new Label
            {
                Text = "0 / 0",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(100, 25),
                Location = new Point(0, 30),
                TextAlign = ContentAlignment.MiddleLeft
            };
            progressPanel.Controls.Add(lblProgress);
            
            // İstatistikler
            lblStats = new Label
            {
                Text = "✅ Doğru: 0 | ❌ Yanlış: 0",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(100, 100, 100),
                Size = new Size(200, 25),
                Location = new Point(250, 30),
                TextAlign = ContentAlignment.MiddleRight
            };
            progressPanel.Controls.Add(lblStats);
            
            // Progress bar'ı güncellemek için referans sakla
            this.Tag = progressBar;
            
            // Sağ panel - Bugünkü çalışma geçmişi
            var rightPanel = new Panel
            {
                Size = new Size(300, 400),
                Location = new Point(760, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(rightPanel);
            
            var lblHistory = new Label
            {
                Text = "📚 Bugünkü Çalışma",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(280, 30),
                Location = new Point(10, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            rightPanel.Controls.Add(lblHistory);
            
            lstTodayHistory = new ListBox
            {
                Size = new Size(280, 350),
                Location = new Point(10, 60),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                ItemHeight = 25
            };
            lstTodayHistory.DrawMode = DrawMode.OwnerDrawFixed;
            lstTodayHistory.DrawItem += LstTodayHistory_DrawItem;
            lstTodayHistory.MouseDoubleClick += LstTodayHistory_MouseDoubleClick;
            rightPanel.Controls.Add(lstTodayHistory);
            
            this.ResumeLayout(false);
        }
        
        private void AnaForm_Paint(object sender, PaintEventArgs e)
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
            int selectedBox = cmbBoxSelection.SelectedIndex + 1; // 0-5 arası index, 1-6 arası kutu
            if (selectedBox > 5) selectedBox = 0; // Tüm kutular için 0
            
            _todayWords = _wordService.GetWordsForToday(50, selectedBox);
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
                txtAnswer.Enabled = false;
                btnCheck.Enabled = false;
            }
            
            UpdateProgress();
        }
        
        private void ShowCurrentWord()
        {
            if (_currentWordIndex < _todayWords.Count)
            {
                _currentWord = _todayWords[_currentWordIndex];
                lblEnglish.Text = $"🎯 {_currentWord.English}";
                txtAnswer.Text = "";
                txtAnswer.Enabled = true;
                txtAnswer.Focus();
                btnCheck.Enabled = true;
                btnShowAnswer.Enabled = true;
                
                // Doğru/yanlış yazısını gizle (yeni kelime geldiğinde)
                if (_currentWordIndex > 0)
                {
                    lblTurkish.Visible = false;
                }
                
                // Kelime değişim animasyonu
                PlayWordChangeAnimation();
            }
            else
            {
                // Eğer cevabı gösterilen kelimeler varsa onları tekrar sor
                if (_showAnswerWords.Count > 0)
                {
                    _todayWords = new List<Word>(_showAnswerWords);
                    _showAnswerWords.Clear();
                    _currentWordIndex = 0;
                    ShowCurrentWord();
                }
                else
                {
                    ShowSessionComplete();
                }
            }
        }
        
        private void PlayWordChangeAnimation()
        {
            // Kelime değişim animasyonu - fade in
            lblEnglish.ForeColor = Color.FromArgb(156, 39, 176);
            var timer = new System.Windows.Forms.Timer();
            var alpha = 0;
            
            timer.Interval = 50;
            timer.Tick += (s, e) =>
            {
                alpha += 25;
                if (alpha >= 255)
                {
                    alpha = 255;
                    timer.Stop();
                    timer.Dispose();
                }
                
                var color = Color.FromArgb(alpha, 156, 39, 176);
                lblEnglish.ForeColor = color;
            };
            timer.Start();
        }
        
        private void ShowSessionComplete()
        {
            lblEnglish.Text = "🎉 Çalışma tamamlandı!";
            txtAnswer.Enabled = false;
            btnCheck.Enabled = false;
            btnShowAnswer.Enabled = false;
            
            var totalAnswered = _correctAnswers + _wrongAnswers;
            var showAnswerCount = _showAnswerWords.Count;
            var successRate = totalAnswered > 0 ? 
                (_correctAnswers * 100.0 / totalAnswered) : 0;
            
            var message = $"🎊 Tebrikler! Çalışma tamamlandı!\n\n" +
                         $"📚 Toplam Kelime: {_originalWords.Count}\n" +
                         $"✅ Doğru: {_correctAnswers}\n" +
                         $"❌ Yanlış: {_wrongAnswers}\n" +
                         $"👁️ Cevabı Gösterilen: {showAnswerCount}\n" +
                         $"📈 Başarı Oranı: {successRate:F1}%";
            
            MessageBox.Show(message, "🎉 Çalışma Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        
        private void UpdateProgress()
        {
            var totalWords = _originalWords.Count;
            var currentProgress = _currentWordIndex + 1;
            var showAnswerCount = _showAnswerWords.Count;
            
            lblProgress.Text = $"📊 {currentProgress} / {_todayWords.Count}";
            lblStats.Text = $"✅ Doğru: {_correctAnswers} | ❌ Yanlış: {_wrongAnswers} | 👁️ Gösterilen: {showAnswerCount}";
            
            // Progress bar'ı güncelle
            if (this.Tag is ProgressBar progressBar && _todayWords.Count > 0)
            {
                var progress = (int)((currentProgress) * 100.0 / _todayWords.Count);
                progressBar.Value = Math.Min(progress, 100);
            }
            
            // Debug: UpdateProgress çağrıldığını göster - KALDIRILDI
            
            // Kutu sayılarını güncelle
            UpdateBoxCounts();
        }
        
        public void UpdateBoxCounts()
        {
            var boxStats = _wordService.GetBoxStatistics();
            
            if (boxCards == null || boxCards.Count == 0)
            {
                return;
            }
            
            for (int i = 0; i < boxCards.Count; i++)
            {
                int boxNumber = i + 1;
                int count = boxStats.ContainsKey(boxNumber) ? boxStats[boxNumber] : 0;
                
                // Kutu kartındaki sayıyı güncelle - UpdateCount metodunu kullan
                boxCards[i].UpdateCount(count);
            }
        }
        
        // UpdateBoxStatistics() metodu kaldırıldı - UpdateBoxCounts() kullanılıyor
        
        private void BtnLoadFile_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Metin dosyaları (*.txt)|*.txt|Tüm dosyalar (*.*)|*.*";
                openFileDialog.Title = "📁 Kelime dosyasını seçin";
                
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _wordService.LoadWordsFromFile(openFileDialog.FileName);
                    LoadTodayWords();
                    UpdateBoxCounts();
                    MessageBox.Show("✅ Kelime dosyası başarıyla yüklendi!", "🎉 Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        
        private void BtnStatistics_Click(object sender, EventArgs e)
        {
            var allWords = _wordService.GetAllWords();
            var totalWords = allWords.Count;
            var totalReviews = allWords.Sum(w => w.ReviewCount);
            var totalCorrect = allWords.Sum(w => w.CorrectCount);
            var totalWrong = allWords.Sum(w => w.WrongCount);
            
            var successRate = totalCorrect + totalWrong > 0 ? 
                (totalCorrect * 100.0 / (totalCorrect + totalWrong)) : 0;
            
            // Güzel istatistik penceresi oluştur
            var statsForm = new StatisticsForm(totalWords, totalReviews, totalCorrect, totalWrong, successRate);
            statsForm.ShowDialog();
        }
        
        private void BoxCard_Click(object sender, EventArgs e)
        {
            BoxCard clickedCard = null;
            
            if (sender is BoxCard boxCard)
            {
                clickedCard = boxCard;
            }
            else if (sender is Label label && label.Parent is BoxCard parentCard)
            {
                clickedCard = parentCard;
            }
            else if (sender is Panel panel && panel is BoxCard panelCard)
            {
                clickedCard = panelCard;
            }
            
            if (clickedCard != null)
            {
                var boxNumber = clickedCard.BoxNumber;
                var wordsInBox = _wordService.GetAllWords().Where(w => w.BoxNumber == boxNumber).ToList();
                
                var detailForm = new BoxDetailForm(boxNumber, wordsInBox);
                detailForm.ShowDialog();
            }
        }
        
        private bool _isProcessingAnswer = false;
        
        private void BtnCheck_Click(object sender, EventArgs e)
        {
            if (_isProcessingAnswer) return; // Çoklu tıklamayı engelle
            
            if (string.IsNullOrWhiteSpace(txtAnswer.Text))
            {
                MessageBox.Show("⚠️ Lütfen bir cevap girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            _isProcessingAnswer = true;
            
            // Türkçe karakterleri normalize et ve karşılaştır
            var userAnswer = NormalizeTurkishText(txtAnswer.Text.Trim());
            var correctAnswer = NormalizeTurkishText(_currentWord.Turkish);
            
            // Çok anlamlı kelimeler için esnek kontrol
            bool isCorrect = CheckMultipleMeanings(userAnswer, correctAnswer);
            
            if (isCorrect)
            {
                _correctAnswers++;
                
                // Debug: Kutu değişimini kontrol et
                var oldBox = _currentWord.BoxNumber;
                _currentWord.MoveToNextBox();
                var newBox = _currentWord.BoxNumber;
                _wordService.SaveData();
                
                // Debug: MessageBox ile kutu değişimini göster - KALDIRILDI
                
                lblTurkish.Text = $"✅ Doğru!";
                lblTurkish.ForeColor = Color.FromArgb(76, 175, 80);
                
                // Bugünkü çalışma geçmişine ekle
                lstTodayHistory.Items.Add($"✅ {_currentWord.English} = {_currentWord.Turkish}");
                
                // Başarı animasyonu
                PlaySuccessAnimation();
            }
            else
            {
                _wrongAnswers++;
                
                // Sağ taraftaki geçmiş tablosundaki gibi doğrudan MoveToPreviousBox() çağır
                _currentWord.MoveToPreviousBox();
                _wordService.SaveData(); // SaveData() çağır
                
                lblTurkish.Text = $"❌ Yanlış! Doğru cevap: {_currentWord.Turkish}";
                lblTurkish.ForeColor = Color.FromArgb(244, 67, 54);
                
                // Bugünkü çalışma geçmişine ekle
                lstTodayHistory.Items.Add($"❌ {_currentWord.English} = {_currentWord.Turkish}");
                
                // Hata animasyonu
                PlayErrorAnimation();
            }
            
            // Cevap kutusunu temizle ve devre dışı bırak
            txtAnswer.Text = "";
            txtAnswer.Enabled = false;
            btnCheck.Enabled = false;
            btnShowAnswer.Enabled = false;
            
            lblTurkish.Visible = true;
            UpdateProgress(); // UpdateProgress() içinde UpdateBoxCounts() çağrılıyor
            
            // 1.5 saniye bekle, sonra sonraki kelimeye geç
            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 1500;
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                timer.Dispose();
                _currentWordIndex++;
                ShowCurrentWord();
                _isProcessingAnswer = false;
            };
            timer.Start();
        }
        
        private string NormalizeTurkishText(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            
            // Türkçe karakterleri normalize et
            text = text.Replace("ı", "i").Replace("İ", "I")
                      .Replace("ğ", "g").Replace("Ğ", "G")
                      .Replace("ü", "u").Replace("Ü", "U")
                      .Replace("ş", "s").Replace("Ş", "S")
                      .Replace("ö", "o").Replace("Ö", "O")
                      .Replace("ç", "c").Replace("Ç", "C");
            
            return text.Trim();
        }
        
        private bool CheckMultipleMeanings(string userAnswer, string correctAnswer)
        {
            // Önce tam eşleşme kontrolü
            if (userAnswer.Equals(correctAnswer, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            
            // Çok anlamlı kelimeler için kontrol (virgülle ayrılmış)
            if (correctAnswer.Contains(","))
            {
                var meanings = correctAnswer.Split(',')
                    .Select(m => m.Trim())
                    .Where(m => !string.IsNullOrEmpty(m))
                    .ToList();
                
                // Kullanıcının cevabı herhangi bir anlamla eşleşiyor mu?
                foreach (var meaning in meanings)
                {
                    if (userAnswer.Equals(meaning, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            
            return false;
        }
        
        private void PlaySuccessAnimation()
        {
            // Başarı animasyonu - yeşil parıltı
            var originalColor = lblEnglish.BackColor;
            var timer = new System.Windows.Forms.Timer();
            var count = 0;
            
            timer.Interval = 100;
            timer.Tick += (s, e) =>
            {
                count++;
                if (count % 2 == 0)
                    lblEnglish.BackColor = Color.FromArgb(76, 175, 80);
                else
                    lblEnglish.BackColor = originalColor;
                
                if (count >= 6)
                {
                    timer.Stop();
                    timer.Dispose();
                    lblEnglish.BackColor = originalColor;
                }
            };
            timer.Start();
        }
        
        private void PlayErrorAnimation()
        {
            // Hata animasyonu - kırmızı titreme
            var originalLocation = lblEnglish.Location;
            var timer = new System.Windows.Forms.Timer();
            var count = 0;
            
            timer.Interval = 50;
            timer.Tick += (s, e) =>
            {
                count++;
                if (count % 2 == 0)
                    lblEnglish.Location = new Point(originalLocation.X + 2, originalLocation.Y);
                else
                    lblEnglish.Location = new Point(originalLocation.X - 2, originalLocation.Y);
                
                if (count >= 10)
                {
                    timer.Stop();
                    timer.Dispose();
                    lblEnglish.Location = originalLocation;
                }
            };
            timer.Start();
        }
        
        private void BtnShowAnswer_Click(object sender, EventArgs e)
        {
            if (_isProcessingAnswer) return; // Çoklu tıklamayı engelle
            
            _isProcessingAnswer = true;
            
            lblTurkish.Text = $"👁️ Cevap: {_currentWord.Turkish}";
            lblTurkish.ForeColor = Color.FromArgb(255, 152, 0);
            lblTurkish.Visible = true;
            
            // Cevabı gösterilen kelimeyi son sıraya ekle
            _showAnswerWords.Add(_currentWord);
            
            // Bugünkü çalışma geçmişine ekle
            lstTodayHistory.Items.Add($"👁️ {_currentWord.English} = {_currentWord.Turkish}");
            
            // Cevap kutusunu temizle ve devre dışı bırak
            txtAnswer.Text = "";
            txtAnswer.Enabled = false;
            btnCheck.Enabled = false;
            btnShowAnswer.Enabled = false;
            
            // 1.5 saniye bekle, sonra sonraki kelimeye geç
            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 1500;
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                timer.Dispose();
                _currentWordIndex++;
                ShowCurrentWord();
                _isProcessingAnswer = false;
            };
            timer.Start();
        }
        
        private void TxtAnswer_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnCheck_Click(sender, e);
                e.Handled = true;
            }
        }
        
        private void TxtAnswer_TextChanged(object sender, EventArgs e)
        {
            // Cevap kutusu rengini değiştir
            if (string.IsNullOrWhiteSpace(txtAnswer.Text))
            {
                txtAnswer.BackColor = Color.White;
            }
            else
            {
                txtAnswer.BackColor = Color.FromArgb(240, 248, 255);
            }
        }
        
        private void AnaForm_KeyDown(object sender, KeyEventArgs e)
        {
            // F11 tuşu ile tam ekran
            if (e.KeyCode == Keys.F11)
            {
                ToggleFullScreen();
            }
            // Escape tuşu ile tam ekrandan çık
            else if (e.KeyCode == Keys.Escape && this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                this.FormBorderStyle = FormBorderStyle.Sizable;
            }
        }
        
        private void ToggleFullScreen()
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                this.FormBorderStyle = FormBorderStyle.Sizable;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                this.FormBorderStyle = FormBorderStyle.None;
            }
        }
        
        private void CmbBoxSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kutu seçimi değiştiğinde kelimeleri yeniden yükle
            LoadTodayWords();
        }
        
        private void LstTodayHistory_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            
            var listBox = sender as ListBox;
            var item = listBox.Items[e.Index].ToString();
            
            // Arka plan rengi
            Color backColor = e.BackColor;
            Color foreColor = e.ForeColor;
            
            if (item.StartsWith("✅"))
            {
                backColor = Color.FromArgb(200, 255, 200); // Açık yeşil
                foreColor = Color.FromArgb(0, 100, 0); // Koyu yeşil
            }
            else if (item.StartsWith("❌"))
            {
                backColor = Color.FromArgb(255, 200, 200); // Açık kırmızı
                foreColor = Color.FromArgb(150, 0, 0); // Koyu kırmızı
            }
            else if (item.StartsWith("👁️"))
            {
                backColor = Color.FromArgb(255, 248, 200); // Açık turuncu
                foreColor = Color.FromArgb(150, 100, 0); // Koyu turuncu
            }
            
            // Çizim
            using (var brush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }
            
            using (var brush = new SolidBrush(foreColor))
            {
                e.Graphics.DrawString(item, e.Font, brush, e.Bounds);
            }
        }
        
        private void LstTodayHistory_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            var listBox = sender as ListBox;
            if (listBox.SelectedIndex >= 0)
            {
                var item = listBox.Items[listBox.SelectedIndex].ToString();
                var newItem = item.StartsWith("✅") ? 
                    item.Replace("✅", "❌") : 
                    item.Replace("❌", "✅");
                
                listBox.Items[listBox.SelectedIndex] = newItem;
                
                // Kelimeyi bul ve kutusunu güncelle
                var englishWord = ExtractEnglishWord(item);
                if (!string.IsNullOrEmpty(englishWord))
                {
                    var word = _wordService.GetAllWords().FirstOrDefault(w => w.English.Equals(englishWord, StringComparison.OrdinalIgnoreCase));
                    if (word != null)
                    {
                        if (newItem.StartsWith("✅"))
                        {
                            // Doğru olarak işaretlendi, bir sonraki kutuya taşı
                            word.MoveToNextBox();
                        }
                        else
                        {
                            // Yanlış olarak işaretlendi, bir önceki kutuya taşı
                            word.MoveToPreviousBox();
                        }
                        
                        // Değişiklikleri kaydet
                        _wordService.SaveData();
                    }
                }
                
                // İstatistikleri güncelle
                UpdateStatsFromHistory();
            }
        }
        
        private string ExtractEnglishWord(string item)
        {
            // "✅ word = translation" formatından "word" kısmını çıkar
            var parts = item.Split('=');
            if (parts.Length >= 1)
            {
                var firstPart = parts[0].Trim();
                // Emoji ve boşlukları temizle
                return firstPart.Substring(2).Trim(); // İlk 2 karakter emoji
            }
            return string.Empty;
        }
        
        private void UpdateStatsFromHistory()
        {
            int correct = 0;
            int wrong = 0;
            int showAnswer = 0;
            
            foreach (string item in lstTodayHistory.Items)
            {
                if (item.StartsWith("✅")) correct++;
                else if (item.StartsWith("❌")) wrong++;
                else if (item.StartsWith("👁️")) showAnswer++;
            }
            
            _correctAnswers = correct;
            _wrongAnswers = wrong;
            UpdateProgress();
        }
        
        private void AnaForm_Resize(object sender, EventArgs e)
        {
            // Responsive tasarım için kontrolleri yeniden konumlandır
            var screenWidth = this.ClientSize.Width;
            var screenHeight = this.ClientSize.Height;
            
            // Ana paneli merkeze hizala
            var centerPanel = this.Controls.OfType<Panel>().FirstOrDefault(p => p.Size.Width == 500);
            if (centerPanel != null)
            {
                centerPanel.Location = new Point((screenWidth - 500) / 2, 100);
            }
            
            // Sol paneli sol tarafa hizala
            var leftPanel = this.Controls.OfType<Panel>().FirstOrDefault(p => p.Size.Width == 200);
            if (leftPanel != null)
            {
                leftPanel.Location = new Point(20, 100);
            }
            
            // Sağ paneli sağ tarafa hizala - 300px genişlik
            var rightPanel = this.Controls.OfType<Panel>().FirstOrDefault(p => p.Size.Width == 300);
            if (rightPanel != null)
            {
                rightPanel.Location = new Point(screenWidth - 320, 100);
                rightPanel.Visible = true; // Her zaman görünür yap
            }
        }
    }
    
    // Kutu kartı sınıfı
    public class BoxCard : Panel
    {
        public int BoxNumber { get; private set; }
        private Label lblBoxNumber;
        private Label lblCount;
        private Label lblInterval;
        private Color _originalColor;
        
        private static readonly Color[] BoxColors = {
            Color.FromArgb(255, 193, 7),   // Kutu 1 - Sarı
            Color.FromArgb(76, 175, 80),   // Kutu 2 - Yeşil
            Color.FromArgb(33, 150, 243),  // Kutu 3 - Mavi
            Color.FromArgb(156, 39, 176),  // Kutu 4 - Mor
            Color.FromArgb(244, 67, 54)    // Kutu 5 - Kırmızı
        };
        
        private static readonly string[] BoxIntervals = {
            "Hemen", "2 gün", "4 gün", "9 gün", "14 gün"
        };
        
        public BoxCard(int boxNumber)
        {
            BoxNumber = boxNumber;
            _originalColor = BoxColors[BoxNumber - 1];
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.Size = new Size(150, 50);
            this.BackColor = _originalColor;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Cursor = Cursors.Hand;
            
            // Sadece ana panel'e tıklama olayı ekle
            this.Click += BoxCard_Click;
            this.MouseEnter += BoxCard_MouseEnter;
            this.MouseLeave += BoxCard_MouseLeave;
            
            // Kutu numarası
            lblBoxNumber = new Label
            {
                Text = $"📦 Kutu {BoxNumber}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(80, 20),
                Location = new Point(5, 5),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblBoxNumber);
            
            // Kelime sayısı
            lblCount = new Label
            {
                Name = "lblCount",
                Text = "0 kelime",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(80, 15),
                Location = new Point(5, 25),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblCount);
            
            // Tekrar süresi
            lblInterval = new Label
            {
                Text = BoxIntervals[BoxNumber - 1],
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.White,
                Size = new Size(60, 15),
                Location = new Point(85, 30),
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblInterval);
        }
        
        private void BoxCard_Click(object sender, EventArgs e)
        {
            // Tıklama animasyonu
            this.BackColor = Color.FromArgb(Math.Min(255, _originalColor.R + 30), 
                                          Math.Min(255, _originalColor.G + 30), 
                                          Math.Min(255, _originalColor.B + 30));
            
            var timer = new System.Windows.Forms.Timer();
            timer.Interval = 150;
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                timer.Dispose();
                this.BackColor = _originalColor;
            };
            timer.Start();
        }
        
        private void BoxCard_MouseEnter(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(Math.Min(255, _originalColor.R + 20), 
                                          Math.Min(255, _originalColor.G + 20), 
                                          Math.Min(255, _originalColor.B + 20));
        }
        
        private void BoxCard_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = _originalColor;
        }
        
        public void UpdateCount(int count)
        {
            // Debug: UpdateCount metodunun çağrıldığını kontrol et
            MessageBox.Show($"UpdateCount çağrıldı!\nKutu: {BoxNumber}\nYeni sayı: {count}\nlblCount null mu: {lblCount == null}", "Debug - UpdateCount");
            
            // UI thread'inde güncelle - BeginInvoke kullan
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => {
                    if (lblCount != null)
                    {
                        lblCount.Text = $"{count} kelime";
                        lblCount.Refresh(); // UI'ı zorla güncelle
                        this.Refresh(); // Tüm kontrolü zorla güncelle
                        MessageBox.Show($"lblCount.Text güncellendi: {lblCount.Text}", "Debug - lblCount Güncellendi");
                    }
                    else
                    {
                        MessageBox.Show("HATA: lblCount null!", "Debug - UpdateCount");
                    }
                }));
            }
            else
            {
                if (lblCount != null)
                {
                    lblCount.Text = $"{count} kelime";
                    lblCount.Refresh(); // UI'ı zorla güncelle
                    this.Refresh(); // Tüm kontrolü zorla güncelle
                    MessageBox.Show($"lblCount.Text güncellendi: {lblCount.Text}", "Debug - lblCount Güncellendi");
                }
                else
                {
                    MessageBox.Show("HATA: lblCount null!", "Debug - UpdateCount");
                }
            }
        }
    }
}