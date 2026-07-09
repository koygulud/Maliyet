using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Printing;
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
    public partial class AylikHammaddeMaliyetRaporu : BarManager
    {
        bool init = false;
        string donem = "";
        DataTable dtPeriod;
        public AylikHammaddeMaliyetRaporu()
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


         
            DataTable dtana = new DataTable();
            //and  [Ekim No] IS NOT NULL ORDER BY SIRA

            dtana = Command.ReturnDTable(Sqltext.AylikHammaddeMaliyet(""+Sqltext.firmno+"", "  ORDER BY SIRA ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            pivotHeader.DataSource = dtana;
             
       

            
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

            dtana = Command.ReturnDTable(Sqltext.AylikHammaddeMaliyet(""+Sqltext.firmno+"", "  ORDER BY SIRA ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            pivotHeader.DataSource = dtana;
        }

        private void btnTest2_Click(object sender, ItemClickEventArgs e)
        {
            DataTable dtana = new DataTable();

            dtana = Command.ReturnDTable(Sqltext.Test2("  ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            pivotHeader.DataSource = dtana;
        }

        private void btnRepeat_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (DXMessageBox.Show("Mevcut kayıtlar silinip yenileri ile güncellenecektir. Devam etmek istediğinzden emin misiniz?", "Güncelleme Onayı", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {

                DateTime date1 = Convert.ToDateTime(Command.ReturnObject(" select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + "  "));

                SqlCommand cmdInsert = new SqlCommand() { CommandText = "spML_"+Sqltext.firmno+"_PERIODCOST", CommandType = CommandType.StoredProcedure };
                cmdInsert.Parameters.AddWithValue("@DATE", date1);
                Command.ReturnScalar(cmdInsert);

                DXMessageBox.Show("İşlem tamamlandı.");
            }
        }

    }
}
