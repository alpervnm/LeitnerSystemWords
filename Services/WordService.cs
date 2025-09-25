using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using KelimeOgrenme.Models;

namespace KelimeOgrenme.Services
{
    public class WordService
    {
        private List<Word> _words;
        private readonly string _dataFilePath;
        
        public WordService()
        {
            _dataFilePath = Path.Combine(Application.StartupPath, "words_data.json");
            _words = new List<Word>();
            LoadWords();
        }
        
        public void LoadWordsFromFile(string filePath)
        {
            try
            {
                var lines = File.ReadAllLines(filePath, System.Text.Encoding.UTF8);
                var newWords = new List<Word>();
                
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    
                    string english = "";
                    string turkish = "";
                    
                    // Önce mevcut formatları dene: "english:turkish", "english-turkish", "english=turkish"
                    var parts = line.Split(new[] { ':', '-', '=' }, 2);
                    if (parts.Length == 2)
                    {
                        english = parts[0].Trim();
                        turkish = parts[1].Trim();
                    }
                    else
                    {
                        // Yeni format kuralları:
                        // - Tek kelime İngilizce: "apple elma" (boşlukla ayrılmış, : yok)
                        // - Çok kelime İngilizce: "look up to:hayran olmak" (: ile ayrılmış)
                        
                        // Önce ":" işaretini kontrol et
                        var colonIndex = line.IndexOf(':');
                        if (colonIndex > 0)
                        {
                            // ":" işareti var - çok kelime İngilizce
                            // "look up to:hayran olmak" formatı
                            english = line.Substring(0, colonIndex).Trim();
                            turkish = line.Substring(colonIndex + 1).Trim();
                        }
                        else
                        {
                            // ":" işareti yok - tek kelime İngilizce
                            // "apple elma" formatı
                            var words = line.Split(' ');
                            if (words.Length >= 2)
                            {
                                // İlk kelime İngilizce, geri kalanı Türkçe
                                english = words[0].Trim();
                                turkish = string.Join(" ", words.Skip(1)).Trim();
                            }
                            else
                            {
                                // Geçersiz format, atla
                                continue;
                            }
                        }
                    }
                    
                    // Eğer kelime zaten varsa güncelle, yoksa ekle
                    var existingWord = _words.FirstOrDefault(w => w.English.Equals(english, StringComparison.OrdinalIgnoreCase));
                    if (existingWord != null)
                    {
                        existingWord.Turkish = turkish;
                    }
                    else
                    {
                        newWords.Add(new Word { English = english, Turkish = turkish });
                    }
                }
                
                _words.AddRange(newWords);
                SaveWords();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dosya okuma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        public List<Word> GetWordsForToday(int maxCount = 50, int selectedBox = 1)
        {
            List<Word> readyWords;
            
            if (selectedBox >= 1 && selectedBox <= 5)
            {
                // Belirli bir kutudaki kelimeler
                readyWords = _words.Where(w => w.BoxNumber == selectedBox).ToList();
            }
            else
            {
                // Tüm kutulardaki hazır kelimeler
                readyWords = _words.Where(w => w.IsReadyForReview()).ToList();
                
                // Eğer yeterli kelime yoksa, tüm kelimeleri al
                if (readyWords.Count < maxCount)
                {
                    readyWords = _words.OrderBy(w => w.LastReviewed).Take(maxCount).ToList();
                }
            }
            
            // Rastgele seç
            var random = new Random();
            return readyWords.OrderBy(x => random.Next()).Take(maxCount).ToList();
        }
        
        public void UpdateWordResult(Word word, bool isCorrect)
        {
            var oldBox = word.BoxNumber;
            if (isCorrect)
            {
                word.MoveToNextBox();
                System.Diagnostics.Debug.WriteLine($"DOĞRU: '{word.English}' - Kutu {oldBox} -> {word.BoxNumber}");
            }
            else
            {
                word.MoveToPreviousBox();
                System.Diagnostics.Debug.WriteLine($"YANLIŞ: '{word.English}' - Kutu {oldBox} -> {word.BoxNumber}");
            }
            
            // Debug: Kaydetme işlemini kontrol et
            System.Diagnostics.Debug.WriteLine($"Kaydetme öncesi: '{word.English}' - Kutu {word.BoxNumber}");
            SaveData(); // Direkt SaveData() çağır
            System.Diagnostics.Debug.WriteLine($"Kaydetme sonrası: '{word.English}' - Kutu {word.BoxNumber}");
        }
        
        public List<Word> GetAllWords()
        {
            return _words.ToList();
        }
        
        public Dictionary<int, int> GetBoxStatistics()
        {
            return _words.GroupBy(w => w.BoxNumber)
                        .ToDictionary(g => g.Key, g => g.Count());
        }
        
        private void LoadWords()
        {
            try
            {
                if (File.Exists(_dataFilePath))
                {
                    var json = File.ReadAllText(_dataFilePath);
                    _words = JsonConvert.DeserializeObject<List<Word>>(json) ?? new List<Word>();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veri yükleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _words = new List<Word>();
            }
        }
        
        public void SaveData()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_words, Formatting.Indented);
                File.WriteAllText(_dataFilePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veri kaydetme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void SaveWords()
        {
            SaveData();
        }
    }
}
