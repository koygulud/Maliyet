using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Printing;
using Maliyet.Girisler;
using Maliyet.Raporlar;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;


namespace Maliyet
{
    /// <summary>
    /// Interaction logic for frmDagitimHazirlik.xaml
    /// </summary>
    public partial class AylikMaliyetHesaplama : BarManager
    {
        bool init = false;
      
        DataTable dtUniteTutar;
        DataTable dtUniteMiktar;
        IslemAkisYonetici islemAkisi;
        int araSafhaSayimYazilan = 0;      // D1: yarimamulhesapla icinde 12 sarfindan once yazilan safha 2/4 sayim farki
        int araSafhaSayimAtlanan = 0;      // D1: girisi 0/negatif oldugu icin yazilamayan (kalan tutar 590 ile kapanir)
        bool yarimamulHesapHatasi = false; // yarimamulhesapla dongusunde yakalanan hata (eskiden yalniz MessageBox)
        public AylikMaliyetHesaplama()
        {
            InitializeComponent();
            islemAkisi = new IslemAkisYonetici(
                txtIslemBaslik,
                txtIslemAdim,
                txtIslemAciklama,
                txtIslemSayac,
                progressIslem,
                dt => gridIslemAkisi.ItemsSource = dt);
        }

        private List<IslemAkisAdimi> HazirlikAkisAdimlariniGetir()
        {
            List<IslemAkisAdimi> adimlar = new List<IslemAkisAdimi>();
            HazirlikVersiyonAdimlariniEkle(adimlar, "01");
            HazirlikVersiyonAdimlariniEkle(adimlar, "03");
            adimlar.Add(new IslemAkisAdimi("haz_kontrol_yarimamul", "Yarımamul kontrolleri",
                "Negatif dönem sonu, formül farkı, safha uyumsuzluğu ve satış tekrarları aranır."));
            adimlar.Add(new IslemAkisAdimi("haz_kontrol_unite", "Dağıtımsız ünite kontrolü",
                "Operasyon gideri atanamayan ünite olup olmadığı kontrol edilir."));
            return adimlar;
        }

        private static void HazirlikVersiyonAdimlariniEkle(List<IslemAkisAdimi> adimlar, string versiyon)
        {
            string onEk = "haz" + versiyon + "_";
            string adOnEk = "Versiyon " + versiyon + " - ";
            adimlar.Add(new IslemAkisAdimi(onEk + "parametre", adOnEk + "dönem başı parametreleri",
                "İlk maliyet dönemindeyse D012 ve D013 dönem başı değerleri alınır."));
            adimlar.Add(new IslemAkisAdimi(onEk + "hareket", adOnEk + "Fitap hareketleri",
                "Seçilen tarih aralığındaki üretim ve hareket kayıtları dönemsel çalışma alanına hazırlanır."));
            adimlar.Add(new IslemAkisAdimi(onEk + "isyeri", adOnEk + "işyeri eşleştirmesi",
                "Kayıtların Merkez veya Adana işyeri bilgileri güncellenir."));
            adimlar.Add(new IslemAkisAdimi(onEk + "asi", adOnEk + "anaç/üst bağlantıları",
                "Aşılı ürünlerin anaç ve üst reçete bağlantıları hazırlanır."));
            adimlar.Add(new IslemAkisAdimi(onEk + "temizle", adOnEk + "eski maliyet verisini temizleme",
                "Aynı dönem ve versiyona ait önceki geçici maliyet sonuçları temizlenir."));
            adimlar.Add(new IslemAkisAdimi(onEk + "donembasi_malzeme", adOnEk + "malzeme dönem başı",
                "Malzeme devri veya ilk dönem başlangıç değerleri maliyet tablosuna alınır."));
            adimlar.Add(new IslemAkisAdimi(onEk + "lotsuz", adOnEk + "lotsuz malzeme maliyeti",
                "Lot takibi olmayan malzeme giriş ve sarflarının maliyetleri hesaplanır."));
            adimlar.Add(new IslemAkisAdimi(onEk + "lotlu", adOnEk + "lotlu malzeme maliyeti",
                "Lot takibi olan malzemelerin maliyetleri ilgili lotlara dağıtılır."));
            adimlar.Add(new IslemAkisAdimi(onEk + "donembasi_yarimamul", adOnEk + "yarımamul dönem başı",
                "İlk maliyet dönemindeyse yarımamul başlangıç miktar ve tutarları oluşturulur."));
            adimlar.Add(new IslemAkisAdimi(onEk + "yarimamul", adOnEk + "yarımamul miktar tablosu",
                "Stok, üretim, transfer, sarf, kayıp ve satış hareketleri ekim/safha bazında birleştirilir."));
            adimlar.Add(new IslemAkisAdimi(onEk + "katsayi", adOnEk + "operasyon katsayıları",
                "Ünite giderlerinin ürünlere dağıtılmasında kullanılacak operasyon katsayıları hesaplanır."));
            adimlar.Add(new IslemAkisAdimi(onEk + "operasyon", adOnEk + "operasyon maliyet tablosu",
                "Dağıtılacak operasyon giderleri dönem ve versiyon bazında hazırlanır."));
        }

        private static List<IslemAkisAdimi> MaliyetAkisAdimlariniGetir()
        {
            return new List<IslemAkisAdimi>
            {
                new IslemAkisAdimi("maliyet_on_kontrol", "Maliyet öncesi kontroller", "Yarımamul hataları ve dağıtımsız üniteler güncel veriden yeniden kontrol edilir."),
                new IslemAkisAdimi("maliyet_f_hesap", "Düz fide maliyeti", "Düz fide üretim safhalarındaki malzeme ve operasyon maliyetleri ekimlere dağıtılır."),
                new IslemAkisAdimi("maliyet_f_transfer", "Düz fide transferleri", "Düz fidelerin ünite ve safhalar arasındaki transfer maliyetleri aktarılır."),
                new IslemAkisAdimi("maliyet_f_cimlenme", "Düz fide çimlenme kaybı", "Çimlenme kaybı miktarlarına oluşan birim maliyet uygulanır."),
                new IslemAkisAdimi("maliyet_f_cop", "Düz fide çöp maliyeti", "Çöp hareketleri maliyetli çıkış olarak hesaplanır."),
                new IslemAkisAdimi("maliyet_f_satis", "Düz fide satış maliyeti", "Satılan düz fide miktarlarına ilgili ekim maliyeti aktarılır."),
                new IslemAkisAdimi("maliyet_anac_ust", "Anaç ve üst sarfları", "Aşılı ürün için kullanılan anaç ve üst ürünlerin maliyetleri sarf edilir."),
                new IslemAkisAdimi("maliyet_a_hesap", "Aşılı fide maliyeti", "Aşılı fide üretim safhalarındaki maliyetler ekimlere dağıtılır."),
                new IslemAkisAdimi("maliyet_a_transfer", "Aşılı fide transferleri", "Aşılı fidelerin ünite ve safhalar arasındaki transfer maliyetleri aktarılır."),
                new IslemAkisAdimi("maliyet_a_cimlenme", "Aşılı fide çimlenme kaybı", "Aşılı ürünlerdeki çimlenme kaybı maliyetli çıkış olarak hesaplanır."),
                new IslemAkisAdimi("maliyet_a_cop", "Aşılı fide çöp maliyeti", "Aşılı fide çöp hareketlerine oluşan maliyet aktarılır."),
                new IslemAkisAdimi("maliyet_a_satis", "Aşılı fide satış maliyeti", "Satılan aşılı fide miktarlarına ilgili ekim maliyeti aktarılır."),
                new IslemAkisAdimi("maliyet_arasafha_sayim", "Ara safha sayım farkları", "Çimlendirme (2) ve aşı yatağı (4) sayım farkları yarımamul döngüsünde girişlerden sonra, 12 sarfından önce işlenir; bu adım özet verir."),
                new IslemAkisAdimi("maliyet_donemsonu", "Dönem sonu maliyeti", "Kalan miktarlar ve kategori tutarları dönem sonu stok maliyetine dönüştürülür; stoku 0 olan yarımamulde kalan tutar sayım düzeltmesi (590) ile kapatılır."),
                new IslemAkisAdimi("maliyet_sonuc", "Maliyet sonuç kontrolü", "Kategori toplamı, SMM/tohum tekrar riski ve miktarsız maliyet kayıtları analiz edilir.")
            };
        }

        private void IslemAkisiSekmesiniAc()
        {
            int index = tabView.Items.IndexOf(pnlIslemAkisi);
            if (index >= 0)
            {
                tabView.SelectedTabIndex = index;
            }
        }

