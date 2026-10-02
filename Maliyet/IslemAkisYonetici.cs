using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace Maliyet
{
    public sealed class IslemAkisAdimi
    {
        public IslemAkisAdimi(string kod, string ad, string aciklama)
        {
            Kod = kod;
            Ad = ad;
            Aciklama = aciklama;
        }

        public string Kod { get; private set; }
        public string Ad { get; private set; }
        public string Aciklama { get; private set; }
    }

    public sealed class IslemAkisYonetici
    {
        private readonly TextBlock baslik;
        private readonly TextBlock adim;
        private readonly TextBlock aciklama;
        private readonly TextBlock sayac;
        private readonly ProgressBar ilerleme;
        private readonly Action<DataTable> veriKaynaginiAyarla;
        private readonly Dictionary<string, DataRow> satirlar = new Dictionary<string, DataRow>();
        private readonly Stopwatch adimSuresi = new Stopwatch();
        private readonly Stopwatch toplamSure = new Stopwatch();

        private DataTable adimlar;
        private DataRow aktifSatir;
        private int toplamAdim;

        public IslemAkisYonetici(
            TextBlock baslik,
            TextBlock adim,
            TextBlock aciklama,
            TextBlock sayac,
            ProgressBar ilerleme,
            Action<DataTable> veriKaynaginiAyarla)
        {
            this.baslik = baslik;
            this.adim = adim;
            this.aciklama = aciklama;
            this.sayac = sayac;
            this.ilerleme = ilerleme;
            this.veriKaynaginiAyarla = veriKaynaginiAyarla;
        }

        public DataTable Adimlar
        {
            get { return adimlar; }
        }

        public void Baslat(string islemAdi, IEnumerable<IslemAkisAdimi> islemAdimlari)
        {
            adimlar = YeniAdimTablosu();
            satirlar.Clear();
            aktifSatir = null;
            toplamAdim = 0;

            foreach (IslemAkisAdimi islemAdimi in islemAdimlari)
            {
                toplamAdim++;
                DataRow row = adimlar.NewRow();
                row["Sıra"] = toplamAdim;
                row["Kod"] = islemAdimi.Kod;
                row["Durum"] = "Bekliyor";
                row["Adım"] = islemAdimi.Ad;
                row["Açıklama"] = islemAdimi.Aciklama;
                row["Sonuç"] = "";
                row["Süre"] = "";
                adimlar.Rows.Add(row);
                satirlar.Add(islemAdimi.Kod, row);
            }

            veriKaynaginiAyarla(adimlar);
            baslik.Text = islemAdi;
            baslik.Foreground = Brushes.SteelBlue;
            adim.Text = "İşlem başlatılıyor";
            aciklama.Text = "Adımlar sırayla çalıştırılacak ve sonuçları bu ekranda tutulacak.";
            sayac.Text = "0 / " + toplamAdim.ToString();
            ilerleme.Minimum = 0;
            ilerleme.Maximum = 100;
            ilerleme.Value = 0;
            toplamSure.Restart();
            ArayuzuYenile();
        }

        public void AdimBaslat(string kod)
        {
            if (aktifSatir != null && Convert.ToString(aktifSatir["Durum"]) == "Çalışıyor")
            {
                AdimTamamla();
            }

            DataRow row;
            if (!satirlar.TryGetValue(kod, out row))
            {
                throw new InvalidOperationException("İşlem akışında adım bulunamadı: " + kod);
            }

            aktifSatir = row;
            aktifSatir["Durum"] = "Çalışıyor";
            aktifSatir["Sonuç"] = "";
            adimSuresi.Restart();

            int sira = Convert.ToInt32(aktifSatir["Sıra"]);
            adim.Text = Convert.ToString(aktifSatir["Adım"]);
            aciklama.Text = Convert.ToString(aktifSatir["Açıklama"]);
            sayac.Text = sira.ToString() + " / " + toplamAdim.ToString();
            ilerleme.Value = toplamAdim == 0 ? 0 : ((sira - 1) * 100.0 / toplamAdim);
            baslik.Foreground = Brushes.SteelBlue;
            ArayuzuYenile();
        }

        public void AdimTamamla(string sonuc = "")
        {
            AdimiBitir("Tamamlandı", sonuc);
        }

        public void AdimUyari(string sonuc)
        {
            AdimiBitir("Uyarı", sonuc);
        }

        public void AdimAtla(string kod, string sonuc)
        {
            DataRow row;
            if (!satirlar.TryGetValue(kod, out row))
            {
                return;
            }

            row["Durum"] = "Atlandı";
            row["Sonuç"] = sonuc;
            row["Süre"] = "-";
            IlerlemeyiGuncelle();
            ArayuzuYenile();
        }

        public void Tamamla(string sonuc)
        {
            if (aktifSatir != null && Convert.ToString(aktifSatir["Durum"]) == "Çalışıyor")
            {
                AdimTamamla();
            }

            toplamSure.Stop();
            baslik.Text = "İşlem tamamlandı";
            baslik.Foreground = Brushes.ForestGreen;
            adim.Text = sonuc;
            aciklama.Text = "Toplam süre: " + SureyiYaz(toplamSure.Elapsed);
            sayac.Text = toplamAdim.ToString() + " / " + toplamAdim.ToString();
            ilerleme.Value = 100;
            ArayuzuYenile();
        }

        public void Iptal(string sonuc)
        {
            if (aktifSatir != null && Convert.ToString(aktifSatir["Durum"]) == "Çalışıyor")
            {
                AdimiBitir("İptal", sonuc);
            }

            toplamSure.Stop();
            baslik.Text = "İşlem iptal edildi";
            baslik.Foreground = Brushes.DarkGoldenrod;
            adim.Text = sonuc;
            aciklama.Text = "Tamamlanan adımlar korunmuştur.";
            ArayuzuYenile();
        }

        public void Hata(Exception hata)
        {
            string mesaj = hata == null ? "Bilinmeyen hata" : hata.Message;
            if (aktifSatir != null)
            {
                AdimiBitir("Hata", mesaj);
            }

            toplamSure.Stop();
            baslik.Text = "İşlem hatayla durdu";
            baslik.Foreground = Brushes.Firebrick;
            adim.Text = mesaj;
            aciklama.Text = "Son başarılı adımdan sonraki kayıtları kontrol edin.";
            ArayuzuYenile();
        }

        private void AdimiBitir(string durum, string sonuc)
        {
            if (aktifSatir == null)
            {
                return;
            }

            adimSuresi.Stop();
            aktifSatir["Durum"] = durum;
            aktifSatir["Sonuç"] = sonuc;
            aktifSatir["Süre"] = SureyiYaz(adimSuresi.Elapsed);
            aktifSatir = null;
            IlerlemeyiGuncelle();
            ArayuzuYenile();
        }

        private void IlerlemeyiGuncelle()
        {
            if (adimlar == null || toplamAdim == 0)
            {
                ilerleme.Value = 0;
                return;
            }

            int biten = 0;
            foreach (DataRow row in adimlar.Rows)
            {
                string durum = Convert.ToString(row["Durum"]);
                if (durum == "Tamamlandı" || durum == "Uyarı" || durum == "Atlandı" || durum == "İptal")
                {
                    biten++;
                }
            }
            ilerleme.Value = biten * 100.0 / toplamAdim;
        }

        private void ArayuzuYenile()
        {
            baslik.UpdateLayout();
            ilerleme.UpdateLayout();
            baslik.Dispatcher.Invoke(DispatcherPriority.Render, new Action(delegate { }));
        }

        private static DataTable YeniAdimTablosu()
        {
            DataTable table = new DataTable("IslemAkisi");
            table.Columns.Add("Sıra", typeof(int));
            table.Columns.Add("Kod", typeof(string));
            table.Columns.Add("Durum", typeof(string));
            table.Columns.Add("Adım", typeof(string));
            table.Columns.Add("Açıklama", typeof(string));
            table.Columns.Add("Sonuç", typeof(string));
            table.Columns.Add("Süre", typeof(string));
            return table;
        }

        private static string SureyiYaz(TimeSpan sure)
        {
            if (sure.TotalHours >= 1)
            {
                return sure.ToString(@"hh\:mm\:ss");
            }
            return sure.ToString(@"mm\:ss");
        }
    }
}
