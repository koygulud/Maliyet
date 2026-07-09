using DevExpress.ClipboardSource.SpreadsheetML;
using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Printing;
using Maliyet.Islemler;
using Maliyet.Raporlar;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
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
    public partial class GunlukKontrolRaporu : BarManager
    {
        bool init = false;
        string donem = "";
        DataTable dtPeriod;
        public GunlukKontrolRaporu()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Focus();
                KontrolRaporTipDoldur();
                if (!init)
                {
                    init = true;
                   
                   
                    SorguDoldur();
                   
                }
            }
            catch(Exception ex)
            {
                DXMessageBox.Show(ex.Message);
            }
        } 
      


        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
              
        }
         
        private void btnPrint_ItemClick(object sender, ItemClickEventArgs e)
        {
            
            
        }

        private void btnExcel_Click_1(object sender, ItemClickEventArgs e)
        {
            var dlg = new SaveFileDialog();
            //dlg.Filter = "*.xls";
            var result = dlg.ShowDialog();

            if (result == true)
            {

                if (tabView.SelectedItem.Name == pnlAylikKatsayiMalzemeOzet.Name)
                {
                    tableViewKatsayiMalzemeOzet.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlAylikKatsayiMalzemeDetay.Name)
                {
                    tableViewKatsayiMalzemeDetay.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlAylikKatsayiYariMamulOzet.Name)
                {
                    tableViewKatsayiYariMamulOzet.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlAylikKatsayiYariMamul.Name)
                {
                    tableViewKatsayiYariMamulDetay.ExportToXls(dlg.FileName + ".xls");
                }
                else if(tabView.SelectedItem.Name==pnlAsiSarf.Name)
                {
                    tableViewAsiSarf.ExportToXls(dlg.FileName + ".xls");
                }
                else if(tabView.SelectedItem.Name == pnlTohumSarf.Name )  
                {
                    tableViewTohum.ExportToXls(dlg.FileName + ".xls");
                }
                else if(tabView.SelectedItem.Name == pnlAylikKatsayiYariMamul.Name)
                {
                    tableViewKatsayiYariMamulDetay.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlAylikDetay.Name)
                {
                    tableViewHeader.ExportToXls(dlg.FileName + ".xls");
                }
                DXMessageBox.Show("Aktarım Tamamlandı", "", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void btnAdd_Click(object sender, ItemClickEventArgs e)
        {
            
        }

        private void insertPeriod(string kod, DateTime tarih1, DateTime tarih2, bool aktif)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "Insert INTO ML_"+Sqltext.firmno+"_PERIOD (KOD,TARIH1,TARIH2,AKTIF) VALUES(@param1,@param2,@param3,@param4) ";
            cmdInsert.Parameters.AddWithValue("@param1", kod);
            cmdInsert.Parameters.AddWithValue("@param2", tarih1);
            cmdInsert.Parameters.AddWithValue("@param3", tarih2);
            cmdInsert.Parameters.AddWithValue("@param4", aktif);
            //  cmdInsert.Parameters.AddWithValue("@param4", rownumber);
            Command.CommandQuery(cmdInsert);
        }

        private void KontrolRaporTipDoldur()
        {
            radioComboboxControl.ItemsSource = Command.ReturnDTable(Sqltext.KontrolRaporTipListe(""), "Period");
            radioComboboxControl.DisplayMember = "KOD";
            radioComboboxControl.ValueMember = "KOD";
        }
        private void updatePeriod(string kod, DateTime tarih1, DateTime tarih2, bool aktif, int logicalref)
        {
            SqlCommand cmdUpdate = new SqlCommand();
            cmdUpdate.CommandText = "UPDATE ML_"+Sqltext.firmno+"_PERIOD SET KOD =@param1,TARIH1=@param2,TARIH2=@param3,AKTIF=@param4 where LOGICALREF =@param5  ";
            cmdUpdate.Parameters.AddWithValue("@param1", kod);
            cmdUpdate.Parameters.AddWithValue("@param2", tarih1);
            cmdUpdate.Parameters.AddWithValue("@param3", tarih2);
            cmdUpdate.Parameters.AddWithValue("@param4", aktif);
            cmdUpdate.Parameters.AddWithValue("@param5", logicalref);
            Command.CommandQuery(cmdUpdate);
        }
        private  void SorguDoldur()
        {
            if(barRadioComboboxControl.EditValue==null)
            {
                DXMessageBox.Show("Lütfen kontrol tipi seçiniz");
                return;
            }
            string controltype = barRadioComboboxControl.EditValue.ToString() ;

                if (barDate1.EditValue == null)
            {
                DXMessageBox.Show("Lütfen başlangıç tarihi seçiniz");
                return;
            }
            if (barDate2.EditValue == null)
            {
                DXMessageBox.Show("Lütfen bitiş tarihi seçiniz");
                return;
            }


            DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            string strAnlik =  "ANLIK-"+ Convert.ToDateTime(barDate1.EditValue).Year.ToString();

            var period = dtPeriod.AsEnumerable().Where(p => p["KOD"].ToString() == strAnlik).FirstOrDefault();


            if(period!=null)
            {
                updatePeriod(strAnlik, Convert.ToDateTime(barDate1.EditValue), Convert.ToDateTime(barDate2.EditValue), true, Convert.ToInt32(period["LOGICALREF"]));


              
            }
            else
            {
                insertPeriod(strAnlik, Convert.ToDateTime(barDate1.EditValue), Convert.ToDateTime(barDate2.EditValue), true);
                dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");

                period = dtPeriod.AsEnumerable().Where(p => p["KOD"].ToString() == strAnlik).FirstOrDefault();
            }
            string versiyon = "01";
             
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "exec spML_"+Sqltext.firmno+"_SETBRANCH";
            Command.CommandQuery(cmdInsert);
            Stopwatch sw = new Stopwatch();
            sw.Start();
            Logging.WriteToLog("<AnacUstBaglanti>");

            StaticMethods.AnacUstBaglanti(period["KOD"].ToString(), versiyon);

            
            Logging.WriteToLog("</AnacUstBaglanti>" + sw.Elapsed.Seconds + "saniye");
            sw.Restart();
            Logging.WriteToLog("<hesaplamaOncesiIslemlerMalzeme>");
            if(controltype=="Tohum" || controltype == "Tümü")
            {
                hesaplamaOncesiIslemlerMalzeme(period, versiyon);
            }
       
            Logging.WriteToLog("</hesaplamaOncesiIslemlerMalzeme>" + sw.Elapsed.Seconds + "saniye");
            sw.Restart();
            Logging.WriteToLog("<geciciyarimamultabloolustur>");

            //katsayitabloolustur(period); //geçiçi yarımamul methoduna taşındı  
            if (controltype == "Yarımamül" || controltype == "Tümü")
            {
                StaticMethods.geciciyarimamultabloolustur(period, versiyon, strAnlik);
                Logging.WriteToLog("</geciciyarimamultabloolustur>" + sw.Elapsed.Seconds + "saniye");
                sw.Restart();
                Logging.WriteToLog("<AylikEkimBalans>");
                DataTable dtana = Command.ReturnDTable(Sqltext.AylikEkimBalans("" + Sqltext.firmno + "", "  ", Convert.ToInt32(period["LOGICALREF"]), period["KOD"].ToString(), versiyon), "vML_" + Sqltext.firmno + "_UNITEGIDERDAGILIM");
                Logging.WriteToLog("</AylikEkimBalans>" + sw.Elapsed.Seconds + "saniye");
                sw.Restart();
                pivotHeader.DataSource = dtana;
                Logging.WriteToLog("<AylikEkimBalansGruplu>");
                gridControl.ItemsSource = Command.ReturnDTable(Sqltext.AylikEkimBalansGruplu("" + Sqltext.firmno + "", "  ", Convert.ToInt32(period["LOGICALREF"]), period["KOD"].ToString(), versiyon, false), "vML_" + Sqltext.firmno + "_UNITEGIDERDAGILIM");
                Logging.WriteToLog("</AylikEkimBalansGruplu>" + sw.Elapsed.Seconds + "saniye");
               
                sw.Restart();
                gridControlKatsayiMalzemeDetay.ItemsSource = Command.ReturnDTable(Sqltext.DonemBasiYariKatsayiMalzeme("" + Sqltext.firmno + "", "  ", Convert.ToInt32(period["LOGICALREF"]), period["KOD"].ToString(), versiyon), "vML_" + Sqltext.firmno + "_UNITEGIDERDAGILIM");
                Logging.WriteToLog("</DonemBasiYariKatsayiMalzeme>" + sw.Elapsed.Seconds + "saniye");
                Logging.WriteToLog("<DonemBasiYariKatsayiYarimamul>");
                sw.Restart();
                gridControlKatsayiYarimamulDetay.ItemsSource = Command.ReturnDTable(Sqltext.DonemBasiYariKatsayiYarimamul("" + Sqltext.firmno + "", "  ", Convert.ToInt32(period["LOGICALREF"]), period["KOD"].ToString(), versiyon), "vML_" + Sqltext.firmno + "_UNITEGIDERDAGILIM");
                Logging.WriteToLog("</DonemBasiYariKatsayiYarimamul>" + sw.Elapsed.Seconds + "saniye");
                gridControlKatsayiYarimamulOzet.ItemsSource = Command.ReturnDTable(Sqltext.DonemBasiYariKatsayiYarimamulOzet("" + Sqltext.firmno + "", "  ", Convert.ToInt32(period["LOGICALREF"]), period["KOD"].ToString(), versiyon), "vML_" + Sqltext.firmno + "_UNITEGIDERDAGILIM");

                gridControlAsiSarf.ItemsSource = Command.ReturnDTable(Sqltext.MaliyetAsiSarfUretimFark("" + Sqltext.firmno + "", "  ", Convert.ToInt32(period["LOGICALREF"]), period["KOD"].ToString(), versiyon), "vML_" + Sqltext.firmno + "_UNITEGIDERDAGILIM");
                sw.Restart();

                Logging.WriteToLog("<DonemBasiYariKatsayiMalzemeOzet>");
                gridControlKatsayiMalzemeOzet.ItemsSource = Command.ReturnDTable(Sqltext.DonemBasiYariKatsayiMalzemeOzet("" + Sqltext.firmno + "", "  ", Convert.ToInt32(period["LOGICALREF"]), period["KOD"].ToString(), versiyon), "vML_" + Sqltext.firmno + "_UNITEGIDERDAGILIM");
                Logging.WriteToLog("</DonemBasiYariKatsayiMalzemeOzet>" + sw.Elapsed.Seconds + "saniye");
                Logging.WriteToLog("<DonemBasiYariKatsayiMalzeme>");
            }
            if (controltype == "Tohum" || controltype == "Tümü")
            {
                gridControlTohum.ItemsSource = Command.ReturnDTable(Sqltext.MaliyetLogoTohumFark("" + Sqltext.firmno + "", "  ", Convert.ToInt32(period["LOGICALREF"]), period["KOD"].ToString(), versiyon), "vML_" + Sqltext.firmno + "_UNITEGIDERDAGILIM");
              
            }
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "DELETE FROM  ML_" + Sqltext.firmno + "_PERIOD WHERE KOD LIKE '%ANLIK%'";
            Command.CommandQuery(cmdInsert);
        }


        private void hesaplamaOncesiIslemlerMalzeme(DataRow period, string versiyon)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
          
            StaticMethods.MaliyetHesapDelete(period["KOD"].ToString(), versiyon);

            DataTable dtDonembasi = Command.ReturnDTable(Sqltext.PeriodListe(" and DONEMBASI = 1"), "Period");
          
            if (period["KOD"].ToString() == dtDonembasi.Rows[0]["KOD"].ToString()) //Kasım ayında artık dönembaşından kayıt alınmayacak
            {

                //DonemBasiInsertDevreden(period, versiyon);
                Logging.WriteToLog("<DeleteD010Donembasi>");

                StaticMethods.DeleteD010Donembasi(period, versiyon);
                Logging.WriteToLog("</DeleteD010Donembasi> "+ sw.Elapsed.Seconds + " saniye");
                sw.Restart();
                Logging.WriteToLog("</DonemBasiInsertBaslangic> " + sw.Elapsed.Seconds + " saniye");
               // MessageBox.Show("DonemBasiInsertBaslangic");
                StaticMethods.DonemBasiInsertBaslangic(period, versiyon);
                Logging.WriteToLog("</DonemBasiInsertBaslangic> " + sw.Elapsed.Seconds + " saniye");
                sw.Restart();
                // DonemBasiInsertDevreden(period, versiyon);
            }
            else
            {
                //MessageBox.Show("DonemBasiInsertDevreden");
                StaticMethods.DonemBasiInsertDevreden(period, versiyon);
            }
         
            Logging.WriteToLog("<Lotsuzhesapla>");
           // MessageBox.Show("Lotsuzhesapla");
            StaticMethods.Lotsuzhesapla(versiyon, period);
            Logging.WriteToLog("</Lotsuzhesapla> " + sw.Elapsed.Seconds + " saniye");
            sw.Restart();
            //DonemBasiInsert(period); 
            // MessageBox.Show("Hesaplama : 30"); 
            Logging.WriteToLog("<Lotluhesapla>");
          
            StaticMethods.Lotluhesapla(versiyon, period);
            Logging.WriteToLog("</Lotluhesapla> " + sw.Elapsed.Seconds + " saniye");
            sw.Restart();
            // MessageBox.Show("Hesaplama : 50");
          
            // MessageBox.Show("Hesaplama : 60"); 
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            SorguDoldur();
        }
       
      
        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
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
        private void MenuItemSeedactBalans_Click(object sender, RoutedEventArgs e)
        {
            if (tableViewHeader.FocusedRowHandle >= 0)
            {

                string trcodefilter = "";
                int branch = -1;
                object objgrup = gridControl.GetFocusedRowCellValue("GRUPADI");
                if(objgrup != null&& objgrup != DBNull.Value)
                {
                    if(objgrup.ToString()!="")
                    {
                        branch = Convert.ToInt32(gridControl.GetFocusedRowCellValue("BRANCH"));
                    } 
                    else
                    {
                        trcodefilter = " and SEEDACT.TRCODE IN (0,10) ";
                    }
                }
                else

                {
                    trcodefilter = " and SEEDACT.TRCODE IN (0,10) ";

                }

                int itemref = Convert.ToInt32(gridControl.GetFocusedRowCellValue("ITEMREF")); 
                frmEkimHareketDetay detay = new frmEkimHareketDetay(itemref, branch.ToString(), Convert.ToDateTime(barDate1.EditValue), Convert.ToDateTime(barDate2.EditValue), trcodefilter);
                detay.ShowDialog();
            }


        }
        private void MenuItemSeedact_Click(object sender, RoutedEventArgs e)
        {
            if(tableViewAsiSarf.FocusedRowHandle>=0)
            {

               
                int branch = -1;
                branch = Convert.ToInt32(gridControlAsiSarf.GetFocusedRowCellValue("ISYERI"));
                int itemref = Convert.ToInt32(gridControlAsiSarf.GetFocusedRowCellValue("FIDEREF"));
                string trcodefilter = " and SEEDACT.TRCODE IN (9) and SEEDACT.IOCODE=1  ";

                frmEkimHareketDetay detay = new frmEkimHareketDetay(itemref, branch.ToString(), Convert.ToDateTime( barDate1.EditValue), Convert.ToDateTime(barDate2.EditValue), trcodefilter);
                detay.ShowDialog();
            }
           

        }

        private void MenuItemSeedact1_Click(object sender, RoutedEventArgs e)
        {

            if (tableViewAsiSarfDetay.FocusedRowHandle >= 0)
            {

                object grupkodu = gridControlAsiSarf.GetFocusedRowCellValue("GRUPADI");
                int branch = -1;
                branch = Convert.ToInt32(gridControlAsiSarf.GetFocusedRowCellValue("ISYERI"));
                
                int itemref = Convert.ToInt32(gridControlAsiSarfDetay.GetFocusedRowCellValue("ITEMREF"));
                string trcodefilter = " and SEEDACT.TRCODE IN (0,10) ";

                frmEkimHareketDetay detay = new frmEkimHareketDetay(itemref, branch.ToString(), Convert.ToDateTime(barDate1.EditValue), Convert.ToDateTime(barDate2.EditValue), trcodefilter);
                detay.ShowDialog();
            }

        }

        

        private void tableViewAsiSarf_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {
            if (tableViewAsiSarf.FocusedRowHandle >= 0)
            {
                string strAnlik = "ANLIK-" + Convert.ToDateTime(barDate1.EditValue).Year.ToString();
                int itemref = Convert.ToInt32(gridControlAsiSarf.GetFocusedRowCellValue("FIDEREF"));
                int branch = Convert.ToInt32(gridControlAsiSarf.GetFocusedRowCellValue("ISYERI"));
                gridControlAsiSarfDetay.ItemsSource = Command.ReturnDTable(Sqltext.AsiFide_Liste("FITAP_H", "GOLDSON", Sqltext.firmno, strAnlik, branch, "01", " AND STCREF =" + itemref), "STCOMPLN");
                 
            }

        }

        private void MenuItemSeedactYarimamul_Click(object sender, RoutedEventArgs e)
        {
            if (tableViewKatsayiYariMamulDetay.FocusedRowHandle >= 0)
            {

              
                int branch = -1;
                branch = Convert.ToInt32(gridControlKatsayiYarimamulDetay.GetFocusedRowCellValue("İşyeri"));

                int itemref = Convert.ToInt32(gridControlKatsayiYarimamulDetay.GetFocusedRowCellValue("ITEMREF"));
                string trcodefilter = " and SEEDACT.TRCODE IN (0,10) ";

                frmEkimHareketDetay detay = new frmEkimHareketDetay(itemref, branch.ToString(), Convert.ToDateTime(barDate1.EditValue), Convert.ToDateTime(barDate2.EditValue),trcodefilter);
                detay.ShowDialog();
            }

        }
    }
}
