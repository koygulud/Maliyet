using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Docking;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;


namespace Maliyet
{
    /// <summary>
    /// Interaction logic for frmDagitimHazirlik.xaml
    /// </summary>
    public partial class AnaUniteAtananDonemselMiktar : BarManager
    {
        bool init = false;
        DataTable dtOranListe = new DataTable();
        DataTable dtUniteGider = new DataTable();
        SqlCommand cmdInsert = new SqlCommand();
        DataTable dtSonuc ;
        DataTable dtPeriod;
        string donem = "";
        public AnaUniteAtananDonemselMiktar()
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
               // SorguDoldur();
                //ComboDoldur();
                
            }
        }
       




        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
              
        }
         
        private void btnPrint_ItemClick(object sender, ItemClickEventArgs e)
        {
             
                pivotControlUniteGider.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
            
        }

        private void btnExcel_Click_1(object sender, ItemClickEventArgs e)
        {
            var dlg = new SaveFileDialog();
            //dlg.Filter = "*.xls";
            var result = dlg.ShowDialog();

            if (result == true)
            {
                if (tabView.SelectedItem.Name == pnlOzetUniteGider.Name)
                {
                    pivotControlUniteGider.ExportToXls(dlg.FileName + ".xls");
                }
               
                
                 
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
               // return;
            }
            AtananDonemselMikar();
             
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            SorguDoldur();
         
          
        }
        private void PeriodDoldur()
        {
            dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            radioComboboxPeriod.ItemsSource = dtPeriod;
            radioComboboxPeriod.DisplayMember = "KOD";
            radioComboboxPeriod.ValueMember   = "LOGICALREF";

             
        }

        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            donem = dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString()).FirstOrDefault()["KOD"].ToString();
            //SorguDoldur();   
           
        
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

        

        private void btnDagitim_Click(object sender, RoutedEventArgs e)
        {

            DXSplashScreen.Show<LoadingWindow>();
            try
            {
                var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();

                Command.ReturnObject(Sqltext.AnaUniteAtananInsert(period["KOD"].ToString(), Convert.ToInt32(period["LOGICALREF"])));
         
            
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            DXSplashScreen.Close();
             
            
        }

         
        private void cmbItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbItem.SelectedIndex >= 0)
            {
                ComboBoxItem comboitem = ((ComboBoxItem)cmbItem.SelectedItem);
                int i =Convert.ToInt32(comboitem.Tag);
               if (i==0)
               {
                 //gridControlUniteGiderleri.ItemsSource =   Command.ReturnDTable(sqltext.UniteGiderListe("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Unite Liste");
               }
               else
               {
                  // gridControlUniteGiderleri.ItemsSource = Command.ReturnDTable(sqltext.UniteGiderListeGeciciListe(donem, Convert.ToInt32(comboitem.Tag)), "Unite Liste Gecici"); 
               }
            }
        }
        private void AtananDonemselMikar()
        {
            
            if (donem!="")
            {
                //gridControlAtananDonemselMikar.ItemsSource = Command.ReturnDTable(sqltext.AnaUniteAtananSelect(donem,Convert.ToInt32( barRadioComboboxPeriod.EditValue)), "Ana Unite Atanan Donemsel");
                
                var period =  dtPeriod.AsEnumerable().Where(p=> Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32( barRadioComboboxPeriod.EditValue)).FirstOrDefault();

                gridControlAtananDonemselMikar.ItemsSource = Command.ReturnDTable(Sqltext.AnaUniteAtananSelect(period["KOD"].ToString(), Convert.ToInt32(period["LOGICALREF"])), "Ana Unite Atanan Donemsel");
          
            
            }
        }
        private void pnlOzetUniteGider_Loaded(object sender, RoutedEventArgs e)
        {
            
            //pnlOzetUniteGiderDoldur();
        }
    

    }
}
