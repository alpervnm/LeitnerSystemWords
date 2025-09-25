# İngilizce Kelime Öğrenme Uygulaması

Bu uygulama, spaced repetition (aralıklı tekrar) sistemi kullanarak İngilizce kelime öğrenmenizi sağlar.

## Özellikler

- **5 Kutu Sistemi**: Kelimeler doğru cevaplandıkça daha yüksek kutulara taşınır
- **Zamanlama Sistemi**: Her kutu farklı aralıklarla tekrar edilir
  - Kutu 1: Hemen (yeni kelimeler)
  - Kutu 2: 2 günde bir
  - Kutu 3: 4 günde bir
  - Kutu 4: 9 günde bir
  - Kutu 5: 14 günde bir
- **Günlük 50 Soru**: Her gün maksimum 50 kelime çalışabilirsiniz
- **İstatistik Takibi**: Doğru/yanlış cevap oranlarını takip edin
- **Dosya Yükleme**: Kendi kelime dosyanızı yükleyebilirsiniz

## Kurulum

1. .NET 6.0 SDK'nın yüklü olduğundan emin olun
2. Projeyi derleyin:
   ```
   dotnet build
   ```
3. Uygulamayı çalıştırın:
   ```
   dotnet run
   ```

## Kelime Dosyası Formatı

Kelime dosyanız şu formatta olmalıdır:
```
english:turkish
apple:elma
book:kitap
car:araba
```

Alternatif formatlar:
```
english-turkish
apple-elma
book-kitap

english=turkish
apple=elma
book=kitap
```

## Kullanım

1. Uygulamayı başlatın
2. "Kelime Dosyası Yükle" butonuna tıklayarak kelime dosyanızı seçin
3. Günlük çalışmanıza başlayın
4. İngilizce kelimeyi görüp Türkçe karşılığını yazın
5. "Kontrol Et" butonuna tıklayın veya Enter tuşuna basın
6. Doğru cevaplar bir sonraki kutuya, yanlış cevaplar 1. kutuya gider

## İstatistikler

- **Kutu Durumları**: Her kutuda kaç kelime olduğunu gösterir
- **Genel İstatistikler**: Toplam kelime sayısı, tekrar sayısı ve başarı oranı
- **Günlük İstatistikler**: O günkü doğru/yanlış cevap sayıları

## Teknik Detaylar

- **Framework**: .NET 6.0 Windows Forms
- **Veri Saklama**: JSON dosyası (words_data.json)
- **Kutu Sistemi**: Spaced repetition algoritması
- **Dosya Formatı**: UTF-8 metin dosyası

## Geliştirici Notları

- Kelime verileri `words_data.json` dosyasında saklanır
- Her kelime için son tekrar tarihi ve kutu numarası takip edilir
- Uygulama her başlatıldığında günlük kelimeleri otomatik seçer

