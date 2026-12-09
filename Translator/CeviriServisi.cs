using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Translator
{
    /// <summary>
    /// MyMemory ücretsiz web API'si ile asenkron çeviri yapan servis sınıfı.
    /// OOP: Encapsulation & IDisposable — HttpClient yaşam döngüsü, JSON çözümleme ve hata yönetimi burada kapsüllenir.
    /// </summary>
    public class CeviriServisi : IDisposable
    {
        private readonly HttpClient _httpClient;
        private bool _disposed;

        private const string ApiBaseUrl = "https://api.mymemory.translated.net/get";

        // ===== Events =====
        public event Action<string>? OnDurumDegisti;
        public event Action<string>? OnHata;

        public CeviriServisi()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(12)
            };
        }

        /// <summary>
        /// Hazır çok dilli sözlük / çeviri dil listesini döner.
        /// </summary>
        public static List<DilSecenegi> HazirDilleriGetir()
        {
            return new List<DilSecenegi>
            {
                new("tr", "Türkçe"),
                new("en", "İngilizce"),
                new("de", "Almanca"),
                new("fr", "Fransızca"),
                new("es", "İspanyolca"),
                new("it", "İtalyanca"),
                new("ru", "Rusça"),
                new("ar", "Arapça"),
                new("ja", "Japonca"),
                new("ko", "Korece")
            };
        }

        /// <summary>
        /// Verilen metni kaynak dilden hedef dile asenkron olarak çevirir.
        /// Arayüz iş parçacığını (UI thread) bloklamaz.
        /// </summary>
        public async Task<CeviriSonucuModel?> CevirAsync(string metin, string kaynakDil, string hedefDil)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                OnHata?.Invoke("Lütfen çevrilecek bir metin girin.");
                return null;
            }

            if (string.Equals(kaynakDil, hedefDil, StringComparison.OrdinalIgnoreCase))
            {
                OnHata?.Invoke("Kaynak dil ve hedef dil aynı olamaz. Lütfen farklı diller seçin.");
                return null;
            }

            try
            {
                OnDurumDegisti?.Invoke("API'ye bağlanılıyor, çeviri yapılıyor...");

                string encodedText = Uri.EscapeDataString(metin.Trim());
                string langPair = $"{kaynakDil}|{hedefDil}";
                string url = $"{ApiBaseUrl}?q={encodedText}&langpair={Uri.EscapeDataString(langPair)}";

                using HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    OnHata?.Invoke($"Çeviri servisi hata döndürdü (HTTP {(int)response.StatusCode}).");
                    return null;
                }

                string json = await response.Content.ReadAsStringAsync();

                using JsonDocument doc = JsonDocument.Parse(json);
                JsonElement root = doc.RootElement;

                int responseStatus = root.TryGetProperty("responseStatus", out var statusEl)
                    ? statusEl.GetInt32()
                    : 200;

                if (responseStatus != 200)
                {
                    string detay = root.TryGetProperty("responseDetails", out var detEl)
                        ? detEl.GetString() ?? "Bilinmeyen servis hatası"
                        : "Servis isteği işleyemedi.";
                    OnHata?.Invoke($"Çeviri API hatası: {detay}");
                    return null;
                }

                if (!root.TryGetProperty("responseData", out var dataEl) ||
                    !dataEl.TryGetProperty("translatedText", out var transEl))
                {
                    OnHata?.Invoke("API yanıtı beklenen JSON formatında değil.");
                    return null;
                }

                string cevrilen = transEl.GetString() ?? string.Empty;
                double match = dataEl.TryGetProperty("match", out var matchEl) && matchEl.ValueKind == JsonValueKind.Number
                    ? matchEl.GetDouble()
                    : 1.0;

                OnDurumDegisti?.Invoke("✓ Çeviri tamamlandı.");

                return new CeviriSonucuModel
                {
                    KaynakMetin = metin.Trim(),
                    CevrilenMetin = cevrilen,
                    KaynakDil = kaynakDil,
                    HedefDil = hedefDil,
                    EslesmePuani = match
                };
            }
            catch (HttpRequestException)
            {
                OnHata?.Invoke("İnternet bağlantısı kurulamadı veya çeviri servisine ulaşılamıyor. Lütfen ağ bağlantınızı kontrol edin.");
                return null;
            }
            catch (TaskCanceledException)
            {
                OnHata?.Invoke("İstek zaman aşımına uğradı. Lütfen bağlantınızı kontrol edip tekrar deneyin.");
                return null;
            }
            catch (JsonException)
            {
                OnHata?.Invoke("Servisten gelen JSON yanıtı çözümlenemedi.");
                return null;
            }
            catch (Exception ex)
            {
                OnHata?.Invoke($"Beklenmeyen hata: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Çeviri geçmişini .txt dosyasına kaydeder.
        /// </summary>
        public bool GecmisiKaydet(IEnumerable<CeviriSonucuModel> gecmis, string dosyaYolu)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("YMH219 - Çok Dilli Sözlük ve Çeviri Geçmişi");
                sb.AppendLine($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
                sb.AppendLine("Öğrenci: Meryem Melek Şimşek | 250541017");
                sb.AppendLine(new string('─', 55));

                foreach (var item in gecmis)
                {
                    sb.AppendLine($"[{item.Zaman:HH:mm:ss}] {item.KaynakDil.ToUpper()} → {item.HedefDil.ToUpper()}");
                    sb.AppendLine($"  Kaynak : {item.KaynakMetin}");
                    sb.AppendLine($"  Çeviri : {item.CevrilenMetin}");
                    sb.AppendLine();
                }

                File.WriteAllText(dosyaYolu, sb.ToString(), Encoding.UTF8);
                OnDurumDegisti?.Invoke($"Geçmiş kaydedildi: {Path.GetFileName(dosyaYolu)}");
                return true;
            }
            catch (Exception ex)
            {
                OnHata?.Invoke($"Dosya kaydetme hatası: {ex.Message}");
                return false;
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _httpClient.Dispose();
                _disposed = true;
            }
            GC.SuppressFinalize(this);
        }
    }
}
