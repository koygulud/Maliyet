using DevExpress.Data.Filtering;
using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.LookUp;
using Maliyet.Girisler;
using Maliyet.Raporlar;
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
    public partial class ReceteListe : BarManager
    {
        bool init = false;
        CriteriaOperator filtercriteria;
        GridControl gridControlItem;
        public ReceteListe()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!init)
            {
                init = true;
                lookupdoldur();
                ReceteListeDoldur();

            }
        }
        private void lookupdoldur()
        { 
            lookupdoldur(lookUpRotaOperasyon);
            lookupdoldur(lookUpUrun2);
            lookupdoldur(lookUpBirim2);
        }
        private void lookupdoldur(LookUpEditSettings lookupedit)
        {
            lookupedit.ItemsSource = Command.ReturnDTable(Sqltext.LookUpSorgu("", lookupedit.Name.Replace("lookUp", "")), "Sorgu");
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
                if (tabbedGroup.SelectedItem.Name == "LayoutPanelReport")
                {
                    tableViewReport.ExportToXls(dlg.FileName + ".xls");
                }
                else
                {
                    tableViewHeader.ExportToXls(dlg.FileName + ".xls");
                }
               

                DXMessageBox.Show("Aktarım Tamamlandı", "", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

       
        private void tableViewHeader_ValidateRow(object sender, DevExpress.Xpf.Grid.GridRowValidationEventArgs e)
        {
            if (((DataRowView)e.Row).IsNew)
            {
                //ekle();
                ReceteListeDoldur();
            }
        }
        private void ekle(string specode,  int rotaref,int ay1,int gun1,int ay2,int gun2,int carpan)
        {
            insertRecete(specode, rotaref, ay1, gun1 ,ay2,gun2,carpan);
            ReceteListeDoldur();
        }
        private void duzenle(string specode, int rotaref, int ay1, int gun1, int ay2, int gun2, int carpan,int logicalref)
        {
            updateRecete(specode, rotaref, ay1, gun1, ay2, gun2, carpan,logicalref);
            ReceteListeDoldur();
        }
        private void ReceteListeDoldur()
        { 
            gridControlHeader.ItemsSource = Command.ReturnDTable(Sqltext.ReceteListe(""), "Recete Liste");
            tableViewHeader.BestFitColumns();
 
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            lookupdoldur();
            ReceteListeDoldur();
        }

        private void NewCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            ReceteKayit recetekayit = new ReceteKayit();
            if ((bool)recetekayit.ShowDialog())
            {
                ekle(recetekayit.lookUpUrunGrup.EditValue.ToString(), Convert.ToInt32(recetekayit.lookUpRota.EditValue), Convert.ToInt32(recetekayit.txtAy1.EditValue), Convert.ToInt32(recetekayit.txtGun1.EditValue), Convert.ToInt32(recetekayit.txtAy2.EditValue), Convert.ToInt32(recetekayit.txtGun2.EditValue),Convert.ToInt32(recetekayit.txtCarpan.EditValue));
            }
        }

        private void EditCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != null && gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
            {
                int logicalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));

                ReceteKayit recetekayit = new ReceteKayit();
                DataTable dt = Command.ReturnDTable( "SELECT * FROM ML_"+Sqltext.firmno+"_RECETE RECETE WHERE LOGICALREF ="+logicalref , "Sorgu");
                recetekayit.lookUpUrunGrup.EditValue = dt.Rows[0]["SPECODE"];
                recetekayit.lookUpRota.EditValue = dt.Rows[0]["ROTAREF"];
                recetekayit.txtAy1.EditValue = dt.Rows[0]["AY1"];
                recetekayit.txtAy2.EditValue = dt.Rows[0]["AY2"];
                recetekayit.txtGun1.EditValue = dt.Rows[0]["GUN1"];
                recetekayit.txtGun2.EditValue = dt.Rows[0]["GUN2"];
                recetekayit.txtCarpan.EditValue = dt.Rows[0]["CARPAN"];
               // recetekayit.
                if ((bool)recetekayit.ShowDialog())
                {
                    duzenle(recetekayit.lookUpUrunGrup.EditValue.ToString(),Convert.ToInt32( recetekayit.lookUpRota.EditValue),Convert.ToInt32( recetekayit.txtAy1.EditValue),Convert.ToInt32(  recetekayit.txtGun1.EditValue),Convert.ToInt32( recetekayit.txtAy2.EditValue),Convert.ToInt32( recetekayit.txtGun2.EditValue),  Convert.ToInt32( recetekayit.txtCarpan.EditValue),  logicalref );
                }
            }             
        }
        private int insertRecete(string specode, int rotaref,int ay1,int gun1,int ay2,int gun2,int carpan)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "Insert INTO ML_"+Sqltext.firmno+"_Recete ( SPECODE, ROTAREF, GUN1,AY1 ,GUN2,AY2,CARPAN) VALUES(@param1,@param2,@param3,@param4,@param5,@param6,@param7 )  ; SELECT SCOPE_IDENTITY();";
            cmdInsert.Parameters.AddWithValue("@param1", specode);
            cmdInsert.Parameters.AddWithValue("@param2", rotaref);
            cmdInsert.Parameters.AddWithValue("@param3", gun1);
            cmdInsert.Parameters.AddWithValue("@param4", ay1);
            cmdInsert.Parameters.AddWithValue("@param5", gun2);
            cmdInsert.Parameters.AddWithValue("@param6", ay2);
            cmdInsert.Parameters.AddWithValue("@param7", carpan);
            return Convert.ToInt32(Command.ExecuteScalar(cmdInsert));
        }
        private void deleteRecete(int logicalref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "delete from  ML_"+Sqltext.firmno+"_Recete where LOGICALREF = @param1";
            cmdInsert.Parameters.AddWithValue("@param1", logicalref);
            Command.CommandQuery(cmdInsert);
        }
        private void updateRecete(string specode, int rotaref, int ay1, int gun1, int ay2, int gun2, int carpan, int logicalref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "UPDATE ML_"+Sqltext.firmno+"_RECETE SET  SPECODE=@param1,ROTAREF =@param2, GUN1 = @param3,AY1=@param4,GUN2=@param5,AY2 =@param6,CARPAN=@param7 where LOGICALREF = @param8 ";
            cmdInsert.Parameters.AddWithValue("@param1", specode);
            cmdInsert.Parameters.AddWithValue("@param2", rotaref);
            cmdInsert.Parameters.AddWithValue("@param3", gun1);
            cmdInsert.Parameters.AddWithValue("@param4", ay1);
            cmdInsert.Parameters.AddWithValue("@param5", gun2);
            cmdInsert.Parameters.AddWithValue("@param6", ay2);
            cmdInsert.Parameters.AddWithValue("@param7", carpan);
            cmdInsert.Parameters.AddWithValue("@param8", logicalref);
            Command.CommandQuery(cmdInsert);
        }
        private void DeleteReceteDetay(  int logicalref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "DELETE  ML_"+Sqltext.firmno+"_Recete_DETAY where LOGICALREF = @param1 ";
            cmdInsert.Parameters.AddWithValue("@param1", logicalref);
            Command.CommandQuery(cmdInsert);
            tableViewHeader_FocusedRowChanged(null, null);
        }
        private void DeleteRecete(int logicalref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "DELETE  ML_"+Sqltext.firmno+"_Recete where LOGICALREF = @param1 ";
            cmdInsert.Parameters.AddWithValue("@param1", logicalref);

            Command.CommandQuery(cmdInsert);
            ReceteListeDoldur();
        }
        private void DeleteCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (DXMessageBox.Show("Kayıtı silmek istediğinizden emin misiniz?", "Silme Onayı", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {
                if (gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != null && gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
                {
                    int logicalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
                    DeleteRecete(logicalref);
                }
            }
        }
         

        private void DeleteCommandBarButtonDetailItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (DXMessageBox.Show("Kayıtı silmek istediğinizden emin misiniz?", "Silme Onayı", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {
                if (gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != null && gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
                {
                    int logicalref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("LOGICALREF"));
                     DeleteReceteDetay(logicalref);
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
                    int receteref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
                    int operasyonref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("OPERASYONREF"));
                    int itemref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("ITEMREF"));
                    decimal miktar = Convert.ToDecimal(gridControlDetail.GetFocusedRowCellValue("MIKTAR"));
                    int birimref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("BIRIMREF"));
                    DataRowView drview = (DataRowView)e.Row;

                    insertReceteDetay(receteref, operasyonref, itemref, miktar,birimref);
                }
                catch (Exception ex)
                {
                    DXMessageBox.Show(ex.Message);
                }
            }

        }
        private void insertReceteDetay(int receteref, int operasyonref, int itemref,decimal miktar,int birimref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "INSERT INTO  ML_"+Sqltext.firmno+"_RECETE_DETAY   ( RECETEREF,OPERASYONREF ,ITEMREF,MIKTAR,BIRIMREF)VALUES (@param1,@param2,@param3,@param4,@param5)   ";
            cmdInsert.Parameters.AddWithValue("@param1", receteref);
            cmdInsert.Parameters.AddWithValue("@param2", operasyonref);
            cmdInsert.Parameters.AddWithValue("@param3", itemref);
            cmdInsert.Parameters.AddWithValue("@param4", miktar);
            cmdInsert.Parameters.AddWithValue("@param5", birimref);
            Command.CommandQuery(cmdInsert);
        }
        private void updateReceteDetay(int receteref, int operasyonref, int itemref, decimal miktar, int birimref,int logicalref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "UPDATE ML_"+Sqltext.firmno+"_RECETE_DETAY   SET RECETEREF = @param1,OPERASYONREF=@param2 ,ITEMREF=@param3,MIKTAR=@param4,BIRIMREF=@param5  where LOGICALREF = @param6  ";
            cmdInsert.Parameters.AddWithValue("@param1", receteref);
            cmdInsert.Parameters.AddWithValue("@param2", operasyonref);
            cmdInsert.Parameters.AddWithValue("@param3", itemref);
            cmdInsert.Parameters.AddWithValue("@param4", miktar);
            cmdInsert.Parameters.AddWithValue("@param5", birimref);
            cmdInsert.Parameters.AddWithValue("@param6", logicalref);
            Command.CommandQuery(cmdInsert);
        }
        private void tableViewHeader_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {
            if (gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != null && gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
            {
                int logicalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
                gridControlDetail.ItemsSource = Command.ReturnDTable(Sqltext.ReceteDetay(" AND RECETEREF=" + logicalref + " "), "Recete Detay");
            }
        }

        private void tableViewDetail_InitNewRow(object sender, DevExpress.Xpf.Grid.InitNewRowEventArgs e)
        {

        }

        private void tableViewDetail_CellValueChanged(object sender, DevExpress.Xpf.Grid.CellValueChangedEventArgs e)
        {
           
                if (e.Column.FieldName == "ITEMREF")
                {
                    if (gridControlDetail.GetFocusedRowCellValue("ITEMREF") == null || gridControlDetail.GetFocusedRowCellValue("ITEMREF") == DBNull.Value)
                    {
                        return;
                    }
                    int itemref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("ITEMREF"));
                    SqlCommand cmdInsert = new SqlCommand();
                    cmdInsert.CommandText = "SELECT LOGICALREF FROM LG_"+Sqltext.firmno+"_UNITSETL WHERE UNITSETREF=(SELECT UNITSETREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF=@param1) AND MAINUNIT=1 ";
                    cmdInsert.Parameters.AddWithValue("@param1", itemref);

                    int birimref = Convert.ToInt32(Command.ReturnScalar(cmdInsert));

                    SqlCommand cmdSelect = new SqlCommand();
                    cmdSelect.CommandText = "SELECT UNITSETREF FROM LG_"+Sqltext.firmno+"_UNITSETL WHERE UNITSETREF=(SELECT UNITSETREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF=@param1) AND MAINUNIT=1 ";
                    cmdSelect.Parameters.AddWithValue("@param1", itemref);

                    int unitsetref = Convert.ToInt32(Command.ReturnScalar(cmdSelect));
                    gridControlDetail.SetFocusedRowCellValue("BIRIMREF", birimref);

                 

                }
                if (tableViewDetail.FocusedRowHandle > -1)
                {

                    if (DXMessageBox.Show("Kayıtı güncellemek istediğinizden emin misiniz?", "Güncelleme Onayı", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
                    {
                        if (gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != null && gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
                        {
                            int logicalref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("LOGICALREF"));
                            int receteref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("RECETEREF"));
                            int itemref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("ITEMREF"));
                            int operasyonref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("OPERASYONREF"));
                            decimal miktar = Convert.ToDecimal(gridControlDetail.GetFocusedRowCellValue("MIKTAR"));
                            int birimref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("BIRIMREF"));
                            updateReceteDetay(receteref, operasyonref, itemref, miktar, birimref,logicalref);
                        }
                    }
                    tableViewHeader_FocusedRowChanged(null, null);
                }
            
        }

        private void tableViewDetail_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {
            
        }

        private void PART_GridControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (gridControlDetail.GetFocusedRowCellValue("ITEMREF") != null && gridControlDetail.GetFocusedRowCellValue("ITEMREF") != DBNull.Value)
            {
                int itemref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("ITEMREF"));
                SqlCommand cmdSelect = new SqlCommand();
                cmdSelect.CommandText = "SELECT UNITSETREF FROM LG_"+Sqltext.firmno+"_UNITSETL WHERE UNITSETREF=(SELECT UNITSETREF FROM LG_"+Sqltext.firmno+"_ITEMS WHERE LOGICALREF=@param1) AND MAINUNIT=1 ";
                cmdSelect.Parameters.AddWithValue("@param1", itemref);

                int unitsetref = Convert.ToInt32(Command.ReturnScalar(cmdSelect));


                string filtre = " [UNITSETREF]='" + unitsetref + "'";
                filtercriteria = CriteriaOperator.Parse(filtre);
                ((GridControl)(sender)).FilterCriteria = filtercriteria;
                   
               

            }
            else
            {
                string filtre = "";
                filtercriteria = CriteriaOperator.Parse(filtre);
              ((GridControl)(sender)).FilterCriteria = filtercriteria; 
                 
            }
        }

        private void CopyCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != null && gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
            {
                int sourcereceteref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));

                ReceteKayit recetekayit = new ReceteKayit();
                DataTable dt = Command.ReturnDTable("SELECT * FROM ML_"+Sqltext.firmno+"_RECETE RECETE WHERE LOGICALREF =" + sourcereceteref, "Sorgu");

                recetekayit.lookUpUrunGrup.EditValue = dt.Rows[0]["SPECODE"];
                recetekayit.lookUpRota.EditValue = dt.Rows[0]["ROTAREF"];
                recetekayit.txtAy1.EditValue = dt.Rows[0]["AY1"];
                recetekayit.txtAy2.EditValue = dt.Rows[0]["AY2"];
                recetekayit.txtGun1.EditValue = dt.Rows[0]["GUN1"];
                recetekayit.txtGun2.EditValue = dt.Rows[0]["GUN2"];
                recetekayit.txtCarpan.EditValue = dt.Rows[0]["CARPAN"];


                if ((bool)recetekayit.ShowDialog())
                {
                    int destreceteref = insertRecete(recetekayit.lookUpUrunGrup.EditValue.ToString(), Convert.ToInt32(recetekayit.lookUpRota.EditValue), Convert.ToInt32(recetekayit.txtAy1.EditValue), Convert.ToInt32(recetekayit.txtGun1.EditValue), Convert.ToInt32(recetekayit.txtAy2.EditValue), Convert.ToInt32(recetekayit.txtGun2.EditValue), Convert.ToInt32(recetekayit.txtCarpan.EditValue));
 
                    SqlCommand cmdInsert = new SqlCommand();
                    cmdInsert.CommandText = "INSERT INTO  ML_"+Sqltext.firmno+"_RECETE_DETAY   ( RECETEREF,OPERASYONREF ,ITEMREF,MIKTAR,BIRIMREF) SELECT @param1 as RECETEREF,OPERASYONREF ,ITEMREF,MIKTAR,BIRIMREF FROM ML_"+Sqltext.firmno+"_RECETE_DETAY   WHERE RECETEREF =@param2  ";
                    cmdInsert.Parameters.AddWithValue("@param1", destreceteref);
                    cmdInsert.Parameters.AddWithValue("@param2", sourcereceteref);
                    Command.CommandQuery(cmdInsert);

                    ReceteListeDoldur();
                    tableViewHeader.FocusedRowHandle = gridControlHeader.VisibleRowCount-1;
                }
            }
        }

        private void btnNotFound_Click_1(object sender, ItemClickEventArgs e)
        {
            RecetesizUrunGrupDialog recetesiz = new RecetesizUrunGrupDialog();
            recetesiz.ShowDialog();
        }

        private void TabbedGroup_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
            if(e.Item.Name == "LayoutPanelReport")
            {

                gridControlReport.ItemsSource = Command.ReturnDTable(Sqltext.ReceteRaporu(""), "Recete Liste");
                tableViewReport.BestFitColumns();
                 
            }
            else
            { 
                ReceteListeDoldur();
            }
        }
    }
}
