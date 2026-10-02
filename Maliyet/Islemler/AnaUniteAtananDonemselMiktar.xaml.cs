using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Docking;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;


namespace Maliyet
{
    /// <summary>
    /// Interaction logic for frmDagitimHazirlik.xaml
    /// </summary>
    public partial class AnaUniteAtananDonemselMiktar : BarManager
    {
        bool init = false;
        DataTable dtOranListe = new DataTable();
        DataTable dtUniteGider = new DataTable();
        SqlCommand cmdInsert = new SqlCommand();
        DataTable dtSonuc ;
        DataTable dtPeriod;
        string donem = "";
        IslemAkisYonetici islemAkisi;
        public AnaUniteAtananDonemselMiktar()
        {
            InitializeComponent();
            islemAkisi = new IslemAkisYonetici(
                txtAtamaIslemBaslik,
                txtAtamaIslemAdim,
                txtAtamaIslemAciklama,
                txtAtamaIslemSayac,
                progressAtamaIslem,
                dt => gridAtamaIslemAkisi.ItemsSource = dt);
        }

        private static List<IslemAkisAdimi> AtamaAkisAdimlariniGetir()
        {
            return new List<IslemAkisAdimi>
            {
                new IslemAkisAdimi("atama_donem", "Dönem kontrolü", "Seçilen dönemin başlangıç ve bitiş tarihleri doğrulanır."),
                new IslemAkisAdimi("atama_olustur", "Ana ünite miktarlarını oluşturma", "Fitap üretimi, dönem başı stok ve satınalma miktarları ürün ve ana ünite bazında birleştirilir."),
                new IslemAkisAdimi("atama_yukle", "Atama sonuçlarını yükleme", "Oluşturulan dönemsel atama tablosu ekrana getirilir."),
                new IslemAkisAdimi("atama_kontrol", "Atama toplamını kontrol etme", "Kayıt sayısı ve atanan toplam miktar hesaplanarak sonuç doğrulanır.")
            };
        }

        private void AtamaAkisSekmesiniAc()
        {
            int index = tabView.Items.IndexOf(pnlAtamaIslemAkisi);
            if (index >= 0)
            {
                tabView.SelectedTabIndex = index;
            }
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!init)
            {
                init = true;
                PeriodDoldur();
               // SorguDoldur();
                //ComboDoldur();
                
            }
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

