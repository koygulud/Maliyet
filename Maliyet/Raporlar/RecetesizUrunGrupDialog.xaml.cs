using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid.LookUp;
using System.Data.SqlClient;
using System.Data;
using DevExpress.Data.Filtering;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Editors;
using System.Data.Entity;
using Microsoft.Win32;

namespace Maliyet.Raporlar
{
    /// <summary>
    /// Interaction logic for UniteVeriKayit.xaml
    /// </summary>
    public partial class RecetesizUrunGrupDialog : DXWindow
    {
       
         public  string urungrubu = "";             
         public RecetesizUrunGrupDialog()
        {
           InitializeComponent();
        } 
         
        private void DXWindow_Loaded(object sender, RoutedEventArgs e)
        {
           gridControlGroup.ItemsSource = Command.ReturnDTable(Sqltext.RecetesizGruplar(""), "RecetesizGruplar");
        }
       

        private void BtnKaydet_Click(object sender, RoutedEventArgs e)
        {
             
           
            this.DialogResult = true;
        }

        private void BtnVazgec_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

        private void ExportCommandBarButtonItem_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {

            var dlg = new SaveFileDialog();
            //dlg.Filter = "*.xls";
            var result = dlg.ShowDialog();

            if (result == true)
            {
                tableViewGroup.ExportToXls(dlg.FileName + ".xls");
                DXMessageBox.Show("Aktarım Tamamlandı", "", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
