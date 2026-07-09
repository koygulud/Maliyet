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
    public partial class AylıkEkimDüzeltme : BarManager
    {
        bool init = false;
        bool bestfit= false;
        string versiyon = "";
        public AylıkEkimDüzeltme()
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
            int rowhanle = gridControlHeader.View.FocusedRowHandle;
            
          
            gridControlHeader.ItemsSource = Command.ReturnDTable(Sqltext.YarimamulDuzeltme("",  barRadioComboboxPeriod.EditValue.ToString(),versiyon), "Sorgu");
            gridControlHeader.View.FocusedRowHandle = rowhanle;
            if (!bestfit)
            {
                tableViewHeader.BestFitColumns();
                bestfit = true;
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
            radioComboboxPeriod.ValueMember = "KOD";
 
        }

        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            //SorguDoldur();       
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

        private void tableViewHeader_CellValueChanged(object sender, DevExpress.Xpf.Grid.CellValueChangedEventArgs e)
        {
            try
            {
                if (e.Column.FieldName == "Çimlenme Çöp")
                {
                    string versiyon = "";
                    float cimlenmecop = Convert.ToSingle(gridControlHeader.GetFocusedRowCellValue("Çimlenme Çöp"));
                    float dsstok = Convert.ToSingle(gridControlHeader.GetFocusedRowCellValue("DsStok"));
                    int logicalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("LOGICALREF"));
                    cimlenmecop = Math.Abs(cimlenmecop) *-1;
                    if(dsstok+cimlenmecop<0)
                    {
                        MessageBox.Show("Dönem sonu negatif bir sayı olamaz. İşlem İptal edildi.");
                        SorguDoldur();
                        return;
                    }
                    SqlCommand cmdUpdate = new SqlCommand();
                    cmdUpdate.CommandText = " \r\n" +
                    "UPDATE   [ML_"+Sqltext.firmno+"_"+versiyon+"_YARIMAMUL_MIKTAR_DUZELTME_" + barRadioComboboxPeriod.EditValue.ToString() + "] SET [Çimlenme Çöp] =@param1 where LOGICALREF = @param2";
                    cmdUpdate.Parameters.AddWithValue("@param1", cimlenmecop);
                    cmdUpdate.Parameters.AddWithValue("@param2", logicalref);

                    Convert.ToInt32(Command.ReturnScalar(cmdUpdate));

                    SqlCommand cmdUpdate2 = new SqlCommand();
                    cmdUpdate2.CommandText = "UPDATE [ML_"+Sqltext.firmno+"_"+versiyon+"_YARIMAMUL_MIKTAR_DUZELTME_" + barRadioComboboxPeriod.EditValue.ToString() + "] SET  DsStok=  (ISNULL(Stok,0))  + (ISNULL(Üretim,0))  + (ISNULL(Sarf,0))  + (ISNULL(Bedelsiz,0))  + (ISNULL(Çöp,0))  + (ISNULL(Satış,0)) +  (ISNULL(Transfer,0)) +  (ISNULL([Çimlenme Çöp],0)) where LOGICALREF =  @param2";
                    cmdUpdate2.Parameters.AddWithValue("@param2", logicalref);

                    Convert.ToInt32(Command.ReturnScalar(cmdUpdate2));

                    SorguDoldur();



                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void tableViewHeader_ValidateRow(object sender, DevExpress.Xpf.Grid.GridRowValidationEventArgs e)
        {
            
             
        }

        private void tableViewHeader_CellValueChanging(object sender, DevExpress.Xpf.Grid.CellValueChangedEventArgs e)
        {
 
        }

        private void MenuItemEkimSil_Click(object sender, RoutedEventArgs e)
        {
            int ekimno = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("Ekim No"));
            DataTable dtEkim = Command.ReturnDTable(Sqltext.YarimamulDuzeltmeCikis(" and [Ekim No]= "+ekimno, barRadioComboboxPeriod.EditValue.ToString(),versiyon), "Sorgu");
            if(Convert.ToSingle( dtEkim.Rows[0]["Satış"])!=0 || Convert.ToSingle( dtEkim.Rows[0]["Çöp"])!=0  )
            {
                MessageBox.Show("Satış yada çöp miktarı olan bir ekim silinemez.");
                return;
            }
            if (DXMessageBox.Show("Kayıtı silmek istediğinizden emin misiniz?", "Silme Onayı", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {
                SqlCommand cmdUpdate2 = new SqlCommand();
                cmdUpdate2.CommandText = "delete FROM  [ML_"+Sqltext.firmno+"_"+versiyon+"_YARIMAMUL_MIKTAR_DUZELTME_" + barRadioComboboxPeriod.EditValue.ToString() + "]    where [Ekim No] =  @param2";
                cmdUpdate2.Parameters.AddWithValue("@param2", ekimno);
                Convert.ToInt32(Command.ReturnScalar(cmdUpdate2));
                SorguDoldur();
            }
            
        }

    }
}
