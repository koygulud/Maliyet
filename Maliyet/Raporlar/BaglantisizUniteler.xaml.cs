using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using Maliyet.Girisler;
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
    public partial class BaglantisizUniteler : BarManager
    {
        bool init = false;


        public BaglantisizUniteler()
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
            if (tabView.SelectedItem.Name == pnlSatinAlma.Name)
            {
                tableViewHeader.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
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
                    tableViewHeader.ExportToXls(dlg.FileName + ".xls");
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

            if (tabView.SelectedItem.Name == pnlSatinAlma.Name)
            {
                gridControlHeader.ItemsSource = Command.ReturnDTable(Sqltext.BaglantisizUniteListe("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Sorgu");
            }
          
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

        private void btnCalculate_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (barRadioComboboxPeriod.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Period Seçiniz");
                return;
            }
            int periodref = Convert.ToInt32(barRadioComboboxPeriod.EditValue);
            Command.ExecuteScalar("EXEC "+Sqltext.logodatabase+"..sp_ML_"+Sqltext.firmno+"_ICMAL_AUTOINSERT " + periodref);

            int scalar =Convert.ToInt32( Command.ExecuteScalar("SELECT COUNT(*) FROM ML_"+Sqltext.firmno+"_ICMAL_PERIOD WHERE PERIODREF = "+ periodref + " AND LOGICALREF IN(select DISTINCT ICMALPERIODREF from ML_"+Sqltext.firmno+"_ICMAL_PERIOD_DETAY where AUTOINSERT = 1)"));
            SorguDoldur();
            if(scalar==0)
            {
                MessageBox.Show("Güncellenecek kayıt bulunamadı.");

            }
            else
            {
                MessageBox.Show("İşlem tamamlandı. " + scalar + " kayıt güncellendi.");

            }


        }

        private void EditCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != null && gridControlHeader.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
            {
                UniteVeriKayit uniteveriKayit = new UniteVeriKayit();
                int _icmalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
                uniteveriKayit.icmalref = _icmalref;
                if ((bool)uniteveriKayit.ShowDialog())
                {
                    SorguDoldur();
                }
            }
            else
            {
                DXMessageBox.Show("Seçili ünite bulunamadı. Lütfen ünite seçiniz.");
            }
        }
    }
}
