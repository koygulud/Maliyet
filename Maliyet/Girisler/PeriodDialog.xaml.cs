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

namespace Maliyet.Girisler
{
    /// <summary>
    /// Interaction logic for UniteVeriKayit.xaml
    /// </summary>
    public partial class PeriodDialog : DXWindow
    {
       
         public  int periodref = 0;
    

         public PeriodDialog()
        {
            InitializeComponent();
        }
    
        
        private void lookupdoldur()
        { 
            lookupdoldur(lookupPeriod2);
            lookupPeriod2.DisplayMember = "KOD";
 
        }
    
        private void lookupdoldur(LookUpEdit lookupedit)
        {
            lookupedit.ItemsSource = Command.ReturnDTable(Sqltext.LookUpSorgu("", lookupedit.Name.Replace("lookup", "")), "Sorgu");
            lookupedit.DisplayMember = "KOD";
            lookupedit.ValueMember = "LOGICALREF";
        }
         
         
        private void DXWindow_Loaded(object sender, RoutedEventArgs e)
        { 
            lookupdoldur();
        }
       

        private void BtnKaydet_Click(object sender, RoutedEventArgs e)
        {
            periodref = Convert.ToInt32(lookupPeriod2.EditValue);
            this.DialogResult = true;
        }

        private void BtnVazgec_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
        

         
       
    }
}
