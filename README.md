# ML.NET ile Görüntü Sınıflandırma Uygulaması (YMH 219 - Ek Uygulama Ödevi 7)

Bu proje, **Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği** bölümü **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında C# Windows Forms ve `Microsoft.ML` (`ML.NET`) kütüphanesi kullanılarak geliştirilmiş görüntü sınıflandırma (Image Classification) masaüstü uygulamasıdır.

## Öğrenci Bilgileri
* **Ad Soyad:** Mohammed Moqbel Abduljalil Al Hemyari
* **Öğrenci No:** 240541605
* **Ders:** YMH 219 - Nesne Tabanlı Programlama

## Kullanılan Teknolojiler ve NuGet Paketleri
* **Dil ve Ortam:** C# (.NET Windows Forms - Visual Studio)
* **Makine Öğrenmesi Kütüphaneleri:** `Microsoft.ML`, `Microsoft.ML.ImageAnalytics`, `Microsoft.ML.Vision`
* **Algoritma:** `LbfgsMaximumEntropy` çok sınıflı sınıflandırma algoritması ve `ImageTransforms` (`LoadImages`, `ResizeImages`, `ExtractPixels`)

## Veri Seti ve Eğitim Ortamı
* **Veri Seti:** 2 kategoriden (`Cat` ve `Dog`) oluşan etiketli yerel görüntü veri seti.
* **Eğitim Ortamı:** Yerel CPU üzerinde çalışma zamanında (Runtime) otomatik eğitim.

## Kurulum ve Çalıştırma Adımları
1. Masaüstünde `Dataset` adında bir klasör oluşturun ve içine kategori adlarıyla alt klasörler (`Cat`, `Dog`) ekleyip eğitim görsellerini yerleştirin.
2. Projeyi Visual Studio ile açın ve NuGet paketlerinin geri yüklenmesini bekleyin.
3. `F5` tuşuna basarak uygulamayı başlatın; model eğitimi tamamlandıktan sonra **Resim Seç** butonuna tıklayarak test görseli seçin.

## Uygulamanın Temel Özellikleri
* **Otomatik Model Eğitimi:** Uygulama açılışında etiketli veri setini okuyarak sınıflandırma modelini asenkron (`Task.Run`) olarak eğitir.
* **Görüntü Seçimi ve Önizleme:** Kullanıcının seçtiği görseli `PictureBox` üzerinde görüntüler.
* **Kategori Tahmini ve Güven Skoru:** Görselin ait olduğu sınıfı ve yüzdelik güven skorunu (`%`) ekrana yazdırır.
* **Hata Yönetimi:** Eksik veri seti veya geçersiz dosya seçimlerinde kullanıcıyı bilgilendirir.

## Bilinen Sınırlamalar / Geliştirme Notları
* Model her açılışta yerel CPU üzerinde küçük bir veri setiyle eğitilmektedir; eğitilen modelin `.zip` olarak diske kaydedilmesi (`mlContext.Model.Save`) sonraki sürümlerde başlangıç süresini daha da kısaltabilir.

## Ekran Görüntüleri
![Cat Kategorisi Tahmin Çıktısı](screenshot1.png%20(7).png)
![Dog Kategorisi Tahmin Çıktısı](screenshot2.png%20(7).png)
