#nullable disable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using KelimeOgrenme.Models;
using KelimeOgrenme.Services;

namespace KelimeOgrenme
{
    public partial class BoxDetailForm : Form
    {
        private int _boxNumber;
        private List<Word> _words;
        
        public BoxDetailForm(int boxNumber, List<Word> words)
        {
            _boxNumber = boxNumber;
            _words = words;
            InitializeComponent();
        }
        
        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form ayarları
            this.Text = $"📦 Kutu {_boxNumber} Detayları";
            this.Size = new Size(800, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 248, 255);
            
            // Başlık
            var lblTitle = new Label
            {
                Text = $"📦 Kutu {_boxNumber} - {_words.Count} Kelime",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                Size = new Size(600, 30),
                Location = new Point(100, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblTitle);
            
            // Kutu bilgisi
            var boxInfo = GetBoxInfo(_boxNumber);
            var lblInfo = new Label
            {
                Text = boxInfo,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 100, 100),
                Size = new Size(600, 40),
                Location = new Point(100, 60),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblInfo);
            
            // Kelime listesi - DataGridView ile daha güzel
            var dataGridView = new DataGridView
            {
                Size = new Size(700, 400),
                Location = new Point(50, 120),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                GridColor = Color.FromArgb(200, 200, 200),
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(248, 250, 252)
                }
            };
            
            // Context menu ekle
            var contextMenu = new ContextMenuStrip();
            var moveToBox1 = new ToolStripMenuItem("1. Kutuya Taşı");
            var moveToBox2 = new ToolStripMenuItem("2. Kutuya Taşı");
            var moveToBox3 = new ToolStripMenuItem("3. Kutuya Taşı");
            var moveToBox4 = new ToolStripMenuItem("4. Kutuya Taşı");
            var moveToBox5 = new ToolStripMenuItem("5. Kutuya Taşı");
            
            moveToBox1.Click += (s, e) => MoveWordToBox(dataGridView, 1);
            moveToBox2.Click += (s, e) => MoveWordToBox(dataGridView, 2);
            moveToBox3.Click += (s, e) => MoveWordToBox(dataGridView, 3);
            moveToBox4.Click += (s, e) => MoveWordToBox(dataGridView, 4);
            moveToBox5.Click += (s, e) => MoveWordToBox(dataGridView, 5);
            
            contextMenu.Items.Add(moveToBox1);
            contextMenu.Items.Add(moveToBox2);
            contextMenu.Items.Add(moveToBox3);
            contextMenu.Items.Add(moveToBox4);
            contextMenu.Items.Add(moveToBox5);
            
            dataGridView.ContextMenuStrip = contextMenu;
            
            // Sütunları ekle
            dataGridView.Columns.Add("English", "İngilizce");
            dataGridView.Columns.Add("Turkish", "Türkçe");
            dataGridView.Columns.Add("LastReview", "Son Tekrar");
            dataGridView.Columns.Add("ReviewCount", "Tekrar Sayısı");
            
            // Sütun genişliklerini ayarla
            dataGridView.Columns["English"].Width = 175;
            dataGridView.Columns["Turkish"].Width = 175;
            dataGridView.Columns["LastReview"].Width = 150;
            dataGridView.Columns["ReviewCount"].Width = 150;
            
            // Verileri ekle
            foreach (var word in _words.OrderBy(w => w.English))
            {
                var lastReview = word.LastReviewed == DateTime.MinValue ? "Hiç" : word.LastReviewed.ToString("dd.MM.yyyy");
                dataGridView.Rows.Add(word.English, word.Turkish, lastReview, word.ReviewCount);
            }
            
            this.Controls.Add(dataGridView);
            
            // İstatistikler
            var stats = $"📊 İstatistikler:\n" +
                       $"• Toplam tekrar: {_words.Sum(w => w.ReviewCount)}\n" +
                       $"• Doğru cevap: {_words.Sum(w => w.CorrectCount)}\n" +
                       $"• Yanlış cevap: {_words.Sum(w => w.WrongCount)}";
            
            var lblStats = new Label
            {
                Text = stats,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(100, 100, 100),
                Size = new Size(700, 60),
                Location = new Point(50, 530),
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(lblStats);
            
            // Kapat butonu
            var btnClose = new Button
            {
                Text = "❌ Kapat",
                Size = new Size(100, 35),
                Location = new Point(350, 600),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
            
            this.ResumeLayout(false);
        }
        
        private string GetBoxInfo(int boxNumber)
        {
            switch (boxNumber)
            {
                case 1:
                    return "🆕 Yeni kelimeler - Hemen tekrar edilir";
                case 2:
                    return "🔄 2 günde bir tekrar edilir";
                case 3:
                    return "⏰ 4 günde bir tekrar edilir";
                case 4:
                    return "📅 9 günde bir tekrar edilir";
                case 5:
                    return "🏆 14 günde bir tekrar edilir - Uzman seviye";
                default:
                    return "";
            }
        }
        
        private void MoveWordToBox(DataGridView dataGridView, int targetBox)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridView.SelectedRows[0];
                var englishWord = selectedRow.Cells["English"].Value.ToString();
                
                // Kelimeyi bul ve kutusunu değiştir
                var word = _words.FirstOrDefault(w => w.English == englishWord);
                if (word != null)
                {
                    word.BoxNumber = targetBox;
                    word.LastReviewed = DateTime.Now;
                    
                    // WordService'e kaydet
                    var wordService = new WordService();
                    wordService.SaveData();
                    
                    MessageBox.Show($"'{englishWord}' kelimesi {targetBox}. kutuya taşındı!", 
                                  "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Ana formdaki kutu sayılarını güncelle
                    var mainForm = Application.OpenForms.OfType<AnaForm>().FirstOrDefault();
                    if (mainForm != null)
                    {
                        mainForm.UpdateBoxCounts();
                    }
                    
                    // Formu yenile
                    this.Close();
                }
            }
        }
    }
}
