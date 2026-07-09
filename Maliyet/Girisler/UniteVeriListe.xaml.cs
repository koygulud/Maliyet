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
    public partial class UniteVeriListe : BarManager
    {
        bool init = false;

    
        public UniteVeriListe()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!init)
            {
                init = true;
                UniteVeriListeDoldur();
            }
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

        
        private void UniteVeriListeDoldur()
        {

            gridControlHeader.ItemsSource = Command.ReturnDTable(Sqltext.UniteVeriListe(""), "Ünite Veri Liste");
            tableViewHeader.BestFitColumns();
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            UniteVeriListeDoldur();
        }

        private void NewCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            UniteVeriKayit uniteveriKayit = new UniteVeriKayit();
            if ((bool)uniteveriKayit.ShowDialog())
            {
                UniteVeriListeDoldur();
            }
        }

        private void EditCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if(gridControlHeader.GetFocusedRowCellValue("LOGICALREF")!=null && gridControlHeader.GetFocusedRowCellValue("LOGICALREF") !=DBNull.Value)
            {
                UniteVeriKayit uniteveriKayit = new UniteVeriKayit();
                int _icmalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
                uniteveriKayit.icmalref = _icmalref;
                if ((bool)uniteveriKayit.ShowDialog())
                {
                    UniteVeriListeDoldur();
                }

            }
                  else
            {
                DXMessageBox.Show("Seçili ünite bulunamadı. Lütfen ünite seçiniz.");

            }

        }

        private void DeleteCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (DXMessageBox.Show("Seçili kayıtı silmek istediğinze emin misiniz?", "", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            {
                return;
            }
            int _icmalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
        }

        private void tableViewHeader_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {

            if(e.Column.FieldName=="AUTO") 
            {
                object objlogref = gridControlHeader.GetFocusedRowCellValue("LOGICALREF");
                if(objlogref!=null && objlogref!=DBNull.Value)
                { 
                    
                    int logicalref = Convert.ToInt32(objlogref);
                    SqlCommand cmdUpdate = new SqlCommand();  
                    cmdUpdate.CommandText = "UPDATE   ML_"+Sqltext.firmno+"_ICMAL  SET AUTO=@param2  where LOGICALREF=@param1  ";
                    cmdUpdate.Parameters.AddWithValue("@param1", logicalref);
                    cmdUpdate.Parameters.AddWithValue("@param2", e.Value);
                    Command.CommandQuery(cmdUpdate); 
                }

          
            }
     

        }
    }
}
