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


namespace Maliyet.Tanımlar
{
    /// <summary>
    /// Interaction logic for UniteKayit.xaml
    /// </summary>
    public partial class ReceteKayit : DXWindow
    {
        int sira = 1;
        public ReceteKayit()
        {
            InitializeComponent();
        }

        

        private void griddoldur()
        {
        

        }
        
        private void DXWindow_Loaded(object sender, RoutedEventArgs e)
        {


            lookupdoldur();

        }
        private void lookupdoldur()
        {

            
            lookupdoldur(lookUpRota);
            lookupdoldur(lookUpUrunGrup);
            
        }
        private void lookupdoldur(LookUpEdit lookupedit)
        {
            lookupedit.ItemsSource = Command.ReturnDTable(Sqltext.LookUpSorgu("", lookupedit.Name.Replace("lookUp", "")), "Sorgu");
            lookupedit.DisplayMember = "AD";
            lookupedit.ValueMember = "LOGICALREF";
        }
        private void BtnVazgec_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }

        private void BtnKaydet_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        private void tableViewHeader_ValidateRow(object sender, DevExpress.Xpf.Grid.GridRowValidationEventArgs e)
        {
            sira++;  
        }

        private void tableViewHeader_InitNewRow(object sender, DevExpress.Xpf.Grid.InitNewRowEventArgs e)
        {
          
        }

        
    }
}
