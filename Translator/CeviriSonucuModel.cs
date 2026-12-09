using System;

namespace Translator
{
    /// <summary>
    /// ComboBox dil listesi için dil adı ve ISO kodunu tutan model sınıfı.
    /// </summary>
    public class DilSecenegi
    {
        public string Kod { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;

        public DilSecenegi(string kod, string ad)
        {
            Kod = kod;
            Ad = ad;
        }

        public override string ToString() => $"{Ad} ({Kod.ToUpperInvariant()})";
    }

    /// <summary>
    /// Çeviri sonucunu ve meta verilerini kapsülleyen model sınıfı.
    /// OOP: Encapsulation — kaynak/hedef metin, diller, kalite puanı ve zaman damgası burada tutulur.
    /// </summary>
    public class CeviriSonucuModel
    {
        public string KaynakMetin { get; set; } = string.Empty;
        public string CevrilenMetin { get; set; } = string.Empty;
        public string KaynakDil { get; set; } = string.Empty;
        public string HedefDil { get; set; } = string.Empty;
        public double EslesmePuani { get; set; }
        public DateTime Zaman { get; set; } = DateTime.Now;

        public string GetOzet()
        {
            string kisaKaynak = KaynakMetin.Length > 28
                ? KaynakMetin.Substring(0, 28) + "..."
                : KaynakMetin;
            string kisaHedef = CevrilenMetin.Length > 28
                ? CevrilenMetin.Substring(0, 28) + "..."
                : CevrilenMetin;

            return $"[{Zaman:HH:mm:ss}] [{KaynakDil.ToUpper()}→{HedefDil.ToUpper()}] {kisaKaynak} => {kisaHedef}";
        }

        public override string ToString() => GetOzet();
    }
}
