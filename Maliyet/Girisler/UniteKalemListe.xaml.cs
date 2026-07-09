using DevExpress.Data.Filtering;
using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.LookUp;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows;


namespace Maliyet.Girisler
{
    /// <summary>
    /// Interaction logic for frmDagitimHazirlik.xaml
    /// </summary>
    public partial class UniteKalemListe : BarManager
    {
        bool init = false;
        CriteriaOperator filtercriteria;

        public UniteKalemListe()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!init)
            {
                init = true;
                lookupdoldur(LookupEditItem,"Urun");
                lookupdoldur(LookupEditItemGrp, "UrunGrup");
                
                UniteKalemListeDoldur();

            }
        }


        private void lookupdoldur(LookUpEditSettings lookupedit,string sorgu)
        {
            lookupedit.ItemsSource = Command.ReturnDTable(Sqltext.LookUpSorgu("", sorgu), "Sorgu");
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

       
        private void tableViewHeader_ValidateRow(object sender, DevExpress.Xpf.Grid.GridRowValidationEventArgs e)
        {
            
        }
          
        private void UniteKalemListeDoldur()
        {

            gridControlHeader.ItemsSource = Command.ReturnDTable(Sqltext.UniteListe(""), "Ünite Liste");
            tableViewHeader.BestFitColumns();
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            UniteKalemListeDoldur();
        }

        private void NewCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
           
        }

       
        private void DeleteCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void tableViewHeader_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {

            if (gridControlHeader.GetFocusedRowCellValue("EMCENTERREF") != null && gridControlHeader.GetFocusedRowCellValue("EMCENTERREF") != DBNull.Value)
            {
                int logicalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("EMCENTERREF"));
                gridControlDetail.ItemsSource = Command.ReturnDTable(Sqltext.UniteKalemListe(" AND UNITEREF=" + logicalref + "  "), "Unite Kalem");
            }
        }

        private void tableViewDetail_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {
            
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
                    int uniteref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("EMCENTERREF"));
                    DataRowView drview = (DataRowView)e.Row;

                    int itemref = 0;
                    if (drview["ITEMREF"] != null && drview["ITEMREF"] != DBNull.Value)
                    {

                     itemref =   Convert.ToInt32(drview["ITEMREF"]);

                    }
                    string itemgrp = "";
                    if ( drview["ITEMGRP"] != null &&  drview["ITEMGRP"] != DBNull.Value)
                    {

                        itemgrp = drview["ITEMGRP"].ToString();

                    }
                       
                    insertUniteKalem(uniteref, itemref, itemgrp);
                }
                catch (Exception ex)
                {
                    DXMessageBox.Show(ex.Message);
                }
                tableViewHeader_FocusedRowChanged(null, null);
            }
            
        }
        private void insertUniteKalem(int uniteref, int itemref,string itemgrp)
        {
            if (itemgrp.Length > 0 && itemref > 0)
            {
                DXMessageBox.Show("Ürün ve Ürün Gurubu aynı anda girilemez. İşlem İptal edildi.", "", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "Insert INTO ML_"+Sqltext.firmno+"_UNITE_KALEM(UNITEREF,ITEMREF,ITEMGRP) VALUES(@param1,@param2,@param3 ) ";
            cmdInsert.Parameters.AddWithValue("@param1", uniteref);
            cmdInsert.Parameters.AddWithValue("@param2", itemref);
            cmdInsert.Parameters.AddWithValue("@param3", itemgrp);
            Command.CommandQuery(cmdInsert);
        }
        private void updateUniteKalem(int uniteref, int itemref, int logicalref,string itemgrp)
        {
            if (itemgrp.Length > 0 && itemref > 0)
            {
                DXMessageBox.Show("Ürün ve Ürün Gurubu aynı anda girilemez. İşlem İptal edildi.", "", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            SqlCommand cmdUpdate = new SqlCommand();
            cmdUpdate.CommandText = "update ML_"+Sqltext.firmno+"_UNITE_KALEM set UNITEREF=@param1,ITEMREF=@param2,ITEMGRP=@param4 where LOGICALREF = @param3";
            cmdUpdate.Parameters.AddWithValue("@param1", uniteref);
            cmdUpdate.Parameters.AddWithValue("@param2", itemref);
            cmdUpdate.Parameters.AddWithValue("@param3", logicalref);
            cmdUpdate.Parameters.AddWithValue("@param4", itemgrp);
            Command.CommandQuery(cmdUpdate);
        }

        private void tableViewDetail_CellValueChanged(object sender, DevExpress.Xpf.Grid.CellValueChangedEventArgs e)
        {
            if (tableViewDetail.FocusedRowHandle > -1)
            {

                if (DXMessageBox.Show("Kayıtı güncellemek istediğinizden emin misiniz?", "Güncelleme Onayı", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
                {
                    if (gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != null && gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
                    {
                        int uniteref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("EMCENTERREF"));
                     
                        int logicalref     = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("LOGICALREF"));
                      
                        int itemref = 0;
                        if (gridControlDetail.GetFocusedRowCellValue("ITEMREF") != null && gridControlDetail.GetFocusedRowCellValue("ITEMREF") != DBNull.Value)
                        {

                            itemref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("ITEMREF"));

                        }
                        string itemgrp = "";
                        if (gridControlDetail.GetFocusedRowCellValue("ITEMGRP") != null && gridControlDetail.GetFocusedRowCellValue("ITEMGRP") != DBNull.Value)
                        {

                            itemgrp = gridControlDetail.GetFocusedRowCellValue("ITEMGRP").ToString();

                        }
                        updateUniteKalem(uniteref, itemref, logicalref, itemgrp);
                    }
                }
                tableViewHeader_FocusedRowChanged(null, null);
            }
            
        }

        private void tableViewDetail_InitNewRow(object sender, DevExpress.Xpf.Grid.InitNewRowEventArgs e)
        {

        }

        private void DeleteCommandBarButtonDetailItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (DXMessageBox.Show("Kayıtı silmek istediğinizden emin misiniz?", "Silme Onayı", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {
                
                if (gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != null && gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
                {
                    int logicalref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("LOGICALREF"));
                    DeleteUniteKalem(logicalref);
                }
                tableViewHeader_FocusedRowChanged(null, null);
            }
        }
        private void DeleteUniteKalem(int logicalref)
        {

            SqlCommand cmddelete = new SqlCommand();
            cmddelete.CommandText = "delete from  ML_"+Sqltext.firmno+"_UNITE_KALEM   where LOGICALREF = @param1  ";
            cmddelete.Parameters.AddWithValue("@param1", logicalref);

            Command.CommandQuery(cmddelete);
        }

        private void GridColumn_Loaded(object sender, RoutedEventArgs e)
        {

        }


        private void PART_GridControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                int kaynakuniteref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("EMCENTERREF"));

                string filtre = " [LOGICALREF]<>'" + kaynakuniteref + "'";
                filtercriteria = CriteriaOperator.Parse(filtre);
                ((GridControl)(sender)).FilterCriteria = filtercriteria;
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message);
            }
        }




    }
}
