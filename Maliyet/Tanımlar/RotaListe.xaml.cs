using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid.LookUp;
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
    public partial class RotaListe : BarManager
    {
        bool init = false;

        
        public RotaListe()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!init)
            {
                init = true;
                lookupdoldur(LookupEditRotaOperasyon);
                RotaListeDoldur();
            }
        }
        
        private void lookupdoldur(LookUpEditSettings lookupedit)
        {
            lookupedit.ItemsSource = Command.ReturnDTable(Sqltext.LookUpSorgu("", "RotaOperasyon"), "Sorgu");

            lookupedit.DisplayMember = "AD";
            lookupedit.ValueMember = "LOGICALREF";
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

       
        
        private void ekle(string kod, string ad)
        {
            insertRota( kod,  ad);

            RotaListeDoldur();
        }
        private void duzenle(string kod, string ad,int logicalref)
        {
            updateRota(kod, ad, logicalref);

            RotaListeDoldur();
        }
        private void sil(  int logicalref)
        {
            deleteRota(logicalref);

            RotaListeDoldur();
        }
        private void insertRota(string kod, string ad)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "Insert INTO ML_"+Sqltext.firmno+"_ROTA (KOD,AD) VALUES(@param1,@param2 ) ";
            cmdInsert.Parameters.AddWithValue("@param1", kod);
            cmdInsert.Parameters.AddWithValue("@param2", ad);
    
            Command.CommandQuery(cmdInsert);
        }
        private void insertRotaOperasyon(int sira, int rotaref,int operasyonref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "Insert INTO ML_"+Sqltext.firmno+"_ROTA_OPERASYON (SIRA,ROTAREF,OPERASYONREF) VALUES(@param1,@param2,@param3 ) ";
            cmdInsert.Parameters.AddWithValue("@param1", sira);
            cmdInsert.Parameters.AddWithValue("@param2", rotaref);
            cmdInsert.Parameters.AddWithValue("@param3", operasyonref);
            Command.CommandQuery(cmdInsert);
        }
 

        private void DeleteRotaOperasyon(  int rotaoperasyonref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "delete from  ML_"+Sqltext.firmno+"_ROTA_OPERASYON   where LOGICALREF = @param1  ";
            cmdInsert.Parameters.AddWithValue("@param1", rotaoperasyonref);
          
            Command.CommandQuery(cmdInsert);
        }

        private void deleteRota( int logicalref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "delete from  ML_"+Sqltext.firmno+"_ROTA where LOGICALREF = @param1";
            cmdInsert.Parameters.AddWithValue("@param1", logicalref);
            Command.CommandQuery(cmdInsert);
        }
        private void updateRota(string kod, string ad,int logicalref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "UPDATE ML_"+Sqltext.firmno+"_ROTA SET  KOD=@param1,AD =@param2 where LOGICALREF = @param3 ";
            cmdInsert.Parameters.AddWithValue("@param1", kod);
            cmdInsert.Parameters.AddWithValue("@param2", ad);
            cmdInsert.Parameters.AddWithValue("@param3", logicalref);
            Command.CommandQuery(cmdInsert);
        }
        private void RotaListeDoldur()
        {
            gridControlHeader.ItemsSource = Command.ReturnDTable(Sqltext.RotaListe(""), "Rota Liste");
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            lookupdoldur(LookupEditRotaOperasyon);
            RotaListeDoldur();
        }

        private void NewCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            RotaKayit Rotakayit = new RotaKayit();
            if ((bool)Rotakayit.ShowDialog())
            {
                ekle(Rotakayit.txtKod.Text, Rotakayit.txtAd.Text);
            }
        }

        private void EditCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != null && gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
            {
                int logicalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
                
                RotaKayit Rotakayit = new RotaKayit();
                Rotakayit.txtKod.Text = gridControlHeader.GetFocusedRowCellValue("KOD").ToString();
                Rotakayit.txtAd.Text = gridControlHeader.GetFocusedRowCellValue("AD").ToString();
             
                if ((bool)Rotakayit.ShowDialog())
                { 
                    duzenle(Rotakayit.txtKod.Text, Rotakayit.txtAd.Text, logicalref);
                    
                }
            }
        }

        private void DeleteCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
           if( DXMessageBox.Show("Kayıtı silmek istediğinizden emin misiniz?","Silme Onayı", MessageBoxButton.OKCancel,MessageBoxImage.Question)==MessageBoxResult.OK )
            {
                if(gridControlHeader.GetFocusedRowCellValue("LOGICALREF")!=null && gridControlHeader.GetFocusedRowCellValue("LOGICALREF")!=DBNull.Value)
                {
                int logicalref =Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
                sil(logicalref);
            }
           }
        }

        private void btnRotaHareket_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void tableViewDetail_InitNewRow(object sender, DevExpress.Xpf.Grid.InitNewRowEventArgs e)
        {

            gridControlDetail.SetFocusedRowCellValue("SIRA", gridControlDetail.VisibleRowCount+1);
        }

        private void tableViewDetail_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {
          
        }

       
        private void DeleteCommandBarButtonDetailItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if( DXMessageBox.Show("Kayıtı silmek istediğinizden emin misiniz?","Silme Onayı", MessageBoxButton.OKCancel,MessageBoxImage.Question)==MessageBoxResult.OK )
            {
                if (gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != null && gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
                {
                int logicalref =Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("LOGICALREF"));
                DeleteRotaOperasyon(logicalref);
                tableViewHeader_FocusedRowChanged(null, null);
            }
           }
            
        }

        private void tableViewDetail_ValidateRow(object sender, DevExpress.Xpf.Grid.GridRowValidationEventArgs e)
        {
            if (e.Row == null)
            {
                return;
            }


            if (((DataRowView)e.Row).IsNew)
            {
                try
                {
                    int rotaref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
                    DataRowView drview = (DataRowView)e.Row;

                    insertRotaOperasyon(Convert.ToInt32(drview["SIRA"]), rotaref, Convert.ToInt32(drview["OPERASYONREF"]));
                }
                catch (Exception ex)
                {
                    DXMessageBox.Show(ex.Message);
                }
            }

        }

        private void tableViewHeader_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {
            if (gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != null && gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
            {
                int logicalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
                gridControlDetail.ItemsSource = Command.ReturnDTable(Sqltext.RotaOperasyon(" AND ROTAREF=" + logicalref + " ORDER BY SIRA"), "Rota Operasyon");
            }
        }

        private void tableViewDetail_CellValueChanged(object sender, DevExpress.Xpf.Grid.CellValueChangedEventArgs e)
        {
            if (tableViewDetail.FocusedRowHandle > -1)
            {

                if (DXMessageBox.Show("Kayıtı güncellemek istediğinizden emin misiniz?", "Güncelleme Onayı", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
                {
                    if (gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != null && gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
                    {
                        int logicalref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("LOGICALREF"));
                        int sira = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("SIRA"));
                        int rotaref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("ROTAREF"));
                        int operasyonref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("OPERASYONREF"));
                        updateRotaOperasyon(sira, rotaref, operasyonref, logicalref);
                    }
                }
                tableViewHeader_FocusedRowChanged(null, null);
            }
        }
        private void updateRotaOperasyon(int sira, int rotaref, int operasyonref,int logicalref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "UPDATE ML_"+Sqltext.firmno+"_ROTA_OPERASYON SET  SIRA=@param1,ROTAREF =@param2,OPERASYONREF=@param3 where LOGICALREF = @param4 ";
            cmdInsert.Parameters.AddWithValue("@param1", sira);
            cmdInsert.Parameters.AddWithValue("@param2", rotaref);
            cmdInsert.Parameters.AddWithValue("@param3", operasyonref);
            cmdInsert.Parameters.AddWithValue("@param4", logicalref);
            Command.CommandQuery(cmdInsert);
        }
         

        


    }
}
