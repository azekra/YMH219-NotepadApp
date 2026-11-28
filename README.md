# 📝 YMH219 - NotepadApp

**Nesne Tabanlı Programlama (YMH 219)** dersi kapsamında **C#** ve **.NET 10 Windows Forms** kullanılarak geliştirilen, notları bilgisayarda kalıcı olarak saklayan masaüstü not defteri uygulamasıdır.

## 📸 Ekran Görüntüleri

### Not kaydetme
![Ana Ekran Görüntüsü](images/notesave.png)

### Note Arama
![Not Düzenleme Ekran Görüntüsü](images/notesearch.png)

### Ana Ekran 
![Not Düzenleme Ekran Görüntüsü](images/mainsc.png)

Bu proje, dosya okuma/yazma işlemleri (**File I/O**), nesnelerin **JSON serileştirme (Serialization)** yöntemiyle kalıcı hâle getirilmesi, sınıf ve koleksiyon yönetimi (`Not`, `List<Not>`) ile hata yönetimi gibi temel programlama kavramlarını uygulamalı olarak göstermek amacıyla geliştirilmiştir. Uygulama kapatılıp yeniden açılsa bile kullanıcının tüm notları korunur.

---

## 🛠️ Kullanılan Teknolojiler ve NuGet Paketleri

* **Programlama Dili:** C#
* **Platform & Framework:** .NET 10 / Windows Forms (WinForms)
* **Dosya İşlemleri (File I/O):** `System.IO` (`File`, `StreamReader`, `StreamWriter`)
* **Serileştirme (Serialization):** `System.Text.Json` (Not listesini JSON formatında kaydetme ve geri yükleme için)
* **Veri Yapıları & OOP:** Özel `Not` sınıfı ve `List<Not>` koleksiyonu
* **Geliştirme Ortamı (IDE):** Visual Studio 2026
* **Sürüm Kontrolü:** Git & GitHub
* **NuGet Paketleri:** Harici bir NuGet paketi kullanılmamıştır. Proje tamamen standart .NET 10 ve Windows Forms kütüphaneleri ile geliştirilmiştir.

---

## 🚀 Kurulum ve Çalıştırma Adımları

Projeyi yerel bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyebilirsiniz:

1. **Gereksinimler:** Bilgisayarınızda **Windows 10/11** işletim sistemi, **.NET 10 SDK** ve **Visual Studio 2026** (veya uyumlu bir sürüm) yüklü olmalıdır.
2. **Depoyu Klonlayın:**
   ```bash
   git clone [https://github.com/azekra/YMH219-NotepadApp.git](https://github.com/azekra/YMH219-NotepadApp.git)
   ```
3. **Projeyi Açın:**
   İndirdiğiniz klasör içerisindeki `.sln` veya `.slnx` çözüm dosyasını **Visual Studio** ile açın.
4. **Derleyin ve Çalıştırın:**
   Üst menüden **Başlat (Start)** butonuna tıklayın veya klavyeden `F5` tuşuna basarak uygulamayı başlatın.

---

## ✨ Uygulamanın Temel Özellikleri

* **Not Yönetimi (CRUD):** Başlık ve içerikten oluşan yeni not ekleme, mevcut notları listeleme, düzenleme ve silme.
* **Kalıcı Depolama (JSON Serileştirme):** Tüm notlar `System.Text.Json` kullanılarak yerel bir JSON dosyasına serileştirilir ve uygulama açıldığında otomatik olarak geri yüklenir.
* **Düz Metin Olarak Dışa Aktarma:** Seçili bir notu `.txt` dosyası olarak bilgisayara dışa aktarma (Export).
* **Tarih ve Zaman Takibi:** Her not için oluşturma ve son düzenleme tarih/saat bilgisi otomatik olarak tutulur.
* **Nesne Tabanlı Yapı:** Not verileri `Not` sınıfı ve `List<Not>` koleksiyonu ile düzenli biçimde yönetilir.
* **Hata Yönetimi:** Veri dosyasının bulunamaması, bozuk JSON formatı veya dosya erişim hataları gibi durumlarda uygulama çökmeden kullanıcıya anlaşılır uyarı mesajları gösterir.

---

## 📝 Bilinen Sınırlamalar ve Geliştirme Notları

* **Yerel Depolama:** Notlar yalnızca uygulamanın çalıştığı bilgisayarda yerel JSON dosyasında saklanmaktadır; bulut senkronizasyonu veya çoklu cihaz desteği bulunmamaktadır.
* **Platform Bağımlılığı:** Windows Forms kullanıldığı için uygulama yalnızca Windows işletim sisteminde çalışmaktadır.
* **Gelecek Geliştirmeler:** İlerleyen sürümlerde başlık/içeriğe göre arama-filtreleme, kategori/etiket desteği ve `RichTextBox` üzerinden zengin metin biçimlendirme (kalın, italik, yazı tipi) özellikleri eklenebilir.
* **Depo Notları:** Derleme çıktıları ve Visual Studio geçici dosyaları (`bin/`, `obj/`, `.vs/`) `.gitignore` dosyası aracılığıyla sürüm kontrolü dışında tutulmaktadır.

---

## 👨‍💻 Geliştirici Bilgileri

* **Ad Soyad:** [Enes Zukra]
* **Öğrenci Numarası:** [250541616]
