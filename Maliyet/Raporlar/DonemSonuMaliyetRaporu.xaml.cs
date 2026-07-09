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
    public partial class DonemSonuMaliyetRaporu : BarManager
    {
        bool init = false;
        public DonemSonuMaliyetRaporu()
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
               SorguDoldur(); 
            }
        }
        private void VersiyonDoldur()
        {

            radioComboboxVersiyon.ItemsSource = Command.ReturnDTable(Sqltext.VersiyonListe(""), "Versiyon");
            radioComboboxVersiyon.DisplayMember = "ACIKLAMA";
            radioComboboxVersiyon.ValueMember = "KOD";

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
            string dinamiksutun = "";
            string dinamikfiltre = "";
            string dinamikgrup = "";

            string raportiphammedde = "";
            string strquerybase = "";
            string raportipyarimamul = "";
            string strunionsuffix = "";
            string strquerycombined = "";
           

            if (barRadioComboboxPeriod.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Period Seçiniz");
                return;
            }
           
            if (barRadioComboboxRaporTip.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Rapor Tipi Seçiniz");
                return;
            }
            if (barRadioComboboxVersiyon.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Versiyon Seçiniz");
                return;
            }
            if (barRadioComboboxRaporTip.EditValue.ToString() == "Ürün Gruplu")
            {
                dinamiksutun = "";
                dinamikfiltre = "";

            }
            else if (barRadioComboboxRaporTip.EditValue.ToString() == "Ürün ve Safha Gruplu")
            {
                dinamiksutun = " SAFHA,";
                dinamikgrup = "SAFHA,";
                dinamikfiltre = " AND MALIYETIC.SAFHA = MALIYET.SAFHA ";

            }
            else if (barRadioComboboxRaporTip.EditValue.ToString() == "Ürün ve Ünite Gruplu")
            {
                dinamiksutun = "     SAFHA,UNITEKODU,";
                dinamikgrup = "SAFHA,UNITEKODU,";
                dinamikfiltre = " AND MALIYETIC.SAFHA = MALIYET.SAFHA AND  MALIYETIC.UNITEKODU = MALIYET.UNITEKODU ";

            }

            string strunionprefix =
                   "SELECT  '" + barRadioComboboxPeriod.EditValue.ToString() + "/" + barRadioComboboxPeriod2.EditValue.ToString() + "' AS[DÖNEM],[ÜRÜN ADI],FITAP_H.DBO.F([ÜRÜN KODU]) AS FİDETİP,FITAP_H.DBO.T_F([ÜRÜN KODU],'') AS TOHUM,[ÜRÜN KODU],[ÜRÜN GRUBU],LOTNO,EKIMNO, İŞYERİ, ROUND(Sum(DONEMSONUMIKTAR) ,2)  AS DONEMSONUMIKTAR, ROUND(  Sum(DONEMSONUTUTAR), 2)      AS DONEMSONUTUTAR, ROUND( Sum(DONEMSONUTUTAR) / NULLIF(Sum(DONEMSONUMIKTAR), 0), 2) AS DONEMSONUBIRIMMALIYET, ROUND( Sum([D010 Tohum]) / NULLIF(Sum(DONEMSONUMIKTAR), 0), 2) AS TOHUMDONEMSONUBIRIMMALIYET,  ROUND( Sum(DONEMSONUTUTAR-[D010 Tohum]) / NULLIF(Sum(DONEMSONUMIKTAR), 0), 2) AS YETISTIRMEDONEMSONUBIRIMMALIYET,  ROUND( Sum([S100 - sabit işçilik] + [D100 - değişken işçilik] ) / NULLIF(Sum(DONEMSONUMIKTAR), 0), 2) AS ISCILIKBIRIMMALIYET,    ROUND( Sum(DONEMSONUTUTAR-[D010 Tohum]- ([S100 - sabit işçilik] + [D100 - değişken işçilik] )) / NULLIF(Sum(DONEMSONUMIKTAR), 0), 2) AS OPERASYONBIRIMMALIYET, Sum(D010)     AS D010,  Sum([D010 Tohum])     AS [D010 Tohum], ROUND( Sum([D010 Tohum] / NULLIF( DONEMSONUMIKTAR ,0)),2) AS [Tohum Birim Maliyet],  \r\n" +
                   "Sum(D012)     AS [D012] , \r\n" +
                   "Sum(D013)     AS [D013], \r\n" +
                   "Sum([D100 - değişken işçilik])     AS [D100 - değişken işçilik], \r\n" +
                   "Sum([D200 - değişken elektrik])     AS [D200 - değişken elektrik], \r\n" +
                   "Sum([D300 - değişken yakıt])     AS [D300 - değişken yakıt], \r\n" +
                   "Sum([D610 - değişken personel diğer])     AS [D610 - değişken personel diğer], \r\n" +
                   "Sum([D640 - değişken endirekt malz.])     AS [D640 - değişken endirekt malz.], \r\n" +
                   "Sum([S100 - sabit işçilik])     AS [S100 - sabit işçilik], \r\n" +
                   "Sum([S200 - sabit elektrik])     AS [S200 - sabit elektrik], \r\n" +
                   "Sum([S300 - sabit yakıt])     AS [S300 - sabit yakıt], \r\n" +
                   "Sum([S400 - sabit diğer])     AS [S400 - sabit diğer], \r\n" +
                   "Sum([S500 - sabit bakım - onarım])     AS [S500 - sabit bakım - onarım], \r\n" +
                   "Sum([S600 - sabit amortisman])     AS [S600 - sabit amortisman], \r\n" +
                   "Sum([S610 - sabit personel diğer])     AS [S610 - sabit personel diğer], \r\n" +
                   "Sum([S620 - sabit sigortalar])     AS [S620 - sabit sigortalar] \r\n" +
                   "FROM \r\n" +
                   "(  \r\n";


            dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(" AND   TARIH1  >= (SELECT IC1.TARIH1 FROM  ML_"+Sqltext.firmno+"_PERIOD IC1 WHERE KOD ='"+ barRadioComboboxPeriod.EditValue.ToString() + "' ) and TARIH2<=  (SELECT IC2.TARIH2 FROM  ML_"+Sqltext.firmno+"_PERIOD IC2 WHERE KOD ='"+ barRadioComboboxPeriod2.EditValue.ToString() + "' ) "), "Period");

            //foreach (DataRow dr in dtPeriod.Rows)
            {
                string donem = barRadioComboboxPeriod.EditValue.ToString();


                //if (barRadioComboboxRaporlamaTip.EditValue.ToString() == "Dönemlerin ortalaması alınacak")
                //{

                //    strquerybase = strquerybase +  Sqltext.DonemSonuRaporu("", dr["KOD"].ToString().ToString(), barRadioComboboxVersiyon.EditValue.ToString(), dinamiksutun, dinamikfiltre, dinamikgrup);
                //    if (barRadioComboboxPeriod2.EditValue.ToString() != dr["KOD"].ToString().ToString())
                //    {
                //        strquerybase = strquerybase + " UNION ALL ";
                //    }
                //}
                //else
                {



                    strunionprefix =
                   "SELECT  '" + donem + "' AS[DÖNEM],"+dinamiksutun+" [ÜRÜN ADI],FITAP_H.DBO.F([ÜRÜN KODU]) AS FİDETİP,FITAP_H.DBO.T_F([ÜRÜN KODU],'') AS TOHUM,[ÜRÜN KODU],[ÜRÜN GRUBU],LOTNO,EKIMNO, İŞYERİ, ROUND(Sum(DONEMSONUMIKTAR) ,2)  AS DONEMSONUMIKTAR, ROUND(  Sum(DONEMSONUTUTAR), 2)      AS DONEMSONUTUTAR, ROUND( Sum(DONEMSONUTUTAR) / NULLIF(Sum(DONEMSONUMIKTAR), 0), 2) AS DONEMSONUBIRIMMALIYET, ROUND( Sum([D010 Tohum]) / NULLIF(Sum(DONEMSONUMIKTAR), 0), 2) AS TOHUMDONEMSONUBIRIMMALIYET,  ROUND( Sum(DONEMSONUTUTAR-[D010 Tohum]) / NULLIF(Sum(DONEMSONUMIKTAR), 0), 2) AS YETISTIRMEDONEMSONUBIRIMMALIYET,  ROUND( Sum([S100 - sabit işçilik] + [D100 - değişken işçilik] ) / NULLIF(Sum(DONEMSONUMIKTAR), 0), 2) AS ISCILIKBIRIMMALIYET,    ROUND( Sum(DONEMSONUTUTAR-[D010 Tohum]- ([S100 - sabit işçilik] + [D100 - değişken işçilik] )) / NULLIF(Sum(DONEMSONUMIKTAR), 0), 2) AS OPERASYONBIRIMMALIYET, Sum(D010)     AS D010,  Sum([D010 Tohum])     AS [D010 Tohum],ROUND( Sum([D010 Tohum] / NULLIF( DONEMSONUMIKTAR ,0)),2) AS [Tohum Birim Maliyet],   \r\n" +
                   "Sum(D012)     AS [D012] , \r\n" +
                   "Sum(D013)     AS [D013], \r\n" +
                   "Sum([D100 - değişken işçilik])     AS [D100 - değişken işçilik], \r\n" +
                   "Sum([D200 - değişken elektrik])     AS [D200 - değişken elektrik], \r\n" +
                   "Sum([D300 - değişken yakıt])     AS [D300 - değişken yakıt], \r\n" +
                   "Sum([D610 - değişken personel diğer])     AS [D610 - değişken personel diğer], \r\n" +
                   "Sum([D640 - değişken endirekt malz.])     AS [D640 - değişken endirekt malz.], \r\n" +
                   "Sum([S100 - sabit işçilik])     AS [S100 - sabit işçilik], \r\n" +
                   "Sum([S200 - sabit elektrik])     AS [S200 - sabit elektrik], \r\n" +
                   "Sum([S300 - sabit yakıt])     AS [S300 - sabit yakıt], \r\n" +
                   "Sum([S400 - sabit diğer])     AS [S400 - sabit diğer], \r\n" +
                   "Sum([S500 - sabit bakım - onarım])     AS [S500 - sabit bakım - onarım], \r\n" +
                   "Sum([S600 - sabit amortisman])     AS [S600 - sabit amortisman], \r\n" +
                   "Sum([S610 - sabit personel diğer])     AS [S610 - sabit personel diğer], \r\n" +
                   "Sum([S620 - sabit sigortalar])     AS [S620 - sabit sigortalar] \r\n" +
                   "FROM \r\n" +
                   "(  \r\n";
                    strquerybase = Sqltext.DonemSonuRaporu("", donem, barRadioComboboxVersiyon.EditValue.ToString(), dinamiksutun, dinamikfiltre, dinamikgrup);
                    strunionsuffix = " )A GROUP BY "+dinamikgrup+"[ÜRÜN ADI],[ÜRÜN KODU],LOTNO,EKIMNO,[ÜRÜN GRUBU],İŞYERİ " ;
                    strquerycombined = strunionprefix + strquerybase + strunionsuffix;
                    dt = Command.ReturnDTable(strquerycombined, "DONEMSONU");
                    dtMain.Merge(dt);
                }

             
                //dt = Command.ReturnDTable(Sqltext.DonemSonuRaporu("", dr["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), dinamiksutun, dinamikfiltre, dinamikgrup), "Sorgu");
                //dtMain.Merge(dt);
            }
            //if (barRadioComboboxRaporlamaTip.EditValue.ToString() == "Dönemlerin ortalaması alınacak")
            //{
            //    strunionsuffix = " )A GROUP BY [ÜRÜN ADI],[ÜRÜN KODU],LOTNO,EKIMNO,[ÜRÜN GRUBU],İŞYERİ";
            //    strquerycombined = strunionprefix + strquerybase + strunionsuffix;
            //    dtMain = Command.ReturnDTable(strquerycombined, "DONEMSONU");
            //}
            gridControlHeader.ItemsSource = dtMain;

           //gridControlHeader.ItemsSource = dtMain;// Command.ReturnDTable(Sqltext.DonemSonuRaporu("" ,barRadioComboboxPeriod.EditValue.ToString(), barRadioComboboxVersiyon.EditValue.ToString(), dinamiksutun, dinamikfiltre),"Sorgu");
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

            radioComboboxRaporTip.ItemsSource = Command.ReturnDTable(Sqltext.DonemSonuRaporTipListe(""), "Period");
            radioComboboxRaporTip.DisplayMember = "KOD";
            radioComboboxRaporTip.ValueMember = "KOD";

            //radioComboboxRaporlamaTip.ItemsSource = Command.ReturnDTable(Sqltext.RaporlamaTipListe(""), "Period");
            //radioComboboxRaporlamaTip.DisplayMember = "KOD";
            //radioComboboxRaporlamaTip.ValueMember = "KOD";
        } 
        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            //SorguDoldur();       
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

        private void radioComboboxIslem2_EditValueChanged(object sender, RoutedEventArgs e)
        {

        }

        private void MenuItemIcmal_Click(object sender, RoutedEventArgs e)
        {
            if (gridControlHeader.GetFocusedRowCellValue("DÖNEM") != null && gridControlHeader.GetFocusedRowCellValue("DÖNEM") != DBNull.Value)
            {
                DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(" AND KOD ='" + barRadioComboboxPeriod.EditValue.ToString() + "'"), "Period");
                IcmalRaporuDialog dialog = new IcmalRaporuDialog();

                dialog.ctlIcmalRapor.periodint = Convert.ToInt32(dtPeriod.Rows[0]["LOGICALREF"]);
                dialog.ctlIcmalRapor.versiyon = barRadioComboboxVersiyon.EditValue.ToString();
                dialog.ctlIcmalRapor.ekimno = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("ITEMREF"));
                dialog.ctlIcmalRapor.itemcode = gridControlHeader.GetFocusedRowCellValue("ÜRÜN KODU").ToString();
                dialog.ctlIcmalRapor.safha = "5-SERALAR";
                dialog.ctlIcmalRapor.dialog = true;
                dialog.Show();
            }

        }
    }
}
