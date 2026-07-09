using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Data;
using System.Windows.Input;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Ribbon;
using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Docking;
using System.Threading;
using System.Xml;
using System.Windows;
using DevExpress.Xpf.Editors;
using System.Globalization;
using Maliyet.Tanımlar;
using Maliyet.Girisler;

namespace Maliyet
{
    public partial class MainWindow : DXRibbonWindow
    { 
        public CheckEdit barcheckdate;

 

        DocumentPanel docpanelislem;
        DocumentPanel docpanelisorgu;
        DocumentPanel docDurusRaporu;
        DocumentPanel docUniteListe;
        DocumentPanel docSafhaListe;
        DocumentPanel docRotaListe;
        DocumentPanel docReceteListe;
        DocumentPanel docUniteKaynakListe;
        DocumentPanel docUniteVeriListe;
        DocumentPanel docUniteKalem;
        DocumentPanel docUniteDepo;
        DocumentPanel docPivot;
        DocumentPanel docGiderAnaUniteDagitim;
        DocumentPanel docFideMaliyet;
        DocumentPanel docBaglantisizUniteler;
        DocumentPanel docUniteKatsayi;
        DocumentPanel docAnaUniteAtananDonemselMiktar;
        DocumentPanel docDonemIciSarf;
        DocumentPanel docGiderlerinKalemlereDagilimi;
        DocumentPanel docAylikEkim;
        DocumentPanel docAylikFideMaliyet;
        DocumentPanel docAylikHammaddeMaliyet;
        DocumentPanel docAylikHammaddeMiktarBalans;
        DocumentPanel docAylikMaliyetHesap;

        DocumentPanel docAylikMaliyetHesapKontrol;
        DocumentPanel docIcmalRaporu;
        DocumentPanel docKategoriBazliTutarDengesi;
        DocumentPanel docUretimMaliyetiBirimAnalizi;
        DocumentPanel docAylikYarimamulDuzeltme;
        DocumentPanel docHammddeSarfRaporu;
        DocumentPanel docEnvanterGirisCikisRaporu;
        DocumentPanel docSatisRaporu;
        DocumentPanel docDonemSonu;
        DocumentPanel docGunlukKontrol;
        DocumentPanel docDetayIcmalRaporu;
        public MainWindow()
        { 
            CultureInfo ci = new CultureInfo("tr");
            Thread.CurrentThread.CurrentCulture = ci;
            Thread.CurrentThread.CurrentUICulture = ci;
            InitializeComponent();
        }

 
        
        public void FormAc()
        { 
             
            RibbonMain.IsEnabled = true;
            LayoutMenu.IsEnabled = true;

        }

         