        private void IslemKontrolleriniAyarla(bool etkin)
        {
            ribbonControlDagitimHazirlik.IsEnabled = etkin;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Focus();
                if (!init)
                {
                    init = true;
                    PeriodDoldur();
                    VersiyonDoldur();
                    barRadioComboboxVersiyon.EditValue = "03";
                }
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message);
            }
        }

        private void VersiyonDoldur()
        {
            radioComboboxVersiyon.ItemsSource = Command.ReturnDTable(Sqltext.VersiyonListe(""), "Period");
            radioComboboxVersiyon.DisplayMember = "ACIKLAMA";
            radioComboboxVersiyon.ValueMember = "KOD";
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {

        }

        private void btnPrint_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (tabView.SelectedItem == null)
            {
                return;
            }

            if (tabView.SelectedItem.Name == pnlYarimamulDurum.Name)
            {
                tableViewYarimamulDurum.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
            }
            else if (tabView.SelectedItem.Name == pnlMaliyetSonucAnalizi.Name)
            {
                tableViewMaliyetSonucAnalizi.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
            }
            else if (tabView.SelectedItem.Name == pnlDagitimsizUnite.Name)
            {
                tableViewDagitimsizUnite.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
            }
            else if (tabView.SelectedItem.Name == pnlIslemAkisi.Name)
            {
                tableViewIslemAkisi.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
            }

        }

        private void btnExcel_Click_1(object sender, ItemClickEventArgs e)
        {
            if (tabView.SelectedItem == null)
            {
                return;
            }

            var dlg = new SaveFileDialog();
            //dlg.Filter = "*.xls";
            var result = dlg.ShowDialog();

            if (result == true)
            {

                if (tabView.SelectedItem.Name == pnlYarimamulDurum.Name)
                {
                    tableViewYarimamulDurum.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlMaliyetSonucAnalizi.Name)
                {
                    tableViewMaliyetSonucAnalizi.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlDagitimsizUnite.Name)
                {
                    tableViewDagitimsizUnite.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlIslemAkisi.Name)
                {
                    tableViewIslemAkisi.ExportToXls(dlg.FileName + ".xls");
                }

                DXMessageBox.Show("Aktarım Tamamlandı", "", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void btnAdd_Click(object sender, ItemClickEventArgs e)
        {

        }


        private void SorguDoldur()
        {
            DataRow period = SeciliPeriodiGetir();
            if (period == null)
            {
                DXMessageBox.Show("Lütfen Period Seçiniz");
                return;
            }

            if (barRadioComboboxVersiyon.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Versiyon Seçiniz");
                return;
            }

            string versiyon = barRadioComboboxVersiyon.EditValue.ToString();
            YarimamulAnaliziYukle(period, versiyon);
            MaliyetSonucAnaliziYukle(period, versiyon);
            DagitimsizUniteAnaliziYukle(period, versiyon);
        }

        private DataRow SeciliPeriodiGetir()
        {
            if (barRadioComboboxPeriod.EditValue == null)
            {
                return null;
            }

            DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            return dtPeriod.AsEnumerable().FirstOrDefault(p =>
                p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString());
        }

        private bool YarimamulAnaliziYukle(DataRow period, string versiyon)
        {
            DataTable dt = Command.ReturnDTable(
                Sqltext.YarimamulHataTespitRaporu(period["KOD"].ToString(), versiyon),
                "YarimamulHataTespit");

            bool analizHazir = dt.Columns.Contains("Analiz Hazır") &&
                !dt.AsEnumerable().Any(r => r["Analiz Hazır"] == DBNull.Value || !Convert.ToBoolean(r["Analiz Hazır"]));
            if (!dt.Columns.Contains("Durum") || !dt.Columns.Contains("Muhtemel Neden") || !analizHazir)
            {
                gridYarimamulDurum.ItemsSource = dt;
                pnlYarimamulDurum.Caption = "Yarımamul Kontrolleri (oluşturulamadı)";
                return false;
            }

            dt = YarimamulAnalizKolonlariniEkle(dt);
            gridYarimamulDurum.ItemsSource = dt;
            YarimamulAnalizOzetiniGuncelle(dt);
            return true;
        }

        private DataTable YarimamulAnalizKolonlariniEkle(DataTable dt)
        {
            if (!dt.Columns.Contains("Önem"))
            {
                dt.Columns.Add("Önem", typeof(string));
            }
            if (!dt.Columns.Contains("Etki"))
            {
                dt.Columns.Add("Etki", typeof(decimal));
            }
            if (!dt.Columns.Contains("Önerilen Kontrol"))
            {
                dt.Columns.Add("Önerilen Kontrol", typeof(string));
            }
            if (!dt.Columns.Contains("Önem Sıra"))
            {
                dt.Columns.Add("Önem Sıra", typeof(int));
            }

            foreach (DataRow row in dt.Rows)
            {
                string durum = Convert.ToString(row["Durum"]);
                string neden = Convert.ToString(row["Muhtemel Neden"]);
                string onem = "Uyarı";
                int onemSira = 3;

                if (MetinIcerir(durum, "Dönem sonu negatif") ||
                    MetinIcerir(durum, "formül farkı") ||
                    MetinIcerir(durum, "Aşı girişi olmayan") ||
                    MetinIcerir(durum, "birden fazla ekime") ||
                    MetinIcerir(neden, "birden fazla ekime"))
                {
                    onem = "Kritik";
                    onemSira = 1;
                }
                else if (MetinIcerir(durum, "Sarf ve üretim"))
                {
                    onem = "Yüksek";
                    onemSira = 2;
                }

                decimal etki = Math.Abs(SayisalDeger(row, "DS Stok"));
                if (etki == 0)
                {
                    etki = Math.Abs(SayisalDeger(row, "Miktar"));
                }

                row["Önem"] = onem;
                row["Önem Sıra"] = onemSira;
                row["Etki"] = etki;
                row["Önerilen Kontrol"] = OnerilenKontroluGetir(durum, neden);
            }

            DataView sirali = new DataView(dt);
            sirali.Sort = "[Önem Sıra] ASC, [Etki] DESC";
            return sirali.ToTable();
        }

        private string OnerilenKontroluGetir(string durum, string neden)
        {
            if (MetinIcerir(durum, "birden fazla ekime") || MetinIcerir(neden, "birden fazla ekime"))
            {
                return "Sevkiyat PLANNO/EKIMNO bilgisini ve aynı satışın kaç ekime yazıldığını karşılaştırın.";
            }
            if (MetinIcerir(durum, "formül farkı"))
            {
                return "DS stok formülünü yeniden hesaplayın ve dönem sonu prosedürünün tamamlandığını kontrol edin.";
            }
            if (MetinIcerir(neden, "Satış miktarı"))
            {
                return "Sevkiyat miktarını stok + üretim + transfer toplamıyla karşılaştırın.";
            }
            if (MetinIcerir(neden, "çimlenme çöp"))
            {
                return "Sayım ve çimlenme kaybı hareketlerinin tarih ve miktarlarını kontrol edin.";
            }
            if (MetinIcerir(neden, "Sarf çıkışı"))
            {
                return "Sarfın kaynak ve hedef safhalarını ekim ve işyeri bazında karşılaştırın.";
            }
            if (MetinIcerir(durum, "Sarf ve üretim"))
            {
                return "Önceki safha sarfı ile sonraki safha üretimini ekim ve işyeri bazında karşılaştırın.";
            }
            if (MetinIcerir(durum, "Aşı girişi olmayan"))
            {
                return "Anaç/üst bağlantısını ve STCOMPLN reçete satırlarını kontrol edin.";
            }
            if (MetinIcerir(durum, "ekimhane ve aşı odaları"))
            {
                return "Sonraki safhaya üretim veya transfer kaydının oluşup oluşmadığını kontrol edin.";
            }

            return "Ekim, işyeri ve safha hareketlerini kaynak kayıtlarla karşılaştırın.";
        }

        private void YarimamulAnalizOzetiniGuncelle(DataTable dt)
        {
            int kritik = dt.AsEnumerable().Count(r => Convert.ToString(r["Önem"]) == "Kritik");
            int satisRiski = dt.AsEnumerable().Count(r =>
                MetinIcerir(Convert.ToString(r["Durum"]), "birden fazla ekime") ||
                MetinIcerir(Convert.ToString(r["Muhtemel Neden"]), "birden fazla ekime"));
            decimal negatifDs = dt.AsEnumerable()
                .Where(r => MetinIcerir(Convert.ToString(r["Durum"]), "Dönem sonu negatif"))
                .Select(r => SayisalDeger(r, "DS Stok"))
                .Where(v => v < 0)
                .Sum(v => Math.Abs(v));

            txtYarimamulToplam.Text = dt.Rows.Count.ToString("N0");
            txtYarimamulKritik.Text = kritik.ToString("N0");
            txtYarimamulNegatif.Text = negatifDs.ToString("N2");
            txtYarimamulSatisRiski.Text = satisRiski.ToString("N0");
            pnlYarimamulDurum.Caption = "Yarımamul Kontrolleri (" + dt.Rows.Count.ToString("N0") + ")";
        }

        private bool MaliyetSonucAnaliziYukle(DataRow period, string versiyon)
        {
            DataTable dt = Command.ReturnDTable(
                Sqltext.MaliyetSonucHataTespitRaporu(period["KOD"].ToString(), versiyon),
                "MaliyetSonucHataTespit");

            if (!dt.Columns.Contains("Önem") || !dt.Columns.Contains("Kontrol") ||
                !dt.Columns.Contains("Fark / Risk Tutarı"))
            {
                gridMaliyetSonucAnalizi.ItemsSource = null;
                pnlMaliyetSonucAnalizi.Caption = "Maliyet Sonuç Kontrolleri (oluşturulamadı)";
                return false;
            }
            if (dt.AsEnumerable().Any(r => Convert.ToString(r["Kontrol"]) == "Maliyet sonucu bulunamadı"))
            {
                gridMaliyetSonucAnalizi.ItemsSource = dt;
                MaliyetSonucAnalizOzetiniGuncelle(dt);
                pnlMaliyetSonucAnalizi.Caption = "Maliyet Sonuç Kontrolleri (oluşturulamadı)";
                return false;
            }
            if (!dt.Columns.Contains("Önem Sıra"))
            {
                dt.Columns.Add("Önem Sıra", typeof(int));
            }

            foreach (DataRow row in dt.Rows)
            {
                row["Önem Sıra"] = Convert.ToString(row["Önem"]) == "Kritik" ? 1 : 2;
            }

            DataView sirali = new DataView(dt);
            sirali.Sort = "[Önem Sıra] ASC, [Fark / Risk Tutarı] DESC";
            dt = sirali.ToTable();
            gridMaliyetSonucAnalizi.ItemsSource = dt;
            MaliyetSonucAnalizOzetiniGuncelle(dt);
            return true;
        }

        private void MaliyetSonucAnalizOzetiniGuncelle(DataTable dt)
        {
            int kritik = dt.AsEnumerable().Count(r => Convert.ToString(r["Önem"]) == "Kritik");
            int tekrarRiski = dt.AsEnumerable().Count(r =>
                MetinIcerir(Convert.ToString(r["Kontrol"]), "tekrar riski"));
            decimal risk = dt.AsEnumerable().Sum(r => Math.Abs(SayisalDeger(r, "Fark / Risk Tutarı")));

            txtMaliyetSonucToplam.Text = dt.Rows.Count.ToString("N0");
            txtMaliyetSonucKritik.Text = kritik.ToString("N0");
            txtMaliyetSonucRisk.Text = risk.ToString("N2");
            txtMaliyetSonucTekrar.Text = tekrarRiski.ToString("N0");
            pnlMaliyetSonucAnalizi.Caption = "Maliyet Sonuç Kontrolleri (" + dt.Rows.Count.ToString("N0") + ")";
        }

        private bool DagitimsizUniteAnaliziYukle(DataRow period, string versiyon)
        {
            DataTable dt = Command.ReturnDTable(
                Sqltext.DagitimsizUniteHataTespitRaporu(period["KOD"].ToString(), versiyon),
                "DagitimsizUniteHataTespit");
            bool analizHazir = dt.Columns.Contains("Analiz Hazır") &&
                !dt.AsEnumerable().Any(r => r["Analiz Hazır"] == DBNull.Value || !Convert.ToBoolean(r["Analiz Hazır"]));
            if (!dt.Columns.Contains("Ünite Kodu") || !dt.Columns.Contains("Ünite Adı") || !analizHazir)
            {
                gridDagitimsizUnite.ItemsSource = dt;
                pnlDagitimsizUnite.Caption = "Dağıtımsız Ünite (oluşturulamadı)";
                return false;
            }

            gridDagitimsizUnite.ItemsSource = dt;
            pnlDagitimsizUnite.Caption = "Dağıtımsız Ünite (" + dt.Rows.Count.ToString("N0") + ")";
            return true;
        }

        private static bool MetinIcerir(string kaynak, string aranan)
        {
            return !String.IsNullOrEmpty(kaynak) &&
                kaynak.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0;
        }

        private static decimal SayisalDeger(DataRow row, string kolon)
        {
            if (!row.Table.Columns.Contains(kolon) || row[kolon] == DBNull.Value)
            {
                return 0;
            }

            decimal deger;
            return Decimal.TryParse(row[kolon].ToString(), out deger) ? deger : 0;
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            SorguDoldur();
        }

        private void PeriodDoldur()
        {
            DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            radioComboboxPeriod.ItemsSource = dtPeriod;
            radioComboboxPeriod.DisplayMember = "KOD";
            radioComboboxPeriod.ValueMember = "LOGICALREF";
             
            radioComboboxPeriod2.ItemsSource = dtPeriod;
            radioComboboxPeriod2.DisplayMember = "KOD"; 
            radioComboboxPeriod2.ValueMember = "LOGICALREF";
        }

        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            gridYarimamulDurum.ItemsSource = null;
            gridMaliyetSonucAnalizi.ItemsSource = null;
            gridDagitimsizUnite.ItemsSource = null;
            txtYarimamulToplam.Text = "0";
            txtYarimamulKritik.Text = "0";
            txtYarimamulNegatif.Text = "0,00";
            txtYarimamulSatisRiski.Text = "0";
            txtMaliyetSonucToplam.Text = "0";
            txtMaliyetSonucKritik.Text = "0";
            txtMaliyetSonucRisk.Text = "0,00";
            txtMaliyetSonucTekrar.Text = "0";
            pnlYarimamulDurum.Caption = "Yarımamul Kontrolleri";
            pnlMaliyetSonucAnalizi.Caption = "Maliyet Sonuç Kontrolleri";
            pnlDagitimsizUnite.Caption = "Dağıtımsız Ünite";
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
            if (e.Item == null || barRadioComboboxVersiyon.EditValue == null)
            {
                return;
            }

            DataRow period = SeciliPeriodiGetir();
            if (period == null)
            {
                return;
            }

            string versiyon = barRadioComboboxVersiyon.EditValue.ToString();
            if (e.Item.Name == pnlDagitimsizUnite.Name)
            {
                DagitimsizUniteAnaliziYukle(period, versiyon);
            }
            else if (e.Item.Name == pnlYarimamulDurum.Name)
            {
                YarimamulAnaliziYukle(period, versiyon);
            }
            else if (e.Item.Name == pnlMaliyetSonucAnalizi.Name)
            {
                MaliyetSonucAnaliziYukle(period, versiyon);
            }
        }

        private void radioComboboxUnite_EditValueChanged(object sender, RoutedEventArgs e)
        {

        }

        private void btnTest1_Click(object sender, ItemClickEventArgs e)
        {

        }

        private void btnTest2_Click(object sender, ItemClickEventArgs e)
        {

        }



        private int MaliyetHesapInsertHizli2(string periodkod, string versiyon, string trcode, string iocode, decimal katsayi, string ekimno, string actline, string grupkodu, string branch)
        {

            string transferfiltre = "";
            decimal katsayiMiktar = katsayi;
            decimal katsayiTutar = katsayi;
            if (trcode == "511" && katsayi > 0)
            {
                katsayiTutar = 0;
                katsayiMiktar = 0;
            }

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "DECLARE @output TABLE(NEWREF int, OLDREF int) \r\n" +
             "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR \r\n" +
             ",TUTAR \r\n" +
             ",LOTREF \r\n" +
             ",UNITEKODU \r\n" +
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA,BRANCH,SOURCEREF \r\n" +
             " ) \r\n" +
             "OUTPUT inserted.LOGICAREF,inserted.SOURCEREF INTO @output \r\n" +
             "SELECT @param1 AS TRCODE,@param2 AS IOCODE   \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR * @param3   \r\n" +
             ",TUTAR * @param4   \r\n" + //511 ise çimlenme çöptür. Çimlenme çöp maliyeti satışta bulunmalıdır. ABS(TUTAR * @param3) *-1
             ",LOTREF \r\n" +
             ",UNITEKODU \r\n" +
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA,BRANCH,LOGICAREF  FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "] MALIYETHESAP1 WHERE MALIYETHESAP1.LOGICAREF IN(" +
             "select LOGICAREF FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "] MALIYETHESAP WHERE 1 = 1    and MALIYETHESAP.EKIMNO = " + ekimno + " and MALIYETHESAP.ACTLINE = " + actline + " and MALIYETHESAP.SAFHA = " + grupkodu + " and(IOCODE IN(1) "+ transferfiltre + " )  and BRANCH = " + branch + " AND (TRCODE >=500 OR TRCODE =-1))   \r\n" +


            "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + periodkod + "]( MALIYETHESAPREF  \r\n" +
            ",KATEGORI \r\n" +
            ",TUTAR \r\n" +
            " ) \r\n" +
            "(SELECT ( SELECT NEWREF FROM @output where OLDREF = MALIYETHESAP_KATEGORI.MALIYETHESAPREF),(KATEGORI ),TUTAR * @param4  FROM    [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + periodkod + "]  MALIYETHESAP_KATEGORI WHERE MALIYETHESAPREF " +
            " IN (SELECT OLDREF FROM @output)" +

            ")  \r\n";


            cmdInsert.Parameters.AddWithValue("@param1", trcode);
            cmdInsert.Parameters.AddWithValue("@param2", iocode);
            cmdInsert.Parameters.AddWithValue("@param3", katsayiMiktar);
            cmdInsert.Parameters.AddWithValue("@param4", katsayiTutar);
            //cmdInsert.Parameters.AddWithValue("@param4", girislogicalref);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }


        private int MaliyetHesapInsertHizli(string periodkod, string versiyon, string girislogicalref, string trcode, string iocode, decimal katsayi, string grupkodu)
        {
            //ABS() İPTAL
            //SqlCommand cmdInsert = new SqlCommand();
            //cmdInsert.CommandText = " \r\n" +
            // "INSERT INTO [ML_"+Sqltext.firmno+"_"+versiyon+"_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
            // ",IOCODE \r\n" +
            // ",ITEMREF \r\n" +
            // ",MIKTAR \r\n" +
            // ",TUTAR \r\n" +
            // ",LOTREF \r\n" +

            // ",EKIMNO \r\n" +
            // ",ACTLINE \r\n" +
            // ",SAFHA,BRANCH \r\n" +
            // " ) \r\n" +
            // " (SELECT @param1 AS TRCODE,@param2 AS IOCODE   \r\n" +
            // ",ITEMREF \r\n" +
            // ", CASE WHEN @param2 = 1 THEN ABS(MIKTAR * @param3) ELSE ABS(MIKTAR * @param3) *-1 END  \r\n" +
            // ", CASE WHEN @param2 = 1 THEN ABS(TUTAR * @param3) ELSE ABS(TUTAR * @param3) *-1 END \r\n" +
            // ",LOTREF \r\n" +

            // ",EKIMNO \r\n" +
            // ",ACTLINE \r\n" +
            // "," + grupkodu + " ,CASE WHEN @param1=516 then CASE WHEN BRANCH =0 THEN 50 ELSE 0 END ELSE BRANCH END  FROM [ML_"+Sqltext.firmno+"_"+versiyon+"_MALIYETHESAP_" + periodkod + "] WHERE LOGICAREF = @param4  )  SELECT SCOPE_IDENTITY() \r\n";


            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR \r\n" +
             ",TUTAR \r\n" +
             ",LOTREF \r\n" +
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA,BRANCH \r\n" +
             " ) \r\n" +
             " (SELECT @param1 AS TRCODE,@param2 AS IOCODE   \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR * @param3 \r\n" +
             ",TUTAR * @param3 \r\n" +
             ",LOTREF \r\n" +
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             "," + grupkodu + " ,CASE WHEN @param1=516 then CASE WHEN BRANCH =0 THEN 50 ELSE 0 END ELSE BRANCH END  FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "] WHERE LOGICAREF = @param4  )  SELECT SCOPE_IDENTITY() \r\n";



            cmdInsert.Parameters.AddWithValue("@param1", trcode);
            cmdInsert.Parameters.AddWithValue("@param2", iocode);
            cmdInsert.Parameters.AddWithValue("@param3", katsayi);
            cmdInsert.Parameters.AddWithValue("@param4", girislogicalref);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }
        private int MaliyetHesapInsertHizli(string periodkod, string versiyon, string girislogicalref, string trcode, string iocode, decimal katsayi, string grupkodu, string hedefekimnno, int branch, string hedefactline = "ACTLINE", string anacustekimno = "")
        {

            //ABS() İPTAL
            //SqlCommand cmdInsert = new SqlCommand();
            //cmdInsert.CommandText = " \r\n" +
            // "INSERT INTO [ML_"+Sqltext.firmno+"_"+versiyon+"_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
            // ",IOCODE \r\n" +
            // ",ITEMREF \r\n" +
            // ",MIKTAR \r\n" +
            // ",TUTAR \r\n" +
            // ",LOTREF \r\n" +

            // ",EKIMNO \r\n" +
            // ",ACTLINE \r\n" +
            // ",SAFHA \r\n" +
            // ",BRANCH \r\n" +
            // ",KAYNAKEKIMNO ) \r\n" +
            // " (SELECT @param1 AS TRCODE,@param2 AS IOCODE   \r\n" +
            // ",ITEMREF \r\n" +
            // ",CASE WHEN @param2 = 1 THEN ABS(MIKTAR * @param3) ELSE ABS(MIKTAR * @param3) *-1 END \r\n" +
            // ", CASE WHEN @param2 = 1 THEN ABS(TUTAR * @param3) ELSE ABS(TUTAR * @param3) *-1 END \r\n" +
            // ",LOTREF \r\n" +

            // ",'" + hedefekimnno + "' \r\n" +
            // "," + hedefactline + " \r\n" +
            // "," + grupkodu + ",'" + branch + "','" + anacustekimno + "' FROM [ML_"+Sqltext.firmno+"_"+versiyon+"_MALIYETHESAP_" + periodkod + "] WHERE LOGICAREF = @param4  )  SELECT SCOPE_IDENTITY() \r\n";


            // ", CASE WHEN ((@param2 = 1 AND IOCODE = 4) OR (@param2 = 4 AND IOCODE = 1) OR (@param2 = 2 AND IOCODE = 3) OR (@param2 = 3 AND IOCODE = 2)   ) THEN  (MIKTAR * @param3) *-1 ELSE  (MIKTAR * @param3)   END  \r\n" +
            //", CASE WHEN ((@param2 = 1 AND IOCODE = 4) OR (@param2 = 4 AND IOCODE = 1) OR (@param2 = 2 AND IOCODE = 3) OR (@param2 = 3 AND IOCODE = 2)   ) THEN  (TUTAR * @param3) *-1 ELSE  (TUTAR * @param3)   END  \r\n" +

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR \r\n" +
             ",TUTAR \r\n" +
             ",LOTREF \r\n" +

             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA \r\n" +
             ",BRANCH \r\n" +
             ",KAYNAKEKIMNO ) \r\n" +
             " (SELECT @param1 AS TRCODE,@param2 AS IOCODE   \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR * @param3  \r\n" +
             ",TUTAR * @param3  \r\n" +
             ",LOTREF \r\n" +
             ",'" + hedefekimnno + "' \r\n" +
             "," + hedefactline + " \r\n" +
             "," + grupkodu + ",'" + branch + "','" + anacustekimno + "' FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "] WHERE LOGICAREF = @param4  )  SELECT SCOPE_IDENTITY() \r\n";

            cmdInsert.Parameters.AddWithValue("@param1", trcode);
            cmdInsert.Parameters.AddWithValue("@param2", iocode);
            cmdInsert.Parameters.AddWithValue("@param3", katsayi);
            cmdInsert.Parameters.AddWithValue("@param4", girislogicalref);

            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }



   
     
     

        private void DonemBasiInsert(DataRow period, string versiyon)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "  \r\n" +
            "SET IDENTITY_INSERT[MALIYET].[dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "]   ON  \r\n" +
            "INSERT INTO[MALIYET].[dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "] \r\n" +
            "( \r\n" +
            "LOGICAREF \r\n" +
            ",[TRCODE] \r\n" +
            ",[IOCODE] \r\n" +
            ",[ITEMREF] \r\n" +
            ",[MIKTAR] \r\n" +
            ",[LOTREF] \r\n" +
            ",[TUTAR] \r\n" +
            ",[EKIMNO] \r\n" +
            ",ACTLINE \r\n" +
            ",[SAFHA] \r\n" +
            ",[UNITEKODU], BRANCH \r\n" +
            ") \r\n" +
            "SELECT LOGICAREF,CASE WHEN TRCODE = 15 THEN 0 WHEN TRCODE =  515 THEN 500 ELSE -500 END ,1, [ITEMREF],[MIKTAR] ,[LOTREF],[TUTAR] ,EKIMNO,ACTLINE,SAFHA,[UNITEKODU],BRANCH \r\n" +
            "FROM [MALIYET].[dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"] + " where TRCODE IN (15,515)  \r\n" +
            "INSERT INTO[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "]  \r\n" +
            "(MALIYETHESAPREF,KATEGORI,TUTAR)   \r\n" +
            "SELECT MALIYETHESAPREF, KATEGORI, TUTAR FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"] + "] WHERE MALIYETHESAPREF IN (SELECT LOGICAREF   FROM [MALIYET].[dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "] where TRCODE IN (15,515) ) \r\n" +
            "SET IDENTITY_INSERT[MALIYET].[dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "] OFF \r\n";
            Command.CommandQuery(cmdInsert);
        }

        private void DonemBasiInsertYariMamul(DataRow period, string versiyon, string D012KATSAYI, string D013KATSAYI)
        {
            SqlCommand cmdInsert = new SqlCommand();
            SqlCommand cmdDelete = new SqlCommand();
            cmdDelete.CommandText = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_DONEMBASIYARIMAMULINSERT_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_DONEMBASIYARIMAMULINSERT_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }


            cmdDelete = new SqlCommand();
            cmdDelete.CommandText = "IF OBJECT_ID('[dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_MALIYETHESAP_" + period["KOD"].ToString() + "]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_MALIYETHESAP_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
            cmdDelete = new SqlCommand();
            cmdDelete.CommandText = "IF OBJECT_ID('[dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_MALIYETHESAP1_" + period["KOD"].ToString() + "]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_MALIYETHESAP1_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
            //YARIMAMUL DONEMBASI OLUSTURULUYOR

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = Sqltext.DONEMBASIYARIMAMUL_MALIYETHESAP_ILK(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon);
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }

            //D012 VE D013 HESAPLANIYOR
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = Sqltext.DONEMBASIYARIMAMUL_MALIYETHESAP1(""+Sqltext.firmno+"", D012KATSAYI, D013KATSAYI, period["KOD"].ToString(), versiyon);
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }

            DataTable dtDonembasi = Command.ReturnDTable(Sqltext.PeriodListe(" and DONEMBASI = 1"), "Period");
            if ((period["KOD"].ToString() == dtDonembasi.Rows[0]["KOD"].ToString())) //MAYIS 2019 SAYIM İÇİN ÇALIŞTIRILMAYACAK. VERİLER ELDEN VERİLDİ
            {

                cmdInsert = new SqlCommand();
                cmdInsert.CommandText = "EXEC [dbo].[ML_" + Sqltext.firmno + "_" + versiyon + "_YARIMAMULDONEMBASI_MALIYETHESAP_" + period["KOD"].ToString() + "]   ";
                Command.CommandQuery(cmdInsert);
            }


          cmdInsert.CommandText = Sqltext.DONEMBASIYARIMAMUL(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon);
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " EXEC [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_DONEMBASIYARIMAMULINSERT_" + period["KOD"].ToString() + "]";
            Command.CommandQuery(cmdInsert);
        }





        private void DonemSonuInsert(DataRow period, string versiyon)
        {

            SqlCommand cmd = new SqlCommand();
            cmd = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('ML_" + Sqltext.firmno + "_" + versiyon + "_DONEMSONUHESAPLAMA_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE[ML_" + Sqltext.firmno + "_" + versiyon + "_DONEMSONUHESAPLAMA_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmd);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }

           string str= Sqltext.DonemsonuProsedurOlustur(period["KOD"].ToString(), versiyon);

            cmd = new SqlCommand();
            cmd.CommandText = str;
            try
            {
                Command.CommandQuery(cmd);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }



            cmd = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('ML_" + Sqltext.firmno + "_" + versiyon + "_CIMLENMETUTARDAGITIM_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE[ML_" + Sqltext.firmno + "_" + versiyon + "_CIMLENMETUTARDAGITIM_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmd);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }

            cmd = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_TEMP_" + period["KOD"].ToString() + "', 'U') IS NOT NULL DROP TABLE [ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_TEMP_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmd);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }

            cmd = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_TEMP_" + period["KOD"].ToString() + "', 'U') IS NOT NULL DROP TABLE [ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_TEMP_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmd);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
            cmd = new SqlCommand();
            cmd.CommandText = "  CREATE TABLE[dbo].[ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_TEMP_" + period["KOD"].ToString() + "](  \r\n " +
                            "[MALIYETHESAPREF][int] NULL,  \r\n " +
                            "[KATEGORI] [nvarchar](50) NULL,  \r\n " +
                            "[TUTAR] [decimal](20, 12) NULL  \r\n " +
                            ") ON[PRIMARY]  \r\n ";
            try
            {
                Command.CommandQuery(cmd);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
            cmd = new SqlCommand();
            cmd.CommandText = " CREATE TABLE [dbo].[ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_TEMP_" + period["KOD"].ToString() + "](  \r\n " +
            "[LOGICAREF][int] IDENTITY(1, 1) NOT NULL,  \r\n " +

            "[SOURCEREF] [int] NULL,  \r\n " +
            "[TRCODE] [int] NULL,  \r\n " +
            "[IOCODE] [int] NULL,  \r\n " +
            " [ITEMREF] [int] NULL,  \r\n " +
            "[MIKTAR] [decimal](20, 12) NULL,  \r\n " +
            "[LOTREF] [int] NULL,  \r\n " +
            "[TUTAR] [decimal](20, 12) NULL,  \r\n " +
            "[EKIMNO] [int] NULL,  \r\n " +
            "[ACTLINE] [int] NULL,  \r\n " +
            "[SAFHA] [nvarchar](50) NULL,  \r\n " +
            "[UNITEKODU] [nvarchar](50) NULL,  \r\n " +
            "[KAYNAKEKIMNO] [int] NULL,  \r\n " +
            "[BRANCH] [int] NOT NULL  \r\n " +
            ") ON[PRIMARY]  \r\n ";
            try
            {
                Command.CommandQuery(cmd);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }



            str = Sqltext.CimlenmeDagitimProsedurOlustur(period["KOD"].ToString(), versiyon);

            cmd = new SqlCommand();
            cmd.CommandText = str;
            try
            {
                Command.CommandQuery(cmd);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "EXEC [ML_"+Sqltext.firmno+"_" + versiyon + "_DONEMSONUHESAPLAMA_" + period["KOD"].ToString() + "]";
            cmdInsert.CommandTimeout = 0;
            Command.CommandQuery(cmdInsert);



            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "EXEC [ML_" + Sqltext.firmno + "_" + versiyon + "_CIMLENMETUTARDAGITIM_" + period["KOD"].ToString() + "]";
            cmdInsert.CommandTimeout = 0;
            Command.CommandQuery(cmdInsert);

            // D2 (2026-10): Sayim duzeltmesi (TRCODE 590). DS stogu 0 olan yari mamul anahtarinda kalan tutari
            // kapatir; DONEMSONU ve CIMLENMETUTARDAGITIM'den SONRA calismali.
            string sayimDuzeltmeProc = "ML_" + Sqltext.firmno + "_" + versiyon + "_SAYIMDUZELTME_" + period["KOD"].ToString();
            cmd = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('" + sayimDuzeltmeProc + "', 'P') IS NOT NULL DROP PROCEDURE [" + sayimDuzeltmeProc + "]";
            Command.CommandQuery(cmd);
            cmd = new SqlCommand();
            cmd.CommandText = Sqltext.SayimDuzeltmeProsedurOlustur(period["KOD"].ToString(), versiyon);
            Command.CommandQuery(cmd);
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "EXEC [" + sayimDuzeltmeProc + "]";
            cmdInsert.CommandTimeout = 0;
            Command.CommandQuery(cmdInsert);

            //cmdInsert = new SqlCommand();
            //cmdInsert.CommandText = "EXEC [ML_" + Sqltext.firmno + "_" + versiyon + "_KUTUTUTARDAGITIM_" + period["KOD"].ToString() + "]";
            //cmdInsert.CommandTimeout = 0;
            //Command.CommandQuery(cmdInsert);


        }



        private void MaliyetHesapKategoriInsertHizli(string periodkod, string versiyon, int maliyethesapref, string girismaliyethesapref, decimal katsayi, int iocode)
        {
            //ABS() İPTAL
            //SqlCommand cmdInsert = new SqlCommand();
            //cmdInsert.CommandText = " \r\n" +
            // "INSERT INTO [ML_"+Sqltext.firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + periodkod + "]( MALIYETHESAPREF  \r\n" +
            // ",KATEGORI \r\n" + 
            // ",TUTAR \r\n" + 
            // " ) \r\n" +
            // "(SELECT @param1,(KATEGORI ),CASE WHEN 1=" + iocode + "  then ABS(TUTAR * @param2 ) ELSE  ABS(TUTAR * @param2 ) *-1 END FROM    [ML_"+Sqltext.firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + periodkod + "] WHERE MALIYETHESAPREF =@param3)  \r\n";

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
            "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + periodkod + "]( MALIYETHESAPREF  \r\n" +
            ",KATEGORI \r\n" +
            ",TUTAR \r\n" +
            " ) \r\n" +
            "(SELECT @param1,(KATEGORI ),TUTAR * @param2  FROM    [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + periodkod + "] WHERE MALIYETHESAPREF =@param3)  \r\n";


            cmdInsert.Parameters.AddWithValue("@param1", maliyethesapref);
            cmdInsert.Parameters.AddWithValue("@param2", katsayi);
            cmdInsert.Parameters.AddWithValue("@param3", girismaliyethesapref);

            Command.CommandQuery(cmdInsert);
        }

     
        private void katsayitabloolustur(DataRow period, string versiyon)
        {
            SqlCommand cmdInsert = new SqlCommand();
            SqlCommand cmdDelete = new SqlCommand();
            cmdDelete = new SqlCommand();
            cmdDelete.CommandText = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULKATSAYIOLUSTUR_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULKATSAYIOLUSTUR_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = Sqltext.YARIMAMULKATSAYIOLUSTUR(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon);
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "EXEC [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULKATSAYIOLUSTUR_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
        }
        private void testlerisilmeislemi(DataRow period, string versiyon, string unitekodu)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "DELETE FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "] MALIYETHESAPREF IN(SELECT LOGICAREF FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "] WHERE   UNITEKODU='" + unitekodu + "')";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {
            }
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "DELETE FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "] WHERE UNITEKODU='" + unitekodu + "'";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {
            }

            //cmdInsert.CommandText = " SELECT * INTO  [ML_"+Sqltext.firmno+"_"+versiyon+"_YARIMAMUL_MIKTAR_" + period["KOD"].ToString() + "]   FROM  [dbo].[tFT_"+Sqltext.firmno+"_ACT_BY_DATE_MALIYET]( (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + period["LOGICALREF"].ToString() + "), (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + period["LOGICALREF"].ToString() + ") )  ORDER BY [Ekim No],ACTLINE,SIRA ";
            //try
            //{
            //    cmdInsert.CommandTimeout = 0;
            //    Command.CommandQuery(cmdInsert);
            //}
            //catch
            //{
            //}




        }
        private void topluyarimamulsilmeislemi(DataRow period, string versiyon)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "DELETE FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "] MALIYETHESAPREF IN(SELECT LOGICAREF FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "] WHERE  ISNULL(SAFHA,0)>0 )";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {
            }
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "DELETE FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "] WHERE   ISNULL(SAFHA,0)>0";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {
            }

            //cmdInsert.CommandText = " SELECT * INTO  [ML_"+Sqltext.firmno+"_"+versiyon+"_YARIMAMUL_MIKTAR_" + period["KOD"].ToString() + "]   FROM  [dbo].[tFT_"+Sqltext.firmno+"_ACT_BY_DATE_MALIYET]( (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + period["LOGICALREF"].ToString() + "), (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + period["LOGICALREF"].ToString() + ") )  ORDER BY [Ekim No],ACTLINE,SIRA ";
            //try
            //{
            //    cmdInsert.CommandTimeout = 0;
            //    Command.CommandQuery(cmdInsert);
            //}
            //catch
            //{
            //}




        }

        private void yarimamuluretimislemi(DataRow period, string versiyon, string ekimno, string actline, int itemref, string sarfgrupkodu, string grupkodu, int branch, decimal ekimmiktar, string trcode, string anacustekimno = "", bool transfer = false)
        {

            // Dictionary<int, int> refdictionary = new Dictionary<int, int>();
            DataTable dtGirisler = new DataTable();
            List<int> listmaliyethesapref = new List<int>();
            string ekimnofiltre = "";
            if (anacustekimno != "")
            {
                ekimnofiltre = anacustekimno;
            }
            else
            {
                ekimnofiltre = ekimno;
            }
            if (transfer)
            {
                int sarfTransfer = -1;
                if (branch == 0)
                {
                    sarfTransfer = 50;

                }
                else if (branch == 50)
                {
                    sarfTransfer = 0;
                }
                dtGirisler = Command.ReturnDTable(Sqltext.EkimTransfer(ekimnofiltre, actline, sarfgrupkodu, period["KOD"].ToString(), versiyon, sarfTransfer, "'16','516'"), "MIKTAR");
            }
            else
            {
                dtGirisler = Command.ReturnDTable(Sqltext.EkimSarflar(ekimnofiltre, actline, sarfgrupkodu, period["KOD"].ToString(), versiyon, branch), "MIKTAR");

            }

            string giristrcode = "";
            if (trcode == "13")
            {
                giristrcode = "12";
            }

            if (trcode == "50")
            {
                giristrcode = "14";
            }
            if (trcode == "16")
            {
                giristrcode = "16";
            }

            decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == giristrcode).Sum(c => Convert.ToDecimal(c["MIKTAR"]));


            foreach (DataRow drGirisler in dtGirisler.Rows)
            {
                //Üretim Miktar neden 0 ona bakmak gerekiyor.
                if (uretimmiktar == 0)
                    return;


                decimal katsayi = ((ekimmiktar) / uretimmiktar);

                if (drGirisler["TRCODE"].ToString() == giristrcode && anacustekimno == "")
                {
                    StaticMethods.MaliyetHesapInsert(period["KOD"].ToString(), versiyon, trcode, 1, itemref, ekimmiktar, 0, 0, ekimno, actline, grupkodu, branch);
                }
                else
                {
                    if (anacustekimno != "")
                    {

                        int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), versiyon, drGirisler["LOGICAREF"].ToString(), "5" + trcode, "1", katsayi, grupkodu, ekimno, branch);
                        //listmaliyethesapref.Add(maliyethesaprefsarf);
                        // sonuc = Math.Round(sonuc, 4);
                        MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), versiyon, maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, 1);
                    }
                    else
                    {
                        int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), versiyon, drGirisler["LOGICAREF"].ToString(), "5" + trcode, "1", katsayi, grupkodu);
                        //listmaliyethesapref.Add(maliyethesaprefsarf);
                        // sonuc = Math.Round(sonuc, 4);
                        MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), versiyon, maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, 1);
                    }
                }
            }
        }

        private void yarimamuluretimislemiAsili(DataRow period, string versiyon, string ekimno, string actline, int itemref, string sarfgrupkodu, string grupkodu, decimal asimiktar, decimal sarfmiktar, string trcode, string anacustekimno, string anacustactline, int branch)
        {
            // Dictionary<int, int> refdictionary = new Dictionary<int, int>();
            DataTable dtGirisler = new DataTable();
            List<int> listmaliyethesapref = new List<int>();
            string ekimnofiltre = "";
            if (anacustekimno != "")
            {
                ekimnofiltre = anacustekimno;
            }
            else
            {
                ekimnofiltre = ekimno;
            }
            //dtGirisler = Command.ReturnDTable(sqltext.EkimSarflar(ekimnofiltre, anacustactline, kaynakunitekodu, period["KOD"].ToString()), "MIKTAR");
            dtGirisler = Command.ReturnDTable(Sqltext.EkimSarflar(ekimnofiltre, anacustactline, sarfgrupkodu, period["KOD"].ToString(), versiyon, branch), "MIKTAR");
            string giristrcode = "";
            if (trcode == "13")
            {
                giristrcode = "12";
            }

            if (trcode == "50")
            {
                giristrcode = "14";
            }
            decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == giristrcode).Sum(c => Convert.ToDecimal(c["MIKTAR"]));


            foreach (DataRow drGirisler in dtGirisler.Rows)
            {

                //Üretim Miktar neden 0 ona bakmak gerekiyor.


                decimal katsayi = ((sarfmiktar) / uretimmiktar) * -1;

                if (drGirisler["TRCODE"].ToString() == giristrcode && anacustekimno == "")
                {
                    StaticMethods.MaliyetHesapInsert(period["KOD"].ToString(), versiyon, trcode, 1, itemref, asimiktar, 0, 0, ekimno, actline, grupkodu, branch);
                }
                else
                {
                    if (anacustekimno != "")
                    {

                        int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), versiyon, drGirisler["LOGICAREF"].ToString(), "5" + trcode, "1", katsayi, grupkodu, ekimno, branch, actline, anacustekimno);

                        MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), versiyon, maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, 1);
                    }
                    else
                    {
                        int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), versiyon, drGirisler["LOGICAREF"].ToString(), "5" + trcode, "1", katsayi, grupkodu);


                        MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), versiyon, maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, 1);
                    }


                }
            }
        }

        //private void yarimamuluretimislemiAsili(DataRow period, string ekimno,string actline ,string kaynakunitekodu, string hedefunitekodu, string grupkodu, decimal ekimmiktar, string anacustekimno)
        //{
        //    List<int> listmaliyethesapref = new List<int>();
        //    Dictionary<int, int> refdictionary = new Dictionary<int, int>();
        //    DataTable dtGirisler = new DataTable();
        //    if (anacustekimno != "")
        //    {
        //        dtGirisler = Command.ReturnDTable(sqltext.EkimSarflarToplam("('" + anacustekimno + "')",actline, kaynakunitekodu), "MIKTAR");

        //    } 

        //    decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "12").Sum(c => Convert.ToDecimal(c["MIKTAR"]));
        //    int itemref = 0;
        //    foreach (DataRow drGirisler in dtGirisler.Rows)
        //    {
        //        itemref = Convert.ToInt32(drGirisler["ITEMREF"]);


        //        if (drGirisler["TRCODE"].ToString() == "12")
        //        {
        //            if (asitemref>0)
        //            { 

        //            }

        //        }
        //        else
        //        {
        //            Bu sorguda aynı ürün referansı var ise maliyet hesap referansı kategorideki ile aynı olacak.
        //            D010 ise burada miktar gelecek
        //            decimal sarfmiktar = (Convert.ToDecimal(drGirisler["MIKTAR"]) * ekimmiktar / uretimmiktar) ;
        //            if (drGirisler["KATEGORI"].ToString() != "D010")
        //            {
        //                sarfmiktar = 0;
        //            } 
        //            decimal tutar = dtGirisler.AsEnumerable().Where(p => p["KATEGORI"].ToString() == drGirisler["KATEGORI"].ToString() && (p["ITEMREF"].ToString() == itemref.ToString())).Sum(c => Convert.ToDecimal(c["TUTAR"]));// Convert.ToDecimal(drGirisler["TUTAR"]);


        //            decimal tutar = Convert.ToDecimal(drGirisler["TUTAR"]);
        //            decimal sonuc = (((tutar * ekimmiktar) / uretimmiktar)) ;
        //            if (!refdictionary.ContainsKey(itemref))
        //            {
        //                int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, itemref, sarfmiktar, 0, 0, hedefunitekodu, ekimno, grupkodu);
        //                refdictionary.Add(itemref, maliyethesaprefsarf);
        //            } 
        //            MaliyetHesapKategoriInsert(period["KOD"].ToString(), refdictionary[itemref], drGirisler["KATEGORI"].ToString(), sonuc); 



        //            int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, itemref, sarfmiktar, 0, 0, hedefunitekodu, ekimno, actline, grupkodu);
        //            listmaliyethesapref.Add(maliyethesaprefsarf);
        //            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["KATEGORI"].ToString(), sonuc);


        //        }

        //    }
        //    foreach (int maliyethesapref in listmaliyethesapref)
        //    {
        //        decimal kategoritoplamekim = 0;
        //        DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //        kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplamekim);
        //    }

        //    foreach (KeyValuePair<int, int> dict in refdictionary)
        //    {
        //        decimal kategoritoplamekim = 0;
        //        DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
        //        kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //        MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
        //    }

        //}

        //private void yarimamuluretimislemi(DataRow period, string ekimno,string actline,string kaynakunitekodu ,string hedefunitekodu, string grupkodu, decimal ekimmiktar ,string trcode)
        //{


        //   // Dictionary<int, int> refdictionary = new Dictionary<int, int>();
        //    DataTable dtGirisler = new DataTable();
        //    List<int> listmaliyethesapref = new List<int>();
        //    dtGirisler = Command.ReturnDTable(sqltext.EkimSarflarToplam("('" + ekimno + "')", actline, kaynakunitekodu), "MIKTAR");
        //    string giristrcode ="";
        //    if(trcode=="13")
        //    {
        //        giristrcode = "12";
        //    }

        //     if(trcode=="50")
        //    {
        //        giristrcode = "14";
        //    }
        //     decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == giristrcode).Sum(c => Convert.ToDecimal(c["MIKTAR"]));
        //    int itemref = 0;
        //    foreach (DataRow drGirisler in dtGirisler.Rows)
        //    {
        //        itemref = Convert.ToInt32(drGirisler["ITEMREF"]);


        //        if (drGirisler["TRCODE"].ToString() ==  giristrcode)
        //        {
        //            MaliyetHesapInsert(period["KOD"].ToString(), trcode, 1, itemref, ekimmiktar, 0, 0, hedefunitekodu, ekimno, actline, grupkodu);
        //        }
        //        else
        //        {

        //            //Bu sorguda aynı ürün referansı var ise maliyet hesap referansı kategorideki ile aynı olacak.
        //            //D010 ise burada miktar gelecek

        //            decimal sarfmiktar = Convert.ToDecimal(drGirisler["MIKTAR"]) * ekimmiktar / uretimmiktar;
        //            if (drGirisler["KATEGORI"].ToString() != "D010")
        //            {
        //                sarfmiktar = 0;
        //            }


        //            //decimal tutar = dtGirisler.AsEnumerable().Where(p => p["KATEGORI"].ToString() == drGirisler["KATEGORI"].ToString() && (p["ITEMREF"].ToString() == itemref.ToString() )).Sum(c => Convert.ToDecimal(c["TUTAR"]));// Convert.ToDecimal(drGirisler["TUTAR"]);


        //            decimal tutar = Convert.ToDecimal(drGirisler["TUTAR"]);
        //            decimal sonuc = ((tutar * ekimmiktar) / uretimmiktar);
        //            sonuc = Math.Round(sonuc, 4);
        //            int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), "5" + trcode, 1, itemref, sarfmiktar, 0, 0, hedefunitekodu, ekimno,actline, grupkodu);
        //            listmaliyethesapref.Add(maliyethesaprefsarf);
        //            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["KATEGORI"].ToString(), sonuc);
        //            //if (!refdictionary.ContainsKey(itemref))
        //            //{
        //            //    int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, itemref, sarfmiktar, 0, 0, hedefunitekodu, ekimno, grupkodu);
        //            //    refdictionary.Add(itemref, maliyethesaprefsarf);
        //            //}

        //             // MaliyetHesapKategoriInsert(period["KOD"].ToString(), refdictionary[itemref], drGirisler["KATEGORI"].ToString(), sonuc);



        //        }

        //    }
        //    foreach (int maliyethesapref in listmaliyethesapref)
        //    {
        //        decimal kategoritoplamekim = 0;
        //        DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //        kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplamekim);
        //    }
        //    //foreach (KeyValuePair<int, int> dict in refdictionary)
        //    //{
        //    //    decimal kategoritoplamekim = 0;
        //    //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
        //    //    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //    //    MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
        //    //}


        //}

        //private void yarimamuluretimislemi(DataRow period, string ekimno, string actline, string kaynakunitekodu, string hedefunitekodu, string grupkodu, decimal ekimmiktar, string trcode)
        //{
        //    // Dictionary<int, int> refdictionary = new Dictionary<int, int>();
        //    DataTable dtGirisler = new DataTable();
        //    List<int> listmaliyethesapref = new List<int>();
        //    if (trcode == "13")
        //    {
        //        dtGirisler = Command.ReturnDTable(sqltext.EkimSarflar(ekimno, actline, kaynakunitekodu, period["KOD"].ToString()), "MIKTAR");
        //    }
        //    else if (trcode == "16")
        //    {
        //        dtGirisler = Command.ReturnDTable(sqltext.EkimTransferler(ekimno, actline, kaynakunitekodu, "16,516", "4", period["KOD"].ToString()), "MIKTAR"); //Çıkış olan transferleri diğer seraya giriş olarak alıyoruz.
        //    }
        //    string giristrcode = "";
        //    if (trcode == "13")
        //    {
        //        giristrcode = "12";
        //    }
        //    if (trcode == "16")
        //    {
        //        giristrcode = "16";
        //    }
        //    //if (trcode == "50")
        //    //{
        //    //    giristrcode = "14";
        //    //}
        //    decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == giristrcode).Sum(c => Convert.ToDecimal(c["MIKTAR"]));
        //    int itemref = 0;

        //    foreach (DataRow drGirisler in dtGirisler.Rows)
        //    {

        //        //Üretim Miktar neden 0 ona bakmak gerekiyor.

        //        if (Math.Abs(uretimmiktar) <= 0 && trcode != "16")
        //            return;



        //        decimal katsayi = ((ekimmiktar) / uretimmiktar);

        //        if (drGirisler["TRCODE"].ToString() == giristrcode)
        //        {
        //            MaliyetHesapInsert(period["KOD"].ToString(), trcode, 1, itemref, Math.Abs(ekimmiktar), 0, 0, ekimno, actline, grupkodu);
        //        }
        //        else
        //        {

        //            int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), drGirisler["LOGICAREF"].ToString(), "5" + trcode, "1", katsayi, hedefunitekodu, grupkodu);
        //            //listmaliyethesapref.Add(maliyethesaprefsarf);
        //            // sonuc = Math.Round(sonuc, 4);
        //            MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, 1);


        //        }

        //    }
        //    //foreach (KeyValuePair<int, int> dict in refdictionary)
        //    //{
        //    //    decimal kategoritoplamekim = 0;
        //    //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
        //    //    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //    //    MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
        //    //}
        //}


        //private void DonemSonuIslemi(DataRow period, string ekimno, string actline, string unitekodu, string grupkodu, decimal ekimmiktar, string fistipi)
        //{

        //    //fistipi üretime sarf ise 12. Eğer satış ise 7 olacak. 14 ise envanter çıkış
        //    Dictionary<int, int> refdictionary = new Dictionary<int, int>();
        //    List<int> listmaliyethesapref = new List<int>();
        //    DataTable dtGirisler = Command.ReturnDTable(sqltext.EkimGirisler(ekimno, actline, grupkodu, period["KOD"].ToString()), "MIKTAR");
        //    decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "0").Sum(c => Convert.ToDecimal(c["MIKTAR"]));
        //    if (uretimmiktar <= 0)
        //    {
        //        return;
        //    }
        //    int itemref = 0;
        //    string detayfistipi = "";
        //    if (fistipi == "15")
        //    {
        //        detayfistipi = "515";
        //    }

        //    decimal katsayi = ((ekimmiktar) / uretimmiktar);
        //    katsayi = Math.Abs(katsayi);

        //    if (dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "0").Count() > 0)
        //    {
        //        MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 1, itemref, Math.Abs(ekimmiktar), 0, 0, ekimno, actline, grupkodu);
        //    }
        //    foreach (DataRow drGirisler in dtGirisler.Rows)
        //    {



        //        if (drGirisler["TRCODE"].ToString() == "13")
        //        {
        //            // MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 4, itemref, Math.Abs( ekimmiktar) *  -1, 0, 0, unitekodu, ekimno, actline, grupkodu);
        //        }
        //        else
        //        {
        //            //Bu sorguda aynı ürün referansı var ise maliyet hesap referansı kategorideki ile aynı olacak.
        //            //D010 ise burada miktar gelecek
        //            //decimal sarfmiktar = Convert.ToDecimal(drGirisler["MIKTAR"]) * ekimmiktar / uretimmiktar;
        //            //if (drGirisler["KATEGORI"].ToString() != "D010")
        //            //{
        //            //    sarfmiktar = 0;
        //            //}
        //            // decimal tutar = dtGirisler.AsEnumerable().Where(p =>p["TRCODE"] == drGirisler["TRCODE"].ToString()  && p["KATEGORI"].ToString() == drGirisler["KATEGORI"].ToString() && (p["ITEMREF"].ToString() == itemref.ToString() )).Sum(c => Convert.ToDecimal(c["TUTAR"]));// Convert.ToDecimal(drGirisler["TUTAR"]);
        //            //OHAAA taaa başladğım noktaya geri döndüm.?????????
        //            int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), drGirisler["LOGICAREF"].ToString(), detayfistipi, "1", katsayi);
        //            //listmaliyethesapref.Add(maliyethesaprefsarf);
        //            // sonuc = Math.Round(sonuc, 4);
        //            MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, 1);
        //        }

        //    }

        //    //
        //    //foreach (int maliyehesapref in listmaliyethesapref)
        //    //{
        //    //    decimal kategoritoplamekim = 0;
        //    //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyehesapref), "Unite Liste Gecici Son Tur");
        //    //    if (dtkategoritoplamekim.Rows.Count > 0)
        //    //    {
        //    //        //17112014_0021 buraya null değer geldi. O ytüzden 0 yazacak.
        //    //        if (dtkategoritoplamekim.Rows[0]["Tutar"] != DBNull.Value)
        //    //        {
        //    //            kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //    //        }

        //    //    }

        //    //    MaliyetHesapUpdate(period["KOD"].ToString(), maliyehesapref, kategoritoplamekim);
        //    //}
        //    //foreach (KeyValuePair<int, int> dict in refdictionary)
        //    //{
        //    //    decimal kategoritoplamekim = 0;
        //    //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
        //    //    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //    //    MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
        //    //}
        //}


        //private void yarimamulsarfislemiUnitesiz(DataRow period, string ekimno, string actline, string grupkodu, decimal ekimmiktar, string fistipi)
        //{

        //    //fistipi üretime sarf ise 12. Eğer satış ise 7 olacak. 14 ise envanter çıkış
        //    Dictionary<int, int> refdictionary = new Dictionary<int, int>();
        //    List<int> listmaliyethesapref = new List<int>();
        //    DataTable dtGirisler = Command.ReturnDTable(sqltext.EkimGirislerUnitesiz(ekimno, actline, period["KOD"].ToString()), "MIKTAR");
        //    int iocode = 4;

        //    decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "0" ).Sum(c => Convert.ToDecimal(c["MIKTAR"]));
        //    if (uretimmiktar <= 0)
        //    {
        //        return;
        //    }
        //    int itemref = 0;
        //    string detayfistipi = "";
        //    if (fistipi == "12")
        //    {
        //        detayfistipi = "512";
        //    }
        //    if (fistipi == "16")
        //    {

        //        detayfistipi = "516";
        //    }

        //    if (fistipi == "7")
        //    {
        //        detayfistipi = "507";
        //    }
        //    decimal katsayi = ((ekimmiktar) / uretimmiktar);
        //    katsayi = Math.Abs(katsayi) * -1;

        //    if (dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "0" ).Count() > 0)
        //    {
        //        MaliyetHesapInsertUnitesiz(period["KOD"].ToString(), fistipi, 4, itemref, Math.Abs(ekimmiktar) * -1, 0, 0, ekimno, actline, grupkodu);
        //    }
        //    foreach (DataRow drGirisler in dtGirisler.Rows)
        //    {

        //        if (drGirisler["TRCODE"].ToString() == "13")
        //        {
        //            // MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 4, itemref, Math.Abs( ekimmiktar) *  -1, 0, 0, unitekodu, ekimno, actline, grupkodu);
        //        }
        //        else
        //        {
        //            int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), drGirisler["LOGICAREF"].ToString(), detayfistipi, iocode.ToString(), katsayi);
        //            //listmaliyethesapref.Add(maliyethesaprefsarf);
        //            // sonuc = Math.Round(sonuc, 4);
        //            MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, iocode);


        //        }

        //    }

        //}
        //ekımhane sarf
        private bool yarimamulsarfislemi(DataRow period, string versiyon, string ekimno, string actline, int itemref, string grupkodu, decimal ekimmiktar, string fistipi, int branch)
        {
            //fistipi üretime sarf ise 12. Eğer satış ise 7 olacak. 14 ise envanter çıkış
            Dictionary<int, int> refdictionary = new Dictionary<int, int>();
            List<int> listmaliyethesapref = new List<int>();

            string filtre = " and (IOCODE IN (1) OR (TRCODE = 11 AND [MIKTAR]>0)) and TRCODE<500";

            //string filtre = " and (IOCODE IN (1)  ) and TRCODE<500";
            //if(fistipi == "7")
            //{
            //    filtre = " and (IOCODE IN (1) OR TRCODE IN(16) ) and TRCODE<500  ";
            //}

            DataTable dtGirisler = Command.ReturnDTable(Sqltext.EkimGirisler(ekimno, actline, grupkodu, period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), branch, filtre), "MIKTAR");
            int iocode = 4;
            //if(fistipi=="11" )
            //{
            //    iocode = 1;
            //}
            decimal uretimmiktar = Convert.ToDecimal(dtGirisler.Rows[0]["MIKTAR"]); //dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "11" || p["TRCODE"].ToString() == "0" || p["TRCODE"].ToString() == "16").Sum(c => Convert.ToDecimal(c["MIKTAR"]));
            if (uretimmiktar <= 0)
            {
                return false; // giris yok/negatif: hicbir hareket yazilmadi
            }

            //if (fistipi == "12")
            //{
            //    MessageBox.Show("Ekim No :" + ekimno + " Actline : " + actline +" Safha :" +grupkodu+ " Ekim Miktar :" + ekimmiktar + " Üretim Miktar :" + uretimmiktar); 
            //}
            string detayfistipi = "";
            if (fistipi == "12")
            {
                detayfistipi = "512";
            }
            if (fistipi == "16")
            {
                detayfistipi = "516";
            }
            if (fistipi == "11")
            {
                detayfistipi = "511";
                //iocode = 1;
            }
            if (fistipi == "14")
            {
                detayfistipi = "514";
            }

            if (fistipi == "7")
            {
                detayfistipi = "507";
            }

            decimal katsayi = ((ekimmiktar) / uretimmiktar);
            //if (dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "0" || p["TRCODE"].ToString() == "16").Count() > 0)
            //{ 

            StaticMethods.MaliyetHesapInsert(period["KOD"].ToString(), versiyon, fistipi, iocode, itemref, ekimmiktar, 0, 0, ekimno, actline, grupkodu, branch);
            //}
            //dtGirisler = Command.ReturnDTable(Sqltext.EkimGirisler(ekimno, actline, grupkodu, period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), branch, " and TRCODE>=500"), "MIKTAR");
            //foreach (DataRow drGirisler in dtGirisler.Rows)
            //{
            //if (drGirisler["TRCODE"].ToString() == "11" || drGirisler["TRCODE"].ToString() == "511")
            //{
            //    continue;
            //    // MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 4, itemref, Math.Abs( ekimmiktar) *  -1, 0, 0, unitekodu, ekimno, actline, grupkodu);
            //}

            int maliyethesaprefsarf = MaliyetHesapInsertHizli2(period["KOD"].ToString(), versiyon, detayfistipi, iocode.ToString(), katsayi, ekimno, actline, grupkodu, branch.ToString());
            return true; // D1: hareket yazildi
            //listmaliyethesapref.Add(maliyethesaprefsarf);
            // sonuc = Math.Round(sonuc, 4);
            //if (detayfistipi=="511")
            //{
            //    continue;
            //}
            //31012018 DEĞİŞİKLİK YAPILDI
            //  MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), versiyon, maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, iocode);

            //31012018 SİLİNDİ
            //if (drGirisler["TRCODE"].ToString() == "13" || drGirisler["TRCODE"].ToString() == "0")
            //{
            //    // MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 4, itemref, Math.Abs( ekimmiktar) *  -1, 0, 0, unitekodu, ekimno, actline, grupkodu);
            //}
            //else
            //{ 
            //    int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), versiyon, drGirisler["LOGICAREF"].ToString(), detayfistipi, iocode.ToString(), katsayi);
            //    //listmaliyethesapref.Add(maliyethesaprefsarf);
            //    // sonuc = Math.Round(sonuc, 4);
            //    //if (detayfistipi=="511")
            //    //{
            //    //    continue;
            //    //}

            //    MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(),versiyon, maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, iocode);
            //}

            //}

            //
            //foreach (int maliyehesapref in listmaliyethesapref)
            //{
            //    decimal kategoritoplamekim = 0;
            //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyehesapref), "Unite Liste Gecici Son Tur");
            //    if (dtkategoritoplamekim.Rows.Count > 0)
            //    {
            //        //17112014_0021 buraya null değer geldi. O ytüzden 0 yazacak.
            //        if (dtkategoritoplamekim.Rows[0]["Tutar"] != DBNull.Value)
            //        {
            //            kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
            //        }

            //    }

            //    MaliyetHesapUpdate(period["KOD"].ToString(), maliyehesapref, kategoritoplamekim);
            //}
            //foreach (KeyValuePair<int, int> dict in refdictionary)
            //{
            //    decimal kategoritoplamekim = 0;
            //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
            //    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
            //    MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
            //}
        }
        //private void yarimamulsarfislemi(DataRow period, string ekimno,string actline ,string unitekodu, string grupkodu, decimal ekimmiktar,string fistipi)
        //{

        //    //fistipi üretime sarf ise 12. Eğer satış ise 7 olacak. 14 ise envanter çıkış
        //    Dictionary<int, int> refdictionary = new Dictionary<int, int>();
        //    List<int> listmaliyethesapref = new List<int>();
        //    DataTable dtGirisler = Command.ReturnDTable(sqltext.EkimGirislerToplam(ekimno, actline, unitekodu), "MIKTAR");
        //    decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13").Sum(c =>Convert.ToDecimal( c["MIKTAR"]));
        //    if(uretimmiktar<=0)
        //    {
        //        return;
        //    }
        //    int itemref = 0;
        //    string detayfistipi = "";
        //    if (fistipi=="12")
        //    {
        //        detayfistipi ="512";
        //    }
        //    if (fistipi == "14")
        //    {
        //        detayfistipi = "514";
        //    }
        //    if (fistipi == "7")
        //    {
        //        detayfistipi = "507";
        //    }

        //    foreach (DataRow drGirisler in dtGirisler.Rows)
        //    {   
        //        itemref =Convert.ToInt32(drGirisler["ITEMREF"]);

        //        if(drGirisler["TRCODE"].ToString()=="13" )
        //        {
        //            MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 4, itemref, ekimmiktar, 0, 0, unitekodu, ekimno, actline,grupkodu);
        //        }
        //        else
        //        {   
        //            //Bu sorguda aynı ürün referansı var ise maliyet hesap referansı kategorideki ile aynı olacak.
        //            //D010 ise burada miktar gelecek
        //            decimal sarfmiktar = Convert.ToDecimal(drGirisler["MIKTAR"]) * ekimmiktar / uretimmiktar;
        //            if(drGirisler["KATEGORI"].ToString() !="D010")
        //            {
        //                sarfmiktar = 0;
        //            } 
        //            // decimal tutar = dtGirisler.AsEnumerable().Where(p =>p["TRCODE"] == drGirisler["TRCODE"].ToString()  && p["KATEGORI"].ToString() == drGirisler["KATEGORI"].ToString() && (p["ITEMREF"].ToString() == itemref.ToString() )).Sum(c => Convert.ToDecimal(c["TUTAR"]));// Convert.ToDecimal(drGirisler["TUTAR"]);

        //            //OHAAA taaa başladğım noktaya geri döndüm.?????????
        //            decimal tutar = Convert.ToDecimal(drGirisler["TUTAR"]);
        //            decimal sonuc = ((tutar * ekimmiktar) / uretimmiktar);
        //            //Buradaki koddan dolayı sarflar bozulmuş!.  Ama bunu başka bir hatayı önlemek için koymuştum. Şimdi o hatanın nasıl oluştuğunu bul bakalım!
        //            //if(!refdictionary.ContainsKey(itemref))
        //            //{
        //            //    int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), detayfistipi, 4, itemref, sarfmiktar, 0, 0, unitekodu, ekimno, grupkodu);
        //            //    refdictionary.Add(itemref,maliyethesaprefsarf);                      
        //            //}
        //            //MaliyetHesapKategoriInsert(period["KOD"].ToString(), refdictionary[itemref], drGirisler["KATEGORI"].ToString(), sonuc);
        //            int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), detayfistipi, 4, itemref, sarfmiktar, 0, 0, unitekodu, ekimno,actline, grupkodu);
        //            listmaliyethesapref.Add(maliyethesaprefsarf);
        //            sonuc = Math.Round(sonuc, 4);
        //            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["KATEGORI"].ToString(), sonuc);


        //        }

        //    }

        //    //
        //    foreach (int maliyehesapref in listmaliyethesapref)
        //    {
        //        decimal kategoritoplamekim = 0;
        //        DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyehesapref), "Unite Liste Gecici Son Tur");
        //        if (dtkategoritoplamekim.Rows.Count>0)
        //        {
        //            //17112014_0021 buraya null değer geldi. O ytüzden 0 yazacak.
        //            if (dtkategoritoplamekim.Rows[0]["Tutar"]!=DBNull.Value)
        //            {
        //                kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //            }

        //        }

        //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyehesapref, kategoritoplamekim);
        //    }
        //    //foreach (KeyValuePair<int, int> dict in refdictionary)
        //    //{
        //    //    decimal kategoritoplamekim = 0;
        //    //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
        //    //    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //    //    MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
        //    //}
        //}

        //private void yarimamulhesapla(DataRow period, string fidetip )
        //{

        //    DataTable dtEkimNolusarfedilenmalzemeler = new DataTable();
        //    DataTable dtToplamsarfedilenmalzemeler = new DataTable();
        //    DataTable dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //    DataTable dtUniteReceteDetay = new DataTable();
        //    DataTable dturetimsarfmiktar = new DataTable();
        //    DataTable dthammaddeKategoriTl = new DataTable();


        //    //Düz fide için dağıtım
        //    DataTable yarimamulcursorgrup = Command.ReturnDTable(sqltext.YariMamulDonemiciGrup(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), fidetip), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //    foreach (DataRow drgrup in yarimamulcursorgrup.Rows)
        //    {
        //        if (drgrup["GRUPKODU"].ToString() == "1") //Ekimhane ünitesi için işlem
        //        {
        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");

        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip  ))
        //            {
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    //Fidenin kendisini bu satırdan kaldırıldı. Çıkarıp toplu ürün döngüsüne eklendi ve fide yerine kullanılan malzemeler koyuldu. SAFHA Normalde boştu 1 yaptım diğer sorguda sorun olursa bakılacak. 16112014
        //                    MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 1);
        //                    // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                    dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //                    dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND  1=0"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
        //                    dtToplamsarfedilenmalzemeler = new DataTable();
        //                    DataTable dtEkimNosuzSarfGecici = new DataTable();
        //                    DataTable uretimtarihviol = new DataTable();
        //                    DataTable uretimtarihtoplam = new DataTable();
        //                    uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate(""+Sqltext.firmno+"", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                    foreach (DataRow druretimtarih in uretimtarihviol.Rows)
        //                    {

        //                        uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
        //                        //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                        dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
        //                        foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                        {
        //                           // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
        //                            decimal urunkatsayi = 0;
        //                            DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF ="+fideref+")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            if (dtreceteKatsayi.Rows.Count > 0)
        //                            {
        //                                urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                            }
        //                            else
        //                            {
        //                                urunkatsayi = 1;
        //                            }

        //                            DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                            decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                            decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(p => Convert.ToDecimal(p[0])));
        //                            decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                            decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                            drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                            drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                            drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                            dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                        }
        //                    }

        //                    dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                    dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum(""+Sqltext.firmno+"", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));

        //                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                    //Ekim Nolu Sarf Edilenler.
        //                    dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                    foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
        //                    {
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 

        //                        string itemref = drSarfMalzeme["STOCKREF"].ToString();
        //                        // Ürünün dönem başı ve sarf edilen miktarları alınıyor
        //                        dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar(""+Sqltext.firmno+"", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
        //                        if (dturetimsarfmiktar.Rows.Count == 0)
        //                        {
        //                            continue;
        //                        }
        //                        if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
        //                        {
        //                            continue;
        //                        }
        //                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

        //                        decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl(""+Sqltext.firmno+"", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
        //                            decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc),1);
        //                        }

        //                        decimal kategoritoplam = 0;
        //                        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                        //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
        //                        if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
        //                        {
        //                            kategoritoplam = 0;
        //                        }
        //                        else
        //                        {
        //                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                        }


        //                        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                    }

        //                    //Ekimhane için operasyon maliyeti : Burada katsayı farklılığı olduğu için 
        //                    decimal toplammiktar = 0;
        //                    decimal ekimmiktar = 0;
        //                    decimal ekimhanesarfmiktar = 0;
        //                    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
        //                    ekimmiktar = Convert.ToDecimal(drEkim["Üretim"]);
        //                    ekimhanesarfmiktar = Convert.ToDecimal(drEkim["Sarf"]);
        //                    int maliyethesaprefekimoperasyon = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                    //Ekim Nolu Sarf Edilenler.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);



        //                    //YariMamulRecete sarf miktarı hesaplanacak. 
        //                    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
        //                    dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                    {
        //                        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                        decimal sonuc = ((tutar / toplammiktar) * ekimmiktar);
        //                        //  Convert.ToDecimal(Math.Round(sonuc, 1))
        //                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                    }

        //                    //UniteGiderListeGeciciSonTurKategoriBazli
        //                    decimal kategoritoplamekim = 0;
        //                    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesaprefekimoperasyon), "Unite Liste Gecici Son Tur");
        //                    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //                    MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesaprefekimoperasyon, kategoritoplamekim);

        //                    //Sarf İşlemi
        //                    if (ekimhanesarfmiktar != 0)
        //                    {
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ekimhanesarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                    }




        //                }
        //            }
        //        }
        //        else if (drgrup["GRUPKODU"].ToString() == "3") //Aşı Yatakları ünitesi için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip ))
        //            {

        //                //Ürün Sarf İşlemi 
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {


        //                    decimal toplammiktargun = 0;
        //                    decimal toplammiktar = 0;
        //                    decimal ekimmiktargun = 0;
        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"]))) ;
        //                    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"]) ;
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal sarfmiktar = 0;
        //                    sarfmiktar = Convert.ToDecimal(drEkim["Sarf"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    if (amount <= 0 || sarfmiktar == 0)
        //                    {
        //                        continue;
        //                    }
        //                    //Buraya fide üretimi gelecek. Seradaki sarf rakamları kullanılacak. Burada foreach kullanılacak. 
        //                    if (amount > 0)
        //                    {
        //                        object tohumtip = Command.ExecuteScalar(sqltext.TohumTipi(fideref.ToString()));
        //                        string sarfsart = "";
        //                        if (tohumtip.ToString() == "M")
        //                        {
        //                            sarfsart = " and [Ekim No] IN ( select PLNNO from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1)   AND Sarf<0 ";
        //                            DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            {
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), "13", drsarfedilenanacveustler["Ekim No"].ToString());
        //                            }

        //                        }
        //                        else if (tohumtip.ToString() == "Ş")
        //                        {
        //                            DataTable uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate(""+Sqltext.firmno+"", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                            //DataTable dtust = Command.ReturnDTable(sqltext.SeedplanItemref(drEkim["Ünite Kodu"].ToString(), "2"), "");
        //                            //if (dtust.Rows.Count > 1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı üstü olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            //DataTable dtanac =  Command.ReturnDTable(sqltext.SeedplanItemref(  drEkim["Ünite Kodu"].ToString(), "3"),"") ;
        //                            //if(dtanac.Rows.Count>1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı anacı olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            DataTable uretimtarihtoplam;
        //                            DataTable anacsarftoplam;
        //                            DataTable ustsarftoplam;
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            decimal toplamuretim = uretimtarihviol.AsEnumerable().Sum(p => Convert.ToDecimal(p["ACTAMOUNT"]));


        //                            //dtust
        //                            //dtanac
        //                            uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimUrunToplamAylik(""+Sqltext.firmno+"", fideref.ToString(),drEkim["Ünite Kodu"].ToString(), Convert.ToInt32(period["LOGICALREF"])), ""); //Bugün aşılanan toplam

        //                            ustsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate(""+Sqltext.firmno+"", fideref,Convert.ToInt32(period["LOGICALREF"]), 1), ""); //sarf edilen toplam
        //                            anacsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate(""+Sqltext.firmno+"", fideref, Convert.ToInt32(period["LOGICALREF"]), 2), ""); //sarf edilen toplam

        //                            //sarfsart = " and [Ekim No] IN () AND LINENO_>1)   AND Sarf<0 ";
        //                            //DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            decimal asitoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(c => Convert.ToDecimal(c[0])));
        //                            //decimal usttoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "2").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            //decimal anactoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "3").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            decimal ustmiktar = 0;
        //                            decimal anacmiktar = 0;

        //                            foreach (DataRow drsarfedilenustler in ustsarftoplam.Rows)
        //                            {
        //                                ustmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenustler["Sarf"]) * -1) / asitoplam);

        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ustmiktar, "13", drsarfedilenustler["Ekim No"].ToString());
        //                            }

        //                            foreach (DataRow drsarfedilenanaclar in anacsarftoplam.Rows)
        //                            {
        //                                anacmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenanaclar["Sarf"]) * -1) / asitoplam);
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanaclar["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), anacmiktar, "13", drsarfedilenanaclar["Ekim No"].ToString());
        //                            }

        //                            //    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                            //    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( SPECODE,'') = ''  AND  SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
        //                            //    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                            //    {
        //                            //        decimal urunkatsayi = 0;
        //                            //        DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //        if (dtreceteKatsayi.Rows.Count > 0)
        //                            //        {
        //                            //            urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                            //        }
        //                            //        else
        //                            //        {
        //                            //            urunkatsayi = 1;
        //                            //        }

        //                            //        DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                            //        decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                            //        decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.Rows[0][0]);
        //                            //        decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                            //        decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                            //        drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                            //        drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                            //        drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                            //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                            //    } 
        //                            //    foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            //    {
        //                            //        yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), drsarfedilenanacveustler["Ekim No"].ToString());
        //                            //    }



        //                            // sarfsart = " and [ITEMREF] IN ( select ITEMREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1) AND    AND Sarf<0 ";
        //                        }





        //                        //yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), "A3K002", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 1274, "154034", 0, 0);
        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                            decimal sonuc = ((tutar / toplammiktar) * amount);
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                        }

        //                        //UniteGiderListeGeciciSonTurKategoriBazli
        //                        decimal kategoritoplam = 0;
        //                        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                        kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                    }


        //                    if (sarfmiktar != 0)
        //                    {
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                    }
        //                    //Burada gömülü ekim numarası var neden? Sarfa kontrol gerekiyor. Herşey otomatik sarf oluyor. Şimdilik yorumlandı. 14112014 Bilal
        //                    //yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount);

        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }

        //        }

        //        else //Diğer Üniteler için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");


        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip ))
        //            {

        //                //Ürün Sarf İşlemi


        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    //if (drgrup["GRUPKODU"].ToString() != "2") //Ekimhane ünitesi için işlem
        //                    // {
        //                    //     continue;

        //                    // }

        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) != 159001)
        //                    //{
        //                    //    continue;
        //                    //}
        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) > 159001)
        //                    // {
        //                    //     MessageBox.Show("BİTTİ");
        //                    //     break;
        //                    //}

        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    decimal toplammiktargun = 0;
        //                    decimal ekimmiktargun = 0;
        //                    //decimal toplammiktar = 0;

        //                    //DataTable dttest = yarimamulcursor.AsEnumerable().Where(p => p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && p["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).CopyToDataTable();
        //                    //toplammiktar = dttest.AsEnumerable().Sum(p => Convert.ToDecimal(p["Üretim"]));


        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"])))  ;
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"])  ;
        //                    //Üretim
        //                    if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                        //Bundan bir önceki safhada sarf edilen ürünleri üretime kaydırıyoruz.
        //                        string sarfgrupkodu = "";
        //                        if (fidetip == "F")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "1")
        //                            {
        //                                sarfgrupkodu = "0";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "2")
        //                            {
        //                                sarfgrupkodu = "1";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "2";
        //                            }
        //                        }
        //                        else if (fidetip == "A")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "4")
        //                            {
        //                                sarfgrupkodu = "3";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "4";
        //                            }
        //                        }
        //                        decimal sarf = 0;
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                        {
        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Sarf", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + sarfgrupkodu + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            {
        //                                sarf = Convert.ToDecimal(drsarf["Sarf"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarf * -1, "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }


        //                    //Envanter Giriş
        //                    decimal transfer = 0;
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString());
        //                        //  toplammiktar = dttest.AsEnumerable().Where(p=>Convert.ToDecimal(p["Transfer"])>0).Sum(c => Convert.ToDecimal(c["Transfer"]));
        //                        if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {
        //                            //DataTable sarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drEkim["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && Convert.ToDecimal(p["Transfer"]) < 0).CopyToDataTable();
        //                            //foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            //{
        //                            //    transfer = Convert.ToDecimal(drsarf["Transfer"]) / toplammiktar * amount;
        //                            //    yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarf["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "50");
        //                            //}



        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Transfer", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + drEkim["GRUPKODU"].ToString() + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drtransfer in dtsarfedilencursor.Rows)
        //                            {
        //                                transfer = Convert.ToDecimal(drtransfer["transfer"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }
        //                    //Operasyon Maliyeti
        //                    if (ekimmiktargun > 0)
        //                    {
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) + Convert.ToDecimal(drEkim["Stok"].ToString()) > 0 || Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {

        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                            dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                            {
        //                                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                                decimal sonuc = ((tutar / toplammiktargun) * ekimmiktargun);
        //                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                            }

        //                            //UniteGiderListeGeciciSonTurKategoriBazli
        //                            decimal kategoritoplam = 0;
        //                            DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                            MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);
        //                        }

        //                    }

        //                    //Sarf
        //                    if (Convert.ToDecimal(drEkim["Sarf"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Sarf"].ToString()) * -1;

        //                        //Burada gömülü ekim numarası var neden?
        //                        if (drgrup["GRUPKODU"].ToString() == "5") //Düz fide için satış. Anaç ve üst için sarf.
        //                        {
        //                            object lineno = Command.ExecuteScalar(sqltext.SeedplanLineno(drEkim["Ekim No"].ToString()));
        //                            if (lineno.ToString() == "2" || lineno.ToString() == "3")
        //                            {
        //                                yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");
        //                            }


        //                        }
        //                        else
        //                        {
        //                            yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");

        //                        }
        //                    }
        //                    //Envanter Çıkış
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Çöp"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Çöp"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Satış"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Satış"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "7");
        //                    }




        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }
        //        }
        //        // OperasyonMaliyetiYariMamul(period, "50" + drgrup["GRUPKODU"].ToString(), drgrup["GRUPKODU"].ToString()); //500 Değişebilir. Şuan için yarımamulden gelen tüm satırlarda trcode 500 olarak tanımlı. 
        //    }








        //}
        //private void yarimamulDonemSonuhesapla(DataRow period, string fidetip, string sart = "")
        //{

        //    DataTable dtEkimNolusarfedilenmalzemeler = new DataTable();
        //    DataTable dtToplamsarfedilenmalzemeler = new DataTable();
        //    DataTable dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //    DataTable dtUniteReceteDetay = new DataTable();
        //    DataTable dturetimsarfmiktar = new DataTable();
        //    DataTable dthammaddeKategoriTl = new DataTable();


        //    //Düz fide için dağıtım
        //    DataTable yarimamulcursorgrup = Command.ReturnDTable(sqltext.YariMamulDonemiciGrup(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), fidetip), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //    foreach (DataRow drgrup in yarimamulcursorgrup.Rows)
        //    {
        //        DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemSonuToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), sart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //        foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip))
        //        {
        //            int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //            decimal DsSonu = Convert.ToDecimal(drEkim["DsSonu"].ToString());
        //            DonemSonuIslemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), DsSonu, "15"); //15 Dönem Sonu anlamına geliyor.

        //        }
        //    }
        //}

        private void yarimamulhesapla(DataRow period, string versiyon, string fidetip, string sart = "")
        {

            //string sonTur =Command.ExecuteScalar("SELECT MAX(TUR) FROM [ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_"+ period["KOD"].ToString() + "]").ToString();

            DataTable dtEkimNolusarfedilenmalzemeler = new DataTable();
            DataTable dtToplamsarfedilenmalzemeler = new DataTable();
            DataTable dtEkimNosuzsarfedilenmalzemeler = new DataTable();
            DataTable dtUniteReceteDetay = new DataTable();
            DataTable dturetimsarfmiktar = new DataTable();
            DataTable dthammaddeKategoriTl = new DataTable();
            //Düz fide için dağıtım
            DataTable dtEkimNosuzSarfGecici = new DataTable();
            //DataTable unitegurubu = Command.ReturnDTable(sqltext.YariMamulUniteler(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");
            //foreach (DataRow drEkim in unitegurubu.Rows)
            //{
            //    dtEkimNosuzSarfGecici.Merge(Command.ReturnDTable(sqltext.SarfEdilenMalzemeListeAylik(""+Sqltext.firmno+"", " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
            //} 

            string errmsg = "0";
            DataTable yarimamulcursorgrup = Command.ReturnDTable(Sqltext.YariMamulDonemiciGrup(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon, period["LOGICALREF"].ToString(), fidetip), "vML_"+Sqltext.firmno+"_YARIMAMUL");
            foreach (DataRow drgrup in yarimamulcursorgrup.Rows)
            {
                if (drgrup["GRUPKODU"].ToString() == "1") //Ekimhane ünitesi için işlem
                {

                    //if (period["KOD"].ToString() != "Mayıs-2019") //Kasım ayında artık dönembaşından kayıt alınmayacak
                    //{
                    SqlCommand cmdInsert = new SqlCommand();
                    cmdInsert.CommandText = "EXEC  [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETINSERT_EKIMHANE_HIZLI_" + period["KOD"].ToString() + "] " + drgrup["GRUPKODU"].ToString() + " ";
                    Command.CommandQuery(cmdInsert);
                    continue;
                    // }



                    errmsg = "Ekimhane cursor başlatılıyor.";
                    DataTable yarimamulcursor = Command.ReturnDTable(Sqltext.YariMamulDonemiciÜniteliToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon, period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), sart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                    string strekimno = "";
                    try
                    {
                        foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip))
                        {
                            if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
                            {
                                string ekimno = drEkim["Ekim No"].ToString();
                                strekimno = ekimno;
                                if(strekimno== "184705")
                                {
                                    MessageBox.Show("184705");
                                }
                                int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
                                string grupkodu = drEkim["STGRPCODE"].ToString();
                                int seeditemref = Convert.ToInt32(drEkim["SEEDITEMREF"].ToString());
                                decimal Uretim = Convert.ToDecimal(drEkim["Üretim"].ToString());
                                decimal Sarf = Convert.ToDecimal(drEkim["Sarf"]);
                                int BRANCH = Convert.ToInt32(drEkim["BRANCH"]);
                                //decimal Violsaat = Convert.ToDecimal(drEkim["VIOLSAAT"].ToString());
                                decimal Cop = Convert.ToDecimal(drEkim["Çöp"].ToString());
                                decimal Bedelsiz = Convert.ToDecimal(drEkim["Bedelsiz"].ToString());
                                decimal Satis = Convert.ToDecimal(drEkim["Satış"].ToString());
                                if (Uretim > 0)
                                {
                                    int sonuc2 = StaticMethods.MaliyetHesapInsertUniteli(period["KOD"].ToString(), versiyon, "13", 1, fideref, Uretim, 0, 0, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), 1, BRANCH);
                                }
                                //Fidenin kendisini bu satırdan kaldırıldı. Çıkarıp toplu ürün döngüsüne eklendi ve fide yerine kullanılan malzemeler koyuldu. SAFHA Normalde boştu 1 yaptım diğer sorguda sorun olursa bakılacak. 16112014
                                if (Uretim > 0)
                                {

                                    // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");

                                    dtEkimNosuzsarfedilenmalzemeler = new DataTable();
                                    dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(Sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND  1=0"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                    dtToplamsarfedilenmalzemeler = new DataTable();
                                    //DataTable uretimtarihviol = new DataTable();
                                    DataTable uretimtarihtoplam = new DataTable();
                                    //Command.ReturnDTable(sqltext.FitapUretimActdate(""+Sqltext.firmno+"", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
                                    //foreach (DataRow druretimtarih in uretimtarihviol.Rows)
                                    //{
                                    //uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
                                    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
                                    // YariMamulKatsayiToplam

                                    dtEkimNosuzSarfGecici = (Command.ReturnDTable(Sqltext.YarimamulKatsayiToplam(""+Sqltext.firmno+"", " AND [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "' AND RECETESPECODE ='" + drEkim["STGRPCODE"].ToString() + "'", period["KOD"].ToString(), versiyon), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                    {
                                        // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                                        //


                                        decimal anakatsayi = 0;
                                        decimal urunkatsayi = 0;
                                        decimal toplamgrupuretim = 0;
                                        //decimal urunsarftoplam =0;
                                        //decimal katsayitoplam = 0;
                                        //DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulKatsayi(""+Sqltext.firmno+"", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik(""+Sqltext.firmno+"", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                        //DataTable dtrecetetoplam = Command.ReturnDTable(sqltext.YariMamulKatsayiToplam(""+Sqltext.firmno+"", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik(""+Sqltext.firmno+"", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                        //DataTable dtUrunSarf     = Command.ReturnDTable(sqltext.UrunSarfToplam(""+Sqltext.firmno+"", " AND ITEMREF =" +drEkimNosuzSarfGecici["STOCKREF"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");


                                        //Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                        toplamgrupuretim = Convert.ToDecimal(drEkimNosuzSarfGecici["Üretim"]);
                                        anakatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["ANAKATSAYI"]);
                                        urunkatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["KATSAYIURETUM"]);

                                        //katsayitoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["TOPLAM"]);
                                        //urunsarftoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["MIKTAR"]); //Convert.ToDecimal(dtUrunSarf.Rows[0][0]);

                                        //}
                                        //else
                                        //{
                                        //    urunkatsayi = 1;
                                        //}

                                        DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                        drEkimNosuzsarfedilentohum["AMOUNT"] = anakatsayi * urunkatsayi * Uretim / toplamgrupuretim;//urunsarftoplam * (urunkatsayi * Uretim) / katsayitoplam;
                                        drEkimNosuzsarfedilentohum["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"].ToString();
                                        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                    }
                                    //AND [SPECODE2] ='" + drEkim["Ünite Kodu"].ToString() + "' 
                                    dtEkimNosuzSarfGecici = (Command.ReturnDTable(Sqltext.YarimamulKatsayiEkimNoluToplam(""+Sqltext.firmno+"", " AND SPECODE ='" + drEkim["Ekim No"].ToString() + "'  AND [SPECODE2] ='" + drEkim["Ünite Kodu"].ToString() + "'", period["KOD"].ToString(), versiyon), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                    //if (dtEkimNosuzSarfGecici.Rows.Count > 1)
                                    //{
                                    //    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.YarimamulKatsayiEkimNoluToplam(""+Sqltext.firmno+"", " AND SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND [SPECODE2] ='" + drEkim["Ünite Kodu"].ToString() + "' ", period["KOD"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                    //}
                                    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                    {
                                        // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                                        //
                                        decimal urunkatsayi = 0;
                                        //decimal urunsarftoplam =0;
                                        //decimal katsayitoplam = 0;
                                        //DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulKatsayi(""+Sqltext.firmno+"", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik(""+Sqltext.firmno+"", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                        //DataTable dtrecetetoplam = Command.ReturnDTable(sqltext.YariMamulKatsayiToplam(""+Sqltext.firmno+"", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik(""+Sqltext.firmno+"", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                        //DataTable dtUrunSarf     = Command.ReturnDTable(sqltext.UrunSarfToplam(""+Sqltext.firmno+"", " AND ITEMREF =" +drEkimNosuzSarfGecici["STOCKREF"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                        //Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");

                                        urunkatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["ANAKATSAYI"]);
                                        //katsayitoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["TOPLAM"]);
                                        //urunsarftoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["MIKTAR"]); //Convert.ToDecimal(dtUrunSarf.Rows[0][0]);
                                        //}
                                        //else
                                        //{
                                        //    urunkatsayi = 1;
                                        //}

                                        DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                        drEkimNosuzsarfedilentohum["AMOUNT"] = urunkatsayi * Uretim;//urunsarftoplam * (urunkatsayi * Uretim) / katsayitoplam;
                                        drEkimNosuzsarfedilentohum["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"].ToString();
                                        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                    }

                                    decimal toplamuretim = Convert.ToDecimal(Command.ReturnDTable(Sqltext.YariMamulUretimToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon, "1", " AND BRANCH = " + BRANCH + " AND SEEDITEMREF =" + seeditemref), "MIKTAR").Rows[0][0]);
                                    dturetimsarfmiktar = Command.ReturnDTable(Sqltext.UretimSarfMiktar(""+Sqltext.firmno+"", " AND BRANCH = " + BRANCH + "  AND TRCODE IN (12) and ITEMREF =" + seeditemref, period["KOD"].ToString(), versiyon), "MIKTAR");

                                    decimal tohumsarfmiktar = 0;
                                    if (dturetimsarfmiktar.Rows.Count > 0)
                                    {
                                        if (dturetimsarfmiktar.Rows[0]["MIKTAR"] != null || dturetimsarfmiktar.Rows[0]["MIKTAR"] != DBNull.Value)
                                        {
                                            tohumsarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                                        }
                                    }

                                    if (tohumsarfmiktar != 0)
                                    {
                                        decimal tohumsonuc = (tohumsarfmiktar * Uretim) / (toplamuretim);
                                        DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                        drEkimNosuzsarfedilentohum["AMOUNT"] = tohumsonuc;
                                        drEkimNosuzsarfedilentohum["STOCKREF"] = seeditemref;
                                        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                    }

                                    //decimal Ekimuretim = Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), "1", " AND [Ekim No] =" + drEkim["Ekim No"].ToString() + " and [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "'"), "MIKTAR").Rows[0][0]);
                                    //decimal urunmiktar = Uretim / Ekimuretim;
                                    //for (int i = 0; i < dtEkimNolusarfedilenmalzemeler.Rows.Count; i++)
                                    //{
                                    //    dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"] = Convert.ToDecimal(dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"]) * urunmiktar;
                                    //}
                                    //dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum(""+Sqltext.firmno+"", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));

                                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                    //Ekim Nolu Sarf Edilenler.
                                    dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                                    foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
                                    {
                                        //YariMamulRecete sarf miktarı hesaplanacak. 

                                        string itemref = drSarfMalzeme["STOCKREF"].ToString();
                                        // Ürünün dönem başı ve sarf edilen miktarları alınıyor

                                        dturetimsarfmiktar = Command.ReturnDTable(Sqltext.UretimSarfMiktar(""+Sqltext.firmno+"", " AND BRANCH = " + BRANCH + " AND TRCODE IN (12) and ITEMREF =" + itemref, period["KOD"].ToString(), versiyon), "MIKTAR");

                                        if (dturetimsarfmiktar.Rows.Count == 0)
                                        {
                                            continue;
                                        }
                                        if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
                                        {
                                            continue;
                                        }


                                        int maliyethesapref = StaticMethods.MaliyetHesapInsertUniteli(period["KOD"].ToString(), versiyon, "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]) * -1, 0, 0, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drgrup["GRUPKODU"].ToString(), BRANCH);
                                        decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                                        dthammaddeKategoriTl = Command.ReturnDTable(Sqltext.HammaddeKategoriTl(""+Sqltext.firmno+"", " AND BRANCH = " + BRANCH + "  and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString(), period["KOD"].ToString(), versiyon), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
                                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                        {
                                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
                                            decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])) * -1; //Burası -1 ile çarpılıyordu ama 
                                            StaticMethods.MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
                                        }

                                        decimal kategoritoplam = 0;
                                        DataTable dtkategoritoplam = Command.ReturnDTable(Sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), versiyon, "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                                        //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.

                                        if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                                        {
                                            kategoritoplam = 0;

                                        }
                                        else
                                        {
                                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                                        }


                                        StaticMethods.MaliyetHesapUpdate(period["KOD"].ToString(), versiyon, maliyethesapref, kategoritoplam);

                                    }

                                    decimal toplammiktar = 0;


                                    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));

                                    int maliyethesaprefekimoperasyon = StaticMethods.MaliyetHesapInsertUniteli(period["KOD"].ToString(), versiyon, "-1", 1, -1, 0, 0, 0, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), BRANCH);

                                    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                                    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                                    //Ekim Nolu Sarf Edilenler.
                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                    //YariMamulRecete sarf miktarı hesaplanacak. 
                                    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
                                    dthammaddeKategoriTl = Command.ReturnDTable(Sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString(), period["KOD"].ToString(), versiyon, "  "), "MIKTAR");
                                    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                    {
                                        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
                                        decimal sonuc = ((tutar / toplammiktar) * Uretim);
                                        //  Convert.ToDecimal(Math.Round(sonuc, 1))
                                        StaticMethods.MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
                                    }
                                    decimal kategoritoplamoperasyon = 0;
                                    DataTable dtkategoritoplamoperasyon = Command.ReturnDTable(Sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), versiyon, "and MALIYETHESAPREF =" + maliyethesaprefekimoperasyon), "Unite Liste Gecici Son Tur");
                                    //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
                                    if (dtkategoritoplamoperasyon.Rows[0]["Tutar"] == DBNull.Value)
                                    {
                                        kategoritoplamoperasyon = 0;
                                    }
                                    else
                                    {
                                        kategoritoplamoperasyon = Convert.ToDecimal(dtkategoritoplamoperasyon.Rows[0]["Tutar"]);
                                    }

                                    StaticMethods.MaliyetHesapUpdate(period["KOD"].ToString(), versiyon, maliyethesaprefekimoperasyon, kategoritoplamoperasyon);
                                }




                                //Ekim Nolu

                                //if (Uretim > 0)
                                //{
                                //   // int sonuc2 = MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, Uretim, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 1);
                                //    // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");


                                //    dtEkimNosuzsarfedilenmalzemeler = new DataTable();
                                //    dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND  1=0"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                //    dtToplamsarfedilenmalzemeler = new DataTable();
                                //    //DataTable uretimtarihviol = new DataTable();
                                //    DataTable uretimtarihtoplam = new DataTable();
                                //    //Command.ReturnDTable(sqltext.FitapUretimActdate(""+Sqltext.firmno+"", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
                                //    //foreach (DataRow druretimtarih in uretimtarihviol.Rows)
                                //    //{
                                //    //uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
                                //    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
                                //    // YariMamulKatsayiToplam

                                //    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.YarimamulKatsayiToplam(""+Sqltext.firmno+"", " AND [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "' AND RECETESPECODE ='" + drEkim["STGRPCODE"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                //    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                //    {
                                //        // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                                //        //


                                //        decimal urunkatsayi = 0;
                                //        //decimal urunsarftoplam =0;
                                //        //decimal katsayitoplam = 0;
                                //        //DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulKatsayi(""+Sqltext.firmno+"", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik(""+Sqltext.firmno+"", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                //        //DataTable dtrecetetoplam = Command.ReturnDTable(sqltext.YariMamulKatsayiToplam(""+Sqltext.firmno+"", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik(""+Sqltext.firmno+"", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                //        //DataTable dtUrunSarf     = Command.ReturnDTable(sqltext.UrunSarfToplam(""+Sqltext.firmno+"", " AND ITEMREF =" +drEkimNosuzSarfGecici["STOCKREF"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");


                                //        //Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");

                                //        urunkatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["ANAKATSAYI"]);
                                //        //katsayitoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["TOPLAM"]);
                                //        //urunsarftoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["MIKTAR"]); //Convert.ToDecimal(dtUrunSarf.Rows[0][0]);

                                //        //}
                                //        //else
                                //        //{
                                //        //    urunkatsayi = 1;
                                //        //}

                                //        DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                //        drEkimNosuzsarfedilentohum["AMOUNT"] = urunkatsayi * Uretim;//urunsarftoplam * (urunkatsayi * Uretim) / katsayitoplam;
                                //        drEkimNosuzsarfedilentohum["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"].ToString();
                                //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                //    }

                                //    decimal toplamuretim = Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), "1", " AND SEEDITEMREF =" + seeditemref), "MIKTAR").Rows[0][0]);
                                //    dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar(""+Sqltext.firmno+"", " AND TRCODE IN (12) and ITEMREF =" + seeditemref), "MIKTAR");
                                //    decimal tohumsarfmiktar = 0;
                                //    if (dturetimsarfmiktar.Rows.Count > 0)
                                //    {
                                //        if (dturetimsarfmiktar.Rows[0]["MIKTAR"] != null || dturetimsarfmiktar.Rows[0]["MIKTAR"] != DBNull.Value)
                                //        {
                                //            tohumsarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                                //        } 
                                //    }

                                //    if (tohumsarfmiktar != 0)
                                //    {
                                //        decimal tohumsonuc = (tohumsarfmiktar * Uretim) / (toplamuretim);
                                //        DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                //        drEkimNosuzsarfedilentohum["AMOUNT"] = tohumsonuc;
                                //        drEkimNosuzsarfedilentohum["STOCKREF"] = seeditemref;
                                //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                //    }

                                //    decimal Ekimuretim = Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), "1", " AND [Ekim No] =" + drEkim["Ekim No"].ToString() + " and [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "'"), "MIKTAR").Rows[0][0]);
                                //    decimal urunmiktar = Uretim / Ekimuretim;
                                //    for (int i = 0; i < dtEkimNolusarfedilenmalzemeler.Rows.Count; i++)
                                //    {
                                //        dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"] = Convert.ToDecimal(dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"]) * urunmiktar;
                                //    }
                                //    //dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum(""+Sqltext.firmno+"", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));

                                //    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
                                //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                //    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                                //    //Ekim Nolu Sarf Edilenler.
                                //    dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                //    dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                                //    foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
                                //    {
                                //        //YariMamulRecete sarf miktarı hesaplanacak. 

                                //        string itemref = drSarfMalzeme["STOCKREF"].ToString();
                                //        // Ürünün dönem başı ve sarf edilen miktarları alınıyor
                                //        dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar(""+Sqltext.firmno+"", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
                                //        if (dturetimsarfmiktar.Rows.Count == 0)
                                //        {
                                //            continue;
                                //        }
                                //        if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
                                //        {
                                //            continue;
                                //        }
                                //        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

                                //        decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                                //        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl(""+Sqltext.firmno+"", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
                                //        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                //        {
                                //            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
                                //            decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
                                //            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
                                //        }

                                //        decimal kategoritoplam = 0;
                                //        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                                //        //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
                                //        if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                                //        {
                                //            kategoritoplam = 0;
                                //        }
                                //        else
                                //        {
                                //            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                                //        }


                                //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

                                //    }

                                //    decimal toplammiktar = 0;


                                //    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));

                                //    int maliyethesaprefekimoperasyon = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

                                //    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                                //    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                //    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                                //    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                                //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                //    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                                //    //Ekim Nolu Sarf Edilenler.
                                //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);



                                //    //YariMamulRecete sarf miktarı hesaplanacak. 
                                //    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
                                //    dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
                                //    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                //    {
                                //        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
                                //        decimal sonuc = ((tutar / toplammiktar) * Uretim);
                                //        //  Convert.ToDecimal(Math.Round(sonuc, 1))
                                //        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
                                //    }
                                //}





                            }
                        }
                        errmsg = "Sarf işlemi";
                        DataTable yarimamulcursorsarf = Command.ReturnDTable(Sqltext.YariMamulDonemiciToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon, period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), sart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                        foreach (DataRow drEkim in yarimamulcursorsarf.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip))
                        {
                            if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
                            {
                                //if (drEkim["Ekim No"].ToString() != "291143")
                                //{
                                //    continue;
                                //}

                                int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());

                                decimal Sarf = Convert.ToDecimal(drEkim["Sarf"]);
                                int BRANCH = Convert.ToInt32(drEkim["BRANCH"]);

                                if (Sarf < 0)
                                {
                                    //Sarf İşlemi
                                    if (Sarf != 0)
                                    {
                                        yarimamulsarfislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), Sarf, "12", BRANCH); //12 Sarf anlamına geliyor.
                                    }
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message + " " + strekimno + " " + errmsg);
                        return;
                    }

                    //foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip  ))
                    //{
                    //    if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
                    //    {

                    //        string ekimno = drEkim["Ekim No"].ToString();

                    //        int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
                    //        int seeditemref = Convert.ToInt32(drEkim["SEEDITEMREF"].ToString());
                    //        decimal Stok = Convert.ToDecimal(drEkim["Stok"].ToString());
                    //        decimal Uretim = Convert.ToDecimal(drEkim["Üretim"].ToString());
                    //        decimal Transfer = Convert.ToDecimal(drEkim["Transfer"].ToString());
                    //        decimal Sarf = Convert.ToDecimal(drEkim["Sarf"]);                       
                    //        decimal Violsaat = Convert.ToDecimal(drEkim["VIOLSAAT"].ToString());
                    //        decimal Cop = Convert.ToDecimal(drEkim["Çöp"].ToString());
                    //        decimal Bedelsiz = Convert.ToDecimal(drEkim["Bedelsiz"].ToString());
                    //        decimal Satis = Convert.ToDecimal(drEkim["Satış"].ToString());

                    //        //Fidenin kendisini bu satırdan kaldırıldı. Çıkarıp toplu ürün döngüsüne eklendi ve fide yerine kullanılan malzemeler koyuldu. SAFHA Normalde boştu 1 yaptım diğer sorguda sorun olursa bakılacak. 16112014
                    //        if (Uretim > 0)
                    //        {
                    //            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, Uretim, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 1);
                    //            // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                    //            dtEkimNosuzsarfedilenmalzemeler = new DataTable();
                    //            dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND  1=0"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                    //            dtToplamsarfedilenmalzemeler = new DataTable();
                    //            DataTable dtEkimNosuzSarfGecici = new DataTable();
                    //            DataTable uretimtarihviol = new DataTable();
                    //            DataTable uretimtarihtoplam = new DataTable();
                    //            uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate(""+Sqltext.firmno+"", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
                    //            foreach (DataRow druretimtarih in uretimtarihviol.Rows)
                    //            {
                    //                uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
                    //                //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
                    //                dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                    //                foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                    //                {
                    //                    // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                    //                    decimal urunkatsayi = 0;
                    //                    DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                    //                    if (dtreceteKatsayi.Rows.Count > 0)
                    //                    {
                    //                        urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
                    //                    }
                    //                    else
                    //                    {
                    //                        urunkatsayi = 1;
                    //                    }

                    //                    DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                    //                    decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
                    //                    decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(p => Convert.ToDecimal(p[0])));
                    //                    decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
                    //                    decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
                    //                    drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
                    //                    drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
                    //                    drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
                    //                    dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
                    //                }
                    //            }


                    //            decimal toplamuretim =Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), "1", " AND SEEDITEMREF =" + seeditemref), "MIKTAR").Rows[0][0]);
                    //            dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar(""+Sqltext.firmno+"", " AND TRCODE IN (12) and ITEMREF =" + seeditemref), "MIKTAR");
                    //            decimal tohumsarfmiktar = 0;
                    //            if(dturetimsarfmiktar.Rows.Count>0)
                    //            {
                    //                if (dturetimsarfmiktar.Rows[0]["MIKTAR"] != null || dturetimsarfmiktar.Rows[0]["MIKTAR"] != DBNull.Value)
                    //                {
                    //                    tohumsarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                    //                }

                    //            }

                    //            if(tohumsarfmiktar!=0)
                    //            { 
                    //                decimal tohumsonuc = (tohumsarfmiktar * Uretim) / (toplamuretim );
                    //                DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                    //                drEkimNosuzsarfedilentohum["AMOUNT"] = tohumsonuc;
                    //                drEkimNosuzsarfedilentohum["STOCKREF"] = seeditemref;
                    //                dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                    //            }

                    //            decimal Ekimuretim = Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), "1", " AND [Ekim No] =" + drEkim["Ekim No"].ToString() + " and [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString()+"'"), "MIKTAR").Rows[0][0]);
                    //            decimal urunmiktar = Uretim / Ekimuretim;
                    //            for (int i = 0; i < dtEkimNolusarfedilenmalzemeler.Rows.Count;i++ )
                    //            {
                    //                dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"] = Convert.ToDecimal(dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"]) * urunmiktar;
                    //            }
                    //            //dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum(""+Sqltext.firmno+"", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));

                    //            //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
                    //            //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                    //            //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                    //            //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                    //            //Ekim Nolu Sarf Edilenler.
                    //            dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                    //            dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                    //            foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
                    //            {
                    //                //YariMamulRecete sarf miktarı hesaplanacak. 

                    //                string itemref = drSarfMalzeme["STOCKREF"].ToString();
                    //                // Ürünün dönem başı ve sarf edilen miktarları alınıyor
                    //                dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar(""+Sqltext.firmno+"", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
                    //                if (dturetimsarfmiktar.Rows.Count == 0)
                    //                {
                    //                    continue;
                    //                }
                    //                if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
                    //                {
                    //                    continue;
                    //                }
                    //                int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

                    //                decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                    //                dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl(""+Sqltext.firmno+"", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
                    //                foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                    //                {
                    //                    decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
                    //                    decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
                    //                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
                    //                }

                    //                decimal kategoritoplam = 0;
                    //                DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                    //                //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
                    //                if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                    //                {
                    //                    kategoritoplam = 0;
                    //                }
                    //                else
                    //                {
                    //                    kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                    //                }


                    //                MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

                    //            }

                    //            decimal toplammiktar = 0;


                    //            toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));

                    //            int maliyethesaprefekimoperasyon = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

                    //            //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                    //            //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                    //            // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                    //            //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                    //            //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                    //            //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                    //            //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                    //            //Ekim Nolu Sarf Edilenler.
                    //            //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);



                    //            //YariMamulRecete sarf miktarı hesaplanacak. 
                    //            //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
                    //            dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
                    //            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                    //            {
                    //                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
                    //                decimal sonuc = ((tutar / toplammiktar) * Uretim);
                    //                //  Convert.ToDecimal(Math.Round(sonuc, 1))
                    //                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
                    //            }
                    //        }
                    //        if (Stok > 0)
                    //        { 
                    //            //select * from ML_DBASIYARIMAMUL
                    //        }
                    //        if (Sarf < 0)
                    //        {
                    //            //Sarf İşlemi
                    //            if (Sarf != 0)
                    //            {
                    //                 yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Sarf * -1, "12"); //12 Sarf anlamına geliyor.
                    //            }
                    //        }



                    //    }
                    //}
                }
                else if (drgrup["GRUPKODU"].ToString() == "3") //Aşı Yatakları ünitesi için işlem
                {

                    DataTable yarimamulcursor = Command.ReturnDTable(Sqltext.YariMamulDonemiciÜniteliToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon, period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), sart), "vML_"+Sqltext.firmno+"_YARIMAMUL");

                    foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip))
                    {
                        string mesaj = "0";
                        //Ürün Sarf İşlemi 
                        try
                        {
                            if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
                            {
                                //if (drEkim["Ekim No"].ToString() != "183425")
                                //{
                                //    continue;
                                //}

                                //if (drEkim["Ekim No"].ToString() == "183425")
                                //{
                                //    MessageBox.Show("Aşılı Domates Veyron+Arazi TEK 98");
                                //}

                                decimal toplammiktar = 0;
                                // toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"])));
                                toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
                                decimal Uretim = Convert.ToDecimal(drEkim["Üretim"].ToString());
                                decimal Sarf = Convert.ToDecimal(drEkim["Sarf"]);
                                decimal Cop = Convert.ToDecimal(drEkim["Çöp"].ToString()); 
                                decimal Bedelsiz = Convert.ToDecimal(drEkim["Bedelsiz"].ToString());
                                decimal Satis = Convert.ToDecimal(drEkim["Satış"].ToString());
                                int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
                                int branch = Convert.ToInt32(drEkim["BRANCH"]);
                                mesaj = "Ekim no : " + drEkim["Ekim No"].ToString() + "10"; 
                                //Buraya fide üretimi gelecek. Seradaki sarf rakamları kullanılacak. Burada foreach kullanılacak. 
                                if (Uretim > 0)
                                {
                                    object tohumtip = Command.ExecuteScalar(Sqltext.TohumTipi(fideref.ToString()));
                                    object ust = Command.ExecuteScalar(Sqltext.AnacUstReferans(fideref.ToString(), 1, versiyon,period["KOD"].ToString()));
                                    object anac = Command.ExecuteScalar(Sqltext.AnacUstReferans(fideref.ToString(), 2, versiyon, period["KOD"].ToString()));
                                    int ustref = Convert.ToInt32(ust);
                                    int anacref = Convert.ToInt32(anac);

                                    //if (tohumtip.ToString() == "M")
                                    //{
                                    //  string  sarfsart = " and [Ekim No] IN ( select PLNNO from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1)   AND Sarf<0 ";
                                    //    DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemiciToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                    //    MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, Uretim, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
                                    //    foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
                                    //    {
                                    //        yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]),, "13", drsarfedilenanacveustler["Ekim No"].ToString(), drsarfedilenanacveustler["ACTLINE"].ToString() );
                                    //    }

                                    //}
                                    //else if (tohumtip.ToString() == "Ş")
                                    {
                                        //DataTable uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate(""+Sqltext.firmno+"", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
                                        //DataTable dtust = Command.ReturnDTable(sqltext.SeedplanItemref(drEkim["Ünite Kodu"].ToString(), "2"), "");
                                        //if (dtust.Rows.Count > 1)
                                        //{
                                        //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı üstü olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString()); 
                                        //}

                                        //DataTable dtanac =  Command.ReturnDTable(sqltext.SeedplanItemref(  drEkim["Ünite Kodu"].ToString(), "3"),"") ;
                                        //if(dtanac.Rows.Count>1)
                                        //{
                                        //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı anacı olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString()); 
                                        //}

                                        DataTable anacuretimtoplam;
                                        DataTable usturetimtoplam;
                                        DataTable anacsarftoplam;
                                        DataTable ustsarftoplam;
                                        mesaj = "Ekim no : " + drEkim["Ekim No"].ToString() + "20";
                                        StaticMethods.MaliyetHesapInsertUniteli(period["KOD"].ToString(), versiyon, "13", 1, fideref, Uretim, 0, 0, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), branch);

                                        //decimal toplamuretim = uretimtarihviol.AsEnumerable().Sum(p => Convert.ToDecimal(p["ACTAMOUNT"]));
                                        //dtust
                                        //dtanac
                                        usturetimtoplam = Command.ReturnDTable(Sqltext.FitapUretimUrunToplamAylik(""+Sqltext.firmno+"", ustref.ToString(), period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), branch), ""); //Bugün aşılanan toplam
                                        anacuretimtoplam = Command.ReturnDTable(Sqltext.FitapUretimUrunToplamAylik(""+Sqltext.firmno+"", anacref.ToString(), period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), branch), ""); //Bugün aşılanan toplam
                                        ustsarftoplam = Command.ReturnDTable(Sqltext.FitapSarfAnacUstToplamActdate(""+Sqltext.firmno+"", ustref, "1", period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), branch), ""); //sarf edilen toplam
                                        anacsarftoplam = Command.ReturnDTable(Sqltext.FitapSarfAnacUstToplamActdate(""+Sqltext.firmno+"", anacref, "2", period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), branch), ""); //sarf edilen toplam
                                        mesaj = "Ekim no : " + drEkim["Ekim No"].ToString() + "30";
                                        //sarfsart = " and [Ekim No] IN () AND LINENO_>1)   AND Sarf<0 ";
                                        //DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                        decimal asiusttoplam = Convert.ToDecimal(usturetimtoplam.AsEnumerable().Sum(c => Convert.ToDecimal(c[0])));
                                        decimal asianactoplam = Convert.ToDecimal(anacuretimtoplam.AsEnumerable().Sum(c => Convert.ToDecimal(c[0])));
                                        //decimal usttoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "2").Sum(c => Convert.ToDecimal(c["Sarf"]));
                                        //decimal anactoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "3").Sum(c => Convert.ToDecimal(c["Sarf"]));
                                        decimal ustmiktar = 0;
                                        decimal anacmiktar = 0;
                                        mesaj = "Ekim no : " + drEkim["Ekim No"].ToString() + "40";
                                        foreach (DataRow drsarfedilenustler in ustsarftoplam.Rows)
                                        {
                                            ustmiktar = (Uretim * (Convert.ToDecimal(drsarfedilenustler["Sarf"])) / asiusttoplam);
                                            // yarimamulsarfislemi(period, drsarfedilenustler["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drsarfedilenustler["GRUPKODU"].ToString(), ustmiktar, "12");
                                            yarimamuluretimislemiAsili(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drsarfedilenustler["GRUPKODU"].ToString(), drEkim["GRUPKODU"].ToString(), Uretim, ustmiktar, "13", drsarfedilenustler["Ekim No"].ToString(), drsarfedilenustler["ACTLINE"].ToString(), branch);
                                        }
                                        mesaj = "Ekim no : " + drEkim["Ekim No"].ToString() + "50";
                                        foreach (DataRow drsarfedilenanaclar in anacsarftoplam.Rows)
                                        {
                                            anacmiktar = (Convert.ToDecimal(Uretim) * (Convert.ToDecimal(drsarfedilenanaclar["Sarf"])) / asianactoplam);
                                            //yarimamulsarfislemi(period, drsarfedilenustler["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drsarfedilenustler["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenustler["Sarf"]), "12");
                                            //yarimamulsarfislemi(period, drsarfedilenanaclar["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanaclar["Ünite Kodu"].ToString(), drsarfedilenanaclar["GRUPKODU"].ToString(), anacmiktar, "12");
                                            yarimamuluretimislemiAsili(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drsarfedilenanaclar["GRUPKODU"].ToString(), drEkim["GRUPKODU"].ToString(), Uretim, anacmiktar, "13", drsarfedilenanaclar["Ekim No"].ToString(), drsarfedilenanaclar["ACTLINE"].ToString(), branch);
                                        }

                                        //    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
                                        //    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( SPECODE,'') = ''  AND  SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                        //    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                        //    {
                                        //        decimal urunkatsayi = 0;
                                        //        DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                        //        if (dtreceteKatsayi.Rows.Count > 0)
                                        //        {
                                        //            urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
                                        //        }
                                        //        else
                                        //        {
                                        //            urunkatsayi = 1;
                                        //        } 
                                        //        DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                        //        decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
                                        //        decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.Rows[0][0]);
                                        //        decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
                                        //        decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
                                        //        drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
                                        //        drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
                                        //        drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
                                        //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
                                        //    } 
                                        //    foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
                                        //    {
                                        //        yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), drsarfedilenanacveustler["Ekim No"].ToString());
                                        //    } 
                                        // sarfsart = " and [ITEMREF] IN ( select ITEMREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1) AND    AND Sarf<0 ";
                                    }

                                    //decimal Ekimuretim = Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), "1", " AND [Ekim No] =" + drEkim["Ekim No"].ToString() + " and [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "'"), "MIKTAR").Rows[0][0]);
                                    //decimal urunmiktar = Uretim / Ekimuretim;
                                    //for (int i = 0; i < dtEkimNolusarfedilenmalzemeler.Rows.Count; i++)
                                    //{
                                    //    dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"] = Convert.ToDecimal(dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"]) * urunmiktar;
                                    //}

                                    mesaj = "Ekim no : " + drEkim["Ekim No"].ToString() + "60";
                                    if (Uretim > 0)
                                    {
                                        // MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, Uretim, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 3);
                                        // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");


                                        dtEkimNosuzsarfedilenmalzemeler = new DataTable();
                                        dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(Sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND  1=0"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                        dtToplamsarfedilenmalzemeler = new DataTable();

                                        //DataTable uretimtarihviol = new DataTable();
                                        DataTable uretimtarihtoplam = new DataTable();
                                        //Command.ReturnDTable(sqltext.FitapUretimActdate(""+Sqltext.firmno+"", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
                                        //foreach (DataRow druretimtarih in uretimtarihviol.Rows)
                                        //{
                                        //uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
                                        //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 


                                        // YariMamulKatsayiToplam


                                        mesaj = "Ekim no : " + drEkim["Ekim No"].ToString() + "70";
                                        dtEkimNosuzSarfGecici = (Command.ReturnDTable(Sqltext.YarimamulKatsayiToplam(""+Sqltext.firmno+"", " AND [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "' AND RECETESPECODE ='" + drEkim["STGRPCODE"].ToString() + "'", period["KOD"].ToString(), versiyon), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                        foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                        {


                                            decimal urunkatsayi = 0;
                                            decimal anakatsayi = 0;
                                            decimal toplamgrupuretim = 0;


                                            toplamgrupuretim = Convert.ToDecimal(drEkimNosuzSarfGecici["Üretim"]);
                                            anakatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["ANAKATSAYI"]);
                                            urunkatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["KATSAYIURETUM"]);


                                            DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                            drEkimNosuzsarfedilentohum["AMOUNT"] = anakatsayi * urunkatsayi * Uretim / toplamgrupuretim;//urunsarftoplam * (urunkatsayi * Uretim) / katsayitoplam;
                                            drEkimNosuzsarfedilentohum["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"].ToString();
                                            dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                        }
                                        mesaj = "Ekim no : " + drEkim["Ekim No"].ToString() + "80";
                                        //AND [SPECODE2] ='" + drEkim["Ünite Kodu"].ToString() + "' 
                                        dtEkimNosuzSarfGecici = (Command.ReturnDTable(Sqltext.YarimamulKatsayiEkimNoluToplam(""+Sqltext.firmno+"", " AND SPECODE2 = '" + drEkim["Ünite Kodu"].ToString() + "'  AND SPECODE ='" + drEkim["Ekim No"].ToString() + "'", period["KOD"].ToString(), versiyon), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                        if (dtEkimNosuzSarfGecici.Rows.Count > 1)
                                        {
                                            dtEkimNosuzSarfGecici = (Command.ReturnDTable(Sqltext.YarimamulKatsayiEkimNoluToplam(""+Sqltext.firmno+"", " AND SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND [SPECODE2] ='" + drEkim["Ünite Kodu"].ToString() + "' ", period["KOD"].ToString(), versiyon), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                        }

                                        foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                        {
                                            // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                                            //


                                            decimal urunkatsayi = 0;
                                            //decimal urunsarftoplam =0;
                                            //decimal katsayitoplam = 0;
                                            //DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulKatsayi(""+Sqltext.firmno+"", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik(""+Sqltext.firmno+"", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                            //DataTable dtrecetetoplam = Command.ReturnDTable(sqltext.YariMamulKatsayiToplam(""+Sqltext.firmno+"", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik(""+Sqltext.firmno+"", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                            //DataTable dtUrunSarf     = Command.ReturnDTable(sqltext.UrunSarfToplam(""+Sqltext.firmno+"", " AND ITEMREF =" +drEkimNosuzSarfGecici["STOCKREF"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");


                                            //Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");

                                            urunkatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["ANAKATSAYI"]);
                                            //katsayitoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["TOPLAM"]);
                                            //urunsarftoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["MIKTAR"]); //Convert.ToDecimal(dtUrunSarf.Rows[0][0]);

                                            //}
                                            //else
                                            //{
                                            //    urunkatsayi = 1;
                                            //}

                                            DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                            drEkimNosuzsarfedilentohum["AMOUNT"] = urunkatsayi * Uretim;//urunsarftoplam * (urunkatsayi * Uretim) / katsayitoplam;
                                            drEkimNosuzsarfedilentohum["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"].ToString();
                                            dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                        }
                                        //dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum(""+Sqltext.firmno+"", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));

                                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
                                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                                        //Ekim Nolu Sarf Edilenler.
                                        dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                        mesaj = "Ekim no : " + drEkim["Ekim No"].ToString() + "90";

                                        foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
                                        {
                                            //YariMamulRecete sarf miktarı hesaplanacak. 

                                            string itemref = drSarfMalzeme["STOCKREF"].ToString();
                                            // Ürünün dönem başı ve sarf edilen miktarları alınıyor
                                            dturetimsarfmiktar = Command.ReturnDTable(Sqltext.UretimSarfMiktar(""+Sqltext.firmno+"", " AND TRCODE IN (12) and ITEMREF =" + itemref + " and BRANCH =" + branch, period["KOD"].ToString(), versiyon), "MIKTAR");
                                            if (dturetimsarfmiktar.Rows.Count == 0)
                                            {
                                                continue;
                                            }
                                            if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
                                            {
                                                continue;
                                            }

                                            int maliyethesapref = StaticMethods.MaliyetHesapInsertUniteli(period["KOD"].ToString(), versiyon, "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]) * -1, 0, 0, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drgrup["GRUPKODU"].ToString(), Convert.ToInt32(drEkim["BRANCH"]));

                                            decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                                            dthammaddeKategoriTl = Command.ReturnDTable(Sqltext.HammaddeKategoriTl(""+Sqltext.firmno+"", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString() + " and BRANCH =" + branch, period["KOD"].ToString(), versiyon), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
                                            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                            {
                                                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
                                                decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"]) * -1); //Burası -1 ile çarpılıyordu ama 
                                                StaticMethods.MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
                                            }

                                            decimal kategoritoplam = 0;
                                            DataTable dtkategoritoplam = Command.ReturnDTable(Sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), versiyon, "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                                            //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
                                            if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                                            {
                                                kategoritoplam = 0;
                                            }
                                            else
                                            {
                                                kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                                            }

                                            StaticMethods.MaliyetHesapUpdate(period["KOD"].ToString(), versiyon, maliyethesapref, kategoritoplam);

                                        }
                                    }

                                    //Aşılı Fide V1 Dağıtım yorumlandı 13122014

                                    //dtEkimNosuzsarfedilenmalzemeler = new DataTable();
                                    //dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND  1=0"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                    //DataTable uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamAylik(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString(), period["LOGICALREF"].ToString()), "");
                                    //DataTable dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzemeToplam(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN  (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ")  and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
                                    //foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                    //{
                                    //    // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                                    //    // decimal urunkatsayi = 0;


                                    //    DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                    //    decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
                                    //    decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(p => Convert.ToDecimal(p[0])));

                                    //    decimal sonuc = (urunsarfMiktar / uretimtoplam) * (Uretim);
                                    //    drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;

                                    //    drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
                                    //    dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
                                    //}


                                    ////dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");



                                    //mesaj = 60;
                                    ////Aşılı fide d010 dağıtım
                                    //foreach (DataRow drSarfMalzeme in dtEkimNosuzsarfedilenmalzemeler.Rows)
                                    //{
                                    //    //YariMamulRecete sarf miktarı hesaplanacak. 

                                    //    string itemref = drSarfMalzeme["STOCKREF"].ToString();
                                    //    // Ürünün dönem başı ve sarf edilen miktarları alınıyor
                                    //    dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar(""+Sqltext.firmno+"", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
                                    //    if (dturetimsarfmiktar.Rows.Count == 0)
                                    //    {
                                    //        continue;
                                    //    }
                                    //    if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
                                    //    {
                                    //        continue;
                                    //    }
                                    //    int maliyethesaprefasi = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

                                    //    decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                                    //    dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl(""+Sqltext.firmno+"", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
                                    //    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                    //    {
                                    //        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
                                    //        decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
                                    //        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefasi, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
                                    //    }

                                    //    decimal kategoritoplamasi = 0;
                                    //    DataTable dtkategoritoplamasi = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesaprefasi), "Unite Liste Gecici Son Tur");
                                    //    //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
                                    //    if (dtkategoritoplamasi.Rows[0]["Tutar"] == DBNull.Value)
                                    //    {
                                    //        kategoritoplamasi = 0;
                                    //    }
                                    //    else
                                    //    {
                                    //        kategoritoplamasi = Convert.ToDecimal(dtkategoritoplamasi.Rows[0]["Tutar"]);
                                    //    }


                                    //    MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesaprefasi, kategoritoplamasi);

                                    //}


                                    //yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), "A3K002", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 1274, "154034", 0, 0);
                                    //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());
                                    int maliyethesaprefasi = StaticMethods.MaliyetHesapInsertUniteli(period["KOD"].ToString(), versiyon, "-1", 1, -1, 0, 0, 0, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToInt32(drEkim["BRANCH"]));
                                    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                                    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                                    //Ekim Nolu Sarf Edilenler.
                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                    //YariMamulRecete sarf miktarı hesaplanacak. 
                                    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
                                    //Operasyon maliyeti


                                    //decimal UniteViolSaat = Convert.ToDecimal(droperasyon["TOPLAMVIOLSAAT"]);
                                    //decimal iscilikKatsayi = Convert.ToDecimal(droperasyon["İşçilik Katsayı"]);
                                    //decimal ToplamiscilikKatsayi = Convert.ToDecimal(droperasyon["Toplam İşçilik Katsayı"]);
                                    //foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                    //{
                                    //    string kategori = drhammaddeKategoriTl["Kategori Kodu"].ToString();
                                    //    decimal sonuc = 0;
                                    //    decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
                                    //    if (kategori.Contains("100"))
                                    //    {
                                    //        sonuc = ((tutar / ToplamiscilikKatsayi) * iscilikKatsayi);
                                    //    }
                                    //    else
                                    //    {
                                    //        sonuc = ((tutar / UniteViolSaat) * Violsaat);
                                    //    }
                                    mesaj = "Ekim no : " + drEkim["Ekim No"].ToString() + "100";

                                    dthammaddeKategoriTl = Command.ReturnDTable(Sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString(), period["KOD"].ToString(), versiyon, "  "), "MIKTAR");
                                    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                    {

                                        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
                                        decimal sonuc = ((tutar / toplammiktar) * Uretim);

                                        StaticMethods.MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesaprefasi, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
                                    }





                                    //UniteGiderListeGeciciSonTurKategoriBazli
                                    decimal kategoritoplamasi = 0;
                                    DataTable dtkategoritoplamasi = Command.ReturnDTable(Sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), versiyon, "and MALIYETHESAPREF =" + maliyethesaprefasi), "Unite Liste Gecici Son Tur");
                                    kategoritoplamasi = Convert.ToDecimal(dtkategoritoplamasi.Rows[0]["Tutar"]);
                                    StaticMethods.MaliyetHesapUpdate(period["KOD"].ToString(), versiyon, maliyethesaprefasi, kategoritoplamasi);

                                }

                                //if (Satis < 0)
                                //{
                                //    yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Sarf * -1, "7"); //12 Sarf anlamına geliyor.
                                //}
                                //if (CimlenmeCop < 0)
                                //{
                                //    yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), CimlenmeCop, "11");
                                //}
                                //if (Sarf != 0)
                                //{
                                //    yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), Sarf * -1, "12",branch); //12 Sarf anlamına geliyor.
                                //}


                                //Burada gömülü ekim numarası var neden? Sarfa kontrol gerekiyor. Herşey otomatik sarf oluyor. Şimdilik yorumlandı. 14112014 Bilal
                                //yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount);

                                //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
                            }
                        }
                        catch (Exception ex)
                        {
                            yarimamulHesapHatasi = true;
                            MessageBox.Show(ex.Message + mesaj);
                        }

                    }

                    DataTable yarimamulcursorsarf = Command.ReturnDTable(Sqltext.YariMamulDonemiciToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon, period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), sart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                    foreach (DataRow drEkim in yarimamulcursorsarf.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip))
                    {
                        if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
                        {
                            //if (drEkim["Ekim No"].ToString() != "291143")
                            //{
                            //    continue;
                            //}
                            int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());

                            decimal Sarf = Convert.ToDecimal(drEkim["Sarf"]);
                            int BRANCH = Convert.ToInt32(drEkim["BRANCH"]);

                            if (Sarf < 0)
                            {
                                //Sarf İşlemi
                                if (Sarf != 0)
                                {
                                    yarimamulsarfislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), Sarf, "12", BRANCH); //12 Sarf anlamına geliyor.
                                }
                            }
                        }
                    } 
                }
                else //Diğer Üniteler için işlem
                {
                    // sart = sart + "and [Ekim No] =266246";
                    DataTable yarimamulcursor = Command.ReturnDTable(Sqltext.YariMamulDonemiciToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon, period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), sart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                    string strekimno = "";
                    string errorno = "0";
                    try
                    {
                        foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip))
                        {

                            //Ürün Sarf İşlemi
                            if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
                            {
                                //if (drEkim["Ekim No"].ToString() != "291143")
                                //{
                                //    continue;
                                //}

                                //if (drgrup["GRUPKODU"].ToString() != "2") //Ekimhane ünitesi için işlem
                                // {
                                //     continue;

                                // }
                                strekimno = drEkim["Ekim No"].ToString();
                                //if (Convert.ToInt32(drEkim["Ekim No"]) != 159001)
                                //{
                                //    continue;
                                //}
                                //if (Convert.ToInt32(drEkim["Ekim No"]) > 159001)
                                // {
                                //     MessageBox.Show("BİTTİ");
                                //     break;
                                //}


                                int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());

                                decimal Uretim = Convert.ToDecimal(drEkim["Üretim"].ToString());

                                decimal Sarf = Convert.ToDecimal(drEkim["Sarf"]);
                                // decimal Violsaat = Convert.ToDecimal(drEkim["VIOLSAAT"].ToString());
                                decimal Cop = Convert.ToDecimal(drEkim["Çöp"].ToString());
                                decimal CimlenmeCop = Convert.ToDecimal(drEkim["Çimlenme Çöp"].ToString());
                                decimal Bedelsiz = Convert.ToDecimal(drEkim["Bedelsiz"].ToString());
                                decimal Satis = Convert.ToDecimal(drEkim["Satış"].ToString());
                                int branch = Convert.ToInt32(drEkim["BRANCH"].ToString());

                                //decimal toplammiktar = 0;

                                //DataTable dttest = yarimamulcursor.AsEnumerable().Where(p => p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && p["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).CopyToDataTable();
                                //toplammiktar = dttest.AsEnumerable().Sum(p => Convert.ToDecimal(p["Üretim"]));



                                // decimal UniteViolSaat = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"])));

                                //ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"]);
                                //Üretim
                                if (Uretim > 0)
                                {

                                    //Bundan bir önceki safhada sarf edilen ürünleri üretime kaydırıyoruz.
                                    string sarfgrupkodu = "";
                                    if (fidetip == "F")
                                    {
                                        if (drEkim["GRUPKODU"].ToString() == "1")
                                        {
                                            sarfgrupkodu = "0";
                                        }
                                        else if (drEkim["GRUPKODU"].ToString() == "2")
                                        {
                                            sarfgrupkodu = "1";
                                        }
                                        else if (drEkim["GRUPKODU"].ToString() == "5")
                                        {
                                            sarfgrupkodu = "2";
                                        }
                                    }
                                    else if (fidetip == "A")
                                    {
                                        if (drEkim["GRUPKODU"].ToString() == "4")
                                        {
                                            sarfgrupkodu = "3";
                                        }
                                        else if (drEkim["GRUPKODU"].ToString() == "5")
                                        {
                                            sarfgrupkodu = "4";
                                        }
                                    }

                                    if (Uretim > 0)
                                    {

                                        yarimamuluretimislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, sarfgrupkodu, drEkim["GRUPKODU"].ToString(), branch, Uretim, "13");

                                        //Sarf edilen kadar üretilsin demişiz . Yukarudaki koda değiştirdim
                                        //string detaysart = "";
                                        //detaysart = sart + "AND   [Ekim No] ='" + drEkim["Ekim No"].ToString() + "' and ACTLINE =" + drEkim["ACTLINE"].ToString();
                                        //DataTable yarimamulcursordetay = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), detaysart), "vML_"+Sqltext.firmno+"_YARIMAMUL");

                                        //foreach (DataRow drcursordetay in yarimamulcursordetay.Rows)
                                        //{
                                        //    DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Sarf", "  AND [Ekim No]=" + drcursordetay["Ekim No"].ToString() + " AND ACTLINE=" + drcursordetay["ACTLINE"].ToString() + " AND GRUPKODU = " + sarfgrupkodu + ""), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                        //    //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drcursordetay["Ekim No"].ToString() && p["ACTLINE"].ToString() == drcursordetay["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
                                        //    foreach (DataRow drsarf in dtsarfedilencursor.Rows)
                                        //    {
                                        //        sarf = Convert.ToDecimal(drsarf["Sarf"]);
                                        //        //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
                                        //        yarimamuluretimislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(),  drcursordetay["GRUPKODU"].ToString(), sarf * -1, "13");
                                        //    }
                                        //}

                                    }

                                    //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

                                    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                                    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                                    //Ekim Nolu Sarf Edilenler.
                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                    //YariMamulRecete sarf miktarı hesaplanacak. 
                                    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
                                    //Operasyon maliyeti

                                }

                                //Envanter Giriş
                                DataTable yarimamuloperasyon = Command.ReturnDTable(Sqltext.YariMamulOperasyon(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon, period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), " AND BRANCH ='" + branch + "' and [Ekim No]='" + drEkim["Ekim No"].ToString() + "' and ACTLINE='" + drEkim["ACTLINE"].ToString() + "' "), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                //Operasyon Maliyeti
                                if (yarimamuloperasyon.Rows.Count > 0)
                                {

                                    foreach (DataRow droperasyon in yarimamuloperasyon.Rows)
                                    {
                                        errorno = "10";
                                        int maliyethesapref = StaticMethods.MaliyetHesapInsertUniteli(period["KOD"].ToString(), versiyon, "-1", 1, -1, 0, 0, 0, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), droperasyon["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), branch);
                                        dthammaddeKategoriTl = Command.ReturnDTable(Sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", droperasyon["Ünite Kodu"].ToString(), period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), ""), "MIKTAR");
                                        decimal Violsaat = Convert.ToDecimal(droperasyon["VIOLSAAT"]);
                                        decimal UniteViolSaat = Convert.ToDecimal(droperasyon["TOPLAMVIOLSAAT"]);
                                        decimal iscilikKatsayi = Convert.ToDecimal(droperasyon["İşçilik Katsayı"]);
                                        decimal EnerjiKatsayi = Convert.ToDecimal(droperasyon["Enerji Katsayı"]); 
                                        decimal ToplamiscilikKatsayi = Convert.ToDecimal(droperasyon["Toplam İşçilik Katsayı"]);
                                        decimal ToplamEnerjiKatsayi = Convert.ToDecimal(droperasyon["Toplam Enerji Katsayı"]);

                                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                        {
                                            string kategori = drhammaddeKategoriTl["Kategori Kodu"].ToString();
                                            decimal sonuc = 0;
                                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
                                            if (kategori.Contains("100") && ToplamiscilikKatsayi > 0)
                                            {
                                                errorno = "20";
                                                if (iscilikKatsayi == 0)
                                                {
                                                    continue;
                                                }
                                                else
                                                {
                                                    sonuc = ((tutar / ToplamiscilikKatsayi) * iscilikKatsayi);
                                                }

                                            }
                                           else if (kategori.Contains("300") && ToplamEnerjiKatsayi > 0)
                                            {
                                                errorno = "20";
                                                if (EnerjiKatsayi == 0)
                                                {
                                                    continue;
                                                }
                                                else
                                                {
                                                    sonuc = ((tutar / ToplamEnerjiKatsayi) * EnerjiKatsayi);
                                                }

                                            }
                                            else
                                            {
                                                errorno = "30";
                                                if (Violsaat == 0)
                                                {
                                                    continue;
                                                }
                                                else
                                                {
                                                    sonuc = ((tutar / UniteViolSaat) * Violsaat);
                                                }

                                            }
                                            errorno = "40";
                                            StaticMethods.MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, kategori, sonuc, 1);
                                        }
                                        errorno = "50";
                                        decimal kategoritoplam = 0;
                                        DataTable dtkategoritoplam = Command.ReturnDTable(Sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), versiyon, "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                                        if (dtkategoritoplam.Rows.Count > 0)
                                        {
                                            if (dtkategoritoplam.Rows[0]["Tutar"] != DBNull.Value)
                                            {
                                                errorno = "60";
                                                kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                                                StaticMethods.MaliyetHesapUpdate(period["KOD"].ToString(), versiyon, maliyethesapref, kategoritoplam);

                                            }

                                        }

                                    }

                                }


                                //if (Transfer != 0)
                                //{

                                //    //  toplammiktar = dttest.AsEnumerable().Where(p=>Convert.ToDecimal(p["Transfer"])>0).Sum(c => Convert.ToDecimal(c["Transfer"]));
                                //    string detaysart = "";
                                //    if (Transfer > 0)
                                //    {
                                //        detaysart = sart + "and [Ekim No] ='" + drEkim["Ekim No"].ToString() + "' and ACTLINE =" + drEkim["ACTLINE"].ToString() + " AND Transfer>0 ";
                                //    }
                                //    else
                                //    {
                                //        detaysart = sart + "and [Ekim No] ='" + drEkim["Ekim No"].ToString() + "' and ACTLINE =" + drEkim["ACTLINE"].ToString() + " AND Transfer<0 ";
                                //    }

                                //    DataTable yarimamulcursordetay = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), detaysart), "vML_"+Sqltext.firmno+"_YARIMAMUL");

                                //    foreach (DataRow drcursordetay in yarimamulcursordetay.Rows)
                                //    {

                                //        //DataTable sarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drEkim["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                //        //DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && Convert.ToDecimal(p["Transfer"]) < 0).CopyToDataTable();
                                //        //foreach (DataRow drsarf in dtsarfedilencursor.Rows)
                                //        //{
                                //        //    transfer = Convert.ToDecimal(drsarf["Transfer"]) / toplammiktar * amount;
                                //        //    yarimamuluretimislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(), drsarf["Ünite Kodu"].ToString(), drcursordetay["Ünite Kodu"].ToString(), drcursordetay["GRUPKODU"].ToString(), transfer * -1, "50");
                                //        //}


                                //        decimal transfer = 0;
                                //        //DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Transfer", " AND [Ünite Kodu] ='" + drcursordetay["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drcursordetay["Ekim No"].ToString() + " AND ACTLINE=" + drcursordetay["ACTLINE"].ToString() + " AND GRUPKODU = " + drcursordetay["GRUPKODU"].ToString() + " AND GIRISUNITE = '" + drcursordetay["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                //        //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drcursordetay["Ekim No"].ToString() && p["ACTLINE"].ToString() == drcursordetay["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
                                //        //foreach (DataRow drtransfer in dtsarfedilencursor.Rows)
                                //        //{
                                //        transfer = Convert.ToDecimal(drcursordetay["transfer"]);
                                //        //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
                                //        if (transfer < 0)
                                //        {
                                //            yarimamulsarfislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(), fideref, drcursordetay["GRUPKODU"].ToString(), transfer, "16", Convert.ToInt32(drcursordetay["BRANCH"]));
                                //        }
                                //        else
                                //        {
                                //            yarimamuluretimislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(), fideref, drcursordetay["GRUPKODU"].ToString(), drcursordetay["GRUPKODU"].ToString(), Convert.ToInt32(drcursordetay["BRANCH"]), transfer, "16",transfer:true);
                                //        }

                                //        // }

                                //    }

                                //}
                                //    //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

                                //    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                                //    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
                                //    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                                //    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                                //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                //    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                                //    //Ekim Nolu Sarf Edilenler.
                                //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                //    //YariMamulRecete sarf miktarı hesaplanacak. 
                                //    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
                                //    //Operasyon maliyeti

                                //}

                                //Dışarı taşındı 09.10.2018 Bilal  (safha 2/4 icin D1 ile asagida yeniden etkin)
                                //if (CimlenmeCop != 0)
                                //{
                                //    yarimamulsarfislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), CimlenmeCop, "11", branch);
                                //}
                                //if (Cop < 0)
                                //{
                                //    yarimamulsarfislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), Cop, "14", branch);
                                //}

                                // D1 (2026-10): ara safha sayim farki (2 cimlendirme, 4 asi yatagi).
                                // Bu anahtarin girisleri (0/500 devir, yukaridaki 13/513 ve -1 operasyon) yazildi; 12 sarfindan
                                // ONCE cagrilir ki arti fark (TRCODE 11, MIKTAR>0) 12 sarfinin paydasina girsin ve sarf katsayisi
                                // sismesin. Eksi farkta (fire) tutar siradan bagimsizdir. Safha 5 burada islenmez.
                                // MaliyetCalistir'da YariMamulCikis("11", .., "2"/"4") ARTIK CAGRILMAZ (cift yazim olur).
                                string araSafhaGrup = drgrup["GRUPKODU"].ToString();
                                if ((araSafhaGrup == "2" || araSafhaGrup == "4") && CimlenmeCop != 0)
                                {
                                    errorno = "70";
                                    if (yarimamulsarfislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, araSafhaGrup, CimlenmeCop, "11", branch))
                                        araSafhaSayimYazilan++;
                                    else
                                        araSafhaSayimAtlanan++;
                                    errorno = "80";
                                }
                                //Sarf


                                if (Sarf < 0)
                                {
                                    //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

                                    //Burada gömülü ekim numarası var neden?
                                    if (drgrup["GRUPKODU"].ToString() == "5") //Düz fide için satış. Anaç ve üst için sarf.
                                    {
                                        // object lineno = Command.ExecuteScalar(sqltext.SeedplanLineno(drEkim["Ekim No"].ToString()));
                                        //if (lineno.ToString() == "2" || lineno.ToString() == "3")
                                        // {
                                        //Serada sarf aşılı üretiminde olsun.
                                        //yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Sarf, "12");
                                        // }
                                    }
                                    else
                                    {
                                        if (drgrup["GRUPKODU"].ToString() == "4") //Düz fide için satış. Anaç ve üst için sarf.
                                        {

                                            object ekimkontrol = Command.ExecuteScalar(Sqltext.UretimKontrol(period["KOD"].ToString(), versiyon, " and GRUPKODU=5 AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE =" + drEkim["ACTLINE"].ToString()));
                                            if (Convert.ToInt32(ekimkontrol) > 0)
                                            {
                                                yarimamulsarfislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), Sarf, "12", branch);
                                            }
                                        }
                                        else
                                        {
                                            yarimamulsarfislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), Sarf, "12", branch);
                                        }
                                    }
                                }
                                //Envanter Çıkış
                                //if (transfer < 0)
                                //{
                                //    //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
                                //    amount = Convert.ToDecimal(drEkim["Transfer"].ToString()) * -1;
                                //    yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
                                //}
                                //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        yarimamulHesapHatasi = true;
                        MessageBox.Show(ex.Message + " ITEMREF:" + strekimno + " error:" + errorno);
                        return;
                    }


                }
                // OperasyonMaliyetiYariMamul(period, "50" + drgrup["GRUPKODU"].ToString(), drgrup["GRUPKODU"].ToString()); //500 Değişebilir. Şuan için yarımamulden gelen tüm satırlarda trcode 500 olarak tanımlı. 
            }








        }

        //private void test(string grupkodu,string testekimno,string fidetip)
        //{
        //    var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
        //    DataTable dthammaddeKategoriTl = new DataTable();
        //    DataTable yarimamulcursor = Command.ReturnDTable(Sqltext.YariMamulDonemiciToplam(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), grupkodu, ""), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //    string strekimno = "";
        //    try
        //    {
        //        foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["Ekim No"].ToString() == testekimno))
        //        {

        //            //Ürün Sarf İşlemi
        //            if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //            {
        //                //if (drgrup["GRUPKODU"].ToString() != "2") //Ekimhane ünitesi için işlem
        //                // {
        //                //     continue;

        //                // }
        //                strekimno = drEkim["Ekim No"].ToString();
        //                //if (Convert.ToInt32(drEkim["Ekim No"]) != 159001)
        //                //{
        //                //    continue;
        //                //}
        //                //if (Convert.ToInt32(drEkim["Ekim No"]) > 159001)
        //                // {
        //                //     MessageBox.Show("BİTTİ");
        //                //     break;
        //                //}


        //                int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());

        //                decimal Uretim = Convert.ToDecimal(drEkim["Üretim"].ToString());

        //                decimal Sarf = Convert.ToDecimal(drEkim["Sarf"]);
        //                // decimal Violsaat = Convert.ToDecimal(drEkim["VIOLSAAT"].ToString());
        //                decimal Cop = Convert.ToDecimal(drEkim["Çöp"].ToString());
        //                decimal CimlenmeCop = Convert.ToDecimal(drEkim["Çimlenme Çöp"].ToString());
        //                decimal Bedelsiz = Convert.ToDecimal(drEkim["Bedelsiz"].ToString());
        //                decimal Satis = Convert.ToDecimal(drEkim["Satış"].ToString());
        //                int branch = Convert.ToInt32(drEkim["BRANCH"].ToString());

        //                //decimal toplammiktar = 0;

        //                //DataTable dttest = yarimamulcursor.AsEnumerable().Where(p => p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && p["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).CopyToDataTable();
        //                //toplammiktar = dttest.AsEnumerable().Sum(p => Convert.ToDecimal(p["Üretim"]));



        //                // decimal UniteViolSaat = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"])));

        //                //ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"]);
        //                //Üretim
        //                if (Uretim > 0)
        //                {

        //                    //Bundan bir önceki safhada sarf edilen ürünleri üretime kaydırıyoruz.
        //                    string sarfgrupkodu = "";
        //                    if (fidetip == "F")
        //                    {
        //                        if (drEkim["GRUPKODU"].ToString() == "1")
        //                        {
        //                            sarfgrupkodu = "0";
        //                        }
        //                        else if (drEkim["GRUPKODU"].ToString() == "2")
        //                        {
        //                            sarfgrupkodu = "1";
        //                        }
        //                        else if (drEkim["GRUPKODU"].ToString() == "5")
        //                        {
        //                            sarfgrupkodu = "2";
        //                        }
        //                    }
        //                    else if (fidetip == "A")
        //                    {
        //                        if (drEkim["GRUPKODU"].ToString() == "4")
        //                        {
        //                            sarfgrupkodu = "3";
        //                        }
        //                        else if (drEkim["GRUPKODU"].ToString() == "5")
        //                        {
        //                            sarfgrupkodu = "4";
        //                        }
        //                    }
        //                    decimal sarf = 0;
        //                    if (Uretim > 0)
        //                    {

        //                        yarimamuluretimislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, sarfgrupkodu, drEkim["GRUPKODU"].ToString(), branch, Uretim, "13");

        //                        //Sarf edilen kadar üretilsin demişiz . Yukarudaki koda değiştirdim
        //                        //string detaysart = "";
        //                        //detaysart = sart + "AND   [Ekim No] ='" + drEkim["Ekim No"].ToString() + "' and ACTLINE =" + drEkim["ACTLINE"].ToString();
        //                        //DataTable yarimamulcursordetay = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), detaysart), "vML_"+Sqltext.firmno+"_YARIMAMUL");

        //                        //foreach (DataRow drcursordetay in yarimamulcursordetay.Rows)
        //                        //{
        //                        //    DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Sarf", "  AND [Ekim No]=" + drcursordetay["Ekim No"].ToString() + " AND ACTLINE=" + drcursordetay["ACTLINE"].ToString() + " AND GRUPKODU = " + sarfgrupkodu + ""), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        //    //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drcursordetay["Ekim No"].ToString() && p["ACTLINE"].ToString() == drcursordetay["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                        //    foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                        //    {
        //                        //        sarf = Convert.ToDecimal(drsarf["Sarf"]);
        //                        //        //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                        //        yarimamuluretimislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(),  drcursordetay["GRUPKODU"].ToString(), sarf * -1, "13");
        //                        //    }
        //                        //}

        //                    }

        //                    //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                    //Ekim Nolu Sarf Edilenler.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    //YariMamulRecete sarf miktarı hesaplanacak. 
        //                    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                    //Operasyon maliyeti

        //                }


        //                //Envanter Giriş
        //                DataTable yarimamuloperasyon = Command.ReturnDTable(Sqltext.YariMamulOperasyon(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), grupkodu, " AND BRANCH ='" + branch + "' and [Ekim No]='" + drEkim["Ekim No"].ToString() + "' and ACTLINE='" + drEkim["ACTLINE"].ToString() + "' "), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                //Operasyon Maliyeti
        //                if (yarimamuloperasyon.Rows.Count > 0)
        //                {

        //                    foreach (DataRow droperasyon in yarimamuloperasyon.Rows)
        //                    {
        //                        decimal UniteViolSaat = Convert.ToDecimal(droperasyon["TOPLAMVIOLSAAT"]);
        //                        int maliyethesapref = StaticMethods.MaliyetHesapInsertUniteli(period["KOD"].ToString(), versiyon, "-1", 1, -1, 0, 0, 0, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), droperasyon["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), branch);
        //                        dthammaddeKategoriTl = Command.ReturnDTable(Sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", droperasyon["Ünite Kodu"].ToString(), period["KOD"].ToString()), "MIKTAR");
        //                        decimal Violsaat = Convert.ToDecimal(droperasyon["VIOLSAAT"]);
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                            decimal sonuc = ((tutar / UniteViolSaat) * Violsaat);
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(),versiyon, maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
        //                        }
        //                        //UniteGiderListeGeciciSonTurKategoriBazli
        //                        decimal kategoritoplam = 0;
        //                        DataTable dtkategoritoplam = Command.ReturnDTable(Sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                        kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                        MaliyetHesapUpdate(period["KOD"].ToString(), versiyon, maliyethesapref, kategoritoplam);
        //                    }

        //                }


        //                //if (Transfer != 0)
        //                //{

        //                //    //  toplammiktar = dttest.AsEnumerable().Where(p=>Convert.ToDecimal(p["Transfer"])>0).Sum(c => Convert.ToDecimal(c["Transfer"]));
        //                //    string detaysart = "";
        //                //    if (Transfer > 0)
        //                //    {
        //                //        detaysart = sart + "and [Ekim No] ='" + drEkim["Ekim No"].ToString() + "' and ACTLINE =" + drEkim["ACTLINE"].ToString() + " AND Transfer>0 ";
        //                //    }
        //                //    else
        //                //    {
        //                //        detaysart = sart + "and [Ekim No] ='" + drEkim["Ekim No"].ToString() + "' and ACTLINE =" + drEkim["ACTLINE"].ToString() + " AND Transfer<0 ";
        //                //    }

        //                //    DataTable yarimamulcursordetay = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), detaysart), "vML_"+Sqltext.firmno+"_YARIMAMUL");

        //                //    foreach (DataRow drcursordetay in yarimamulcursordetay.Rows)
        //                //    {

        //                //        //DataTable sarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drEkim["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                //        //DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && Convert.ToDecimal(p["Transfer"]) < 0).CopyToDataTable();
        //                //        //foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                //        //{
        //                //        //    transfer = Convert.ToDecimal(drsarf["Transfer"]) / toplammiktar * amount;
        //                //        //    yarimamuluretimislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(), drsarf["Ünite Kodu"].ToString(), drcursordetay["Ünite Kodu"].ToString(), drcursordetay["GRUPKODU"].ToString(), transfer * -1, "50");
        //                //        //}


        //                //        decimal transfer = 0;
        //                //        //DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Transfer", " AND [Ünite Kodu] ='" + drcursordetay["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drcursordetay["Ekim No"].ToString() + " AND ACTLINE=" + drcursordetay["ACTLINE"].ToString() + " AND GRUPKODU = " + drcursordetay["GRUPKODU"].ToString() + " AND GIRISUNITE = '" + drcursordetay["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                //        //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drcursordetay["Ekim No"].ToString() && p["ACTLINE"].ToString() == drcursordetay["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                //        //foreach (DataRow drtransfer in dtsarfedilencursor.Rows)
        //                //        //{
        //                //        transfer = Convert.ToDecimal(drcursordetay["transfer"]);
        //                //        //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                //        if (transfer < 0)
        //                //        {
        //                //            yarimamulsarfislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(), fideref, drcursordetay["GRUPKODU"].ToString(), transfer, "16", Convert.ToInt32(drcursordetay["BRANCH"]));
        //                //        }
        //                //        else
        //                //        {
        //                //            yarimamuluretimislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(), fideref, drcursordetay["GRUPKODU"].ToString(), drcursordetay["GRUPKODU"].ToString(), Convert.ToInt32(drcursordetay["BRANCH"]), transfer, "16",transfer:true);
        //                //        }

        //                //        // }

        //                //    }

        //                //}
        //                //    //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                //    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                //    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                //    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                //    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                //    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                //    //Ekim Nolu Sarf Edilenler.
        //                //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                //    //YariMamulRecete sarf miktarı hesaplanacak. 
        //                //    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                //    //Operasyon maliyeti

        //                //}
        //                if (CimlenmeCop < 0)
        //                {
        //                    yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), CimlenmeCop, "11", branch);
        //                }
        //                if (Cop < 0)
        //                {
        //                    yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), Cop, "14", branch);
        //                }
        //                //Sarf


        //                if (Sarf < 0)
        //                {
        //                    //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                    Sarf = Sarf * -1;
        //                    //Burada gömülü ekim numarası var neden?
        //                    if (grupkodu == "5") //Düz fide için satış. Anaç ve üst için sarf.
        //                    {
        //                        // object lineno = Command.ExecuteScalar(sqltext.SeedplanLineno(drEkim["Ekim No"].ToString()));
        //                        //if (lineno.ToString() == "2" || lineno.ToString() == "3")
        //                        // {
        //                        //Serada sarf aşılı üretiminde olsun.
        //                        //yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Sarf, "12");
        //                        // }
        //                    }
        //                    else
        //                    {
        //                        if (grupkodu == "4") //Düz fide için satış. Anaç ve üst için sarf.
        //                        {

        //                            object ekimkontrol = Command.ExecuteScalar(Sqltext.UretimKontrol(period["KOD"].ToString(), " and GRUPKODU=5 AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE =" + drEkim["ACTLINE"].ToString()));
        //                            if (Convert.ToInt32(ekimkontrol) > 0)
        //                            {
        //                                yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), Sarf, "12", branch);
        //                            }
        //                        }
        //                        else
        //                        {
        //                            yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), fideref, drEkim["GRUPKODU"].ToString(), Sarf, "12", branch);
        //                        }
        //                    }
        //                }
        //                //Envanter Çıkış
        //                //if (transfer < 0)
        //                //{
        //                //    //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                //    amount = Convert.ToDecimal(drEkim["Transfer"].ToString()) * -1;
        //                //    yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                //}
        //                //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message + " " + strekimno);
        //        return;
        //    }


        //}

        //private void yarimamulhesapla(DataRow period, string fidetip, string ekimno)
        //{

        //    DataTable dtEkimNolusarfedilenmalzemeler = new DataTable();
        //    DataTable dtToplamsarfedilenmalzemeler = new DataTable();
        //    DataTable dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //    DataTable dtUniteReceteDetay = new DataTable();
        //    DataTable dturetimsarfmiktar = new DataTable();
        //    DataTable dthammaddeKategoriTl = new DataTable();


        //    //Düz fide için dağıtım
        //    DataTable yarimamulcursorgrup = Command.ReturnDTable(sqltext.YariMamulDonemiciGrup(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), fidetip), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //    foreach (DataRow drgrup in yarimamulcursorgrup.Rows)
        //    {
        //        if (drgrup["GRUPKODU"].ToString() == "1") //Ekimhane ünitesi için işlem
        //        {
        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");

        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno) )
        //            {
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());

        //                    decimal  ekimhanesarfmiktar = Convert.ToDecimal(drEkim["Sarf"]);
        //                    //Fidenin kendisini bu satırdan kaldırıldı. Çıkarıp toplu ürün döngüsüne eklendi ve fide yerine kullanılan malzemeler koyuldu. SAFHA Normalde boştu 1 yaptım diğer sorguda sorun olursa bakılacak. 16112014
        //                    if (amount>0)
        //                    {
        //                        MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 1);
        //                        // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //                        dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND  1=0"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
        //                        dtToplamsarfedilenmalzemeler = new DataTable();
        //                        DataTable dtEkimNosuzSarfGecici = new DataTable();
        //                        DataTable uretimtarihviol = new DataTable();
        //                        DataTable uretimtarihtoplam = new DataTable();
        //                        uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate(""+Sqltext.firmno+"", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                        foreach (DataRow druretimtarih in uretimtarihviol.Rows)
        //                        {

        //                            uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
        //                            //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                            dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
        //                            foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                            {
        //                                // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
        //                                decimal urunkatsayi = 0;
        //                                DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                                if (dtreceteKatsayi.Rows.Count > 0)
        //                                {
        //                                    urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                                }
        //                                else
        //                                {
        //                                    urunkatsayi = 1;
        //                                }

        //                                DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                                decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                                decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(p => Convert.ToDecimal(p[0])));
        //                                decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                                decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                                drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                                drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                                drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                                dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                            }
        //                        }

        //                        dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum(""+Sqltext.firmno+"", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
        //                        {
        //                            //YariMamulRecete sarf miktarı hesaplanacak. 

        //                            string itemref = drSarfMalzeme["STOCKREF"].ToString();
        //                            // Ürünün dönem başı ve sarf edilen miktarları alınıyor
        //                            dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar(""+Sqltext.firmno+"", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
        //                            if (dturetimsarfmiktar.Rows.Count == 0)
        //                            {
        //                                continue;
        //                            }
        //                            if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
        //                            {
        //                                continue;
        //                            }
        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

        //                            decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
        //                            dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl(""+Sqltext.firmno+"", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
        //                            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                            {
        //                                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
        //                                decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
        //                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
        //                            }

        //                            decimal kategoritoplam = 0;
        //                            DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                            //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
        //                            if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
        //                            {
        //                                kategoritoplam = 0;
        //                            }
        //                            else
        //                            {
        //                                kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                            }


        //                            MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                        }
        //                        decimal toplammiktar = 0;


        //                        toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));

        //                        int maliyethesaprefekimoperasyon = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);



        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                            decimal sonuc = ((tutar / toplammiktar) * amount);
        //                            //  Convert.ToDecimal(Math.Round(sonuc, 1))
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
        //                        }
        //                    }

        //                    if(ekimhanesarfmiktar<0)
        //                    { 
        //                        //Sarf İşlemi
        //                        if (ekimhanesarfmiktar != 0)
        //                        {
        //                            yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ekimhanesarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                        }
        //                    }

        //                }
        //            }
        //        }
        //        else if (drgrup["GRUPKODU"].ToString() == "3") //Aşı Yatakları ünitesi için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno))
        //            {

        //                //Ürün Sarf İşlemi 
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {


        //                    decimal toplammiktargun = 0;
        //                    decimal toplammiktar = 0;
        //                    decimal ekimmiktargun = 0;
        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"])))  ;
        //                    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"])  ;
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal sarfmiktar = 0;
        //                    sarfmiktar = Convert.ToDecimal(drEkim["Sarf"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    if (amount <= 0 || sarfmiktar == 0)
        //                    {
        //                        continue;
        //                    }
        //                    //Buraya fide üretimi gelecek. Seradaki sarf rakamları kullanılacak. Burada foreach kullanılacak. 
        //                    if (amount > 0)
        //                    {
        //                        object tohumtip = Command.ExecuteScalar(sqltext.TohumTipi(fideref.ToString()));
        //                        string sarfsart = "";
        //                        if (tohumtip.ToString() == "M")
        //                        {
        //                            sarfsart = " and [Ekim No] IN ( select PLNNO from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1)   AND Sarf<0 ";
        //                            DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            {
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), "13", drsarfedilenanacveustler["Ekim No"].ToString());
        //                            }

        //                        }
        //                        else if (tohumtip.ToString() == "Ş")
        //                        {
        //                            DataTable uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate(""+Sqltext.firmno+"", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                            //DataTable dtust = Command.ReturnDTable(sqltext.SeedplanItemref(drEkim["Ünite Kodu"].ToString(), "2"), "");
        //                            //if (dtust.Rows.Count > 1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı üstü olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            //DataTable dtanac =  Command.ReturnDTable(sqltext.SeedplanItemref(  drEkim["Ünite Kodu"].ToString(), "3"),"") ;
        //                            //if(dtanac.Rows.Count>1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı anacı olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            DataTable uretimtarihtoplam;
        //                            DataTable anacsarftoplam;
        //                            DataTable ustsarftoplam;
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            decimal toplamuretim = uretimtarihviol.AsEnumerable().Sum(p => Convert.ToDecimal(p["ACTAMOUNT"]));


        //                            //dtust
        //                            //dtanac
        //                            uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimUrunToplamAylik(""+Sqltext.firmno+"", fideref.ToString(), drEkim["Ünite Kodu"].ToString(), Convert.ToInt32(period["LOGICALREF"])), ""); //Bugün aşılanan toplam

        //                            ustsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate(""+Sqltext.firmno+"", fideref, Convert.ToInt32(period["LOGICALREF"]), 1), ""); //sarf edilen toplam
        //                            anacsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate(""+Sqltext.firmno+"", fideref, Convert.ToInt32(period["LOGICALREF"]), 2), ""); //sarf edilen toplam

        //                            //sarfsart = " and [Ekim No] IN () AND LINENO_>1)   AND Sarf<0 ";
        //                            //DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            decimal asitoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(c => Convert.ToDecimal(c[0])));
        //                            //decimal usttoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "2").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            //decimal anactoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "3").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            decimal ustmiktar = 0;
        //                            decimal anacmiktar = 0;

        //                            foreach (DataRow drsarfedilenustler in ustsarftoplam.Rows)
        //                            {
        //                                ustmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenustler["Sarf"]) * -1) / asitoplam);

        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ustmiktar, "13", drsarfedilenustler["Ekim No"].ToString());
        //                            }

        //                            foreach (DataRow drsarfedilenanaclar in anacsarftoplam.Rows)
        //                            {
        //                                anacmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenanaclar["Sarf"]) * -1) / asitoplam);
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanaclar["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), anacmiktar, "13", drsarfedilenanaclar["Ekim No"].ToString());
        //                            }

        //                            //    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                            //    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( SPECODE,'') = ''  AND  SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
        //                            //    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                            //    {
        //                            //        decimal urunkatsayi = 0;
        //                            //        DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //        if (dtreceteKatsayi.Rows.Count > 0)
        //                            //        {
        //                            //            urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                            //        }
        //                            //        else
        //                            //        {
        //                            //            urunkatsayi = 1;
        //                            //        }

        //                            //        DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                            //        decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                            //        decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.Rows[0][0]);
        //                            //        decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                            //        decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                            //        drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                            //        drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                            //        drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                            //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                            //    } 
        //                            //    foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            //    {
        //                            //        yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), drsarfedilenanacveustler["Ekim No"].ToString());
        //                            //    }



        //                            // sarfsart = " and [ITEMREF] IN ( select ITEMREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1) AND    AND Sarf<0 ";
        //                        }





        //                        //yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), "A3K002", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 1274, "154034", 0, 0);
        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                            decimal sonuc = ((tutar / toplammiktar) * amount);
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
        //                        }

        //                        //UniteGiderListeGeciciSonTurKategoriBazli
        //                        decimal kategoritoplam = 0;
        //                        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                        kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                    }


        //                    if (sarfmiktar != 0)
        //                    {
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                    }
        //                    //Burada gömülü ekim numarası var neden? Sarfa kontrol gerekiyor. Herşey otomatik sarf oluyor. Şimdilik yorumlandı. 14112014 Bilal
        //                    //yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount);

        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }

        //        }

        //        else //Diğer Üniteler için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");


        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno))
        //            {

        //                //Ürün Sarf İşlemi


        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    //if (drgrup["GRUPKODU"].ToString() != "2") //Ekimhane ünitesi için işlem
        //                    // {
        //                    //     continue;

        //                    // }

        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) != 159001)
        //                    //{
        //                    //    continue;
        //                    //}
        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) > 159001)
        //                    // {
        //                    //     MessageBox.Show("BİTTİ");
        //                    //     break;
        //                    //}

        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    decimal toplammiktargun = 0;
        //                    decimal ekimmiktargun = 0;
        //                    //decimal toplammiktar = 0;

        //                    //DataTable dttest = yarimamulcursor.AsEnumerable().Where(p => p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && p["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).CopyToDataTable();
        //                    //toplammiktar = dttest.AsEnumerable().Sum(p => Convert.ToDecimal(p["Üretim"]));


        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"]))) ;
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"]);
        //                    //Üretim
        //                    if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                        //Bundan bir önceki safhada sarf edilen ürünleri üretime kaydırıyoruz.
        //                        string sarfgrupkodu = "";
        //                        if (fidetip == "F")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "1")
        //                            {
        //                                sarfgrupkodu = "0";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "2")
        //                            {
        //                                sarfgrupkodu = "1";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "2";
        //                            }
        //                        }
        //                        else if (fidetip == "A")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "4")
        //                            {
        //                                sarfgrupkodu = "3";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "4";
        //                            }
        //                        }
        //                        decimal sarf = 0;
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                        {
        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Sarf", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + sarfgrupkodu + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            {
        //                                sarf = Convert.ToDecimal(drsarf["Sarf"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarf * -1, "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }


        //                    //Envanter Giriş
        //                    decimal transfer = 0;
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString());
        //                        //  toplammiktar = dttest.AsEnumerable().Where(p=>Convert.ToDecimal(p["Transfer"])>0).Sum(c => Convert.ToDecimal(c["Transfer"]));
        //                        if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {
        //                            //DataTable sarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drEkim["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && Convert.ToDecimal(p["Transfer"]) < 0).CopyToDataTable();
        //                            //foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            //{
        //                            //    transfer = Convert.ToDecimal(drsarf["Transfer"]) / toplammiktar * amount;
        //                            //    yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarf["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "50");
        //                            //}



        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Transfer", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + drEkim["GRUPKODU"].ToString() + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drtransfer in dtsarfedilencursor.Rows)
        //                            {
        //                                transfer = Convert.ToDecimal(drtransfer["transfer"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }
        //                    //Operasyon Maliyeti
        //                    if (ekimmiktargun > 0)
        //                    {
        //                        ekimmiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString() && c["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && c["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"])));
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) + Convert.ToDecimal(drEkim["Stok"].ToString()) > 0 || Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {

        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                            dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                            {
        //                                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                                decimal sonuc = ((tutar / toplammiktargun) * ekimmiktargun);
        //                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
        //                            }

        //                            //UniteGiderListeGeciciSonTurKategoriBazli
        //                            decimal kategoritoplam = 0;
        //                            DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                            MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);
        //                        }

        //                    }

        //                    //Sarf
        //                    if (Convert.ToDecimal(drEkim["Sarf"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Sarf"].ToString()) * -1;

        //                        //Burada gömülü ekim numarası var neden?
        //                        if (drgrup["GRUPKODU"].ToString() == "5") //Düz fide için satış. Anaç ve üst için sarf.
        //                        {
        //                            object lineno = Command.ExecuteScalar(sqltext.SeedplanLineno(drEkim["Ekim No"].ToString()));
        //                            if (lineno.ToString() == "2" || lineno.ToString() == "3")
        //                            {
        //                                yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");
        //                            }


        //                        }
        //                        else
        //                        {
        //                            yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");

        //                        }
        //                    }
        //                    //Envanter Çıkış
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Çöp"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Çöp"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Satış"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Satış"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "7");
        //                    }




        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }
        //        }
        //        // OperasyonMaliyetiYariMamul(period, "50" + drgrup["GRUPKODU"].ToString(), drgrup["GRUPKODU"].ToString()); //500 Değişebilir. Şuan için yarımamulden gelen tüm satırlarda trcode 500 olarak tanımlı. 
        //    }








        //}



        //private void yarimamulhesapla(DataRow period, string fidetip,string ekimno)
        //{

        //    DataTable dtEkimNolusarfedilenmalzemeler = new DataTable();
        //    DataTable dtToplamsarfedilenmalzemeler = new DataTable();
        //    DataTable dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //    DataTable dtUniteReceteDetay = new DataTable();
        //    DataTable dturetimsarfmiktar = new DataTable();
        //    DataTable dthammaddeKategoriTl = new DataTable();


        //    //Düz fide için dağıtım
        //    DataTable yarimamulcursorgrup = Command.ReturnDTable(sqltext.YariMamulDonemiciGrup(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), fidetip), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //    foreach (DataRow drgrup in yarimamulcursorgrup.Rows)
        //    {

        //        if (drgrup["GRUPKODU"].ToString() == "1") //Ekimhane ünitesi için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");

        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno))
        //            {
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    //Fidenin kendisini bu satırdan kaldırıldı. Çıkarıp toplu ürün döngüsüne eklendi ve fide yerine kullanılan malzemeler koyuldu. SAFHA Normalde boştu 1 yaptım diğer sorguda sorun olursa bakılacak. 16112014
        //                    MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 1);
        //                    // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                    dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //                    dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND  1=0"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
        //                    dtToplamsarfedilenmalzemeler = new DataTable();
        //                    DataTable dtEkimNosuzSarfGecici = new DataTable();
        //                    DataTable uretimtarihviol = new DataTable();
        //                    DataTable uretimtarihtoplam = new DataTable();
        //                    uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate(""+Sqltext.firmno+"", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                    foreach (DataRow druretimtarih in uretimtarihviol.Rows)
        //                    {

        //                        uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
        //                        //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                        dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
        //                        foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                        {
        //                            // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
        //                            decimal urunkatsayi = 0;
        //                            DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            if (dtreceteKatsayi.Rows.Count > 0)
        //                            {
        //                                urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                            }
        //                            else
        //                            {
        //                                urunkatsayi = 1;
        //                            }

        //                            DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                            decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                            decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(p => Convert.ToDecimal(p[0])));
        //                            decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                            decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                            drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                            drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                            drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                            dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                        }
        //                    }

        //                    dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                    dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum(""+Sqltext.firmno+"", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));

        //                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                    //Ekim Nolu Sarf Edilenler.
        //                    dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                    foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
        //                    {
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 

        //                        string itemref = drSarfMalzeme["STOCKREF"].ToString();
        //                        // Ürünün dönem başı ve sarf edilen miktarları alınıyor
        //                        dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar(""+Sqltext.firmno+"", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
        //                        if (dturetimsarfmiktar.Rows.Count == 0)
        //                        {
        //                            continue;
        //                        }
        //                        if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
        //                        {
        //                            continue;
        //                        }
        //                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

        //                        decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl(""+Sqltext.firmno+"", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
        //                            decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc),1);
        //                        }

        //                        decimal kategoritoplam = 0;
        //                        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                        //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
        //                        if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
        //                        {
        //                            kategoritoplam = 0;
        //                        }
        //                        else
        //                        {
        //                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                        }


        //                        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                    }

        //                    //Ekimhane için operasyon maliyeti : Burada katsayı farklılığı olduğu için 
        //                    decimal toplammiktar = 0;
        //                    decimal ekimmiktar = 0;
        //                    decimal ekimhanesarfmiktar = 0;
        //                    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
        //                    ekimmiktar = Convert.ToDecimal(drEkim["Üretim"]);
        //                    ekimhanesarfmiktar = Convert.ToDecimal(drEkim["Sarf"]);
        //                    int maliyethesaprefekimoperasyon = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                    //Ekim Nolu Sarf Edilenler.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);



        //                    //YariMamulRecete sarf miktarı hesaplanacak. 
        //                    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
        //                    dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                    {
        //                        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                        decimal sonuc = ((tutar / toplammiktar) * ekimmiktar);
        //                        //  Convert.ToDecimal(Math.Round(sonuc, 1))
        //                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                    }

        //                    //UniteGiderListeGeciciSonTurKategoriBazli
        //                    decimal kategoritoplamekim = 0;
        //                    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesaprefekimoperasyon), "Unite Liste Gecici Son Tur");
        //                    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //                    MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesaprefekimoperasyon, kategoritoplamekim);

        //                    //Sarf İşlemi
        //                    if (ekimhanesarfmiktar != 0)
        //                    {
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ekimhanesarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                    }




        //                }
        //            }
        //        }
        //        else if (drgrup["GRUPKODU"].ToString() == "3") //Aşı Yatakları ünitesi için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno))
        //            {

        //                //Ürün Sarf İşlemi 
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {


        //                    decimal toplammiktargun = 0;
        //                    decimal toplammiktar = 0;
        //                    decimal ekimmiktargun = 0;
        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"]))) / 24;
        //                    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"]) / 24;
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal sarfmiktar = 0;
        //                    sarfmiktar = Convert.ToDecimal(drEkim["Sarf"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    if (amount <= 0 || sarfmiktar == 0)
        //                    {
        //                        continue;
        //                    }
        //                    //Buraya fide üretimi gelecek. Seradaki sarf rakamları kullanılacak. Burada foreach kullanılacak. 
        //                    if (amount > 0)
        //                    {
        //                        object tohumtip = Command.ExecuteScalar(sqltext.TohumTipi(fideref.ToString()));
        //                        string sarfsart = "";
        //                        if (tohumtip.ToString() == "M")
        //                        {
        //                            sarfsart = " and [Ekim No] IN ( select PLNNO from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1)   AND Sarf<0 ";
        //                            DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            {
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), "13", drsarfedilenanacveustler["Ekim No"].ToString());
        //                            }

        //                        }
        //                        else if (tohumtip.ToString() == "Ş")
        //                        {
        //                            DataTable uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate(""+Sqltext.firmno+"", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                            //DataTable dtust = Command.ReturnDTable(sqltext.SeedplanItemref(drEkim["Ünite Kodu"].ToString(), "2"), "");
        //                            //if (dtust.Rows.Count > 1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı üstü olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            //DataTable dtanac =  Command.ReturnDTable(sqltext.SeedplanItemref(  drEkim["Ünite Kodu"].ToString(), "3"),"") ;
        //                            //if(dtanac.Rows.Count>1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı anacı olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            DataTable uretimtarihtoplam;
        //                            DataTable anacsarftoplam;
        //                            DataTable ustsarftoplam;
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            decimal toplamuretim = uretimtarihviol.AsEnumerable().Sum(p => Convert.ToDecimal(p["ACTAMOUNT"]));


        //                            //dtust
        //                            //dtanac
        //                            uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimUrunToplamAylik(""+Sqltext.firmno+"", fideref.ToString(), drEkim["Ünite Kodu"].ToString(), Convert.ToInt32(period["LOGICALREF"])), ""); //Bugün aşılanan toplam

        //                            ustsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate(""+Sqltext.firmno+"", fideref, Convert.ToInt32(period["LOGICALREF"]), 1), ""); //sarf edilen toplam
        //                            anacsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate(""+Sqltext.firmno+"", fideref, Convert.ToInt32(period["LOGICALREF"]), 2), ""); //sarf edilen toplam

        //                            //sarfsart = " and [Ekim No] IN () AND LINENO_>1)   AND Sarf<0 ";
        //                            //DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            decimal asitoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(c => Convert.ToDecimal(c[0])));
        //                            //decimal usttoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "2").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            //decimal anactoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "3").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            decimal ustmiktar = 0;
        //                            decimal anacmiktar = 0;

        //                            foreach (DataRow drsarfedilenustler in ustsarftoplam.Rows)
        //                            {
        //                                ustmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenustler["Sarf"]) * -1) / asitoplam);
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ustmiktar, "13", drsarfedilenustler["Ekim No"].ToString());
        //                            }

        //                            foreach (DataRow drsarfedilenanaclar in anacsarftoplam.Rows)
        //                            {
        //                                anacmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenanaclar["Sarf"]) * -1) / asitoplam);
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanaclar["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), anacmiktar, "13", drsarfedilenanaclar["Ekim No"].ToString());
        //                            }

        //                            //    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                            //    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( SPECODE,'') = ''  AND  SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL"));
        //                            //    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                            //    {
        //                            //        decimal urunkatsayi = 0;
        //                            //        DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme(""+Sqltext.firmno+"", " and ITEMREF IN( SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //        if (dtreceteKatsayi.Rows.Count > 0)
        //                            //        {
        //                            //            urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                            //        }
        //                            //        else
        //                            //        {
        //                            //            urunkatsayi = 1;
        //                            //        }

        //                            //        DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                            //        decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                            //        decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.Rows[0][0]);
        //                            //        decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                            //        decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                            //        drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                            //        drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                            //        drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                            //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                            //    } 
        //                            //    foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            //    {
        //                            //        yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), drsarfedilenanacveustler["Ekim No"].ToString());
        //                            //    }



        //                            // sarfsart = " and [ITEMREF] IN ( select ITEMREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from "+fitapdatabase+".DBO.FT_"+Sqltext.firmno+"_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1) AND    AND Sarf<0 ";
        //                        }





        //                        //yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), "A3K002", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 1274, "154034", 0, 0);
        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                            decimal sonuc = ((tutar / toplammiktar) * amount);
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                        }

        //                        //UniteGiderListeGeciciSonTurKategoriBazli
        //                        decimal kategoritoplam = 0;
        //                        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                        kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                    }


        //                    if (sarfmiktar != 0)
        //                    {
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                    }
        //                    //Burada gömülü ekim numarası var neden? Sarfa kontrol gerekiyor. Herşey otomatik sarf oluyor. Şimdilik yorumlandı. 14112014 Bilal
        //                    //yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount);

        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }

        //        }

        //        else //Diğer Üniteler için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");


        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno))
        //            {

        //                //Ürün Sarf İşlemi


        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    //if (drgrup["GRUPKODU"].ToString() != "2") //Ekimhane ünitesi için işlem
        //                    // {
        //                    //     continue;

        //                    // }

        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) != 159001)
        //                    //{
        //                    //    continue;
        //                    //}
        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) > 159001)
        //                    // {
        //                    //     MessageBox.Show("BİTTİ");
        //                    //     break;
        //                    //}

        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    decimal toplammiktargun = 0;
        //                    decimal ekimmiktargun = 0;
        //                    //decimal toplammiktar = 0;

        //                    //DataTable dttest = yarimamulcursor.AsEnumerable().Where(p => p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && p["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).CopyToDataTable();
        //                    //toplammiktar = dttest.AsEnumerable().Sum(p => Convert.ToDecimal(p["Üretim"]));


        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"]))) / 24;
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"]) / 24;
        //                    //Üretim
        //                    if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                        //Bundan bir önceki safhada sarf edilen ürünleri üretime kaydırıyoruz.
        //                        string sarfgrupkodu = "";
        //                        if (fidetip == "F")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "1")
        //                            {
        //                                sarfgrupkodu = "0";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "2")
        //                            {
        //                                sarfgrupkodu = "1";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "2";
        //                            }
        //                        }
        //                        else if (fidetip == "A")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "4")
        //                            {
        //                                sarfgrupkodu = "3";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "4";
        //                            }
        //                        }
        //                        decimal sarf = 0;
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                        {
        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Sarf", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + sarfgrupkodu + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            {
        //                                sarf = Convert.ToDecimal(drsarf["Sarf"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarf  , "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }


        //                    //Envanter Giriş
        //                    decimal transfer = 0;
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString());
        //                        //  toplammiktar = dttest.AsEnumerable().Where(p=>Convert.ToDecimal(p["Transfer"])>0).Sum(c => Convert.ToDecimal(c["Transfer"]));
        //                        if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {
        //                            //DataTable sarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemici(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drEkim["GRUPKODU"].ToString()), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && Convert.ToDecimal(p["Transfer"]) < 0).CopyToDataTable();
        //                            //foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            //{
        //                            //    transfer = Convert.ToDecimal(drsarf["Transfer"]) / toplammiktar * amount;
        //                            //    yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarf["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "50");
        //                            //}



        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar(""+Sqltext.firmno+"", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Transfer", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + drEkim["GRUPKODU"].ToString() + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drtransfer in dtsarfedilencursor.Rows)
        //                            {
        //                                transfer = Convert.ToDecimal(drtransfer["transfer"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme(""+Sqltext.firmno+"", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }
        //                    //Operasyon Maliyeti
        //                    if (ekimmiktargun > 0)
        //                    {
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) + Convert.ToDecimal(drEkim["Stok"].ToString()) > 0 || Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {

        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                            dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                            {
        //                                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                                decimal sonuc = ((tutar / toplammiktargun) * ekimmiktargun);
        //                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                            }

        //                            //UniteGiderListeGeciciSonTurKategoriBazli
        //                            decimal kategoritoplam = 0;
        //                            DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                            MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);
        //                        }

        //                    }

        //                    //Sarf
        //                    if (Convert.ToDecimal(drEkim["Sarf"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Sarf"].ToString());

        //                        //Burada gömülü ekim numarası var neden?
        //                        if (drgrup["GRUPKODU"].ToString() == "5") //Düz fide için satış. Anaç ve üst için sarf.
        //                        {
        //                            object lineno = Command.ExecuteScalar(sqltext.SeedplanLineno(drEkim["Ekim No"].ToString()));
        //                            if (lineno.ToString() == "2" || lineno.ToString() == "3")
        //                            {
        //                                yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");
        //                            }


        //                        }
        //                        else
        //                        {
        //                            yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");

        //                        }
        //                    }
        //                    //Envanter Çıkış
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Çöp"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Çöp"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Satış"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Satış"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "7");
        //                    }




        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }
        //        }
        //        // OperasyonMaliyetiYariMamul(period, "50" + drgrup["GRUPKODU"].ToString(), drgrup["GRUPKODU"].ToString()); //500 Değişebilir. Şuan için yarımamulden gelen tüm satırlarda trcode 500 olarak tanımlı. 
        //    }








        //}


        private void GirisTlTutarLotluHesaplama(DataRow period, string versiyon, string trcode)
        {

            //DataTable dtLotUniteMiktar = Command.ReturnDTable(sqltext.DonemIciLotluAmbarliHareketDokumu(" and   SLTRANS.INVENNO <> 0 AND SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  FICHETYPE NOT IN(2,3) AND (IOCODE = 1 or FICHETYPE = 6   ) AND IOCODE NOT IN(2,3) AND ITEMREF = " + itemref), "MALIYET");
            string sart = " and IOCODE=1 and LOTREF > 0 and TRCODE NOT IN (0,1, -1, 50)   ";

            if (trcode == "50")
            {
                sart = " and IOCODE=1 and LOTREF > 0 and TRCODE   IN (50)   ";
            }

            DataTable dtHareketTablo = Command.ReturnDTable(Sqltext.DonemIciHareketDokumu(sart, period["KOD"].ToString(), versiyon), "MALIYET");
            if (dtHareketTablo.Rows.Count == 0)
            {
                return;
            }
            foreach (DataRow drHareketSatir in dtHareketTablo.Rows)
            {
                int maliyethesapref = Convert.ToInt32(drHareketSatir["LOGICAREF"]);
                int lotref = Convert.ToInt32(drHareketSatir["LOTREF"]);


                string drtrcode = drHareketSatir["TRCODE"].ToString();


                //and TRCODE NOT IN(-1,50)
                decimal miktar = Convert.ToDecimal(drHareketSatir["MIKTAR"]);
                DataTable dtAylikGirisMiktar = Command.ReturnDTable(Sqltext.UniteAylikGirisMiktar(period["KOD"].ToString(), versiyon, " AND LOTREF=" + lotref.ToString()), "Giriş Miktar");
                //Ünite kategori bazında tutar bulundu
                dtUniteTutar = Command.ReturnDTable(Sqltext.UniteAylikCikisTutar(period["KOD"].ToString(), versiyon, "  and LOTREF =" + lotref), "Unite Liste Gecici Son Tur");
                //Ünite Dönem başı ve alış miktarı bulundu
                //if(  Convert.ToDecimal(dtAylikGirisMiktar.Rows[0]["Miktar"]) == miktar )
                //{ 
                //    continue;
                //}
                foreach (DataRow drUniteTutar in dtUniteTutar.Rows)
                {
                    decimal kategoritutar = Convert.ToDecimal(drUniteTutar["Tutar"]);
                    decimal hesaplanantutar = (kategoritutar / (Convert.ToDecimal(dtAylikGirisMiktar.Rows[0]["Miktar"]) - miktar)) * miktar;
                    StaticMethods.MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, drUniteTutar["Kategori Kodu"].ToString(), Convert.ToDecimal(hesaplanantutar), 1);
                }
                if (dtUniteTutar.Rows.Count > 0)
                {
                    DataTable dtkategoritoplam = Command.ReturnDTable(Sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), versiyon, "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                    decimal kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                    StaticMethods.MaliyetHesapUpdate(period["KOD"].ToString(), versiyon, maliyethesapref, kategoritoplam);
                }


            }
        }


        //private void OperasyonMaliyetiYariMamul(DataRow period,string trcode,string safha)
        //{ 
        //    DataTable dtLotUniteMiktar = Command.ReturnDTable(sqltext.DonemIciLotluAmbarliHareketDokumu(" and TRCODE IN ('"+trcode+"')"), "MALIYET");
        //    if (dtLotUniteMiktar.Rows.Count == 0)
        //    {
        //        return;
        //    }


        //    foreach (DataRow drHareket in dtLotUniteMiktar.Rows)
        //    {
        //        int itemref = Convert.ToInt32(drHareket["ITEMREF"]);
        //        int iocode = 1;
        //        decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
        //        decimal tutar = 0;
        //        int lotref = Convert.ToInt32(drHareket["LOTREF"]);

        //        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), trcode, iocode, itemref, miktar, tutar, lotref, drHareket["UNITEKODU"].ToString(), -1, safha);

        //        //Ünite kategori bazında tutar bulundu
        //        dtUniteTutar = Command.ReturnDTable(sqltext.UniteAylikTutar(period, drHareket["UNITEKODU"].ToString()), "Unite Liste Gecici Son Tur");
        //        //Ünite Dönem başı ve alış miktarı bulundu
        //        dtUniteMiktar = Command.ReturnDTable(sqltext.UniteAylikMiktar(period, " and UNITEKODU ='" + drHareket["UNITEKODU"].ToString() + "' and TRCODE IN (" + trcode + ")"), "Unite Aylik");
        //        if (dtUniteMiktar.Rows.Count>0)
        //        {

        //        if (Convert.ToDecimal(dtUniteMiktar.Rows[0]["Miktar"])>0)
        //        {
        //            foreach (DataRow drUniteTutar in dtUniteTutar.Rows)
        //            {
        //                decimal kategoritutar = Convert.ToDecimal(drUniteTutar["Tutar"]);
        //                decimal hesaplanantutar = (kategoritutar / Convert.ToDecimal(dtUniteMiktar.Rows[0]["Miktar"])) * miktar;
        //                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drUniteTutar["Kategori Kodu"].ToString(), Convert.ToDecimal(hesaplanantutar));
        //            }
        //        }
        //        }
        //        decimal  kategoritoplam = 0;

        //        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //        kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);


        //    }
        //}
       
    

      

        //private void Lotsuzhesapla()
        //{
        //        var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
        //        DataTable lotsuzStoklar = Command.ReturnDTable(sqltext.LotsuzStoklar("  "), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
        //        DataTable dtGirisHareket;
        //        DataTable dtCikisHareket;


        //        foreach (DataRow drlotsuzStok in lotsuzStoklar.Rows)
        //        {
        //            //Dönem İçi Giriş Hareketler


        //            dtGirisHareket = Command.ReturnDTable(sqltext.DonemIciLotsuzHareketDokumu(" AND  STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  TRCODE NOT IN(2,3) AND (IOCODE = 1 or TRCODE = 6   )  AND STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
        //            //if (dtGirisHareket.Rows.Count == 0)
        //            //{
        //            //    continue;
        //            //}
        //            foreach (DataRow drHareket in dtGirisHareket.Rows)
        //            {
        //                int iocode = 1;
        //                decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
        //                decimal tutar = Convert.ToDecimal(drHareket["TUTAR"]);
        //                if (drHareket["TRCODE"].ToString() == "6")
        //                {

        //                    miktar = miktar *-1;
        //                    tutar = tutar * -1;
        //                    int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drlotsuzStok["LOGICALREF"]), miktar, tutar, 0, "", null, null, null);
        //                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar);
        //                }
        //                else
        //                {

        //                    int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drlotsuzStok["LOGICALREF"]), miktar, tutar, 0, "", null, null, null);
        //                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar, iocode);
        //                }

        //            }

        //            //Dönem İçi Çıkış Hareketler
        //            dtCikisHareket = Command.ReturnDTable(sqltext.DonemIciLotsuzHareketDokumu(" AND   STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND TRCODE NOT IN(6) AND  (IOCODE = 4  or TRCODE IN( 2,3)   )  AND  STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
        //            if (dtCikisHareket.Rows.Count > 0)
        //            { 
        //                try
        //                { 

        //                    DataTable dtGirisBirimFiyat = Command.ReturnDTable(sqltext.MaliyetHesapGirisBirimMaliyet(" AND  IOCODE = 1  AND  ITEMREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"]), period["KOD"].ToString()), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
        //                    if( dtGirisBirimFiyat.Rows.Count==0)
        //                    {

        //                    }
        //                    if(dtGirisBirimFiyat.Rows[0]["BirimFiyat"] ==DBNull.Value)
        //                    {

        //                    }
        //                    decimal birimfiyat = Convert.ToDecimal(dtGirisBirimFiyat.Rows[0]["BirimFiyat"]);
        //                    foreach (DataRow drHareket in dtCikisHareket.Rows)
        //                    {

        //                        int iocode = 4;
        //                        decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
        //                        decimal tutar = Convert.ToDecimal(drHareket["TUTAR"]);
        //                        if (drHareket["TRCODE"].ToString() == "2" || drHareket["TRCODE"].ToString() == "3")
        //                        {

        //                            miktar = miktar * -1;
        //                            tutar = miktar * birimfiyat;
        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drlotsuzStok["LOGICALREF"]), miktar, tutar, 0, "", null, null, null);


        //                            //Buraya kategori bazında tutarlar gelecek. lotsuzlar sadece D010 alacak
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar);
        //                        }
        //                        else
        //                        {
        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drlotsuzStok["LOGICALREF"]), miktar, tutar, 0, "", null, null, null);


        //                            //Buraya kategori bazında tutarlar gelecek. lotsuzlar sadece D010 alacak
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar, iocode);

        //                        }



        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    MessageBox.Show(ex.Message);
        //                }
        //            }

        //            //Dönem Başı Stoklar Şimdilik yok
        //          //  dtDonemBasi = Command.ReturnDTable(sqltext.DonemIcıHareketDokumu(" AND STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");

        //            //foreach (DataRow drHareket in dtHareket.Rows)
        //            //{
        //            //    MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), Convert.ToInt32(drlotsuzStok["LOGICALREF"]), Convert.ToDecimal(drHareket["MIKTAR"]), Convert.ToDecimal(drHareket["TUTAR"]));

        //            //}



        //        }



        //}


        //private void kategoriTlKaydet(string period,string unite, decimal toplammiktar, decimal birimmiktar, int maliyethesapref)
        //{
        //    DataTable dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli(""+Sqltext.firmno+"", unite), "MIKTAR");
        //    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //    {
        //        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //        decimal sonuc = ((tutar / toplammiktar) * birimmiktar);
        //        MaliyetHesapKategoriInsert(period, maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), Convert.ToDecimal(Math.Round(sonuc, 1)),);
        //    }
        //    //UniteGiderListeGeciciSonTurKategoriBazli
        //    decimal kategoritoplam = 0;
        //    DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period, "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //    kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //    MaliyetHesapUpdate(period, maliyethesapref, kategoritoplam);

        //}
        private void hesaplamaOncesiIslemlerYariMamul(DataRow period, string versiyon, string D012, string D013)
        {
            DonemBasiInsertYariMamul(period, versiyon, D012, D013); //Dönem başı insert artık hem yarımamul hem hammedde için var 
        }
       
    private void hesaplamaOncesiIslemlerMalzeme(DataRow period, string versiyon, string akisOnEk)
        {
            islemAkisi.AdimBaslat(akisOnEk + "temizle");
            StaticMethods.MaliyetHesapDelete(period["KOD"].ToString(), versiyon);
            islemAkisi.AdimTamamla("Önceki geçici maliyet kayıtları temizlendi.");

            islemAkisi.AdimBaslat(akisOnEk + "donembasi_malzeme");
            DataTable dtDonembasi = Command.ReturnDTable(Sqltext.PeriodListe(" and DONEMBASI = 1"), "Period");

            if (period["KOD"].ToString() == dtDonembasi.Rows[0]["KOD"].ToString() ) //Kasım ayında artık dönembaşından kayıt alınmayacak // || period["KOD"].ToString() =="Ocak-2021"
            {
                 
                //DonemBasiInsertDevreden(period, versiyon);
                
                StaticMethods.DeleteD010Donembasi(period, versiyon);

                StaticMethods.DonemBasiInsertBaslangic(period, versiyon);

               // DonemBasiInsertDevreden(period, versiyon);
            }
            else
            {
                StaticMethods.DonemBasiInsertDevreden(period, versiyon);
            }

            if(period["KOD"].ToString() == "Ocak-2021"   ||  period["KOD"].ToString() == "Çeyrek1-2021" || period["KOD"].ToString() == "Ocak_Haziran-2021" || period["KOD"].ToString() == "Ocak_Ağustos-2021" || period["KOD"].ToString() == "Ocak_Eylül-2021" )
            {
                StaticMethods.DeleteD010Donembasi(period, versiyon);

                StaticMethods.DonemBasiInsertBaslangic(period, versiyon);
            }
            islemAkisi.AdimTamamla("Malzeme dönem başı ve devreden tutarlar hazırlandı.");

            islemAkisi.AdimBaslat(akisOnEk + "lotsuz");
            StaticMethods.Lotsuzhesapla(versiyon, period);
            islemAkisi.AdimTamamla("Lotsuz malzeme maliyetleri hesaplandı.");

            islemAkisi.AdimBaslat(akisOnEk + "lotlu");
            StaticMethods.Lotluhesapla(versiyon, period);
            islemAkisi.AdimTamamla("Lotlu malzeme maliyetleri hesaplandı.");
        }


        private string MaliyetCalistir(DataRow period,string versiyon)
        {
            islemAkisi.AdimBaslat("maliyet_on_kontrol");
            bool yarimamulAnaliziHazir = YarimamulAnaliziYukle(period, versiyon);
            bool dagitimsizUniteAnaliziHazir = DagitimsizUniteAnaliziYukle(period, versiyon);
            if (!yarimamulAnaliziHazir || !dagitimsizUniteAnaliziHazir)
            {
                islemAkisi.AdimUyari("Maliyet öncesi kontrol raporlarından biri oluşturulamadı.");
                DXMessageBox.Show("Maliyet öncesi kontroller oluşturulamadığı için işlem başlatılmadı.",
                    "Maliyet Kontrolü", MessageBoxButton.OK, MessageBoxImage.Warning);
                return "";
            }

            if (gridYarimamulDurum.ItemsSource != null)
            {
                DataTable yarimamulAnalizi = (DataTable)gridYarimamulDurum.ItemsSource;
                if (yarimamulAnalizi.Rows.Count > 0)
                {
                    int kritik = yarimamulAnalizi.AsEnumerable()
                        .Count(r => Convert.ToString(r["Önem"]) == "Kritik");
                    decimal negatifDs = yarimamulAnalizi.AsEnumerable()
                        .Where(r => MetinIcerir(Convert.ToString(r["Durum"]), "Dönem sonu negatif"))
                        .Select(r => SayisalDeger(r, "DS Stok"))
                        .Where(v => v < 0)
                        .Sum(v => Math.Abs(v));
                    string mesaj = yarimamulAnalizi.Rows.Count.ToString("N0") +
                        " kontrol kaydı bulundu; " + kritik.ToString("N0") +
                        " tanesi kritik. Negatif DS toplamı: " + negatifDs.ToString("N2") +
                        ". Yine de devam etmek ister misiniz?";

                    if (DXMessageBox.Show(mesaj, "Yarımamul Kontrolleri", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
                    {

                    }
                    else
                    {
                        islemAkisi.AdimUyari("Kullanıcı yarımamul uyarıları nedeniyle maliyeti başlatmadı.");
                        return "";
                    }
                }
            }

            if (gridDagitimsizUnite.ItemsSource != null)
            {
                if (((DataTable)gridDagitimsizUnite.ItemsSource).Rows.Count > 0)
                {
                    islemAkisi.AdimUyari("Dağıtımı olmayan ünite bulundu.");
                    MessageBox.Show("Dağıtımı olmayan üniteler tespit için maliyet çalıştırma işlemi iptal edildi.");
                    return "";
                }
            }

            islemAkisi.AdimTamamla("Maliyet öncesi kontroller tamamlandı.");
            Stopwatch sw = Stopwatch.StartNew();
            araSafhaSayimYazilan = 0;
            araSafhaSayimAtlanan = 0;
            yarimamulHesapHatasi = false;

            islemAkisi.AdimBaslat("maliyet_f_hesap");
            yarimamulhesapla(period, versiyon, "F", "");
            // D1/D2: dongu hatayla kesilirse kalan ekimler islenmemis olur; donem sonu ve sayim duzeltmesi (590)
            // yarim veriyle calismasin (590 islenmemis ekimlerin tutarini sessizce kapatirdi).
            if (yarimamulHesapHatasi)
                throw new InvalidOperationException("Düz fide yarımamul hesabı hata ile kesildi; kalan ekimler işlenmedi. Dönem sonu ve sayım düzeltmesi (590) çalıştırılmadı. Hatayı giderip maliyeti tekrar çalıştırın.");
            islemAkisi.AdimTamamla("Düz fide üretim maliyetleri dağıtıldı.");

            islemAkisi.AdimBaslat("maliyet_f_transfer");
            yarimamultransfer(period, versiyon,"F");
            islemAkisi.AdimTamamla("Düz fide transfer maliyetleri aktarıldı.");

            islemAkisi.AdimBaslat("maliyet_f_cimlenme");
            YariMamulCikis(period, versiyon, "11", "F");
            islemAkisi.AdimTamamla("Düz fide çimlenme kaybı maliyetlendirildi.");

            islemAkisi.AdimBaslat("maliyet_f_cop");
            YariMamulCikis(period, versiyon, "14", "F");
            islemAkisi.AdimTamamla("Düz fide çöp hareketleri maliyetlendirildi.");

            islemAkisi.AdimBaslat("maliyet_f_satis");
            YariMamulCikis(period, versiyon,"7", "F");
            islemAkisi.AdimTamamla("Düz fide satış maliyetleri oluşturuldu.");

            islemAkisi.AdimBaslat("maliyet_anac_ust");
            DataTable sarftoplam = Command.ReturnDTable(Sqltext.FitapSarfEdilecekAnacUst(""+Sqltext.firmno+"", period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString()), ""); //sarf edilen toplam 
            foreach (DataRow drsarfedilenustler in sarftoplam.Rows)
            { 
                yarimamulsarfislemi(period, versiyon, drsarfedilenustler["Ekim No"].ToString(), drsarfedilenustler["ACTLINE"].ToString(), Convert.ToInt32(drsarfedilenustler["ITEMREF"]), drsarfedilenustler["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenustler["Sarf"]), "12", Convert.ToInt32(drsarfedilenustler["BRANCH"]));
            }
            islemAkisi.AdimTamamla(sarftoplam.Rows.Count.ToString("N0") + " anaç/üst sarf kaydı işlendi.");

            islemAkisi.AdimBaslat("maliyet_a_hesap");
            yarimamulhesapla(period, versiyon, "A", "");
            if (yarimamulHesapHatasi)
                throw new InvalidOperationException("Aşılı fide yarımamul hesabı hata ile kesildi; kalan ekimler işlenmedi. Dönem sonu ve sayım düzeltmesi (590) çalıştırılmadı. Hatayı giderip maliyeti tekrar çalıştırın.");
            islemAkisi.AdimTamamla("Aşılı fide üretim maliyetleri dağıtıldı.");

            islemAkisi.AdimBaslat("maliyet_a_transfer");
            yarimamultransfer(period, versiyon, "A");
            islemAkisi.AdimTamamla("Aşılı fide transfer maliyetleri aktarıldı.");

            islemAkisi.AdimBaslat("maliyet_a_cimlenme");
            YariMamulCikis(period, versiyon, "11","A");
            islemAkisi.AdimTamamla("Aşılı fide çimlenme kaybı maliyetlendirildi.");

            islemAkisi.AdimBaslat("maliyet_a_cop");
            YariMamulCikis(period, versiyon, "14", "A");
            islemAkisi.AdimTamamla("Aşılı fide çöp hareketleri maliyetlendirildi.");

            islemAkisi.AdimBaslat("maliyet_a_satis");
            YariMamulCikis(period, versiyon, "7", "A");
            islemAkisi.AdimTamamla("Aşılı fide satış maliyetleri oluşturuldu.");

            // D1: ara safha (2/4) sayim farklari yarimamulhesapla icinde, her anahtarin girislerinden sonra ve
            // 12 sarfindan once yaziliyor (maliyet_f_hesap / maliyet_a_hesap). Burada YariMamulCikis("11", .., "2"/"4")
            // TEKRAR CAGRILMAZ; aksi halde 11/511 iki kez yazilir. Bu adim yalniz ozet verir.
            islemAkisi.AdimBaslat("maliyet_arasafha_sayim");
            string araSafhaMesaj = araSafhaSayimYazilan.ToString("N0") + " ara safha sayım farkı 12 sarfından önce maliyetlendirildi; " +
                araSafhaSayimAtlanan.ToString("N0") + " anahtar girişi sıfır/negatif olduğu için atlandı (kalan tutar sayım düzeltmesine düşer).";
            islemAkisi.AdimTamamla(araSafhaMesaj);

            islemAkisi.AdimBaslat("maliyet_donemsonu");
            DonemSonuInsert(period, versiyon);
            // D2: sayim duzeltmesi (590) proseduru olustu mu ve ne yazdi? CommandQuery hatayi yuttugu icin burada kontrol edilir.
            string sdTablo = "[ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "]";
            object sdProc = Command.ExecuteScalar("SELECT OBJECT_ID('ML_" + Sqltext.firmno + "_" + versiyon + "_SAYIMDUZELTME_" + period["KOD"].ToString() + "', 'P')");
            object sdSayi = Command.ExecuteScalar("SELECT COUNT(*) FROM " + sdTablo + " WHERE TRCODE = 590");
            object sdTutar = Command.ExecuteScalar("SELECT ISNULL(SUM(TUTAR),0) FROM " + sdTablo + " WHERE TRCODE = 590");
            object sdSmm = Command.ExecuteScalar("SELECT ISNULL(SUM(TUTAR),0) FROM " + sdTablo + " WHERE TRCODE = 590 AND KAYNAKEKIMNO = -4");
            object sdBrut = Command.ExecuteScalar("SELECT ISNULL(SUM(ABS(TUTAR)),0) FROM " + sdTablo + " WHERE TRCODE = 590");
            object sdKritik = Command.ExecuteScalar("SELECT COUNT(*) FROM " + sdTablo + " WHERE TRCODE = 590 AND ABS(TUTAR) > 100000");
            // 590 sonrasi hala farki kalan ekim anahtari (KATEGORI: 15/515 disi hareket - 15/515) - normalde 0 olmali.
            // CommandQuery/ExecuteScalar hatayi yuttugu icin sonucu dogrudan olcuyoruz.
            string sdKatTablo = "[ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "]";
            object sdKalan = Command.ExecuteScalar(
                "SELECT COUNT(*) FROM (SELECT M.EKIMNO, M.ACTLINE, M.SAFHA, M.BRANCH FROM " + sdTablo + " M INNER JOIN " + sdKatTablo + " K ON K.MALIYETHESAPREF = M.LOGICAREF " +
                "WHERE ISNULL(M.EKIMNO,0) > 0 AND M.SAFHA IN ('1','2','3','4','5') GROUP BY M.EKIMNO, M.ACTLINE, M.SAFHA, M.BRANCH " +
                "HAVING ABS(SUM(CASE WHEN M.TRCODE IN (15,515) THEN -ISNULL(K.TUTAR,0) ELSE ISNULL(K.TUTAR,0) END)) > 1) X");
            int sdKalanSayi = (sdKalan == null || sdKalan == DBNull.Value) ? -1 : Convert.ToInt32(sdKalan);
            string sdMesaj = "Sayım düzeltmesi (590): " +
                (sdSayi == null || sdSayi == DBNull.Value ? 0 : Convert.ToInt32(sdSayi)).ToString("N0") + " kayıt (" +
                (sdKritik == null || sdKritik == DBNull.Value ? 0 : Convert.ToInt32(sdKritik)).ToString("N0") + " tanesi 100.000 TL üstü), net " +
                (sdTutar == null || sdTutar == DBNull.Value ? 0m : Convert.ToDecimal(sdTutar)).ToString("N2") + " TL, brüt " +
                (sdBrut == null || sdBrut == DBNull.Value ? 0m : Convert.ToDecimal(sdBrut)).ToString("N2") + " TL (satışlı ekim/SMM kalıntısı: " +
                (sdSmm == null || sdSmm == DBNull.Value ? 0m : Convert.ToDecimal(sdSmm)).ToString("N2") + " TL). " +
                (sdKalanSayi < 0 ? "Kalan fark ölçülemedi." : "590 sonrası farkı kalan ekim anahtarı: " + sdKalanSayi.ToString("N0") + ".");
            if (sdProc == null || sdProc == DBNull.Value)
            {
                islemAkisi.AdimUyari("Dönem sonu hesaplandı ancak sayım düzeltmesi prosedürü oluşmadı; 590 yazılmadı.");
            }
            else if (sdKalanSayi != 0)
            {
                islemAkisi.AdimUyari("Dönem sonu hesaplandı ancak tutar dengesi kapanmadı (sayım düzeltmesi çalışmamış ya da yarımamul satırı olmayan/DS'i olan ekimde fark var). " + sdMesaj);
            }
            else
            {
                islemAkisi.AdimTamamla("Dönem sonu miktar ve kategori tutarları hesaplandı. " + sdMesaj);
            }

            sw.Stop();

            string result = String.Format("Toplam Süre: {0:hh\\:mm\\:ss}", sw.Elapsed);
            return result;
        }
        private void btnRepeat_ItemClick(object sender, ItemClickEventArgs e)
        {
            bool akisBasladi = false;
            try
            {
                if (barRadioComboboxVersiyon.EditValue == null)
                {
                    throw new InvalidOperationException("Maliyet için bir versiyon seçiniz.");
                }
                string versiyon = barRadioComboboxVersiyon.EditValue.ToString();
                DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
                DataRow period = dtPeriod.AsEnumerable().FirstOrDefault(p =>
                    barRadioComboboxPeriod.EditValue != null &&
                    p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString());
                if (period == null)
                {
                    throw new InvalidOperationException("Maliyet için bir dönem seçiniz.");
                }

                islemAkisi.Baslat("Maliyet hesaplanıyor", MaliyetAkisAdimlariniGetir());
                akisBasladi = true;
                IslemAkisiSekmesiniAc();
                IslemKontrolleriniAyarla(false);

                string result = MaliyetCalistir(period,versiyon);
                if (String.IsNullOrEmpty(result))
                {
                    islemAkisi.Iptal("Maliyet hesaplama başlatılmadı veya kullanıcı tarafından iptal edildi.");
                    return;
                }

                islemAkisi.AdimBaslat("maliyet_sonuc");
                bool sonucAnaliziHazir = MaliyetSonucAnaliziYukle(period, versiyon);
                if (!sonucAnaliziHazir)
                {
                    islemAkisi.AdimUyari("Maliyet tamamlandı ancak sonuç kontrolü oluşturulamadı.");
                    islemAkisi.Tamamla("Maliyet tamamlandı, sonuç kontrolü uyarılı");
                    MessageBox.Show("Maliyet çalıştırma işlemi tamamlandı. " + result +
                        ". Sonuç kontrolü oluşturulamadı.");
                    return;
                }

                DataTable sonucAnalizi = gridMaliyetSonucAnalizi.ItemsSource as DataTable;
                int sonucSayisi = sonucAnalizi == null ? 0 : sonucAnalizi.Rows.Count;
                islemAkisi.AdimTamamla(sonucSayisi.ToString("N0") + " sonuç kontrol kaydı bulundu.");
                islemAkisi.Tamamla("Maliyet ve sonuç kontrolleri tamamlandı");
                if (sonucSayisi > 0)
                {
                    tabView.SelectedTabIndex = 1;
                }

                MessageBox.Show("Maliyet çalıştırma işlemi tamamlandı. " + result +
                    ". Sonuç kontrolü: " + sonucSayisi.ToString("N0") + " kayıt.");

            }
            catch (Exception ex)
            {
                if (akisBasladi)
                {
                    islemAkisi.Hata(ex);
                }
                MessageBox.Show(ex.Message);
            }
            finally
            {
                IslemKontrolleriniAyarla(true);
            }
        }


        private void yarimamultransfer(DataRow period, string versiyon,string FideTip)
        {
            decimal transfer = 0;
            string Filtre = " and FIDETIP ='" + FideTip+"'";
            DataTable yarimamulcursor = Command.ReturnDTable(Sqltext.YariMamulTransfer(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon, Filtre, "HAVING SUM(Transfer)<0"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
            foreach (DataRow drEkim in yarimamulcursor.Rows)
            {
                transfer = Convert.ToDecimal(drEkim["TRANSFER"]);
                yarimamulsarfislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), Convert.ToInt32(drEkim["ITEMREF"]), drEkim["GRUPKODU"].ToString(), transfer, "16", Convert.ToInt32(drEkim["BRANCH"]));
            }
            yarimamulcursor = Command.ReturnDTable(Sqltext.YariMamulTransfer(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon, Filtre, "HAVING SUM(Transfer)>0"), "vML_"+Sqltext.firmno+"_YARIMAMUL");
            foreach (DataRow drEkim in yarimamulcursor.Rows)
            {
                transfer = Convert.ToDecimal(drEkim["TRANSFER"]);
                yarimamuluretimislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), Convert.ToInt32(drEkim["ITEMREF"]), drEkim["GRUPKODU"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToInt32(drEkim["BRANCH"]), transfer, "16", transfer: true);
            }
        }


        private void SatisTest(DataRow period, string versiyon, int Itemref1, int Itemref2)
        {

            string query = "";
            query = "DELETE FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "]  where MALIYETHESAPREF IN   \r\n" +
            "(  \r\n" +
            "SELECT LOGICAREF FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "]  where TRCODE IN(15, 515, 590)  \r\n" +
            ")  \r\n" +
            "DELETE FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "]  where TRCODE IN(15, 515, 590)  \r\n";

            Command.ExecuteScalar(query);
            query = "DELETE FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "]  where MALIYETHESAPREF IN   \r\n" +
             "(  \r\n" +
             "SELECT LOGICAREF FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "]  where TRCODE IN(7, 507) AND SAFHA=5 \r\n" +
             ")  \r\n" +
             "DELETE FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "]  where TRCODE IN(7, 507) AND SAFHA=5 \r\n";

            Command.ExecuteScalar(query);




            query = "DELETE FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period["KOD"].ToString() + "]  \r\n" +
            "INSERT INTO[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period["KOD"].ToString() + "]  \r\n" +
            "(  \r\n" +
            "[ITEMREF]  \r\n" +
            ",[STGRPCODE]  \r\n" +
            ",[FIDETIP]  \r\n" +
            ",[GRUPKODU]  \r\n" +
            ",[GRUPADI]  \r\n" +
            ",[Ünite Kodu]  \r\n" +
            ",[Ünite Adı]  \r\n" +
            ",[Kalem Adı]  \r\n" +
            ",[Ekim No]  \r\n" +
            ",[Stok]  \r\n" +
            ",[Üretim]  \r\n" +
            ",[Transfer]  \r\n" +
            ",[Sarf]  \r\n" +
            ",[VIOLSAAT]  \r\n" +
            ",[ACTLINE]  \r\n" +
            ",[Bedelsiz]  \r\n" +
            ",[Çöp]  \r\n" +
            ",[Çimlenme Çöp]  \r\n" +
            ",[Satış]  \r\n" +
            ",[SIRA]  \r\n" +
            ",[SEEDITEMREF]  \r\n" +
            ",[BRANCH]     \r\n" +
            ",[İşçilik Katsayı]  \r\n" +
            ")  \r\n" +
            "SELECT  \r\n" +
            "[ITEMREF]  \r\n" +
            ",[STGRPCODE]  \r\n" +
            ",[FIDETIP]  \r\n" +
            ",[GRUPKODU]  \r\n" +
            ",[GRUPADI]  \r\n" +
            ",[Ünite Kodu]  \r\n" +
            ",[Ünite Adı]  \r\n" +
            ",[Kalem Adı]  \r\n" +
            ",[Ekim No]  \r\n" +
            ",[Stok]  \r\n" +
            ",[Üretim] \r\n" +
            ",[Transfer]  \r\n" +
            ",[Sarf] \r\n" +
            ",[VIOLSAAT] \r\n" +
            ",[ACTLINE] \r\n" +
            ",[Bedelsiz] \r\n" +
            ",[Çöp] \r\n" +
            ",[Çimlenme Çöp] \r\n" +
            ",[Satış] \r\n" +
            ",[SIRA] \r\n" +
            ",[SEEDITEMREF] \r\n" +
            ",[BRANCH]  \r\n" +
            ",[İşçilik Katsayı] \r\n" +
            "FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_YEDEK_" + period["KOD"].ToString() + "] \r\n";

            Command.ExecuteScalar(query);

            query = "Update   [ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period["KOD"].ToString() + "]  SET Satış=0 where ITEMREF BETWEEN " + Itemref1 + " AND " + Itemref2 + " AND FIDETIP = 'A' AND GRUPKODU = 5";

            Command.ExecuteScalar(query);

            YariMamulCikis(period, versiyon,"7","F");
            YariMamulCikis(period, versiyon, "7", "A");
            DonemSonuInsert(period, versiyon);


        }
        private void YariMamulCikis(DataRow period, string versiyon,string trcode,string FideTip, string grupkodu = "5")
        {
            string sutun = "";
            if (trcode == "7")
            {
                sutun = "Satış";
            }
            else if (trcode == "11")
            {
                sutun = "Çimlenme Çöp";
            }
            else if (trcode == "14")
            {
                sutun = "Çöp";
            }

            DataTable yarimamulcursor = Command.ReturnDTable(Sqltext.YariMamulCikis(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon, sutun, FideTip, grupkodu), "vML_"+Sqltext.firmno+"_YARIMAMUL");
            foreach (DataRow drEkim in yarimamulcursor.Rows)
            { 
                decimal cikis = Convert.ToDecimal(drEkim[sutun]);
                yarimamulsarfislemi(period, versiyon, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), Convert.ToInt32(drEkim["ITEMREF"]), drEkim["GRUPKODU"].ToString(), cikis, trcode, Convert.ToInt32(drEkim["BRANCH"])); //12 Sarf anlamına geliyor.
            }
        }

       

        private void MaliyetHesapOperasyonInsert(string periodkod, string versiyon)
        {
            SqlCommand cmdDelete = new SqlCommand();
            cmdDelete.CommandText = "DELETE FROM  [ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "] WHERE TUR<(SELECT MAX(TUR) FROM  [ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "])";
            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch
            {

            }

            cmdDelete.CommandText = " IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + periodkod + "', 'U') IS NOT NULL  DROP TABLE    [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + periodkod + "] ";
            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch
            {

            }
            //SqlCommand cmdInsert = new SqlCommand();
            //cmdInsert.CommandText = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + periodkod + "', 'U') IS NOT NULL DROP TABLE[ML_" + Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + periodkod + "] \r\n" +
            //"CREATE TABLE[dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + periodkod + "]( \r\n" +

            //"[Ünite Kodu][varchar](50) NULL, \r\n" +
            //"[Kategori Kodu] [varchar](50) NULL, \r\n" +
            //"[Tutar] [decimal](38, 12) NULL, \r\n" +
            //"[Döviz Tutar] [decimal](38, 12) NULL \r\n" +
            //") ON[PRIMARY] \r\n";
            //Command.CommandQuery(cmdInsert);


            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "SELECT [Kaynak Ünite Kodu] AS [Ünite Kodu],[Kategori Kodu], SUM(TUTAR) AS Tutar,SUM([Döviz Tutar])  as [Döviz Tutar] INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + periodkod + "] FROM[MALIYET].[dbo].[ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "] GROUP BY[Kaynak Ünite Kodu],[Kategori Kodu]";
            Command.CommandQuery(cmdInsert);

            if (versiyon == "01" || versiyon == "02" || versiyon == "03")
            {
                cmdInsert = new SqlCommand();  
                string test = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + periodkod + "', 'U') IS NOT NULL DROP TABLE[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + periodkod + "] \r\n";
                cmdInsert.CommandText = test;
                Command.CommandQuery(cmdInsert);



                test = "UPDATE OPERASYON SET [Ünite Kodu] = LEFT([Ünite Kodu],3) from[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + periodkod + "] OPERASYON WHERE \r\n" +
                "LEFT([Ünite Kodu],3) IN \r\n" +
                "( \r\n" +
                "SELECT LEFT(IC.[Ünite Kodu], 3) FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + periodkod + "] IC \r\n" +
                ") \r\n" +
                "SELECT* INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + periodkod + "] FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + periodkod + "] \r\n" +
                "DELETE FROM  [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + periodkod + "] \r\n" +
                "INSERT INTO  [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + periodkod + "] \r\n" +
                "( \r\n" +
                "[Ünite Kodu],[Kategori Kodu], Tutar,[Döviz Tutar] \r\n" +
                ") \r\n" +
                "SELECT[Ünite Kodu],[Kategori Kodu],SUM(Tutar),SUM([Döviz Tutar]) FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + periodkod + "] GROUP BY  [Ünite Kodu],[Kategori Kodu] \r\n";
                cmdInsert.CommandText = test;
                Command.CommandQuery(cmdInsert);
            }

        }

        

        private void btnYenile_Click(object sender, ItemClickEventArgs e)
        {
            //  pivotHeader.DataSource = Command.ReturnDTable(Sqltext.MaliyetHesapRapor("", barRadioComboboxPeriod.EditValue.ToString(), barRadioComboboxVersiyon.EditValue.ToString()), "");
        }

        private void btnGirisLotluTl_Click(object sender, ItemClickEventArgs e)
        {
            //var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
            //DataTable sarftoplam = Command.ReturnDTable(sqltext.FitapSarfEdilecekAnacUst(""+Sqltext.firmno+"", period["KOD"].ToString()), ""); //sarf edilen toplam
            //foreach (DataRow drsarfedilenustler in sarftoplam.Rows)
            //{
            //    yarimamulsarfislemi(period, drsarfedilenustler["Ekim No"].ToString(), drsarfedilenustler["ACTLINE"].ToString(), fideref, drsarfedilenustler["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenustler["Sarf"]), "12");
            //}

            //DonemBasiInsertYariMamul(period);
            //GirisTlTutarLotluHesaplama(period, "");
            //
            //List<int> itemlist = new List<int>();
            //itemlist.Add(103243);
            //cikisHesapla(itemlist, period);
            //DonemSonuInsert(period);
            //yarimamulhesapla(period, "F", "164801");
            //yarimamulhesapla(period, "F");

            //GirisTlTutarLotluHesaplama(period, "");
            //  OperasyonMaliyeti(period);
            //Burada sadece envanter girişi yapılacak
            //GirisTlTutarLotluHesaplama(period, "50");
            // List<int> itemlist = new List<int>();
            //itemlist.Add(102944);
            //cikisHesapla(itemlist, period); 

            // yarimamulsarfislemi(period, "153618", "A3E002", "1", 15330);
            //yarimamuluretimislemi(period, "162977", "A3E002", "A3F001", "2", 15330);
        }

        //private void btnRepeat_ItemYariMamulAsiliClick(object sender, ItemClickEventArgs e)
        //{
        //    if (DXMessageBox.Show("Aşılı Yarı Mamul Hesaplama", "Test", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
        //    {
        //        var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
        //        topluyarimamulsilmeislemi(period);
        //        //yarimamulhesapla(period, "F");
        //        //yarimamulhesapla(period, "A");
        //        yarimamulhesapla(period, "F", "");
        //        DonemSonuInsert(period,versiyon);
        //    }

        //}
        private string HazirlikCalistir(DataRow period, string versiyon, string akisOnEk)
        {
            Parametreler parametre = new Parametreler();
            DataTable dtDonembasi = Command.ReturnDTable(Sqltext.PeriodListe(" and DONEMBASI = 1"), "Period");
            bool ilkDonem = dtDonembasi.Rows[0]["KOD"].ToString() == period["KOD"].ToString();

            if (ilkDonem)
            {
                islemAkisi.AdimBaslat(akisOnEk + "parametre");
                if ((bool)parametre.ShowDialog())
                {
                    islemAkisi.AdimTamamla("D012 ve D013 dönem başı parametreleri alındı.");
                }
                else
                {
                    islemAkisi.Iptal("Dönem başı parametre girişi iptal edildi.");
                    return "";
                }
            }
            else
            {
                islemAkisi.AdimAtla(akisOnEk + "parametre", "Seçili dönem ilk maliyet dönemi değil.");
            }

            islemAkisi.AdimBaslat(akisOnEk + "hareket");
            StaticMethods.InsertFIX_SEEDACT_PERIODIC_Proc(period["KOD"].ToString(), period["STRTARIH1"].ToString(), period["STRTARIH2"].ToString());
            islemAkisi.AdimTamamla("Dönemsel Fitap hareket kayıtları hazırlandı.");

            islemAkisi.AdimBaslat(akisOnEk + "isyeri");
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "exec spML_" + Sqltext.firmno + "_SETBRANCH";
            Command.CommandQuery(cmdInsert);
            islemAkisi.AdimTamamla("İşyeri kodları güncellendi.");

            islemAkisi.AdimBaslat(akisOnEk + "asi");
            StaticMethods.AnacUstBaglanti(period["KOD"].ToString(), versiyon);
            islemAkisi.AdimTamamla("Anaç ve üst ürün bağlantıları hazırlandı.");

            hesaplamaOncesiIslemlerMalzeme(period, versiyon, akisOnEk);

            if (ilkDonem)
            {
                islemAkisi.AdimBaslat(akisOnEk + "donembasi_yarimamul");
                hesaplamaOncesiIslemlerYariMamul(period, versiyon, parametre.D012, parametre.D013);
                islemAkisi.AdimTamamla("Yarımamul dönem başı miktar ve tutarları oluşturuldu.");
            }
            else
            {
                islemAkisi.AdimAtla(akisOnEk + "donembasi_yarimamul", "Seçili dönem ilk maliyet dönemi değil.");
            }

            islemAkisi.AdimBaslat(akisOnEk + "yarimamul");
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = Sqltext.OncekiDonem(period["KOD"].ToString());
            string eskidonem = Command.ExecuteScalarObject(cmdInsert).ToString();
            if (ilkDonem)
            {
                eskidonem = "";
            }

            string strError = StaticMethods.geciciyarimamultabloolustur(period, versiyon, eskidonem);
            if (strError != "" && strError != "OK")
            {
                islemAkisi.AdimUyari(strError);
                MessageBox.Show(strError);
            }
            else
            {
                islemAkisi.AdimTamamla("Yarımamul hareket ve miktar tablosu oluşturuldu.");
            }

            islemAkisi.AdimBaslat(akisOnEk + "katsayi");
            strError = StaticMethods.OperasyonKatsayiTablosuOlustur(period, versiyon);
            if (strError != "" && strError != "OK")
            {
                islemAkisi.AdimUyari(strError);
                MessageBox.Show(strError);
            }
            else
            {
                islemAkisi.AdimTamamla("Operasyon dağıtım katsayıları oluşturuldu.");
            }

            islemAkisi.AdimBaslat(akisOnEk + "operasyon");
            MaliyetHesapOperasyonInsert(period["KOD"].ToString(), versiyon);
            islemAkisi.AdimTamamla("Operasyon maliyet tablosu oluşturuldu.");

            return "ok";
        }


        private void btn_MalzemeClick(object sender, ItemClickEventArgs e)
        {
            if (DXMessageBox.Show("Hazırlık tablolarını oluşturmak istediğinize emin misiniz?", "Yarı Mamul Miktar Tablosu", MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK)
            {
                return;
            }

            bool akisBasladi = false;
            try
            {
                DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
                DataRow period = dtPeriod.AsEnumerable().FirstOrDefault(p =>
                    barRadioComboboxPeriod.EditValue != null &&
                    p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString());
                if (period == null)
                {
                    throw new InvalidOperationException("Hazırlık için bir dönem seçiniz.");
                }

                islemAkisi.Baslat("Hazırlık tabloları oluşturuluyor", HazirlikAkisAdimlariniGetir());
                akisBasladi = true;
                IslemAkisiSekmesiniAc();
                IslemKontrolleriniAyarla(false);

                Stopwatch sw = Stopwatch.StartNew();
                barRadioComboboxVersiyon.EditValue = "01";
                string versiyon = barRadioComboboxVersiyon.EditValue.ToString();
                string hazirlikSonucu = HazirlikCalistir(period, versiyon, "haz01_");
                if (String.IsNullOrEmpty(hazirlikSonucu))
                {
                    islemAkisi.Iptal("Versiyon 01 hazırlığı kullanıcı tarafından iptal edildi.");
                    return;
                }

                barRadioComboboxVersiyon.EditValue = "03";
                versiyon = barRadioComboboxVersiyon.EditValue.ToString();
                hazirlikSonucu = HazirlikCalistir(period, versiyon, "haz03_");
                if (String.IsNullOrEmpty(hazirlikSonucu))
                {
                    islemAkisi.Iptal("Versiyon 03 hazırlığı kullanıcı tarafından iptal edildi.");
                    return;
                }

                islemAkisi.AdimBaslat("haz_kontrol_yarimamul");
                bool yarimamulAnaliziHazir = YarimamulAnaliziYukle(period, versiyon);
                DataTable yarimamulAnalizi = gridYarimamulDurum.ItemsSource as DataTable;
                int yarimamulSayisi = yarimamulAnalizi == null ? 0 : yarimamulAnalizi.Rows.Count;
                if (yarimamulAnaliziHazir)
                {
                    islemAkisi.AdimTamamla(yarimamulSayisi.ToString("N0") + " kontrol kaydı bulundu.");
                }
                else
                {
                    islemAkisi.AdimUyari("Yarımamul kontrolü oluşturulamadı.");
                }

                islemAkisi.AdimBaslat("haz_kontrol_unite");
                bool dagitimsizUniteAnaliziHazir = DagitimsizUniteAnaliziYukle(period, versiyon);
                DataTable dagitimsizUnite = gridDagitimsizUnite.ItemsSource as DataTable;
                int dagitimsizSayisi = dagitimsizUnite == null ? 0 : dagitimsizUnite.Rows.Count;
                if (dagitimsizUniteAnaliziHazir)
                {
                    islemAkisi.AdimTamamla(dagitimsizSayisi.ToString("N0") + " dağıtımsız ünite bulundu.");
                }
                else
                {
                    islemAkisi.AdimUyari("Dağıtımsız ünite kontrolü oluşturulamadı.");
                }

                sw.Stop();
                string result = String.Format("Toplam Süre: {0:hh\\:mm\\:ss}", sw.Elapsed);
                islemAkisi.Tamamla("Hazırlık tabloları oluşturuldu");
                DXMessageBox.Show("Hazırlık tabloları oluşturma işlemi tamamlandı. " + result +
                    ". Yarımamul kontrolü: " + (yarimamulAnaliziHazir ? yarimamulSayisi.ToString("N0") : "oluşturulamadı") +
                    ", dağıtımsız ünite: " + (dagitimsizUniteAnaliziHazir ? dagitimsizSayisi.ToString("N0") : "oluşturulamadı") + ".");
            }
            catch (Exception ex)
            {
                if (akisBasladi)
                {
                    islemAkisi.Hata(ex);
                }
                DXMessageBox.Show(ex.Message, "Hazırlık İşlemi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IslemKontrolleriniAyarla(true);
            }
        }

        private void BarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void BarButtonItemYenile_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void btnSalesTest_ItemClick(object sender, ItemClickEventArgs e)
        {

            ItemRange parametre = new ItemRange();
            string versiyon = barRadioComboboxVersiyon.EditValue.ToString();
            if ((bool)parametre.ShowDialog())
            {
                DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
                var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
                Stopwatch sw = new Stopwatch();
                sw.Start();
                SatisTest(period, versiyon, parametre.itemref1, parametre.itemref2);
                sw.Stop();
                string result = String.Format("Toplam Süre: {0:hh\\:mm\\:ss}", sw.Elapsed);
                DXMessageBox.Show("Satış dağıtım testi tamamlandı. " + result);
            }
            else
            {
                return;
            }
         
        }

        private void btnRunAll_ItemClick(object sender, ItemClickEventArgs e)
        {
             
        }

        private void btn_SayimClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                
                string versiyon = barRadioComboboxVersiyon.EditValue.ToString();
                DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
                DataRow period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();

                StaticMethods.CreateEnumTable(period["SAYIM_NR"].ToString());
                int rownum=  InsertDataFromExcel("AYSONU",period["SAYIM_NR"].ToString()); 
                StaticMethods.InsertEnumProc(period["SAYIM_NR"].ToString());
                DXMessageBox.Show("Sayım yükleme tamamlandı. "+ rownum  + " satır kayıt yüklendi.");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message);
            } 
        }

        private int InsertDataFromExcel(string prefix,string period)
        {


            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.FileName = "*.xls";
            if ((bool)openFileDialog1.ShowDialog() )
            {
                try
                {
                    DataTable tbl_Excel = new DataTable();
                    OleDbConnection conn = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source='" + openFileDialog1.FileName + "';Excel 12.0 Xml;HDR=Yes;");
                    conn.Open();
                    DataTable dt = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                    string tabloadi = "Liste$";// dt.Rows[0]["TABLE_NAME"].ToString(); 
                    OleDbDataAdapter adp;
                    adp = new OleDbDataAdapter("SELECT *  FROM [" + tabloadi + "]", conn);
                    adp.Fill(tbl_Excel); 
                    tbl_Excel.TableName = prefix +"_" + period + ""; 
                    StaticMethods.InsertDataTabletoSql(tbl_Excel, period);
                    return tbl_Excel.Rows.Count;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return 0;
                }

            }
            return 0;
        }



        private void btn_UniteClick(object sender, ItemClickEventArgs e)
        {

            try
            {

                string versiyon = barRadioComboboxVersiyon.EditValue.ToString();
                DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
                DataRow period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();

                StaticMethods.CreateUniteVeriTable(period["KOD"].ToString());
                int rownum = InsertDataFromExcel("UNITE_VERI", period["KOD"].ToString());
                StaticMethods.InsertUniteVeriProc(period["KOD"].ToString(), period["LOGICALREF"].ToString());


                DXMessageBox.Show("Ünite veri yükleme tamamlandı. " + rownum + " satır kayıt yüklendi.");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message);
            }

        }

        private void btn_DonembasiClick(object sender, ItemClickEventArgs e)
        {
            try
            { 
                string versiyon = barRadioComboboxVersiyon.EditValue.ToString();
                DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
                DataRow period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
                SqlCommand  cmdInsert = new SqlCommand();
                cmdInsert.CommandText = Sqltext.OncekiDonem(period["KOD"].ToString());

                string eskidonem = Command.ExecuteScalarObject(cmdInsert).ToString();


                StaticMethods.CreateDSTable(eskidonem.ToString());
                int rownum = InsertDataFromExcel("YARIMAMUL_DS", eskidonem.ToString());
                StaticMethods.InsertYARIMAMULDSProc(eskidonem.ToString());

                DXMessageBox.Show("Yarımamul dönembaşı düzelme işlemi tamamlandı. " + rownum + " satır kayıt yüklendi.");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message);
            }


        }

        private void btn_DonembasiMalzemeClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                string versiyon = barRadioComboboxVersiyon.EditValue.ToString();
                DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
                DataRow period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.CommandText = Sqltext.OncekiDonem(period["KOD"].ToString());

                string eskidonem = Command.ExecuteScalarObject(cmdInsert).ToString();


                StaticMethods.CreateMalzemeDSTable(eskidonem.ToString());
                int rownum = InsertDataFromExcel("MALZEME_DS", eskidonem.ToString());
                StaticMethods.InsertMALZEMEDSProc(eskidonem.ToString());

                DXMessageBox.Show("Malzeme dönembaşı düzelme işlemi tamamlandı. " + rownum + " satır kayıt yüklendi.");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message);
            }

        }
    }
}
