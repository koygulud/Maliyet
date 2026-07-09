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
    public partial class OperasyonListe : BarManager
    {
        bool init = false;


        public OperasyonListe()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!init)
            {
                init = true;
                OperasyonListeDoldur();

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

       
        
        private void ekle(string kod, string ad)
        {
            insertOperasyon( kod,  ad);

            OperasyonListeDoldur();
        }
        private void duzenle(string kod, string ad,int logicalref)
        {
            updateOperasyon(kod, ad, logicalref);

            OperasyonListeDoldur();
        }
        private void sil(  int logicalref)
        {
            deleteOperasyon(logicalref);

            OperasyonListeDoldur();
        }
        private void insertOperasyon(string kod, string ad)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "Insert INTO ML_"+Sqltext.firmno+"_Operasyon (KOD,AD) VALUES(@param1,@param2 ) ";
            cmdInsert.Parameters.AddWithValue("@param1", kod);
            cmdInsert.Parameters.AddWithValue("@param2", ad);
    
            Command.CommandQuery(cmdInsert);
        }
        private void deleteOperasyon( int logicalref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "delete from  ML_"+Sqltext.firmno+"_Operasyon where LOGICALREF = @param1";
            cmdInsert.Parameters.AddWithValue("@param1", logicalref);
            Command.CommandQuery(cmdInsert);
        }
        private void updateOperasyon(string kod, string ad,int logicalref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "UPDATE ML_"+Sqltext.firmno+"_Operasyon SET  KOD=@param1,AD =@param2 where LOGICALREF = @param3 ";
            cmdInsert.Parameters.AddWithValue("@param1", kod);
            cmdInsert.Parameters.AddWithValue("@param2", ad);
            cmdInsert.Parameters.AddWithValue("@param3", logicalref);
            Command.CommandQuery(cmdInsert);
        }
        private void OperasyonListeDoldur()
        {
            gridControlHeader.ItemsSource = Command.ReturnDTable(Sqltext.OperasyonListe(""), "Ünite Liste");
            tableViewHeader.BestFitColumns();
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            OperasyonListeDoldur();
        }

        private void NewCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            OperasyonKayit Operasyonkayit = new OperasyonKayit();
            if ((bool)Operasyonkayit.ShowDialog())
            {
                ekle(Operasyonkayit.txtKod.Text, Operasyonkayit.txtAd.Text);
            }
        }

        private void EditCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != null && gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
            {
                int logicalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
                
                OperasyonKayit Operasyonkayit = new OperasyonKayit();
                Operasyonkayit.txtKod.Text = gridControlHeader.GetFocusedRowCellValue("KOD").ToString();
                Operasyonkayit.txtAd.Text = gridControlHeader.GetFocusedRowCellValue("AD").ToString();
                if ((bool)Operasyonkayit.ShowDialog())
                { 
                    duzenle(Operasyonkayit.txtKod.Text, Operasyonkayit.txtAd.Text, logicalref);
                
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


    }
}