        private void pencerehazirla()
        {
            docpanelislem = new DocumentPanel() { Caption = "Maliyet Dönemleri" };
            docpanelisorgu = new DocumentPanel() { Caption = "Maliyet Rapor" };
            docUniteListe = new DocumentPanel() { Caption = "Ünite Listesi" };
            docSafhaListe = new DocumentPanel() { Caption = "Operasyon Tanımları" };
            docRotaListe = new DocumentPanel() { Caption = "Rota Tanımları" };
            docReceteListe = new DocumentPanel() { Caption = "Reçete" };
            docUniteKaynakListe = new DocumentPanel() { Caption = "Kaynak-Hedef Ünite" };
            docUniteVeriListe = new DocumentPanel() { Caption = "Ünite Veri Girişi" };
            docUniteKalem = new DocumentPanel() { Caption = "Ünite Kalem" };
            docUniteDepo = new DocumentPanel() { Caption = "Ünite Depo Girişi" };
            docPivot = new DocumentPanel() { Caption = "Özet Tablo" };
            docGiderAnaUniteDagitim = new DocumentPanel() { Caption = "Giderlerin Ana Ünitelere Dağıtımı" };
            docFideMaliyet = new DocumentPanel() { Caption = "Fide Maliyet" };
            docBaglantisizUniteler = new DocumentPanel() { Caption = "Veri Girişi Yapılmayan Üniteler" };
            docHammddeSarfRaporu = new DocumentPanel() { Caption = "Hammadde Üretime Sarf Raporu" };
            docUniteKatsayi = new DocumentPanel() { Caption = "Ünite Katsayı Girişi" };
            docAnaUniteAtananDonemselMiktar = new DocumentPanel() { Caption = "Ana Ünite Atanan Dönemsel Miktar" };
            docDonemIciSarf  = new DocumentPanel() { Caption = "Dönem İçi Sarflar" };
            docGiderlerinKalemlereDagilimi = new DocumentPanel() { Caption = "Ünite Giderlerinin Kalemlere Dağılımı" };
            docAylikEkim = new DocumentPanel() { Caption = "Aylık Ekim Dağılımı" };
            docAylikFideMaliyet = new DocumentPanel() { Caption = "Aylık Fide Maliyet" };
            docAylikHammaddeMaliyet = new DocumentPanel() { Caption = "Aylık Hammadde Maliyet" };
            docDurusRaporu = new DocumentPanel() { Caption = "Duruş Raporu" };
            docAylikHammaddeMiktarBalans = new DocumentPanel() { Caption = "Aylık Hammadde Miktar Balansı" };
            docEnvanterGirisCikisRaporu = new DocumentPanel() { Caption = "Envanter Giriş Çıkış Raporu" };
            docAylikMaliyetHesap = new DocumentPanel() { Caption = "Aylık Maliyet Hesaplama" }; 
            docAylikMaliyetHesapKontrol = new DocumentPanel() { Caption = "Aylık Maliyet Hesaplama Kontrol" }; 
            docIcmalRaporu = new DocumentPanel() { Caption = "İcmal Raporu" };
            docDetayIcmalRaporu = new DocumentPanel() { Caption = "Detaylı İcmal Raporu" };
            docKategoriBazliTutarDengesi = new DocumentPanel() { Caption = "Kategori Bazlı Tutar Dengesi" };
            docUretimMaliyetiBirimAnalizi = new DocumentPanel() { Caption = "Üretim Maliyeti Birim Analizi" };
            docAylikYarimamulDuzeltme = new DocumentPanel() { Caption = "Aylık Yarımamul Düzeltme" }; 
            docSatisRaporu = new DocumentPanel() { Caption = "Satılan / Üretilen Mamul Maliyet Raporu" };
            docDonemSonu = new DocumentPanel() { Caption = "Dönem Sonu Maliyet Raporu" };
            docGunlukKontrol = new DocumentPanel() { Caption = "Kontrol Raporları" };
        }
        private void DXRibbonWindow_Loaded(object sender, RoutedEventArgs e)
        {
 
            pencerehazirla();
 
        }
  
 
 
 
  


        private void combotheme_Loaded_1(object sender, RoutedEventArgs e)
        {
            ((ComboBoxEdit)sender).Items.Clear();
            ((ComboBoxEdit)sender).Items.Add("DXStyle");
            ((ComboBoxEdit)sender).Items.Add("DeepBlue");
            ((ComboBoxEdit)sender).Items.Add("LightGray");
            ((ComboBoxEdit)sender).Items.Add("MetropolisDark");
            ((ComboBoxEdit)sender).Items.Add("MetropolisLight");
            ((ComboBoxEdit)sender).Items.Add("Office2007Black");
            ((ComboBoxEdit)sender).Items.Add("Office2007Blue");
            ((ComboBoxEdit)sender).Items.Add("Office2007Silver");
            ((ComboBoxEdit)sender).Items.Add("Office2010Black");
            ((ComboBoxEdit)sender).Items.Add("Seven");
            ((ComboBoxEdit)sender).Items.Add("VS2010");
        }

        

        private void barcheckdate_EditValueChanged(object sender, RoutedEventArgs e)
        {

       
           
 
            


        }

