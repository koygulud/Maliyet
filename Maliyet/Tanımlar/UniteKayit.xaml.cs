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
    public partial class UniteKayit : DXWindow
    {
        public UniteKayit()
        {
            InitializeComponent();
        }

        private void lookupdoldur(LookUpEdit lookupedit) 
        {
            lookupedit.ItemsSource = Command.ReturnDTable(Sqltext.LookUpSorgu("", lookupedit.Name.Replace("lookUp","")), "Sorgu");

            lookupedit.DisplayMember = "AD";
            lookupedit.ValueMember = "LOGICALREF";
        }

        private void griddoldur()
        {
        

        }
        private void lookupdoldur()
        {
            lookupdoldur(lookUpUniteTip);
            lookupdoldur(lookUpAnaUniteTip);
            lookupdoldur(lookUpBirim);
            //lookupdoldur(lookUpDepo);
            lookupdoldur(lookUpSabitHesTip);
            lookupdoldur(lookUpDegiskenHesTip);
            lookupdoldur(lookUpGrupAd);
        }
        private void DXWindow_Loaded(object sender, RoutedEventArgs e)
        {
            lookupdoldur();
          
            

        }

        private void btnKaydet_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
        }

        private void btnVazgec_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
