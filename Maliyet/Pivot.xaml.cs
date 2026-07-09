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


namespace Maliyet
{
    /// <summary>
    /// Interaction logic for frmDagitimHazirlik.xaml
    /// </summary>
    public partial class Pivot : BarManager
    {
        bool init = false;


        public Pivot()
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
                SorguDoldur();

            }
        }

      




        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
              
        }
         
        private void btnPrint_ItemClick(object sender, ItemClickEventArgs e)
        {
             
                pivotControlHeader.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
            
        }

        private void btnExcel_Click_1(object sender, ItemClickEventArgs e)
        {
            var dlg = new SaveFileDialog();
            //dlg.Filter = "*.xls";
            var result = dlg.ShowDialog();

            if (result == true)
            {

             
                    pivotControlHeader.ExportToXls(dlg.FileName + ".xls");
             }
                DXMessageBox.Show("Aktarım Tamamlandı", "", MessageBoxButton.OK, MessageBoxImage.Information);
          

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


           // pivotControlHeader.DataSource = Command.ReturnDTable(sqltext.PivotTest("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Dönem Sonu Stok");
   
           // pivotControlHeader2.DataSource = Command.ReturnDTable(sqltext.PivotTestDagilim("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Dönem Sonu Stok");
            DataTable dt =Command.ReturnDTable(Sqltext.KaynakHedefUniteOran("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Dönem Sonu Stok");
            pivotControlHeader3.DataSource = dt;
            gridControlHeader.ItemsSource = dt;
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            SorguDoldur();
        }
        private void PeriodDoldur()
        {

            radioComboboxPeriod.ItemsSource = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            radioComboboxPeriod.DisplayMember = "KOD";
            radioComboboxPeriod.ValueMember   = "LOGICALREF";

        }

        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            //SorguDoldur();       
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

    }
}