            if (tabView.SelectedItem.Name == pnlAtamaIslemAkisi.Name)
            {
                tableViewAtamaIslemAkisi.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
            }
            else if (tabView.SelectedItem.Name == pnlUniteDonemselMiktar.Name)
            {
                tableViewUniteGiderleri.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
            }
            else
            {
                pivotControlUniteGider.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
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
                if (tabView.SelectedItem.Name == pnlOzetUniteGider.Name)
                {
                    pivotControlUniteGider.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlAtamaIslemAkisi.Name)
                {
                    tableViewAtamaIslemAkisi.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlUniteDonemselMiktar.Name)
                {
                    tableViewUniteGiderleri.ExportToXls(dlg.FileName + ".xls");
                }

                DXMessageBox.Show("Aktarım Tamamlandı", "", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void btnAdd_Click(object sender, ItemClickEventArgs e)
        {
            
        }

       
        private  void SorguDoldur()
        {
            if (barRadioComboboxPeriod.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Period Seçiniz");
               // return;
            }
            AtananDonemselMikar();
             
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            SorguDoldur();
         
          
        }
        private void PeriodDoldur()
        {
            dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            radioComboboxPeriod.ItemsSource = dtPeriod;
            radioComboboxPeriod.DisplayMember = "KOD";
            radioComboboxPeriod.ValueMember   = "LOGICALREF";

             
        }

        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            donem = dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString()).FirstOrDefault()["KOD"].ToString();
            //SorguDoldur();   
           
        
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

        

        private void btnDagitim_Click(object sender, RoutedEventArgs e)
        {
            bool akisBasladi = false;
            try
            {
                islemAkisi.Baslat("Ana ünite dönemsel miktarları atanıyor", AtamaAkisAdimlariniGetir());
                akisBasladi = true;
                AtamaAkisSekmesiniAc();
                ribbonControlDagitimHazirlik.IsEnabled = false;
                btnDagitim.IsEnabled = false;

                islemAkisi.AdimBaslat("atama_donem");
                DataRow period = dtPeriod == null ? null : dtPeriod.AsEnumerable().FirstOrDefault(p =>
                    barRadioComboboxPeriod.EditValue != null &&
                    p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString());
                if (period == null)
                {
                    throw new InvalidOperationException("Atama için bir dönem seçiniz.");
                }
                islemAkisi.AdimTamamla(period["KOD"].ToString() + " dönemi seçildi.");

                islemAkisi.AdimBaslat("atama_olustur");
                Command.ReturnObject(Sqltext.AnaUniteAtananInsert(period["KOD"].ToString(), Convert.ToInt32(period["LOGICALREF"])));
                islemAkisi.AdimTamamla("Üretim, stok ve satınalma miktarları ana ünitelere bağlandı.");

                islemAkisi.AdimBaslat("atama_yukle");
                donem = period["KOD"].ToString();
                AtananDonemselMikar();
                DataTable sonuc = gridControlAtananDonemselMikar.ItemsSource as DataTable;
                if (sonuc == null || !sonuc.Columns.Contains("TOPLAM"))
                {
                    throw new InvalidOperationException("Atama sonuç tablosu yüklenemedi.");
                }
                int kayitSayisi = sonuc == null ? 0 : sonuc.Rows.Count;
                islemAkisi.AdimTamamla(kayitSayisi.ToString("N0") + " atama kaydı ekrana yüklendi.");

                islemAkisi.AdimBaslat("atama_kontrol");
                decimal toplam = 0;
                if (sonuc != null && sonuc.Columns.Contains("TOPLAM"))
                {
                    foreach (DataRow row in sonuc.Rows)
                    {
                        decimal miktar;
                        if (row["TOPLAM"] != DBNull.Value && Decimal.TryParse(row["TOPLAM"].ToString(), out miktar))
                        {
                            toplam += miktar;
                        }
                    }
                }
                islemAkisi.AdimTamamla("Atanan toplam miktar: " + toplam.ToString("N2"));
                islemAkisi.Tamamla("Ana ünite ataması tamamlandı");
            }
            catch(Exception ex)
            {
                if (akisBasladi)
                {
                    islemAkisi.Hata(ex);
                }
                MessageBox.Show(ex.Message);
            }
            finally
            {
                ribbonControlDagitimHazirlik.IsEnabled = true;
                btnDagitim.IsEnabled = true;
            }
        }

         
        private void cmbItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbItem.SelectedIndex >= 0)
            {
                ComboBoxItem comboitem = ((ComboBoxItem)cmbItem.SelectedItem);
                int i =Convert.ToInt32(comboitem.Tag);
               if (i==0)
               {
                 //gridControlUniteGiderleri.ItemsSource =   Command.ReturnDTable(sqltext.UniteGiderListe("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Unite Liste");
               }
               else
               {
                  // gridControlUniteGiderleri.ItemsSource = Command.ReturnDTable(sqltext.UniteGiderListeGeciciListe(donem, Convert.ToInt32(comboitem.Tag)), "Unite Liste Gecici"); 
               }
            }
        }
        private void AtananDonemselMikar()
        {
            
            if (donem!="")
            {
                //gridControlAtananDonemselMikar.ItemsSource = Command.ReturnDTable(sqltext.AnaUniteAtananSelect(donem,Convert.ToInt32( barRadioComboboxPeriod.EditValue)), "Ana Unite Atanan Donemsel");
                
                var period =  dtPeriod.AsEnumerable().Where(p=> Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32( barRadioComboboxPeriod.EditValue)).FirstOrDefault();

                gridControlAtananDonemselMikar.ItemsSource = Command.ReturnDTable(Sqltext.AnaUniteAtananSelect(period["KOD"].ToString(), Convert.ToInt32(period["LOGICALREF"])), "Ana Unite Atanan Donemsel");
          
            
            }
        }
        private void pnlOzetUniteGider_Loaded(object sender, RoutedEventArgs e)
        {
            
            //pnlOzetUniteGiderDoldur();
        }
    

    }
}
