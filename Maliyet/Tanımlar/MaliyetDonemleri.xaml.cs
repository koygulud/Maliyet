using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;

using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows;


namespace Maliyet.Tanımlar
{
    /// <summary>
    /// Interaction logic for frmDagitimHazirlik.xaml
    /// </summary>
    public partial class MaliyetDonemleri : BarManager
    {
        bool init = false;
     
        
        public MaliyetDonemleri()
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
               
            }
        }

      




        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
              
        }
         
        private void btnPrint_ItemClick(object sender, ItemClickEventArgs e)
        {
            tableViewHeader.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
        }

        private void btnExcel_Click_1(object sender, ItemClickEventArgs e)
        {
            var dlg = new SaveFileDialog();
            //dlg.Filter = "*.xls";
            var result = dlg.ShowDialog();

            if (result == true)
            {
                tableViewHeader.ExportToXls(dlg.FileName + ".xls");
                DXMessageBox.Show("Aktarım Tamamlandı", "", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void btnAdd_Click(object sender, ItemClickEventArgs e)
        {
            FrmPeriod PER = new FrmPeriod();
            PER.ShowDialog();
        }

        private void tableViewHeader_ValidateRow(object sender, DevExpress.Xpf.Grid.GridRowValidationEventArgs e)
        {
            if (((DataRowView)e.Row).IsNew)
            {
                ekle();
                PeriodDoldur();
            }
        }
        private void ekle()
        {
            bool aktif =true;
            if (gridControlHeader.GetFocusedRowCellValue("AKTIF") != null && gridControlHeader.GetFocusedRowCellValue("AKTIF") != DBNull.Value)
            {
                aktif = Convert.ToBoolean(gridControlHeader.GetFocusedRowCellValue("AKTIF"));
            }
            insertPeriod(gridControlHeader.GetFocusedRowCellValue("KOD").ToString(), Convert.ToDateTime(gridControlHeader.GetFocusedRowCellValue("TARIH1")), Convert.ToDateTime(gridControlHeader.GetFocusedRowCellValue("TARIH2")), aktif);
            PeriodDoldur();
        }
        private void insertPeriod(string kod, DateTime tarih1, DateTime tarih2,bool aktif)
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
        private void updatePeriod(string kod, DateTime tarih1, DateTime tarih2, bool aktif,int logicalref)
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
        private  void PeriodDoldur()
        {

            gridControlHeader.ItemsSource = Command.ReturnDTable(Sqltext.PeriodTumListe(""), "Period");
            tableViewHeader.BestFitColumns();
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            PeriodDoldur();
        }

        private void tableViewHeader_CellValueChanged(object sender, DevExpress.Xpf.Grid.CellValueChangedEventArgs e)
        {
            if (tableViewHeader.FocusedRowHandle > -1)
            {

                if (DXMessageBox.Show("Kayıtı güncellemek istediğinizden emin misiniz?", "Güncelleme Onayı", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
                {
                    if (gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != null && gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
                    {


                        updatePeriod(gridControlHeader.GetFocusedRowCellValue("KOD").ToString(), Convert.ToDateTime(gridControlHeader.GetFocusedRowCellValue("TARIH1")), Convert.ToDateTime(gridControlHeader.GetFocusedRowCellValue("TARIH2")), Convert.ToBoolean(gridControlHeader.GetFocusedRowCellValue("AKTIF")), Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF")));
                    }
                }
              
            }
        }


    }
}