        private void NavBarItem_Click_2(object sender, EventArgs e)
        {

            if ((docpanelislem.Content != null))
            {
                dockLayoutManager.DockController.Restore(docpanelislem);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docpanelislem);
            }
            else
            {
                docpanelislem.Content = new MaliyetDonemleri();
                mdiContainer.Items.Add(docpanelislem);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docpanelislem);

            }
        }

        private void NavBarItem_Click_3(object sender, EventArgs e)
        {
            if ((docpanelisorgu.Content != null))
            {
                dockLayoutManager.DockController.Restore(docpanelisorgu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docpanelisorgu);
            }
            else
            {
                docpanelisorgu.Content = new MaliyetSorgu();
                mdiContainer.Items.Add(docpanelisorgu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docpanelisorgu);

            }

        }

         
        private void BarItemFaaliyet_Click(object sender, EventArgs e)
        {

        }

        private void BarItemAltFaaliyet_Click(object sender, EventArgs e)
        {

        }

        private void BarItemUrunGrup_Click(object sender, EventArgs e)
        {

        }

        private void BarItemUnite_Click(object sender, EventArgs e)
        {
            if ((docUniteListe.Content != null))
            {
                dockLayoutManager.DockController.Restore(docUniteListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteListe);
            }
            else
            {
                docUniteListe.Content = new UniteListe();
                mdiContainer.Items.Add(docUniteListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteListe);

            }
        }

        private void BarItemAltUnite_Click(object sender, EventArgs e)
        {

        }

        private void BarItemDegiskenTip_Click(object sender, EventArgs e)
        {

        }

        private void BarItemSabitTip_Click(object sender, EventArgs e)
        {

        }

        private void BarItemDepo_Click(object sender, EventArgs e)
        {

        }

        private void BarItemKalem_Click(object sender, EventArgs e)
        {

            if ((docReceteListe.Content != null))
            {
                dockLayoutManager.DockController.Restore(docReceteListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docReceteListe);
            }
            else
            {
                docReceteListe.Content = new ReceteListe();
                mdiContainer.Items.Add(docReceteListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docReceteListe);

            } 
        }

        private void BarItemSafha_Click(object sender, EventArgs e)
        {
            if ((docSafhaListe.Content != null))
            {
                dockLayoutManager.DockController.Restore(docSafhaListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docSafhaListe);
            }
            else
            {
                docSafhaListe.Content = new  OperasyonListe();
                mdiContainer.Items.Add(docSafhaListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docSafhaListe);

            } 
        }

        private void BarItemKalemSafha_Click(object sender, EventArgs e)
        {

        }

        private void BarItemUniteTip_Click(object sender, EventArgs e)
        {
        
   
        }

        private void BarItemRota_Click(object sender, EventArgs e)
        {
            if ((docRotaListe.Content != null))
            {
                dockLayoutManager.DockController.Restore(docRotaListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docRotaListe);
            }
            else
            {
                docRotaListe.Content = new RotaListe();
                mdiContainer.Items.Add(docRotaListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docRotaListe);

            } 
        }

        private void BarItemHedefKaynak_Click(object sender, EventArgs e)
        {
            if ((docUniteKaynakListe.Content != null))
            {
                dockLayoutManager.DockController.Restore(docUniteKaynakListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteKaynakListe);
            }
            else
            {
                docUniteKaynakListe.Content = new UniteKaynakListe();
                mdiContainer.Items.Add(docUniteKaynakListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteKaynakListe);

            } 
        }

        private void BarItemUniteVeri_Click(object sender, EventArgs e)
        {
            if ((docUniteVeriListe.Content != null))
            {
                dockLayoutManager.DockController.Restore(docUniteVeriListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteVeriListe);
            }
            else
            {
                docUniteVeriListe.Content = new UniteVeriListe();
                mdiContainer.Items.Add(docUniteVeriListe);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteVeriListe);

            } 
                
        }
        private void BarItemUniteKalem_Click(object sender, EventArgs e)
        {
            if ((docUniteKalem.Content != null))
            {
                dockLayoutManager.DockController.Restore(docUniteKalem);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteKalem);
            }
            else
            {
                docUniteKalem.Content = new UniteKalemListe();
                mdiContainer.Items.Add(docUniteKalem);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteKalem);

            }

        }

        private void BarItemUniteDepo_Click(object sender, EventArgs e)
        {
            if ((docUniteDepo.Content != null))
            {
                dockLayoutManager.DockController.Restore(docUniteDepo);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteDepo);
            }
            else
            {
                docUniteDepo.Content = new UniteDepoListe();
                mdiContainer.Items.Add(docUniteDepo);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteDepo);

            }
        }

        private void NavBarItem_Click_Ozet(object sender, EventArgs e)
        {
            if ((docPivot.Content != null))
            {
                dockLayoutManager.DockController.Restore(docPivot);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docPivot);
            }
            else
            {
                docPivot.Content = new Pivot();
                mdiContainer.Items.Add(docPivot);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docPivot);

            }
        }

        private void NavBarItem_Click_Maliyet(object sender, EventArgs e)
        {
            if ((docGiderAnaUniteDagitim.Content != null))
            {
                dockLayoutManager.DockController.Restore(docGiderAnaUniteDagitim);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docGiderAnaUniteDagitim);
            }
            else
            {
                docGiderAnaUniteDagitim.Content = new GiderAnaUniteDagitim();
                mdiContainer.Items.Add(docGiderAnaUniteDagitim);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docGiderAnaUniteDagitim);

            }       
        }

        private void NavBarItem_Click_FideMaliyet(object sender, EventArgs e)
        {
            if ((docFideMaliyet.Content != null))
            {
                dockLayoutManager.DockController.Restore(docFideMaliyet);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docFideMaliyet);
            }
            else
            {
                docFideMaliyet.Content = new FideMaliyetSorgu();
                mdiContainer.Items.Add(docFideMaliyet);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docFideMaliyet);

            } 
        }

        private void NavBarItem_Click(object sender, EventArgs e)
        {
            if ((docBaglantisizUniteler.Content != null))
            {
                dockLayoutManager.DockController.Restore(docBaglantisizUniteler);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docBaglantisizUniteler);
            }
            else
            {
                docBaglantisizUniteler.Content = new BaglantisizUniteler();
                mdiContainer.Items.Add(docBaglantisizUniteler);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docBaglantisizUniteler);

            } 
        }

        private void BarItemUniteKatsayi_Click(object sender, EventArgs e)
        {
            if ((docUniteKatsayi.Content != null))
            {
                dockLayoutManager.DockController.Restore(docUniteKatsayi);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteKatsayi);
            }
            else
            {
                docUniteKatsayi.Content = new UniteKatsayiListe();
                mdiContainer.Items.Add(docUniteKatsayi);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUniteKatsayi);

            } 
        }

        private void NavBarItem_Click_5(object sender, EventArgs e)
        {
            if ((docAnaUniteAtananDonemselMiktar.Content != null))
            {
                dockLayoutManager.DockController.Restore(docAnaUniteAtananDonemselMiktar);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAnaUniteAtananDonemselMiktar);
            }
            else
            {
                docAnaUniteAtananDonemselMiktar.Content = new  AnaUniteAtananDonemselMiktar();
                mdiContainer.Items.Add(docAnaUniteAtananDonemselMiktar);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAnaUniteAtananDonemselMiktar);

            } 
                        
        }

        private void NavBarItem_Click_DonemIcıSarf(object sender, EventArgs e)
        {
            if ((docDonemIciSarf.Content != null))
            {
                dockLayoutManager.DockController.Restore(docDonemIciSarf);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docDonemIciSarf);
            }
            else
            {
                docDonemIciSarf.Content = new DonemIciSarflar();
                mdiContainer.Items.Add(docDonemIciSarf);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docDonemIciSarf);

            } 
        }


        private void NavBarItem_Click_UniteGiderKalemDagilim(object sender, EventArgs e)
        {
            if ((docGiderlerinKalemlereDagilimi.Content != null))
            {
                dockLayoutManager.DockController.Restore(docGiderlerinKalemlereDagilimi);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docGiderlerinKalemlereDagilimi);
            }
            else
            {
                docGiderlerinKalemlereDagilimi.Content = new GiderlerinKalemlereDagilimi();
                mdiContainer.Items.Add(docGiderlerinKalemlereDagilimi);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docGiderlerinKalemlereDagilimi);

            }
        }

        private void NavBarItem_Click_AylikEkimRapor(object sender, EventArgs e)
        {
            if ((docAylikEkim.Content != null))
            {
                dockLayoutManager.DockController.Restore(docAylikEkim);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikEkim);
            }
            else
            {
                docAylikEkim.Content = new AylikEkimRaporu();
                mdiContainer.Items.Add(docAylikEkim);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikEkim);

            } 
        }

        private void NavBarItem_Click_FideMaliyetRapor(object sender, EventArgs e)
        {
            if ((docAylikFideMaliyet.Content != null))
            {
                dockLayoutManager.DockController.Restore(docAylikFideMaliyet);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikFideMaliyet);
            }
            else
            {
                docAylikFideMaliyet.Content = new AylikFideMaliyetRaporu();
                mdiContainer.Items.Add(docAylikFideMaliyet);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikFideMaliyet);

            } 
        }

        private void NavBarItem_Click_HammaddeMaliyetRapor(object sender, EventArgs e)
        {
            if ((docAylikHammaddeMaliyet.Content != null))
            {
                dockLayoutManager.DockController.Restore(docAylikHammaddeMaliyet);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikHammaddeMaliyet);
            }
            else
            {
                docAylikHammaddeMaliyet.Content = new AylikHammaddeMaliyetRaporu();
                mdiContainer.Items.Add(docAylikHammaddeMaliyet);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikHammaddeMaliyet);

            } 
        }

        private void NavBarItem_Click_HammaddeMiktarBalansRapor(object sender, EventArgs e)
        {

            if ((docAylikHammaddeMiktarBalans.Content != null))
            {
                dockLayoutManager.DockController.Restore(docAylikHammaddeMiktarBalans);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikHammaddeMiktarBalans);
            }
            else
            {
                docAylikHammaddeMiktarBalans.Content = new AylikHammaddeMiktarBalansi();
                mdiContainer.Items.Add(docAylikHammaddeMiktarBalans);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikHammaddeMiktarBalans);

            } 
        }

        private void NavBarItem_Click_MaliyetCalistirma(object sender, EventArgs e)
        {
            if ((docAylikMaliyetHesap.Content != null))
            {
                dockLayoutManager.DockController.Restore(docAylikMaliyetHesap);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikMaliyetHesap);
            }
            else
            {
                docAylikMaliyetHesap.Content = new AylikMaliyetHesaplama();
                mdiContainer.Items.Add(docAylikMaliyetHesap);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikMaliyetHesap);

            }    
        }

        private void BarItemMaliyetHesap_Click(object sender, EventArgs e)
        {
            if ((docAylikMaliyetHesapKontrol.Content != null))
            {
                dockLayoutManager.DockController.Restore(docAylikMaliyetHesapKontrol);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikMaliyetHesapKontrol);
            }
            else
            {
                docAylikMaliyetHesapKontrol.Content = new AylikMaliyetHesapKontrol();
                mdiContainer.Items.Add(docAylikMaliyetHesapKontrol);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikMaliyetHesapKontrol); 
            }  
        }

        private void BarItemIcmalRapor_Click(object sender, EventArgs e)
        {
            if ((docIcmalRaporu.Content != null))
            {
                dockLayoutManager.DockController.Restore(docIcmalRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docIcmalRaporu);
            }
            else
            {
                docIcmalRaporu.Content = new IcmalRaporu();
                mdiContainer.Items.Add(docIcmalRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docIcmalRaporu);

            }  
        }

        private void NavBarItemKategoriTutar_Click(object sender, EventArgs e)
        { 
            if ((docKategoriBazliTutarDengesi.Content != null))
            {
                dockLayoutManager.DockController.Restore(docKategoriBazliTutarDengesi);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docKategoriBazliTutarDengesi);
            }
            else
            {
                docKategoriBazliTutarDengesi.Content = new  KategoriBazliTutarDengesi();
                mdiContainer.Items.Add(docKategoriBazliTutarDengesi);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docKategoriBazliTutarDengesi);

            } 

        }

        private void NavBarItemKategoribirimAnaliz_Click(object sender, EventArgs e)
        {
            if ((docUretimMaliyetiBirimAnalizi.Content != null))
            {
                dockLayoutManager.DockController.Restore(docUretimMaliyetiBirimAnalizi);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUretimMaliyetiBirimAnalizi);
            }
            else
            {
                docUretimMaliyetiBirimAnalizi.Content = new UretimMaliyetiBirimAnalizi();
                mdiContainer.Items.Add(docUretimMaliyetiBirimAnalizi);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docUretimMaliyetiBirimAnalizi);

            } 
        }

        private void BarItemDezenfekteRapor_Click(object sender, EventArgs e)
        {
                        
        }

        private void BarItemDezenfekteTohum_Click(object sender, EventArgs e)
        {

        }

        private void BarItemMiktarGiris_Click(object sender, EventArgs e)
        {

        }

        private void BarItemUniteDurus_Click(object sender, EventArgs e)
        {
            if ((docDurusRaporu.Content != null))
            {
                dockLayoutManager.DockController.Restore(docDurusRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docDurusRaporu);
            }
            else
            {
                docDurusRaporu.Content = new DurusRaporu();
                mdiContainer.Items.Add(docDurusRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docDurusRaporu);

            }

        }

        private void BarItemUniteEnvanter_Click(object sender, EventArgs e)
        {
            if ((docEnvanterGirisCikisRaporu.Content != null))
            {
                dockLayoutManager.DockController.Restore(docEnvanterGirisCikisRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docEnvanterGirisCikisRaporu);
            }
            else
            {
                docEnvanterGirisCikisRaporu.Content = new EnvanterGirisCikisRaporu();
                mdiContainer.Items.Add(docEnvanterGirisCikisRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docEnvanterGirisCikisRaporu);

            }
            
        }

        private void BarItemYarimamul_Click(object sender, EventArgs e)
        {
            if ((docUretimMaliyetiBirimAnalizi.Content != null))
            {
                dockLayoutManager.DockController.Restore(docAylikYarimamulDuzeltme);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikYarimamulDuzeltme);
            }
            else
            {
                docAylikYarimamulDuzeltme.Content = new AylıkEkimDüzeltme();
                mdiContainer.Items.Add(docAylikYarimamulDuzeltme);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docAylikYarimamulDuzeltme);

            } 
        }

        private void BarItemSarfRaporu_Click(object sender, EventArgs e)
        {
            if ((docHammddeSarfRaporu.Content != null))
            {
                dockLayoutManager.DockController.Restore(docHammddeSarfRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docHammddeSarfRaporu);
            }
            else
            {
                docHammddeSarfRaporu.Content = new HammaddeUretimeSarf();
                mdiContainer.Items.Add(docHammddeSarfRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docHammddeSarfRaporu);

            }   
            
             
        }

        private void BarItemSatisMaliyet_Click(object sender, EventArgs e)
        {
            if ((docSatisRaporu.Content != null))
            {
                dockLayoutManager.DockController.Restore(docSatisRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docSatisRaporu);
            }
            else
            {
                docSatisRaporu.Content = new SatisMaliyetRaporu();
                mdiContainer.Items.Add(docSatisRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docSatisRaporu);

            }


        }

        private void BarItemDonemSonuMaliyet_Click(object sender, EventArgs e)
        {
            if ((docDonemSonu.Content != null))
            {
                dockLayoutManager.DockController.Restore(docDonemSonu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docDonemSonu);
            }
            else
            {
                docDonemSonu.Content = new DonemSonuMaliyetRaporu();
                mdiContainer.Items.Add(docDonemSonu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docDonemSonu);

            }

        }

        private void NavBarItem_Click_GunlukKontrol(object sender, EventArgs e)
        {
            if ((docGunlukKontrol.Content != null))
            {
                dockLayoutManager.DockController.Restore(docGunlukKontrol);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docGunlukKontrol);
            }
            else
            {
                docGunlukKontrol.Content = new GunlukKontrolRaporu();
                mdiContainer.Items.Add(docGunlukKontrol);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docGunlukKontrol);

            }
        }

        private void BarItemIcmalRaporDetay_Click(object sender, EventArgs e)
        {
            if ((docDetayIcmalRaporu.Content != null))
            {
                dockLayoutManager.DockController.Restore(docDetayIcmalRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docDetayIcmalRaporu);
            }
            else
            {
                docDetayIcmalRaporu.Content = new IcmalRaporuDetay();
                mdiContainer.Items.Add(docDetayIcmalRaporu);
                mdiContainer.SelectedTabIndex = mdiContainer.Items.IndexOf(docDetayIcmalRaporu);

            }
        }
    }


}
