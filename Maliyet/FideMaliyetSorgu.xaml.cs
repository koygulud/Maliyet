using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid;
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
    public partial class FideMaliyetSorgu : BarManager
    {
        bool init = false;
        GridControl gridLoaded;

        public FideMaliyetSorgu()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!init)
            {
                init = true;
                UrunDoldur();


            }
            else
            {
                SorguDoldur();
            }
        }

      




        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
              
        }
         
        private void btnPrint_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (tabView.SelectedItem.Name == pnlFideMaliyet.Name)
            {
                tableViewHeaderFideMaliyet.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
            }
          
        }

        private void btnExcel_Click_1(object sender, ItemClickEventArgs e)
        {
            var dlg = new SaveFileDialog();
            //dlg.Filter = "*.xls";
            var result = dlg.ShowDialog();

            if (result == true)
            {

               
                if (tabView.SelectedItem.Name == pnlFideMaliyet.Name)
                {
                    tableViewHeaderFideMaliyet.ExportToXls(dlg.FileName + ".xls");
                }
                DXMessageBox.Show("Aktarım Tamamlandı", "", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

        private void btnAdd_Click(object sender, ItemClickEventArgs e)
        {
            
        }

       
        private  void SorguDoldur()
        {
            if (barComboBoxUrun.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Period Seçiniz");
                return;
            }

            if (tabView.SelectedItem.Name == pnlFideMaliyet.Name)
            {
                int itemref = Convert.ToInt32(barComboBoxUrun.EditValue);
               DataTable dtDuzAsiKontrol = Command.ReturnDTable(Sqltext.DuzAsiKontrol( Convert.ToInt32(barComboBoxUrun.EditValue)  ),"Sorgu");
               string fidekodu = dtDuzAsiKontrol.Rows[0][0].ToString();
               if (fidekodu == "A")
               {
                   DataTable dtUstAnacListe = Command.ReturnDTable(Sqltext.UstAnacListe(Convert.ToInt32(barComboBoxUrun.EditValue),"",""), "Sorgu");
                   int ustitemref = Convert.ToInt32(dtUstAnacListe.Rows[0][0]);
                   int anacitemref = Convert.ToInt32(dtUstAnacListe.Rows[1][0]);
                   gridControlFideMaliyet.ItemsSource = Command.ReturnDTable(Sqltext.FideMaliyetListeAsili("", Convert.ToInt32(barComboBoxUrun.EditValue), ustitemref, anacitemref, Convert.ToDateTime(bardateTarih.EditValue), Convert.ToDecimal(bartxtMiktar.EditValue)), "Sorgu");
                   tableViewHeaderFideMaliyet.BestFitColumns();
               }
               else
               {
                   gridControlFideMaliyet.ItemsSource = Command.ReturnDTable(Sqltext.FideMaliyetListe("", Convert.ToInt32(barComboBoxUrun.EditValue), Convert.ToDateTime(bardateTarih.EditValue), Convert.ToDecimal(bartxtMiktar.EditValue)), "Sorgu");
                   tableViewHeaderFideMaliyet.BestFitColumns();
               }
               
           
            
            }
            
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            SorguDoldur();
        }
        private void UrunDoldur()
        {

            ComboBoxUrun.ItemsSource = Command.ReturnDTable(Sqltext.UrunListe(""), "Period");
            ComboBoxUrun.DisplayMember = "NAME";
            ComboBoxUrun.ValueMember = "LOGICALREF";
            //radioComboboxPeriod.ItemsSource = Command.ReturnDTable(sqltext.UrunListe(""), "Period");
            //radioComboboxPeriod.DisplayMember = "NAME";
            //radioComboboxPeriod.ValueMember   = "LOGICALREF";

        }

        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            //SorguDoldur();       
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

        private void ComboBoxUrun_GridLoaded(object sender, RoutedEventArgs e)
        {
           
        }

    }
}
