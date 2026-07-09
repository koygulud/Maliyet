using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using Maliyet.Raporlar;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows;


namespace Maliyet
{
    /// <summary>
    /// Interaction logic for frmDagitimHazirlik.xaml
    /// </summary>
    public partial class SatisMaliyetRaporu : BarManager
    {
        bool init = false;
        public SatisMaliyetRaporu()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!init)
            {
                init = true;
               PeriodDoldur();
                VersiyonDoldur();  
            }
        }
          
        private void btnPrint_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (tabView.SelectedItem.Name == pnlSatinAlma.Name)
            {
                tableViewHeader.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
            } 
        }

        private void btnExcel_Click_1(object sender, ItemClickEventArgs e)
        {
            var dlg = new SaveFileDialog();
            //dlg.Filter = "*.xls";
            var result = dlg.ShowDialog();  
            if (result == true)
            { 
                if (tabView.SelectedItem.Name == pnlSatinAlma.Name)
                {
                    tableViewHeader.ExportToXls(dlg.FileName + ".xls");
                }
              
                DXMessageBox.Show("Aktarım Tamamlandı", "", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void btnAdd_Click(object sender, ItemClickEventArgs e)
        {
            
        } 
        private  void SorguDoldur()
        {


            DataTable dtPeriod = new DataTable();
            DataTable dt = new DataTable();
            DataTable dtMain = new DataTable();
            string strquerycombined = "";
            string raportiphammedde = "";
            string strquerybase = "";
            string raportipyarimamul = "";
            string strunionsuffix = "";
            
            if (barRadioComboboxPeriod.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Period Seçiniz");
                return;
            }
            if (barRadioComboboxVersiyon.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Versiyon Seçiniz");
                return;
            }
            if (barRadioComboboxRaporTip.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Rapor Tipi Seçiniz");
                return;
            }
            //if (barRadioComboboxRaporlamaTip.EditValue == null)
            //{
            //    DXMessageBox.Show("Lütfen Raporlama Tipi Seçiniz");
            //    return;
            //}
            string strunionprefix =
                    "SELECT  '" + barRadioComboboxPeriod.EditValue.ToString() + "/" + barRadioComboboxPeriod2.EditValue.ToString() + "' AS[DÖNEM],[ÜRÜN ADI],FITAP_H.DBO.F([ÜRÜN KODU]) AS FİDETİP,FITAP_H.DBO.T_F([ÜRÜN KODU],'') AS TOHUM,[ÜRÜN KODU],[ÜRÜN GRUBU],LOTNO,EKIMNO, İŞYERİ, ROUND(Sum(SATISMIKTAR) ,2)  AS SATISMIKTAR, ROUND(  Sum(SATISTUTAR), 2)      AS SATISTUTAR, ROUND( Sum(SATISTUTAR) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS SATISBIRIMMALIYET, ROUND( Sum([D010 Tohum]) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS TOHUMSATISBIRIMMALIYET,  ROUND( Sum(SATISTUTAR-[D010 Tohum]) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS YETISTIRMESATISBIRIMMALIYET,  ROUND( Sum([S100] + [D100] ) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS ISCILIKBIRIMMALIYET,    ROUND( Sum(SATISTUTAR-[D010 Tohum]- ([S100] + [D100] )) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS OPERASYONBIRIMMALIYET, Sum(D010)     AS D010,  Sum([D010 Tohum])     AS [D010 Tohum],   \r\n" +
                    "Sum(D012)     AS [D012] , \r\n" +
                    "Sum(D013)     AS [D013], \r\n" +
                    "Sum([D100])     AS [D100 - değişken işçilik], \r\n" +
                    "Sum([D200])     AS [D200 - değişken elektrik], \r\n" +
                    "Sum([D300])     AS [D300 - değişken yakıt], \r\n" +
                    "Sum([D610])     AS [D610 - değişken personel diğer], \r\n" +
                    "Sum([D640])     AS [D640 - değişken endirekt malz.], \r\n" +
                    "Sum([S100])     AS [S100 - sabit işçilik], \r\n" +
                    "Sum([S200])     AS [S200 - sabit elektrik], \r\n" +
                    "Sum([S300])     AS [S300 - sabit yakıt], \r\n" +
                    "Sum([S400])     AS [S400 - sabit diğer], \r\n" +
                    "Sum([S500])     AS [S500 - sabit bakım - onarım], \r\n" +
                    "Sum([S600])     AS [S600 - sabit amortisman], \r\n" +
                    "Sum([S610])     AS [S610 - sabit personel diğer], \r\n" +
                    "Sum([S620])     AS [S620 - sabit sigortalar] \r\n" +
                    "FROM \r\n" +
                    "(  \r\n";
            dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(" AND   TARIH1  >= (SELECT IC1.TARIH1 FROM  ML_"+Sqltext.firmno+"_PERIOD IC1 WHERE KOD ='" + barRadioComboboxPeriod.EditValue.ToString() + "' ) and TARIH2<=  (SELECT IC2.TARIH2 FROM  ML_"+Sqltext.firmno+"_PERIOD IC2 WHERE KOD ='" + barRadioComboboxPeriod2.EditValue.ToString() + "' ) "), "Period");
           // foreach (DataRow dr in dtPeriod.Rows)
            {
                string donem = barRadioComboboxPeriod.EditValue.ToString();
                if (barRadioComboboxRaporTip.EditValue.ToString() == "Çöp")
                {
                    raportiphammedde = "14";
                    raportipyarimamul = "514";
                }
                else if (barRadioComboboxRaporTip.EditValue.ToString() == "Satış")
                {
                    raportiphammedde = "7";
                    raportipyarimamul = "507";

                    colMIKTAR.Header = "SATILAN MAMÜL MİKTARI";
                    colTUTAR.Header = "SATILAN MAMÜL MALİYET TUTARI";
                    colBIRIMMALIYET.Header = "SATILAN MAMÜL BİRİM MALİYETİ";
                    colTOHUMBIRIMMALIYET.Header = "SATILAN MAMÜLÜN TOHUM BİRİM MALİYETİ";
                    colYETISTIRMEBIRIMMALIYET.Header = "SATILAN MAMÜL YETİŞTİRME BİRİM MALİYET";

                }
                else if (barRadioComboboxRaporTip.EditValue.ToString() == "Çimlenme Kaybı")
                {
                    raportiphammedde = "11";
                    raportipyarimamul = "511";
                }
                else if (barRadioComboboxRaporTip.EditValue.ToString() == "Üretim")
                {
                    colMIKTAR.Header = "ÜRETİLEN MAMUL MİKTARI";
                    colTUTAR.Header = "ÜRETİLEN MAMUL MALİYET TUTARI";
                    colBIRIMMALIYET.Header = "ÜRETİLEN MAMÜL BİRİM MALİYETİ";
                    colTOHUMBIRIMMALIYET.Header = "ÜRETİLEN MAMÜL TOHUM BİRİM MALİYETİ";
                    colYETISTIRMEBIRIMMALIYET.Header = "ÜRETİLEN MAMÜL YETİŞTİRME BİRİM MALİYETİ";

                    raportiphammedde = "0,12,13";
                    raportipyarimamul = "-1,500,512,513";
                }
                
                if (barRadioComboboxRaporTip.EditValue.ToString() == "Satış & Çimlenme Kaybı")
                {

                    string strquery = 
                    "SELECT  '" + donem + "' AS[DÖNEM],[ÜRÜN ADI],FITAP_H.DBO.F([ÜRÜN KODU]) AS FİDETİP,FITAP_H.DBO.T_F([ÜRÜN KODU],'') AS TOHUM,[ÜRÜN KODU],[ÜRÜN GRUBU],LOTNO,EKIMNO, İŞYERİ, ROUND(Sum(SATISMIKTAR) ,2)  AS SATISMIKTAR, ROUND(  Sum(SATISTUTAR), 2)      AS SATISTUTAR, ROUND( Sum(SATISTUTAR) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS SATISBIRIMMALIYET, ROUND( Sum([D010 Tohum]) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS TOHUMSATISBIRIMMALIYET,  ROUND( Sum(SATISTUTAR-[D010 Tohum]) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS YETISTIRMESATISBIRIMMALIYET,  ROUND( Sum([S100] + [D100] ) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS ISCILIKBIRIMMALIYET,    ROUND( Sum(SATISTUTAR-[D010 Tohum]- ([S100] + [D100] )) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS OPERASYONBIRIMMALIYET, Sum(D010)     AS D010,  Sum([D010 Tohum])     AS [D010 Tohum],   \r\n" +
                    "Sum(D012)     AS [D012] , \r\n" +
                    "Sum(D013)     AS [D013], \r\n" +
                    "Sum([D100])     AS [D100 - değişken işçilik], \r\n" +
                    "Sum([D200])     AS [D200 - değişken elektrik], \r\n" +
                    "Sum([D300])     AS [D300 - değişken yakıt], \r\n" +
                    "Sum([D610])     AS [D610 - değişken personel diğer], \r\n" +
                    "Sum([D640])     AS [D640 - değişken endirekt malz.], \r\n" +
                    "Sum([S100])     AS [S100 - sabit işçilik], \r\n" +
                    "Sum([S200])     AS [S200 - sabit elektrik], \r\n" +
                    "Sum([S300])     AS [S300 - sabit yakıt], \r\n" +
                    "Sum([S400])     AS [S400 - sabit diğer], \r\n" +
                    "Sum([S500])     AS [S500 - sabit bakım - onarım], \r\n" +
                    "Sum([S600])     AS [S600 - sabit amortisman], \r\n" +
                    "Sum([S610])     AS [S610 - sabit personel diğer], \r\n" +
                    "Sum([S620])     AS [S620 - sabit sigortalar] \r\n" +
                    "FROM \r\n" +
                    "(  \r\n";

                    raportiphammedde = "7";
                    raportipyarimamul = "507";
                    strquery = strquery + Sqltext.SatisMaliyetiRaporu("", donem, barRadioComboboxVersiyon.EditValue.ToString(), raportiphammedde, raportipyarimamul);
                    strquery = strquery + " UNION ALL ";
                    raportiphammedde = "11";
                    raportipyarimamul = "511";
                    strquery = strquery + Sqltext.SatisMaliyetiRaporu("", donem, barRadioComboboxVersiyon.EditValue.ToString(), raportiphammedde, raportipyarimamul);
                    strquery = strquery + " )A GROUP BY [ÜRÜN ADI],[ÜRÜN KODU],LOTNO,EKIMNO,[ÜRÜN GRUBU],İŞYERİ";
                    dt = Command.ReturnDTable(strquery, "Sorgu");
                    dtMain.Merge(dt);

                }
                else
                {
                    //if (barRadioComboboxRaporlamaTip.EditValue.ToString() == "Dönemlerin ortalaması alınacak")
                    //{

                    //    strquerybase = strquerybase + Sqltext.SatisMaliyetiRaporu("", dr["KOD"].ToString().ToString(), barRadioComboboxVersiyon.EditValue.ToString(), raportiphammedde, raportipyarimamul);
                    //    if(barRadioComboboxPeriod2.EditValue.ToString()!= dr["KOD"].ToString().ToString())
                    //    {
                    //        strquerybase = strquerybase + " UNION ALL ";
                    //    } 
                    //}
                    //else
                    {
                      
                        strunionprefix =
                    "SELECT  '" + donem  + "' AS[DÖNEM],[ÜRÜN ADI],FITAP_H.DBO.F([ÜRÜN KODU]) AS FİDETİP,FITAP_H.DBO.T_F([ÜRÜN KODU],'') AS TOHUM,[ÜRÜN KODU],[ÜRÜN GRUBU],LOTNO,EKIMNO, İŞYERİ, ROUND(Sum(SATISMIKTAR) ,2)  AS SATISMIKTAR, ROUND(  Sum(SATISTUTAR), 2)      AS SATISTUTAR, ROUND( Sum(SATISTUTAR) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS SATISBIRIMMALIYET, ROUND( Sum([D010 Tohum]) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS TOHUMSATISBIRIMMALIYET,  ROUND( Sum(SATISTUTAR-[D010 Tohum]) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS YETISTIRMESATISBIRIMMALIYET,  ROUND( Sum([S100] + [D100] ) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS ISCILIKBIRIMMALIYET,    ROUND( Sum(SATISTUTAR-[D010 Tohum]- ([S100] + [D100] )) / NULLIF(Sum(SATISMIKTAR), 0), 2) AS OPERASYONBIRIMMALIYET, Sum(D010)     AS D010,  Sum([D010 Tohum])     AS [D010 Tohum],   \r\n" +
                    "Sum(D012)     AS [D012] , \r\n" +
                    "Sum(D013)     AS [D013], \r\n" +
                    "Sum([D100])     AS [D100 - değişken işçilik], \r\n" +
                    "Sum([D200])     AS [D200 - değişken elektrik], \r\n" +
                    "Sum([D300])     AS [D300 - değişken yakıt], \r\n" +
                    "Sum([D610])     AS [D610 - değişken personel diğer], \r\n" +
                    "Sum([D640])     AS [D640 - değişken endirekt malz.], \r\n" +
                    "Sum([S100])     AS [S100 - sabit işçilik], \r\n" +
                    "Sum([S200])     AS [S200 - sabit elektrik], \r\n" +
                    "Sum([S300])     AS [S300 - sabit yakıt], \r\n" +
                    "Sum([S400])     AS [S400 - sabit diğer], \r\n" +
                    "Sum([S500])     AS [S500 - sabit bakım - onarım], \r\n" +
                    "Sum([S600])     AS [S600 - sabit amortisman], \r\n" +
                    "Sum([S610])     AS [S610 - sabit personel diğer], \r\n" +
                    "Sum([S620])     AS [S620 - sabit sigortalar] \r\n" +
                    "FROM \r\n" +
                    "(  \r\n";
                        strquerybase = Sqltext.SatisMaliyetiRaporu("", donem, barRadioComboboxVersiyon.EditValue.ToString(), raportiphammedde, raportipyarimamul);
                        strunionsuffix = " )A GROUP BY [ÜRÜN ADI],[ÜRÜN KODU],LOTNO,EKIMNO,[ÜRÜN GRUBU],İŞYERİ";
                        strquerycombined = strunionprefix + strquerybase + strunionsuffix;
                        dt = Command.ReturnDTable(strquerycombined, "SATIS");
                        dtMain.Merge(dt);
                    }
                       
                }
               // dtMain.Merge(dt); 
               
            }
            //if (barRadioComboboxRaporlamaTip.EditValue.ToString() == "Dönemlerin ortalaması alınacak")
            //{
            //    strunionsuffix = " )A GROUP BY [ÜRÜN ADI],[ÜRÜN KODU],LOTNO,EKIMNO,[ÜRÜN GRUBU],İŞYERİ";
            //    strquerycombined = strunionprefix + strquerybase + strunionsuffix;
            //    dtMain = Command.ReturnDTable(strquerycombined, "SATIS");
            //}
            gridControlHeader.ItemsSource = dtMain;
        }
      
        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            SorguDoldur();
        }
        private void PeriodDoldur()
        {

            radioComboboxPeriod.ItemsSource = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            radioComboboxPeriod.DisplayMember = "KOD";
            radioComboboxPeriod.ValueMember = "KOD";


            radioComboboxPeriod2.ItemsSource = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            radioComboboxPeriod2.DisplayMember = "KOD";
            radioComboboxPeriod2.ValueMember = "KOD";

            radioComboboxRaporTip.ItemsSource = Command.ReturnDTable(Sqltext.RaporTipListe(""), "Period");
            radioComboboxRaporTip.DisplayMember = "KOD";
            radioComboboxRaporTip.ValueMember = "KOD";

            //radioComboboxRaporlamaTip.ItemsSource = Command.ReturnDTable(Sqltext.RaporlamaTipListe(""), "Period");
            //radioComboboxRaporlamaTip.DisplayMember = "KOD";
            //radioComboboxRaporlamaTip.ValueMember = "KOD";


        }

        private void VersiyonDoldur()
        {

            radioComboboxVersiyon.ItemsSource = Command.ReturnDTable(Sqltext.VersiyonListe(""), "Versiyon");
            radioComboboxVersiyon.DisplayMember = "ACIKLAMA";
            radioComboboxVersiyon.ValueMember = "KOD";

        }
        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            //SorguDoldur();       
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

        private void MenuItemIcmal_Click(object sender, RoutedEventArgs e)
        { 
            if(barRadioComboboxPeriod2.EditValue != null )
            {
                DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(" AND KOD ='" + barRadioComboboxPeriod2.EditValue.ToString() + "'"), "Period");
                IcmalRaporuDialog dialog = new IcmalRaporuDialog();
               
                dialog.ctlIcmalRapor.periodint = Convert.ToInt32( dtPeriod.Rows[0]["LOGICALREF"]); 
                dialog.ctlIcmalRapor.versiyon = barRadioComboboxVersiyon.EditValue.ToString(); 
                dialog.ctlIcmalRapor.ekimno = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("EKIMNO")); 
                dialog.ctlIcmalRapor.itemcode =gridControlHeader.GetFocusedRowCellValue("ÜRÜN KODU").ToString();
                dialog.ctlIcmalRapor.safha = "5-SERALAR";
                dialog.ctlIcmalRapor.dialog = true;
                dialog.Show();
            }
           
        }
    }
}
