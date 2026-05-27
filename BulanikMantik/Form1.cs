using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace BulanikMantik
{
    public partial class Form1 : Form
    {
        // Sabitler: Çıkışlar için centroid noktaları (PDF'deki yamuk fonksiyonların tam centroid'leri)
        private readonly double[] DETERJAN_CENTROIDS = { 35, 85, 150, 170, 240 }; // ÇOK AZ, AZ, ORTA, FAZLA, ÇOK FAZLA
        private readonly double[] SURE_CENTROIDS = { 31.7, 39.9, 57.5, 65, 92.7 }; // KISA, NORMAL KISA, ORTA, NORMAL UZUN, UZUN
        private readonly double[] DEVIR_HAZI_CENTROIDS = { 0.5, 2.75, 5, 5.5, 9.5 }; // HASSAS, NORMAL HASSAS, ORTA, NORMAL GÜÇLÜ, GÜÇLÜ

        public Form1()
        {
            InitializeComponent();

            // NumericUpDown kontrollerinin aralıklarını ve ondalık ayarlarını yap
            if (nudHassaslik != null)
            {
                nudHassaslik.Minimum = 0;
                nudHassaslik.Maximum = 10;
                nudHassaslik.DecimalPlaces = 2;
                nudHassaslik.Increment = 0.1M;
            }

            if (nudKirlilik != null)
            {
                nudKirlilik.Minimum = 0;
                nudKirlilik.Maximum = 10;
                nudKirlilik.DecimalPlaces = 2;
                nudKirlilik.Increment = 0.1M;
            }

            if (nudMiktar != null)
            {
                nudMiktar.Minimum = 0;
                nudMiktar.Maximum = 10;
                nudMiktar.DecimalPlaces = 2;
                nudMiktar.Increment = 0.1M;
            }

            // ListBox'ların fontunu monospaced yaparak hizalamayı iyileştir
            if (listBoxGiris != null)
                listBoxGiris.Font = new Font("Consolas", 10);
            if (listBoxMamdani != null)
                listBoxMamdani.Font = new Font("Consolas", 10);

            // Çıkış etiketlerini başlangıçta temizle
            if (lblDeterjan != null) lblDeterjan.Text = "";
            if (lblSure != null) lblSure.Text = "";
            if (lblHiz != null) lblHiz.Text = "";

            // Chart'ları başlangıçta çiz (sabit üyelik fonksiyonları)
            CizHassaslikGrafik();
            CizMiktarGrafik();
            CizKirlilikGrafik();
            CizDeterjanGrafik();
            CizSureGrafik();
            CizDevirHiziGrafik();
        }

        // Üçgen üyelik fonksiyonu
        private double UcgenUyelikFonksiyonu(double x, double a, double b, double c)
        {
            if (x <= a || x >= c)
                return 0;
            else if (Math.Abs(x - b) < double.Epsilon)
                return 1;
            else if (x < b)
                return (x - a) / (b - a);
            else
                return (c - x) / (c - b);
        }

        // Deterjan için ağırlıklı ortalama hesaplayan metod
        private double HesaplaDeterjanAgirlikliOrtalama(double[] etkinlikDereceleri, string[] aktifDeterjanEtiketleri)
        {
            double pay = 0, payda = 0;
            string[] deterjanEtiketler = { "ÇOK AZ", "AZ", "ORTA", "FAZLA", "ÇOK FAZLA" };

            listBoxMamdani?.Items.Add("Deterjan Miktarı Hesaplama (Ağırlıklı Ortalama):");
            for (int i = 0; i < etkinlikDereceleri.Length; i++)
            {
                if (etkinlikDereceleri[i] > 0)
                {
                    int index = Array.IndexOf(deterjanEtiketler, aktifDeterjanEtiketleri[i]);
                    double centroid = DETERJAN_CENTROIDS[index];
                    pay += etkinlikDereceleri[i] * centroid;
                    payda += etkinlikDereceleri[i];
                    listBoxMamdani?.Items.Add($"  Kural {i + 1}: Etkinlik = {etkinlikDereceleri[i]:F7}, Centroid = {centroid:F2} ({aktifDeterjanEtiketleri[i]})");
                }
            }

            double sonuc = payda > 0 ? pay / payda : 0;
            listBoxMamdani?.Items.Add($"  Toplam Pay: {pay:F7}, Toplam Payda: {payda:F7}");
            listBoxMamdani?.Items.Add($"  Deterjan Miktarı: {sonuc:F2} g");
            listBoxMamdani?.Items.Add(new string('-', 70));

            return sonuc;
        }

        // Süre için ağırlıklı ortalama hesaplayan metod
        private double HesaplaSureAgirlikliOrtalama(double[] etkinlikDereceleri, string[] aktifSureEtiketleri)
        {
            double pay = 0, payda = 0;
            string[] sureEtiketler = { "KISA", "NORMAL KISA", "ORTA", "NORMAL UZUN", "UZUN" };

            listBoxMamdani?.Items.Add("Yıkama Süresi Hesaplama (Ağırlıklı Ortalama):");
            for (int i = 0; i < etkinlikDereceleri.Length; i++)
            {
                if (etkinlikDereceleri[i] > 0)
                {
                    int index = Array.IndexOf(sureEtiketler, aktifSureEtiketleri[i]);
                    double centroid = SURE_CENTROIDS[index];
                    pay += etkinlikDereceleri[i] * centroid;
                    payda += etkinlikDereceleri[i];
                    listBoxMamdani?.Items.Add($"  Kural {i + 1}: Etkinlik = {etkinlikDereceleri[i]:F7}, Centroid = {centroid:F2} ({aktifSureEtiketleri[i]})");
                }
            }

            double sonuc = payda > 0 ? pay / payda : 0;
            listBoxMamdani?.Items.Add($"  Toplam Pay: {pay:F7}, Toplam Payda: {payda:F7}");
            listBoxMamdani?.Items.Add($"  Yıkama Süresi: {sonuc:F2} dk");
            listBoxMamdani?.Items.Add(new string('-', 70));

            return sonuc;
        }

        // Devir Hızı için ağırlıklı ortalama hesaplayan metod
        private double HesaplaDevirHiziAgirlikliOrtalama(double[] etkinlikDereceleri, string[] aktifDevirHiziEtiketleri)
        {
            double pay = 0, payda = 0;
            string[] devirHiziEtiketler = { "HASSAS", "NORMAL HASSAS", "ORTA", "NORMAL GÜÇLÜ", "GÜÇLÜ" };

            listBoxMamdani?.Items.Add("Devir Hızı Hesaplama (Ağırlıklı Ortalama):");
            for (int i = 0; i < etkinlikDereceleri.Length; i++)
            {
                if (etkinlikDereceleri[i] > 0)
                {
                    int index = Array.IndexOf(devirHiziEtiketler, aktifDevirHiziEtiketleri[i]);
                    double centroid = DEVIR_HAZI_CENTROIDS[index];
                    pay += etkinlikDereceleri[i] * centroid;
                    payda += etkinlikDereceleri[i];
                    listBoxMamdani?.Items.Add($"  Kural {i + 1}: Etkinlik = {etkinlikDereceleri[i]:F7}, Centroid = {centroid:F2} ({aktifDevirHiziEtiketleri[i]})");
                }
            }

            double sonuc = payda > 0 ? pay / payda : 0;
            listBoxMamdani?.Items.Add($"  Toplam Pay: {pay:F7}, Toplam Payda: {payda:F7}");
            listBoxMamdani?.Items.Add($"  Devir Hızı: {sonuc:F2}");
            listBoxMamdani?.Items.Add(new string('-', 70));

            return sonuc;
        }

        // Centroid yöntemi için integral hesaplama yardımcı metodları
        private double IntegrateLinear(double x1, double x2, double y1, double y2, bool multiplyByX)
        {
            if (x1 >= x2) return 0;
            double m = (y2 - y1) / (x2 - x1);
            double c = y1 - m * x1;
            if (multiplyByX)
                return (m / 3) * (x2 * x2 * x2 - x1 * x1 * x1) + (c / 2) * (x2 * x2 - x1 * x1);
            else
                return (m / 2) * (x2 * x2 - x1 * x1) + c * (x2 - x1);
        }

        // Deterjan için centroid hesaplama (sadece üçgen)
        private double HesaplaDeterjanCentroid(double[] etkinlikDereceleri, string[] aktifDeterjanEtiketleri)
        {
            double pay = 0, payda = 0;
            Dictionary<string, (double a, double b, double c)> uyelikFonksiyonlari = new Dictionary<string, (double, double, double)>
            {
                { "ÇOK AZ", (0, 35, 85) },
                { "AZ", (20, 85, 150) },
                { "ORTA", (85, 150, 215) }, //burda mesela %30 etkili olduysa 150*%30 etki gibi düşünülebilir.
                                            //Burda da ilk bulanıklaştırma yaparkenki yaptığımız işlemi yapıyoruz .
                                            //85 ile 215 uç noktadır ikisi arasındaki değerli uyum sağlar 
                { "FAZLA", (130, 170, 210) },
                { "ÇOK FAZLA", (200, 240, 280) }
            };

            listBoxMamdani?.Items.Add("Deterjan Miktarı Hesaplama (Centroid Yöntemi):");
            for (int i = 0; i < etkinlikDereceleri.Length; i++)
            {
                if (etkinlikDereceleri[i] <= 0) continue;
                string etiket = aktifDeterjanEtiketleri[i];
                var (a, b, c) = uyelikFonksiyonlari[etiket];

                double x1 = a, x2 = b, x3 = c;
                if (etkinlikDereceleri[i] < 1)
                {
                    double h = etkinlikDereceleri[i];
                    x1 = b - (b - a) * h;
                    x3 = b + (c - b) * h;
                }
                pay += IntegrateLinear(x1, x2, 0, etkinlikDereceleri[i], true) + IntegrateLinear(x2, x3, etkinlikDereceleri[i], 0, true);
                payda += IntegrateLinear(x1, x2, 0, etkinlikDereceleri[i], false) + IntegrateLinear(x2, x3, etkinlikDereceleri[i], 0, false);
                listBoxMamdani?.Items.Add($"  Kural {i + 1}: Etkinlik = {etkinlikDereceleri[i]:F7}, Etiket = {etiket}");
            }

            double sonuc = payda > 0 ? pay / payda : 0;
            listBoxMamdani?.Items.Add($"  Toplam Pay: {pay:F7}, Toplam Payda: {payda:F7}");
            listBoxMamdani?.Items.Add($"  Deterjan Miktarı: {sonuc:F2} g");
            listBoxMamdani?.Items.Add(new string('-', 70));

            return sonuc;
        }

        // Süre için centroid hesaplama (sadece üçgen)
        private double HesaplaSureCentroid(double[] etkinlikDereceleri, string[] aktifSureEtiketleri)
        {
            double pay = 0, payda = 0;
            Dictionary<string, (double a, double b, double c)> uyelikFonksiyonlari = new Dictionary<string, (double, double, double)>
            {
                { "KISA", (-10, 31.7, 39.9) },
                { "NORMAL KISA", (22.3, 39.9, 57.5) },
                { "ORTA", (39.9, 57.5, 75.1) },
                { "NORMAL UZUN", (50, 65, 80) },
                { "UZUN", (75, 92.7, 110) }
            };

            listBoxMamdani?.Items.Add("Yıkama Süresi Hesaplama (Centroid Yöntemi):");
            for (int i = 0; i < etkinlikDereceleri.Length; i++)
            {
                if (etkinlikDereceleri[i] <= 0) continue;
                string etiket = aktifSureEtiketleri[i];
                var (a, b, c) = uyelikFonksiyonlari[etiket];

                double x1 = a, x2 = b, x3 = c;
                if (etkinlikDereceleri[i] < 1)
                {
                    double h = etkinlikDereceleri[i];
                    x1 = b - (b - a) * h;
                    x3 = b + (c - b) * h;
                }
                pay += IntegrateLinear(x1, x2, 0, etkinlikDereceleri[i], true) + IntegrateLinear(x2, x3, etkinlikDereceleri[i], 0, true);
                payda += IntegrateLinear(x1, x2, 0, etkinlikDereceleri[i], false) + IntegrateLinear(x2, x3, etkinlikDereceleri[i], 0, false);
                listBoxMamdani?.Items.Add($"  Kural {i + 1}: Etkinlik = {etkinlikDereceleri[i]:F7}, Etiket = {etiket}");
            }

            double sonuc = payda > 0 ? pay / payda : 0;
            listBoxMamdani?.Items.Add($"  Toplam Pay: {pay:F7}, Toplam Payda: {payda:F7}");
            listBoxMamdani?.Items.Add($"  Yıkama Süresi: {sonuc:F2} dk");
            listBoxMamdani?.Items.Add(new string('-', 70));

            return sonuc;
        }

        // Devir Hızı için centroid hesaplama (sadece üçgen)
        private double HesaplaDevirHiziCentroid(double[] etkinlikDereceleri, string[] aktifDevirHiziEtiketleri)
        {
            double pay = 0, payda = 0;
            Dictionary<string, (double a, double b, double c)> uyelikFonksiyonlari = new Dictionary<string, (double, double, double)>
            {
                { "HASSAS", (-2, 0.5, 2) },
                { "NORMAL HASSAS", (0.5, 2.75, 5) },
                { "ORTA", (2.75, 5, 7.25) },
                { "NORMAL GÜÇLÜ", (4, 5.5, 7) },
                { "GÜÇLÜ", (7, 9.5, 12) }
            };

            listBoxMamdani?.Items.Add("Devir Hızı Hesaplama (Centroid Yöntemi):");
            for (int i = 0; i < etkinlikDereceleri.Length; i++)
            {
                if (etkinlikDereceleri[i] <= 0) continue;
                string etiket = aktifDevirHiziEtiketleri[i];
                var (a, b, c) = uyelikFonksiyonlari[etiket];

                double x1 = a, x2 = b, x3 = c;
                if (etkinlikDereceleri[i] < 1)
                {
                    double h = etkinlikDereceleri[i];
                    x1 = b - (b - a) * h;
                    x3 = b + (c - b) * h;
                }
                pay += IntegrateLinear(x1, x2, 0, etkinlikDereceleri[i], true) + IntegrateLinear(x2, x3, etkinlikDereceleri[i], 0, true);
                payda += IntegrateLinear(x1, x2, 0, etkinlikDereceleri[i], false) + IntegrateLinear(x2, x3, etkinlikDereceleri[i], 0, false);
                listBoxMamdani?.Items.Add($"  Kural {i + 1}: Etkinlik = {etkinlikDereceleri[i]:F7}, Etiket = {etiket}");
            }

            double sonuc = payda > 0 ? pay / payda : 0;
            listBoxMamdani?.Items.Add($"  Toplam Pay: {pay:F7}, Toplam Payda: {payda:F7}");
            listBoxMamdani?.Items.Add($"  Devir Hızı: {sonuc:F2}");
            listBoxMamdani?.Items.Add(new string('-', 70));

            return sonuc;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Giriş Değerlerini Al
                if (nudHassaslik == null || nudKirlilik == null || nudMiktar == null)
                    throw new Exception("Giriş kontrolleri eksik.");

                double hassasiyet = (double)nudHassaslik.Value;
                double kirlilikSeviyesi = (double)nudKirlilik.Value;
                double camasirMiktari = (double)nudMiktar.Value;

                // 2. Bulanıklaştırma: Girişlerin üyelik derecelerini hesapla
                double[] hassasiyetDizisi = {
                    UcgenUyelikFonksiyonu(hassasiyet, -4, 0.25, 4),   // SAĞLAM
                    UcgenUyelikFonksiyonu(hassasiyet, 3, 5, 7),       // ORTA
                    UcgenUyelikFonksiyonu(hassasiyet, 5.5, 10.25, 14) // HASSAS
                };

                double[] kirlilikDizisi = {
                    UcgenUyelikFonksiyonu(kirlilikSeviyesi, -4.5, 0.25, 4.5), // KÜÇÜK
                    UcgenUyelikFonksiyonu(kirlilikSeviyesi, 3, 5, 7),        // ORTA
                    UcgenUyelikFonksiyonu(kirlilikSeviyesi, 5.5, 10.25, 15)  // BÜYÜK
                };

                double[] camasirMiktariDizisi = {
                    UcgenUyelikFonksiyonu(camasirMiktari, -4, 0.25, 4),   // KÜÇÜK
                    UcgenUyelikFonksiyonu(camasirMiktari, 3, 5, 7),       // ORTA
                    UcgenUyelikFonksiyonu(camasirMiktari, 5.5, 10.25, 14) // BÜYÜK
                };

                string[] hassasiyetEtiketleri = { "SAĞLAM", "ORTA", "HASSAS" };
                string[] kirlilikEtiketleri = { "KÜÇÜK", "ORTA", "BÜYÜK" };
                string[] camasirMiktariEtiketleri = { "KÜÇÜK", "ORTA", "BÜYÜK" };

                // 3. Girişlerin üyelik derecelerini listBoxGiris'e ekle
                listBoxGiris?.Items.Clear();
                listBoxGiris?.Items.Add("Hassaslık:".PadRight(12));
                listBoxGiris?.Items.Add($"  SAĞLAM: {hassasiyetDizisi[0]:F7}".PadRight(30));
                listBoxGiris?.Items.Add($"  ORTA  : {hassasiyetDizisi[1]:F7}".PadRight(30));
                listBoxGiris?.Items.Add($"  HASSAS: {hassasiyetDizisi[2]:F7}".PadRight(30));
                listBoxGiris?.Items.Add("Miktar:".PadRight(12));
                listBoxGiris?.Items.Add($"  KÜÇÜK : {camasirMiktariDizisi[0]:F7}".PadRight(30));
                listBoxGiris?.Items.Add($"  ORTA  : {camasirMiktariDizisi[1]:F7}".PadRight(30));
                listBoxGiris?.Items.Add($"  BÜYÜK : {camasirMiktariDizisi[2]:F7}".PadRight(30));
                listBoxGiris?.Items.Add("Kirlilik:".PadRight(12));
                listBoxGiris?.Items.Add($"  KÜÇÜK : {kirlilikDizisi[0]:F7}".PadRight(30));
                listBoxGiris?.Items.Add($"  ORTA  : {kirlilikDizisi[1]:F7}".PadRight(30));
                listBoxGiris?.Items.Add($"  BÜYÜK : {kirlilikDizisi[2]:F7}".PadRight(30));

                // 4. Giriş grafiklerini güncelle
                CizHassaslikGrafik(hassasiyet);
                CizMiktarGrafik(camasirMiktari);
                CizKirlilikGrafik(kirlilikSeviyesi);

                // 5. Kural tabanı (27 kural, PDF ile tam uyumlu)
                string[,] kuralTabani = new string[27, 6]
                {
                    // HASSASLIK, KİRLİLİK, MİKTAR, DETERJAN, SÜRE, DÖNÜŞ HIZI
                    { "HASSAS", "KÜÇÜK", "KÜÇÜK", "ÇOK AZ", "KISA", "HASSAS" },
                    { "HASSAS", "ORTA", "KÜÇÜK", "AZ", "KISA", "NORMAL HASSAS" },
                    { "HASSAS", "BÜYÜK", "KÜÇÜK", "ORTA", "NORMAL KISA", "ORTA" },
                    { "HASSAS", "KÜÇÜK", "ORTA", "ORTA", "KISA", "HASSAS" },
                    { "HASSAS", "ORTA", "ORTA", "ORTA", "NORMAL KISA", "NORMAL HASSAS" },
                    { "HASSAS", "BÜYÜK", "ORTA", "FAZLA", "ORTA", "ORTA" },
                    { "HASSAS", "KÜÇÜK", "BÜYÜK", "ORTA", "NORMAL KISA", "NORMAL HASSAS" },
                    { "HASSAS", "ORTA", "BÜYÜK", "FAZLA", "ORTA", "NORMAL HASSAS" },
                    { "HASSAS", "BÜYÜK", "BÜYÜK", "FAZLA", "NORMAL UZUN", "ORTA" },
                    { "ORTA", "KÜÇÜK", "KÜÇÜK", "AZ", "NORMAL KISA", "NORMAL HASSAS" },
                    { "ORTA", "ORTA", "KÜÇÜK", "ORTA", "KISA", "ORTA" },
                    { "ORTA", "BÜYÜK", "KÜÇÜK", "FAZLA", "ORTA", "NORMAL GÜÇLÜ" },
                    { "ORTA", "KÜÇÜK", "ORTA", "ORTA", "NORMAL KISA", "NORMAL HASSAS" },
                    { "ORTA", "ORTA", "ORTA", "ORTA", "ORTA", "ORTA" },
                    { "ORTA", "BÜYÜK", "ORTA", "FAZLA", "NORMAL UZUN", "NORMAL GÜÇLÜ" },
                    { "ORTA", "KÜÇÜK", "BÜYÜK", "ORTA", "NORMAL KISA", "NORMAL HASSAS" },
                    { "ORTA", "ORTA", "BÜYÜK", "FAZLA", "ORTA", "NORMAL GÜÇLÜ" },
                    { "ORTA", "BÜYÜK", "BÜYÜK", "ÇOK FAZLA", "UZUN", "NORMAL GÜÇLÜ" },
                    { "SAĞLAM", "KÜÇÜK", "KÜÇÜK", "AZ", "KISA", "NORMAL GÜÇLÜ" },
                    { "SAĞLAM", "ORTA", "KÜÇÜK", "ORTA", "NORMAL KISA", "NORMAL GÜÇLÜ" },
                    { "SAĞLAM", "BÜYÜK", "KÜÇÜK", "FAZLA", "ORTA", "GÜÇLÜ" },
                    { "SAĞLAM", "KÜÇÜK", "ORTA", "ORTA", "NORMAL KISA", "NORMAL GÜÇLÜ" },
                    { "SAĞLAM", "ORTA", "ORTA", "FAZLA", "ORTA", "GÜÇLÜ" },
                    { "SAĞLAM", "BÜYÜK", "ORTA", "ÇOK FAZLA", "ORTA", "GÜÇLÜ" },
                    { "SAĞLAM", "KÜÇÜK", "BÜYÜK", "FAZLA", "NORMAL UZUN", "NORMAL GÜÇLÜ" },
                    { "SAĞLAM", "ORTA", "BÜYÜK", "FAZLA", "UZUN", "NORMAL GÜÇLÜ" },
                    { "SAĞLAM", "BÜYÜK", "BÜYÜK", "ÇOK FAZLA", "UZUN", "GÜÇLÜ" }
                };

                // 6. Tetiklenen kuralların etkinlik derecelerini hesapla
                double[] etkinlikDereceleri = new double[27];
                string[] aktifDeterjanEtiketleri = new string[27];
                string[] aktifSureEtiketleri = new string[27];
                string[] aktifDevirHiziEtiketleri = new string[27];

                listBoxMamdani?.Items.Clear();
                listBoxMamdani?.Items.Add("Tetiklenen Kurallar (Mamdani Değerleri):");
                listBoxMamdani?.Items.Add(new string('-', 70));

                string baslik = "HASSASLIK".PadRight(12) +
                                "KİRLİLİK".PadRight(12) +
                                "MİKTAR".PadRight(12) +
                                "DETERJAN".PadRight(12) +
                                "SÜRE".PadRight(12) +
                                "DÖNÜŞ HIZI".PadRight(12) +
                                "ETKİNLİK";
                listBoxMamdani?.Items.Add(baslik);
                listBoxMamdani?.Items.Add(new string('-', 70));

                for (int i = 0; i < 27; i++)
                {
                    int hassasiyetIndex = Array.IndexOf(hassasiyetEtiketleri, kuralTabani[i, 0]);
                    int kirlilikIndex = Array.IndexOf(kirlilikEtiketleri, kuralTabani[i, 1]);
                    int miktarIndex = Array.IndexOf(camasirMiktariEtiketleri, kuralTabani[i, 2]);

                    etkinlikDereceleri[i] = Math.Min(Math.Min(hassasiyetDizisi[hassasiyetIndex], kirlilikDizisi[kirlilikIndex]), camasirMiktariDizisi[miktarIndex]);

                    aktifDeterjanEtiketleri[i] = kuralTabani[i, 3];
                    aktifSureEtiketleri[i] = kuralTabani[i, 4];
                    aktifDevirHiziEtiketleri[i] = kuralTabani[i, 5];

                    if (etkinlikDereceleri[i] > 0)
                    {
                        string satir = kuralTabani[i, 0].PadRight(12) +
                                       kuralTabani[i, 1].PadRight(12) +
                                       kuralTabani[i, 2].PadRight(12) +
                                       kuralTabani[i, 3].PadRight(12) +
                                       kuralTabani[i, 4].PadRight(12) +
                                       kuralTabani[i, 5].PadRight(12) +
                                       $"{etkinlikDereceleri[i]:F7}";
                        listBoxMamdani?.Items.Add(satir);
                    }
                }
                listBoxMamdani?.Items.Add(new string('-', 70));

                // 7. Çıkış değerlerini ayrı ayrı hesapla (Ağırlıklı Ortalama ve Centroid)
                double deterjanSonucAgirlikli = HesaplaDeterjanAgirlikliOrtalama(etkinlikDereceleri, aktifDeterjanEtiketleri);
                double sureSonucAgirlikli = HesaplaSureAgirlikliOrtalama(etkinlikDereceleri, aktifSureEtiketleri);
                double devirHiziSonucAgirlikli = HesaplaDevirHiziAgirlikliOrtalama(etkinlikDereceleri, aktifDevirHiziEtiketleri);

                double deterjanSonucCentroid = HesaplaDeterjanCentroid(etkinlikDereceleri, aktifDeterjanEtiketleri);
                double sureSonucCentroid = HesaplaSureCentroid(etkinlikDereceleri, aktifSureEtiketleri);
                double devirHiziSonucCentroid = HesaplaDevirHiziCentroid(etkinlikDereceleri, aktifDevirHiziEtiketleri);

                // 8. Sonuçları ekranda göster (Centroid sonuçlarını gösteriyoruz)
                if (lblDeterjan != null) lblDeterjan.Text = $"{deterjanSonucCentroid:F2} g";
                if (lblSure != null) lblSure.Text = $"{sureSonucCentroid:F2} dk";
                if (lblHiz != null) lblHiz.Text = $"{devirHiziSonucCentroid:F2}";

                // 9. Çıkış grafiklerini güncelle
                CizDeterjanGrafik(deterjanSonucCentroid, etkinlikDereceleri, aktifDeterjanEtiketleri);
                CizSureGrafik(sureSonucCentroid, etkinlikDereceleri, aktifSureEtiketleri);
                CizDevirHiziGrafik(devirHiziSonucCentroid, etkinlikDereceleri, aktifDevirHiziEtiketleri);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Hassaslık grafiğini çiz
        private void CizHassaslikGrafik(double? deger = null)
        {
            if (chartHassaslik == null) return;
            chartHassaslik.Series.Clear();
            chartHassaslik.ChartAreas.Clear();
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Minimum = -4;
            chartArea.AxisX.Maximum = 14;
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = 1;
            chartHassaslik.ChartAreas.Add(chartArea);

            Series seriesSaglam = new Series("SAĞLAM") { ChartType = SeriesChartType.Spline, Color = Color.Blue };
            seriesSaglam.Points.AddXY(-4, 0);
            seriesSaglam.Points.AddXY(0.25, 1);
            seriesSaglam.Points.AddXY(4, 0);
            chartHassaslik.Series.Add(seriesSaglam);

            Series seriesOrta = new Series("ORTA") { ChartType = SeriesChartType.Spline, Color = Color.Green };
            seriesOrta.Points.AddXY(3, 0);
            seriesOrta.Points.AddXY(5, 1);
            seriesOrta.Points.AddXY(7, 0);
            chartHassaslik.Series.Add(seriesOrta);

            Series seriesHassas = new Series("HASSAS") { ChartType = SeriesChartType.Spline, Color = Color.Red };
            seriesHassas.Points.AddXY(5.5, 0);
            seriesHassas.Points.AddXY(10.25, 1);
            seriesHassas.Points.AddXY(14, 0);
            chartHassaslik.Series.Add(seriesHassas);

            if (deger.HasValue)
            {
                double saglamUyelik = UcgenUyelikFonksiyonu(deger.Value, -4, 0.25, 4);
                double ortaUyelik = UcgenUyelikFonksiyonu(deger.Value, 3, 5, 7);
                double hassasUyelik = UcgenUyelikFonksiyonu(deger.Value, 5.5, 10.25, 14);

                if (saglamUyelik > 0)
                {
                    Series seriesSaglamDolu = new Series("SAĞLAM_Dolu") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Blue) };
                    for (double x = -4; x <= 4; x += 0.1)
                    {
                        double uyelik = Math.Min(saglamUyelik, UcgenUyelikFonksiyonu(x, -4, 0.25, 4));
                        seriesSaglamDolu.Points.AddXY(x, uyelik);
                    }
                    chartHassaslik.Series.Add(seriesSaglamDolu);
                }

                if (ortaUyelik > 0)
                {
                    Series seriesOrtaDolu = new Series("ORTA_Dolu") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Green) };
                    for (double x = 3; x <= 7; x += 0.1)
                    {
                        double uyelik = Math.Min(ortaUyelik, UcgenUyelikFonksiyonu(x, 3, 5, 7));
                        seriesOrtaDolu.Points.AddXY(x, uyelik);
                    }
                    chartHassaslik.Series.Add(seriesOrtaDolu);
                }

                if (hassasUyelik > 0)
                {
                    Series seriesHassasDolu = new Series("HASSAS_Dolu") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Red) };
                    for (double x = 5.5; x <= 14; x += 0.1)
                    {
                        double uyelik = Math.Min(hassasUyelik, UcgenUyelikFonksiyonu(x, 5.5, 10.25, 14));
                        seriesHassasDolu.Points.AddXY(x, uyelik);
                    }
                    chartHassaslik.Series.Add(seriesHassasDolu);
                }

                Series seriesDeger = new Series("Değer") { ChartType = SeriesChartType.Line, Color = Color.Black, BorderWidth = 2 };
                seriesDeger.Points.AddXY(deger.Value, 0);
                seriesDeger.Points.AddXY(deger.Value, 1);
                chartHassaslik.Series.Add(seriesDeger);
            }
        }

        // Miktar grafiğini çiz
        private void CizMiktarGrafik(double? deger = null)
        {
            if (chartMiktar == null) return;
            chartMiktar.Series.Clear();
            chartMiktar.ChartAreas.Clear();
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Minimum = -4;
            chartArea.AxisX.Maximum = 14;
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = 1;
            chartMiktar.ChartAreas.Add(chartArea);

            Series seriesKucuk = new Series("KÜÇÜK") { ChartType = SeriesChartType.Spline, Color = Color.Blue };
            seriesKucuk.Points.AddXY(-4, 0);
            seriesKucuk.Points.AddXY(0.25, 1);
            seriesKucuk.Points.AddXY(4, 0);
            chartMiktar.Series.Add(seriesKucuk);

            Series seriesOrta = new Series("ORTA") { ChartType = SeriesChartType.Spline, Color = Color.Green };
            seriesOrta.Points.AddXY(3, 0);
            seriesOrta.Points.AddXY(5, 1);
            seriesOrta.Points.AddXY(7, 0);
            chartMiktar.Series.Add(seriesOrta);

            Series seriesBuyuk = new Series("BÜYÜK") { ChartType = SeriesChartType.Spline, Color = Color.Red };
            seriesBuyuk.Points.AddXY(5.5, 0);
            seriesBuyuk.Points.AddXY(10.25, 1);
            seriesBuyuk.Points.AddXY(14, 0);
            chartMiktar.Series.Add(seriesBuyuk);

            if (deger.HasValue)
            {
                double kucukUyelik = UcgenUyelikFonksiyonu(deger.Value, -4, 0.25, 4);
                double ortaUyelik = UcgenUyelikFonksiyonu(deger.Value, 3, 5, 7);
                double buyukUyelik = UcgenUyelikFonksiyonu(deger.Value, 5.5, 10.25, 14);

                if (kucukUyelik > 0)
                {
                    Series seriesKucukDolu = new Series("KÜÇÜK_Dolu") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Blue) };
                    for (double x = -4; x <= 4; x += 0.1)
                    {
                        double uyelik = Math.Min(kucukUyelik, UcgenUyelikFonksiyonu(x, -4, 0.25, 4));
                        seriesKucukDolu.Points.AddXY(x, uyelik);
                    }
                    chartMiktar.Series.Add(seriesKucukDolu);
                }

                if (ortaUyelik > 0)
                {
                    Series seriesOrtaDolu = new Series("ORTA_Dolu") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Green) };
                    for (double x = 3; x <= 7; x += 0.1)
                    {
                        double uyelik = Math.Min(ortaUyelik, UcgenUyelikFonksiyonu(x, 3, 5, 7));
                        seriesOrtaDolu.Points.AddXY(x, uyelik);
                    }
                    chartMiktar.Series.Add(seriesOrtaDolu);
                }

                if (buyukUyelik > 0)
                {
                    Series seriesBuyukDolu = new Series("BÜYÜK_Dolu") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Red) };
                    for (double x = 5.5; x <= 14; x += 0.1)
                    {
                        double uyelik = Math.Min(buyukUyelik, UcgenUyelikFonksiyonu(x, 5.5, 10.25, 14));
                        seriesBuyukDolu.Points.AddXY(x, uyelik);
                    }
                    chartMiktar.Series.Add(seriesBuyukDolu);
                }

                Series seriesDeger = new Series("Değer") { ChartType = SeriesChartType.Line, Color = Color.Black, BorderWidth = 2 };
                seriesDeger.Points.AddXY(deger.Value, 0);
                seriesDeger.Points.AddXY(deger.Value, 1);
                chartMiktar.Series.Add(seriesDeger);
            }
        }

        // Kirlilik grafiğini çiz
        private void CizKirlilikGrafik(double? deger = null)
        {
            if (chartKirlilik == null) return;
            chartKirlilik.Series.Clear();
            chartKirlilik.ChartAreas.Clear();
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Minimum = -4.5;
            chartArea.AxisX.Maximum = 15;
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = 1;
            chartKirlilik.ChartAreas.Add(chartArea);

            Series seriesKucuk = new Series("KÜÇÜK") { ChartType = SeriesChartType.Spline, Color = Color.Blue };
            seriesKucuk.Points.AddXY(-4.5, 0);
            seriesKucuk.Points.AddXY(0.25, 1);
            seriesKucuk.Points.AddXY(4.5, 0);
            chartKirlilik.Series.Add(seriesKucuk);

            Series seriesOrta = new Series("ORTA") { ChartType = SeriesChartType.Spline, Color = Color.Green };
            seriesOrta.Points.AddXY(3, 0);
            seriesOrta.Points.AddXY(5, 1);
            seriesOrta.Points.AddXY(7, 0);
            chartKirlilik.Series.Add(seriesOrta);

            Series seriesBuyuk = new Series("BÜYÜK") { ChartType = SeriesChartType.Spline, Color = Color.Red };
            seriesBuyuk.Points.AddXY(5.5, 0);
            seriesBuyuk.Points.AddXY(10.25, 1);
            seriesBuyuk.Points.AddXY(15, 0);
            chartKirlilik.Series.Add(seriesBuyuk);

            if (deger.HasValue)
            {
                double kucukUyelik = UcgenUyelikFonksiyonu(deger.Value, -4.5, 0.25, 4.5);
                double ortaUyelik = UcgenUyelikFonksiyonu(deger.Value, 3, 5, 7);
                double buyukUyelik = UcgenUyelikFonksiyonu(deger.Value, 5.5, 10.25, 15);

                if (kucukUyelik > 0)
                {
                    Series seriesKucukDolu = new Series("KÜÇÜK_Dolu") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Blue) };
                    for (double x = -4.5; x <= 4.5; x += 0.1)
                    {
                        double uyelik = Math.Min(kucukUyelik, UcgenUyelikFonksiyonu(x, -4.5, 0.25, 4.5));
                        seriesKucukDolu.Points.AddXY(x, uyelik);
                    }
                    chartKirlilik.Series.Add(seriesKucukDolu);
                }

                if (ortaUyelik > 0)
                {
                    Series seriesOrtaDolu = new Series("ORTA_Dolu") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Green) };
                    for (double x = 3; x <= 7; x += 0.1)
                    {
                        double uyelik = Math.Min(ortaUyelik, UcgenUyelikFonksiyonu(x, 3, 5, 7));
                        seriesOrtaDolu.Points.AddXY(x, uyelik);
                    }
                    chartKirlilik.Series.Add(seriesOrtaDolu);
                }

                if (buyukUyelik > 0)
                {
                    Series seriesBuyukDolu = new Series("BÜYÜK_Dolu") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Red) };
                    for (double x = 5.5; x <= 15; x += 0.1)
                    {
                        double uyelik = Math.Min(buyukUyelik, UcgenUyelikFonksiyonu(x, 5.5, 10.25, 15));
                        seriesBuyukDolu.Points.AddXY(x, uyelik);
                    }
                    chartKirlilik.Series.Add(seriesBuyukDolu);
                }

                Series seriesDeger = new Series("Değer") { ChartType = SeriesChartType.Line, Color = Color.Black, BorderWidth = 2 };
                seriesDeger.Points.AddXY(deger.Value, 0);
                seriesDeger.Points.AddXY(deger.Value, 1);
                chartKirlilik.Series.Add(seriesDeger);
            }
        }

        // Deterjan grafiğini çiz
        private void CizDeterjanGrafik(double? deger = null, double[] etkinlikDereceleri = null, string[] aktifDeterjanEtiketleri = null)
        {
            if (chartDeterjan == null) return;
            chartDeterjan.Series.Clear();
            chartDeterjan.ChartAreas.Clear();
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Minimum = 0;
            chartArea.AxisX.Maximum = 300;
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = 1;
            chartDeterjan.ChartAreas.Add(chartArea);

            Series seriesCokAz = new Series("ÇOK AZ") { ChartType = SeriesChartType.Spline, Color = Color.Cyan };
            seriesCokAz.Points.AddXY(0, 0);
            seriesCokAz.Points.AddXY(35, 1);
            seriesCokAz.Points.AddXY(85, 0);
            chartDeterjan.Series.Add(seriesCokAz);

            Series seriesAz = new Series("AZ") { ChartType = SeriesChartType.Spline, Color = Color.Yellow };
            seriesAz.Points.AddXY(20, 0);
            seriesAz.Points.AddXY(85, 1);
            seriesAz.Points.AddXY(150, 0);
            chartDeterjan.Series.Add(seriesAz);

            Series seriesOrta = new Series("ORTA") { ChartType = SeriesChartType.Spline, Color = Color.Green };
            seriesOrta.Points.AddXY(85, 0);
            seriesOrta.Points.AddXY(150, 1);
            seriesOrta.Points.AddXY(215, 0);
            chartDeterjan.Series.Add(seriesOrta);

            Series seriesFazla = new Series("FAZLA") { ChartType = SeriesChartType.Spline, Color = Color.Pink };
            seriesFazla.Points.AddXY(130, 0);
            seriesFazla.Points.AddXY(180, 1);
            seriesFazla.Points.AddXY(230, 0);
            chartDeterjan.Series.Add(seriesFazla);

            Series seriesCokFazla = new Series("ÇOK FAZLA") { ChartType = SeriesChartType.Spline, Color = Color.Orange };
            seriesCokFazla.Points.AddXY(200, 0);
            seriesCokFazla.Points.AddXY(240, 1);
            seriesCokFazla.Points.AddXY(300, 0);
            chartDeterjan.Series.Add(seriesCokFazla);

            if (deger.HasValue && etkinlikDereceleri != null && aktifDeterjanEtiketleri != null)
            {
                for (int i = 0; i < aktifDeterjanEtiketleri.Length; i++)
                {
                    string etiket = aktifDeterjanEtiketleri[i];
                    double etkinlik = etkinlikDereceleri[i];
                    if (etkinlik <= 0) continue;

                    if (etiket == "ÇOK AZ")
                    {
                        Series seriesCokAzDolu = new Series($"ÇOK AZ_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Cyan) };
                        for (double x = 0; x <= 85; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 0, 35, 85));
                            seriesCokAzDolu.Points.AddXY(x, uyelik);
                        }
                        chartDeterjan.Series.Add(seriesCokAzDolu);
                    }
                    else if (etiket == "AZ")
                    {
                        Series seriesAzDolu = new Series($"AZ_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Yellow) };
                        for (double x = 20; x <= 150; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 20, 85, 150));
                            seriesAzDolu.Points.AddXY(x, uyelik);
                        }
                        chartDeterjan.Series.Add(seriesAzDolu);
                    }
                    else if (etiket == "ORTA")
                    {
                        Series seriesOrtaDolu = new Series($"ORTA_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Green) };
                        for (double x = 85; x <= 215; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 85, 150, 215));
                            seriesOrtaDolu.Points.AddXY(x, uyelik);
                        }
                        chartDeterjan.Series.Add(seriesOrtaDolu);
                    }
                    else if (etiket == "FAZLA")
                    {
                        Series seriesFazlaDolu = new Series($"FAZLA_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Pink) };
                        for (double x = 130; x <= 230; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 130, 180, 230));
                            seriesFazlaDolu.Points.AddXY(x, uyelik);
                        }
                        chartDeterjan.Series.Add(seriesFazlaDolu);
                    }
                    else if (etiket == "ÇOK FAZLA")
                    {
                        Series seriesCokFazlaDolu = new Series($"ÇOK FAZLA_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Orange) };
                        for (double x = 200; x <= 300; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 200, 240, 300));
                            seriesCokFazlaDolu.Points.AddXY(x, uyelik);
                        }
                        chartDeterjan.Series.Add(seriesCokFazlaDolu);
                    }
                }

                Series seriesDeger = new Series("Centroid") { ChartType = SeriesChartType.Line, Color = Color.Red, BorderWidth = 3 };
                seriesDeger.Points.AddXY(deger.Value, 0);
                seriesDeger.Points.AddXY(deger.Value, 1);
                chartDeterjan.Series.Add(seriesDeger);
            }
        }

        // Süre grafiğini çiz
        private void CizSureGrafik(double? deger = null, double[] etkinlikDereceleri = null, string[] aktifSureEtiketleri = null)
        {
            if (chartSure == null) return;
            chartSure.Series.Clear();
            chartSure.ChartAreas.Clear();
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Minimum = -10;
            chartArea.AxisX.Maximum = 110;
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = 1;
            chartSure.ChartAreas.Add(chartArea);

            Series seriesKisa = new Series("KISA") { ChartType = SeriesChartType.Spline, Color = Color.Cyan };
            seriesKisa.Points.AddXY(-10, 0);
            seriesKisa.Points.AddXY(31.7, 1);
            seriesKisa.Points.AddXY(39.9, 0);
            chartSure.Series.Add(seriesKisa);

            Series seriesNormalKisa = new Series("NORMAL KISA") { ChartType = SeriesChartType.Spline, Color = Color.Yellow };
            seriesNormalKisa.Points.AddXY(22.3, 0);
            seriesNormalKisa.Points.AddXY(39.9, 1);
            seriesNormalKisa.Points.AddXY(57.5, 0);
            chartSure.Series.Add(seriesNormalKisa);

            Series seriesOrta = new Series("ORTA") { ChartType = SeriesChartType.Spline, Color = Color.Green };
            seriesOrta.Points.AddXY(39.9, 0);
            seriesOrta.Points.AddXY(57.5, 1);
            seriesOrta.Points.AddXY(75.1, 0);
            chartSure.Series.Add(seriesOrta);

            Series seriesNormalUzun = new Series("NORMAL UZUN") { ChartType = SeriesChartType.Spline, Color = Color.Pink };
            seriesNormalUzun.Points.AddXY(50, 0);
            seriesNormalUzun.Points.AddXY(65, 1);
            seriesNormalUzun.Points.AddXY(85, 0);
            chartSure.Series.Add(seriesNormalUzun);

            Series seriesUzun = new Series("UZUN") { ChartType = SeriesChartType.Spline, Color = Color.Orange };
            seriesUzun.Points.AddXY(75, 0);
            seriesUzun.Points.AddXY(92.7, 1);
            seriesUzun.Points.AddXY(110, 0);
            chartSure.Series.Add(seriesUzun);

            if (deger.HasValue && etkinlikDereceleri != null && aktifSureEtiketleri != null)
            {
                for (int i = 0; i < aktifSureEtiketleri.Length; i++)
                {
                    string etiket = aktifSureEtiketleri[i];
                    double etkinlik = etkinlikDereceleri[i];
                    if (etkinlik <= 0) continue;

                    if (etiket == "KISA")
                    {
                        Series seriesKisaDolu = new Series($"KISA_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Cyan) };
                        for (double x = -10; x <= 39.9; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, -10, 31.7, 39.9));
                            seriesKisaDolu.Points.AddXY(x, uyelik);
                        }
                        chartSure.Series.Add(seriesKisaDolu);
                    }
                    else if (etiket == "NORMAL KISA")
                    {
                        Series seriesNormalKisaDolu = new Series($"NORMAL KISA_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Yellow) };
                        for (double x = 22.3; x <= 57.5; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 22.3, 39.9, 57.5));
                            seriesNormalKisaDolu.Points.AddXY(x, uyelik);
                        }
                        chartSure.Series.Add(seriesNormalKisaDolu);
                    }
                    else if (etiket == "ORTA")
                    {
                        Series seriesOrtaDolu = new Series($"ORTA_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Green) };
                        for (double x = 39.9; x <= 75.1; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 39.9, 57.5, 75.1));
                            seriesOrtaDolu.Points.AddXY(x, uyelik);
                        }
                        chartSure.Series.Add(seriesOrtaDolu);
                    }
                    else if (etiket == "NORMAL UZUN")
                    {
                        Series seriesNormalUzunDolu = new Series($"NORMAL UZUN_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Pink) };
                        for (double x = 50; x <= 85; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 50, 65, 85));
                            seriesNormalUzunDolu.Points.AddXY(x, uyelik);
                        }
                        chartSure.Series.Add(seriesNormalUzunDolu);
                    }
                    else if (etiket == "UZUN")
                    {
                        Series seriesUzunDolu = new Series($"UZUN_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Orange) };
                        for (double x = 75; x <= 110; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 75, 92.7, 110));
                            seriesUzunDolu.Points.AddXY(x, uyelik);
                        }
                        chartSure.Series.Add(seriesUzunDolu);
                    }
                }

                Series seriesDeger = new Series("Centroid") { ChartType = SeriesChartType.Line, Color = Color.Red, BorderWidth = 3 };
                seriesDeger.Points.AddXY(deger.Value, 0);
                seriesDeger.Points.AddXY(deger.Value, 1);
                chartSure.Series.Add(seriesDeger);
            }
        }
        // Dönüş Hızı grafiğini çiz
        private void CizDevirHiziGrafik(double? deger = null, double[] etkinlikDereceleri = null, string[] aktifDevirHiziEtiketleri = null)
        {
            if (chartDevirHizi == null) return;
            chartDevirHizi.Series.Clear();
            chartDevirHizi.ChartAreas.Clear();
            ChartArea chartArea = new ChartArea();
            chartArea.AxisX.Minimum = -5.8;
            chartArea.AxisX.Maximum = 15.2;
            chartArea.AxisY.Minimum = 0;
            chartArea.AxisY.Maximum = 1;
            chartDevirHizi.ChartAreas.Add(chartArea);

            Series seriesHassas = new Series("HASSAS") { ChartType = SeriesChartType.Spline, Color = Color.Cyan };
            seriesHassas.Points.AddXY(-5.8, 0);
            seriesHassas.Points.AddXY(-2.15, 1);
            seriesHassas.Points.AddXY(1.5, 0);
            chartDevirHizi.Series.Add(seriesHassas);

            Series seriesNormalHassas = new Series("NORMAL HASSAS") { ChartType = SeriesChartType.Spline, Color = Color.Yellow };
            seriesNormalHassas.Points.AddXY(0.5, 0);
            seriesNormalHassas.Points.AddXY(2.75, 1);
            seriesNormalHassas.Points.AddXY(5, 0);
            chartDevirHizi.Series.Add(seriesNormalHassas);

            Series seriesOrta = new Series("ORTA") { ChartType = SeriesChartType.Spline, Color = Color.Green };
            seriesOrta.Points.AddXY(2.75, 0);
            seriesOrta.Points.AddXY(5, 1);
            seriesOrta.Points.AddXY(7.25, 0);
            chartDevirHizi.Series.Add(seriesOrta);

            Series seriesNormalGuclu = new Series("NORMAL GÜÇLÜ") { ChartType = SeriesChartType.Spline, Color = Color.Pink };
            seriesNormalGuclu.Points.AddXY(5, 0);
            seriesNormalGuclu.Points.AddXY(7.25, 1);
            seriesNormalGuclu.Points.AddXY(9.5, 0);
            chartDevirHizi.Series.Add(seriesNormalGuclu);

            Series seriesGuclu = new Series("GÜÇLÜ") { ChartType = SeriesChartType.Spline, Color = Color.Orange };
            seriesGuclu.Points.AddXY(8.5, 0);
            seriesGuclu.Points.AddXY(11.15, 1);
            seriesGuclu.Points.AddXY(15.2, 0);
            chartDevirHizi.Series.Add(seriesGuclu);

            if (deger.HasValue && etkinlikDereceleri != null && aktifDevirHiziEtiketleri != null)
            {
                for (int i = 0; i < aktifDevirHiziEtiketleri.Length; i++)
                {
                    string etiket = aktifDevirHiziEtiketleri[i];
                    double etkinlik = etkinlikDereceleri[i];
                    if (etkinlik <= 0) continue;

                    if (etiket == "HASSAS")
                    {
                        Series seriesHassasDolu = new Series($"HASSAS_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Cyan) };
                        for (double x = -5.8; x <= 1.5; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, -5.8, -2.15, 1.5));
                            seriesHassasDolu.Points.AddXY(x, uyelik);
                        }
                        chartDevirHizi.Series.Add(seriesHassasDolu);
                    }
                    else if (etiket == "NORMAL HASSAS")
                    {
                        Series seriesNormalHassasDolu = new Series($"NORMAL HASSAS_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Yellow) };
                        for (double x = 0.5; x <= 5; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 0.5, 2.75, 5));
                            seriesNormalHassasDolu.Points.AddXY(x, uyelik);
                        }
                        chartDevirHizi.Series.Add(seriesNormalHassasDolu);
                    }
                    else if (etiket == "ORTA")
                    {
                        Series seriesOrtaDolu = new Series($"ORTA_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Green) };
                        for (double x = 2.75; x <= 7.25; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 2.75, 5, 7.25));
                            seriesOrtaDolu.Points.AddXY(x, uyelik);
                        }
                        chartDevirHizi.Series.Add(seriesOrtaDolu);
                    }
                    else if (etiket == "NORMAL GÜÇLÜ")
                    {
                        Series seriesNormalGucluDolu = new Series($"NORMAL GÜÇLÜ_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Pink) };
                        for (double x = 5; x <= 9.5; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 5, 7.25, 9.5));
                            seriesNormalGucluDolu.Points.AddXY(x, uyelik);
                        }
                        chartDevirHizi.Series.Add(seriesNormalGucluDolu);
                    }
                    else if (etiket == "GÜÇLÜ")
                    {
                        Series seriesGucluDolu = new Series($"GÜÇLÜ_Dolu_{i}") { ChartType = SeriesChartType.Area, Color = Color.FromArgb(100, Color.Orange) };
                        for (double x = 8.5; x <= 15.2; x += 0.1)
                        {
                            double uyelik = Math.Min(etkinlik, UcgenUyelikFonksiyonu(x, 8.5, 11.15, 15.2));
                            seriesGucluDolu.Points.AddXY(x, uyelik);
                        }
                        chartDevirHizi.Series.Add(seriesGucluDolu);
                    }
                }

                Series seriesDeger = new Series("Centroid") { ChartType = SeriesChartType.Line, Color = Color.Red, BorderWidth = 3 };
                seriesDeger.Points.AddXY(deger.Value, 0);
                seriesDeger.Points.AddXY(deger.Value, 1);
                chartDevirHizi.Series.Add(seriesDeger);
            }
        }

        private void chartHassaslik_Click(object sender, EventArgs e)
        {
        }
    }
}