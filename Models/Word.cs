using System;

namespace KelimeOgrenme.Models
{
    public class Word
    {
        public string English { get; set; } = string.Empty;
        public string Turkish { get; set; } = string.Empty;
        public int BoxNumber { get; set; } = 1; // 1-5 arası kutu numarası
        public DateTime LastReviewed { get; set; } = DateTime.MinValue;
        public int ReviewCount { get; set; } = 0;
        public int CorrectCount { get; set; } = 0;
        public int WrongCount { get; set; } = 0;
        
        // Kutuya göre tekrar süreleri (gün cinsinden)
        public static readonly int[] BoxIntervals = { 0, 2, 4, 9, 14 };
        
        public bool IsReadyForReview()
        {
            if (LastReviewed == DateTime.MinValue) return true;
            
            int daysSinceLastReview = (DateTime.Now - LastReviewed).Days;
            return daysSinceLastReview >= BoxIntervals[BoxNumber - 1];
        }
        
        public void MoveToNextBox()
        {
            var oldBox = BoxNumber;
            if (BoxNumber < 5)
            {
                BoxNumber++;
            }
            LastReviewed = DateTime.Now;
            ReviewCount++;
            CorrectCount++;
            
            // Debug: Kutu değişimini konsola yazdır
            System.Diagnostics.Debug.WriteLine($"Kelime '{English}': Kutu {oldBox} -> {BoxNumber}");
        }
        
        public void MoveToPreviousBox()
        {
            if (BoxNumber > 1)
            {
                BoxNumber--;
            }
            LastReviewed = DateTime.Now;
            ReviewCount++;
            WrongCount++;
        }
        
        public void MoveToFirstBox()
        {
            BoxNumber = 1;
            LastReviewed = DateTime.Now;
            ReviewCount++;
            WrongCount++;
        }
    }
}
