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
    public partial class KalemKayit : DXWindow
    {
        public KalemKayit()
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
        
            lookupdoldur(lookUpAnaUniteTip);
            lookupdoldur(lookUpBirim);
            lookupdoldur(lookUpUniteTip);
            lookupdoldur(lookUpSabitHesTip);
            lookupdoldur(lookUpDegiskenHesTip);
        }
        private void DXWindow_Loaded(object sender, RoutedEventArgs e)
        {
            lookupdoldur();
          
            

        }
    }
}
