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
    public partial class ItemRange : DXWindow
    {


       
         public  int itemref1 = 0;

         public int itemref2 = 0;
        public ItemRange()
        {
              InitializeComponent();
        }
    
      
         
         
        private void DXWindow_Loaded(object sender, RoutedEventArgs e)
        { 
            
        }
       

        private void BtnKaydet_Click(object sender, RoutedEventArgs e)
        {

            itemref1 = Convert.ToInt32(txtItemref1.Text);
            itemref2 = Convert.ToInt32(txtItemref2.Text);
            this.DialogResult = true;
        }

        private void BtnVazgec_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
        

         
       
    }
}
