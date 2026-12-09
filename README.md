# YMH219 - Translator: Çok Dilli Sözlük ve Çeviri Uygulaması (API)

<div align="center">

![C#](https://img.shields.io/badge/C%23-.NET%206.0-512BD4?style=for-the-badge&logo=dotnet)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-WinForms-0078D4?style=for-the-badge)
![API](https://img.shields.io/badge/API-MyMemory%20Translation-009688?style=for-the-badge)
![GitHub Pages](https://img.shields.io/badge/Live%20Demo-GitHub%20Pages-222?style=for-the-badge&logo=github)

**🌐 HttpClient + async/await + System.Text.Json | 10 Dil | Sesli Okutma & Geçmiş**

[🌐 Canlı Demo](https://meryemmelek41-mm.github.io/YMH219-Translator/) | [📁 Repo](https://github.com/meryemmelek41-mm/YMH219-Translator)

</div>

---

## 👩‍💻 Öğrenci Bilgileri

| Alan | Bilgi |
|------|-------|
| **Ad Soyad** | Meryem Melek Şimşek |
| **Öğrenci No** | 250541017 |
| **Ders** | YMH219 - Nesne Tabanlı Programlama |
| **Ödev No** | 8 (Ek Uygulama Ödevi) |

---

## 📌 Proje Açıklaması

Bu uygulama dış bir çeviri web servisine (**MyMemory Translation API**) `HttpClient` ile **asenkron (`async/await`)** istek göndererek kullanıcının girdiği metni seçilen hedef dile çeviren çok dilli bir sözlük ve çeviri uygulamasıdır:

- 🌐 **Asenkron API İsteği:** Çeviri yapılırken arayüz iş parçacığı (UI thread) bloklanmaz, buton üzerinde yükleniyor göstergesi görünür
- 🔄 **Hazır 10 Dil & Dil Takası (`⇄`):** Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Japonca, Korece
- 🧩 **JSON Çözümleme:** `System.Text.Json.JsonDocument` ile API yanıtından `translatedText`, `responseStatus` ve `match` alanları ayrıştırılır
- 🛡️ **Ağ ve Servis Hata Yönetimi:** İnternet bağlantısı yokken (`HttpRequestException`), zaman aşımında (`TaskCanceledException`) veya API hatasında uygulama çökmeden kullanıcıya anlaşılır hata mesajı gösterilir
- 📜 **Çeviri Geçmişi & Dışa Aktarma:** Yapılan çeviriler listelenir ve `.txt` dosyasına kaydedilebilir
- 🔊 **Sesli Okutma:** Çevrilen metin `System.Speech` (Web demosunda Web Speech API) ile seslendirilebilir

---

## 🔑 API Tercihi

- **Kullanılan Servis:** **MyMemory Translation API** (`https://api.mymemory.translated.net/get`)
- **Neden Seçildi?** Ücretsiz ve **API anahtarı gerektirmeyen (anahtarsız)** bir REST API'dir. Bu sayede repoya herhangi bir gizli anahtar gömülmez ve ekstra kayıt/yapılandırma olmadan doğrudan çalışır.

---

## 🖼️ Ekran Görüntüleri

### Başarılı Çeviri Görünümü (Türkçe → İngilizce)
![Başarılı Çeviri](Translator/screenshots/translation_success.png)

### Çevrimdışı / Ağ Hatası Yönetimi ve Çeviri Geçmişi
![Çevrimdışı Hata ve Geçmiş](Translator/screenshots/offline_error_and_history.png)

---

## 🏗️ OOP Sınıf Yapısı

| Sınıf | Tür | Sorumluluk | OOP İlkeleri |
|-------|-----|------------|--------------|
| `DilSecenegi` | Model | Dil adı ve ISO kodunu tutar (`ComboBox` için) | Properties, `ToString()` override |
| `CeviriSonucuModel` | Model | Çeviri sonucunu, eşleşme puanını ve zamanı kapsüller | Encapsulation, Properties |
| `CeviriServisi` | Service | `HttpClient` ile API çağrısı, JSON ayrıştırma, `.txt` kayıt, hata yönetimi | Encapsulation, `async/await`, `IDisposable`, Event |
| `FormMain` | View | WinForms arayüzü, asenkron olay yönetimi, `SpeechSynthesizer` | Composition, Event Handler, `SafeInvoke` |

---

## 📦 Kullanılan Teknoloji ve NuGet Paketleri

| Teknoloji / Paket | Versiyon | Açıklama |
|-------------------|----------|----------|
| `System.Net.Http.HttpClient` | .NET 6 Yerleşik | Web API HTTP GET istekleri |
| `System.Text.Json` | .NET 6 Yerleşik | JSON yanıt çözümleme (`JsonDocument`) |
| `System.Speech` | 8.0.0 | Çevrilen metni sesli okutma (TTS) |

---

## 🚀 Kurulum ve Çalıştırma Adımları

### Gereksinimler
- **Windows 10/11**
- **Visual Studio 2022** veya üstü
- **.NET 6.0 SDK**
- **İnternet bağlantısı** (çevrimdışı durumda hata yakalama mekanizması devreye girer)

### Adımlar
```bash
# 1. Repoyu klonla
git clone https://github.com/meryemmelek41-mm/YMH219-Translator.git
cd YMH219-Translator

# 2. Visual Studio'da aç
start Translator.sln

# 3. NuGet paketleri otomatik yüklenir
# 4. F5 ile çalıştırın
```

### 🌐 Web Demo
Tarayıcı üzerinden canlı MyMemory API ile denemek için:  
👉 **https://meryemmelek41-mm.github.io/YMH219-Translator/**

---

## ⚠️ Bilinen Sınırlamalar / Geliştirme Notları

- **Günlük Karakter Limiti:** MyMemory ücretsiz anahtarsız kullanımında IP başına günlük yaklaşık 5.000 karakterlik istek limiti bulunur; limit aşılırsa API hata mesajı döner ve uygulama bunu kullanıcıya bildirir.
- **İnternet Gereksinimi:** Çeviri işlemleri dış web servisine bağlıdır; internet bağlantısı olmadığında çevrimdışı hata uyarısı görüntülenir.
- **Sesli Okutma:** Windows Forms sürümünde `System.Speech` yalnızca Windows'ta çalışır; yüklü olmayan dil paketlerinde sistem varsayılan sesi kullanılır.

---

## 📜 Lisans

Bu proje YMH219 dersi ödev amaçlı hazırlanmıştır.
