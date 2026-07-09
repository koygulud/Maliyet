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
using System.Linq;
using System.Text;
using System.Windows;


namespace Maliyet
{
    /// <summary>
    /// Interaction logic for frmDagitimHazirlik.xaml
    /// </summary>
    public partial class AylikEkimRaporu : BarManager
    {
        bool init = false;
        string donem = "";
        DataTable dtPeriod;
        public AylikEkimRaporu()
        {
            InitializeComponent();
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
                    SorguDoldur();

                }
            }
            catch(Exception ex)
            {
                DXMessageBox.Show(ex.Message);
            }
        } 
        private void VersiyonDoldur()
        { 
            radioComboboxVersiyon.ItemsSource = Command.ReturnDTable(Sqltext.VersiyonListe(""), "Versiyon");
            radioComboboxVersiyon.DisplayMember = "ACIKLAMA";
            radioComboboxVersiyon.ValueMember = "KOD"; 
        }


        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
              
        }
         
        private void btnPrint_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (tabView.SelectedItem.Name == pnlSatinAlma.Name)
            {
                pivotHeader.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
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
                    pivotHeader.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlAylikDetay.Name)
                {
                    tableViewHeader.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlAylikDetayMaliyet.Name)
                {
                    tableViewYarimamulDonembasi.ExportToXls(dlg.FileName + ".xls");
                } 
                else if (tabView.SelectedItem.Name == pnlAylikKatsayiMalzeme.Name)
                {
                    tableViewKatsayiMalzeme.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlAylikKatsayiYariMamul.Name)
                {
                    tableViewKatsayiYariMamul.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlTohumSarf.Name)
                {
                    tableViewTohum.ExportToXls(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlAsiSarf.Name)
                {
                    tableViewAsiSarf.ExportToXls(dlg.FileName + ".xls");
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
                return;
            }
            if (barRadioComboboxVersiyon.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Versiyon Seçiniz");
                return;
            }
            string versiyon = barRadioComboboxVersiyon.EditValue.ToString();
            DataTable dtana = new DataTable();
            DataTable dtDonembasi = Command.ReturnDTable(Sqltext.PeriodListe(" and DONEMBASI = 1"), "Period");
            //and  [Ekim No] IS NOT NULL ORDER BY SIRA
            if (donem== dtDonembasi.Rows[0]["KOD"].ToString())
            {
            
                gridControlYarimamulDonembasi.ItemsSource = Command.ReturnDTable(Sqltext.DonemBasiYariMamulMaliyet(""+Sqltext.firmno+"", "  ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem, barRadioComboboxVersiyon.EditValue.ToString()), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            }

            dtana = Command.ReturnDTable(Sqltext.AylikEkimBalans(""+Sqltext.firmno+"", "  ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem, barRadioComboboxVersiyon.EditValue.ToString()), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            pivotHeader.DataSource = dtana; 
            gridControl.ItemsSource = Command.ReturnDTable(Sqltext.AylikEkimBalansGruplu(""+Sqltext.firmno+"", "  ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem, barRadioComboboxVersiyon.EditValue.ToString()), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            gridControlKatsayiMalzeme.ItemsSource = Command.ReturnDTable(Sqltext.DonemBasiYariKatsayiMalzeme(""+Sqltext.firmno+"", "  ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem, barRadioComboboxVersiyon.EditValue.ToString()), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            gridControlKatsayiYarimamul.ItemsSource = Command.ReturnDTable(Sqltext.DonemBasiYariKatsayiYarimamul(""+Sqltext.firmno+"", "  ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem, barRadioComboboxVersiyon.EditValue.ToString()), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            gridControlTohum.ItemsSource = Command.ReturnDTable(Sqltext.MaliyetLogoTohumFark(""+Sqltext.firmno+"", "  ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem, barRadioComboboxVersiyon.EditValue.ToString()), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            gridControlAsiSarf.ItemsSource = Command.ReturnDTable(Sqltext.MaliyetAsiSarfUretimFark(""+Sqltext.firmno+"", "  ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem, barRadioComboboxVersiyon.EditValue.ToString()), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
             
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
            radioComboboxPeriod.ValueMember = "LOGICALREF";
        }
      
        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            donem = dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString()).FirstOrDefault()["KOD"].ToString();
            //SorguDoldur();   
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

        private void radioComboboxUnite_EditValueChanged(object sender, RoutedEventArgs e)
        {

        }

        private void btnTest1_Click(object sender, ItemClickEventArgs e)
        {
            DataTable dtana = new DataTable();

            dtana = Command.ReturnDTable(Sqltext.GiderlerinKalemlereDagilimi(""+Sqltext.firmno+""," and  [Ekim No] IS NOT NULL ORDER BY SIRA ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            pivotHeader.DataSource = dtana;
        }

        private void btnTest2_Click(object sender, ItemClickEventArgs e)
        {
            DataTable dtana = new DataTable();

            dtana = Command.ReturnDTable(Sqltext.Test2("  ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            pivotHeader.DataSource = dtana;
        }

        private void MenuItemSeedact_Click(object sender, RoutedEventArgs e)
        {
            if (tableViewAsiSarf.FocusedRowHandle >= 0)
            {


                int branch = -1;
                branch = Convert.ToInt32(gridControlAsiSarf.GetFocusedRowCellValue("ISYERI"));
                int itemref = Convert.ToInt32(gridControlAsiSarf.GetFocusedRowCellValue("FIDEREF"));
                string trcodefilter = " and SEEDACT.TRCODE IN (9) and SEEDACT.IOCODE=1  ";
                DateTime date1 = Convert.ToDateTime(dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString()).FirstOrDefault()["TARIH1"]);
                DateTime date2 = Convert.ToDateTime(dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString()).FirstOrDefault()["TARIH2"]);
                frmEkimHareketDetay detay = new frmEkimHareketDetay(itemref, branch.ToString(), date1, date2, trcodefilter);
                detay.ShowDialog();
            }

        }

        private void MenuItemSeedact_Click1(object sender, RoutedEventArgs e)
        {
            if (tableViewHeader.FocusedRowHandle >= 0)
            {


                int branch = -1;
                branch = Convert.ToInt32(gridControl.GetFocusedRowCellValue("BRANCH"));
                int itemref = Convert.ToInt32(gridControl.GetFocusedRowCellValue("Ekim No"));
                string trcodefilter = " and SEEDACT.TRCODE IN (0,10) and SEEDACT.IOCODE=1  ";
                DateTime date1 = Convert.ToDateTime(dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString()).FirstOrDefault()["TARIH1"]);
                DateTime date2 = Convert.ToDateTime(dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString()).FirstOrDefault()["TARIH2"]);
                frmEkimHareketDetay detay = new frmEkimHareketDetay(itemref, branch.ToString(), date1, date2, trcodefilter);
                detay.ShowDialog();
            }
        }
    }
}
