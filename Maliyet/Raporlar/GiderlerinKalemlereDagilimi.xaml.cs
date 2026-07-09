using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Printing;
using Maliyet.Raporlar;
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
    public partial class GiderlerinKalemlereDagilimi : BarManager
    {
        bool init = false;
        string donem = "";
        DataTable dtPeriod;
        public GiderlerinKalemlereDagilimi()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Focus();
                if (!init)
                {
                    init = true;
                    PeriodDoldur();
                    UniteDoldur();
                    SorguDoldur();

                }
            }
            catch(Exception ex)
            {
                DXMessageBox.Show(ex.Message);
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


            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dtana = new DataTable();
            UniteGiderKalemDagilim kalemdagilim = new UniteGiderKalemDagilim();
           
             DataTable dtunite = Command.ReturnDTable( "select CODE from LG_"+Sqltext.firmno+"_EMCENTER WHERE SPECODE ='03' and CODE>='"+barRadioComboboxUnite.EditValue+"' AND CODE <='"+barRadioComboboxUnite2.EditValue+"' ORDER BY CODE","");
             foreach (DataRow drunite in dtunite.Rows)
             {

                 dt1 = Command.ReturnDTable(Sqltext.GiderlerinKalemlereDagilimi(""+Sqltext.firmno+""," and [Ünite Kodu]='" + drunite["CODE"].ToString() + "'", Convert.ToInt32(barRadioComboboxPeriod.EditValue), donem), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
                 dt2 = Command.ReturnDTable(Sqltext.UniteKategoriToplam(" and [Kaynak Ünite Kodu] ='" + drunite["CODE"].ToString() + "'", 1), "vML_"+Sqltext.firmno+"_UNITEKATEGORITOPLAM");
                 
                 if (dt1.Rows.Count == 1 && dt2.Rows.Count == 0)
                 {
                     if (dt1.Rows[0]["Toplam"] == DBNull.Value)
                     {

                     }
                     else
                     {
                         if (dtana.Rows.Count == 0)
                         {
                             dtana = dt1;

                         }
                         else
                         {
                             dtana.Merge(dt1);
                         }
                     }
                 }
                  
                 else
                 {
                     if (dtana.Rows.Count == 0)
                     {
                         dtana = dt1;

                     }
                     else
                     {
                         dtana.Merge(dt1);
                     }
                 }
             }
             gridControlHeader.ItemsSource = dtana;
            kalemdagilim.DataSource = dtana;
            kalemdagilim.DataMember = "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM";
       

            kalemdagilim.CreateDocument();
            PrintHelper.ShowPrintPreview((Window.GetWindow(this)), kalemdagilim, "Ünite Gider Dağılım");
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
            radioComboboxPeriod.ValueMember = "LOGICALREF";


        }
        private void UniteDoldur()
        {
            radioComboboxUnite.ItemsSource = Command.ReturnDTable(Sqltext.UniteListeKalemDagilim(" SPECODE='03'"), "Ünite");
            radioComboboxUnite.DisplayMember = "CODE";
            radioComboboxUnite.ValueMember = "CODE";

            radioComboboxUnite2.ItemsSource = Command.ReturnDTable(Sqltext.UniteListeKalemDagilim(" SPECODE='03'"), "Ünite");
            radioComboboxUnite2.DisplayMember = "CODE";
            radioComboboxUnite2.ValueMember = "CODE";
        }
        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
           
            donem = dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString()).FirstOrDefault()["KOD"].ToString();
            //SorguDoldur();   
           
        
          
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

        private void radioComboboxUnite_EditValueChanged(object sender, RoutedEventArgs e)
        {

        }

    }
}
