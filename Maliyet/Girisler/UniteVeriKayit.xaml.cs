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
    public partial class UniteVeriKayit : DXWindow
    {
        int tableref = 0;
        int icmalperiodref = 0;
        public int icmalref = 0;
        public int focusedrow = -1;
        MaliyetEntities maliyetentities = new MaliyetEntities();
         public  ML_005_ICMAL icmal;
       
        public UniteVeriKayit()
        {
            InitializeComponent();
        }
        private void Yenile()
        {
            maliyetentities.ML_005_ICMAL.Load();
            if (icmalref == 0)
            {
                icmal = new ML_005_ICMAL();
                maliyetentities.ML_005_ICMAL.Add(icmal);
            }
            else
            {
                icmal = maliyetentities.ML_005_ICMAL.Where(p => p.LOGICALREF == icmalref).FirstOrDefault();
            }
            icmalref = icmal.LOGICALREF;
            lookupUnite5.EditValue = icmal.EMCENTERREF;
            //txtGecerliGunSayi.EditValue = icmal.GECERLI_AY_SAYI;
            //txtToplamHizmetMiktar.EditValue  =icmal.TOPLAM_HIZMET_MIKTAR;
        }
          
        private void gridIcmalPeriodDoldur(ML_005_ICMAL _icmal)
        {
            gridControlPeriod.ItemsSource = _icmal.ML_005_ICMAL_PERIOD.ToList();
        }
        private void IcmalPeriodDetayDoldur(ML_005_ICMAL_PERIOD _icmalperiod)
        {
          
            gridControlIcmalPeriodDetay.ItemsSource = _icmalperiod.ML_005_ICMAL_PERIOD_DETAY.ToList();
             
        }
        private void lookupdoldur()
        { 
            lookupdoldur(lookupPeriod);
            lookupPeriod.DisplayMember = "KOD";
            lookupdoldur(lookupPeriod2);
            lookupPeriod2.DisplayMember = "KOD";
            lookupdoldur(lookupUnite5);
            lookupdoldur(lookupUnite2);
            lookupdoldur(lookupUnite3);
            //lookupdoldur(lookupUnite3);
           
        }
        private void lookupdoldur(LookUpEditSettings lookupedit)
        {
            lookupedit.ItemsSource = Command.ReturnDTable(Sqltext.LookUpSorgu("", lookupedit.Name.Replace("lookup", "")), "Sorgu");
            lookupedit.DisplayMember = "KOD";
            lookupedit.ValueMember = "LOGICALREF";
        }
        private void lookupdoldur(LookUpEdit lookupedit)
        {
            lookupedit.ItemsSource = Command.ReturnDTable(Sqltext.LookUpSorgu("", lookupedit.Name.Replace("lookup", "")), "Sorgu");
            lookupedit.DisplayMember = "KOD";
            lookupedit.ValueMember = "LOGICALREF";
        }
         
         
        private void DXWindow_Loaded(object sender, RoutedEventArgs e)
        {
            this.Topmost = true;
            Yenile();
            gridIcmalPeriodDoldur(icmal);
            lookupdoldur();
            this.Activate();
        }
        private void kaydet()
        {
            maliyetentities.SaveChanges();
        }
        private void IcmalPeriodKaydet(object icmalref)
        {
            DataTable dtIcmalPeriod = ((DataTable)gridControlPeriod.ItemsSource);
            int icmalperiodref = 0;
            foreach (DataRow dr in dtIcmalPeriod.Rows)
            {
                icmalperiodref =IcmalPeriodKaydet(icmalref, dr["PERIODREF"]);
                IcmalPeriodDetayKaydet(icmalperiodref);
            }
        }
        private void IcmalPeriodDetayKaydet(object icmalperiodref)
        {
            DataTable dtIcmalPeriodDetay = ((DataTable)gridControlIcmalPeriodDetay.ItemsSource);
            
            foreach (DataRow dr in dtIcmalPeriodDetay.Rows)
            {
                icmalperiodref = IcmalPeriodDetayKaydet(icmalperiodref, dr["EMCENTERREF"],dr["HIZMET_MIKTAR"]);

            }
        }
        private int IcmalKaydet(object emcenterref, object toplamhizmetmiktar, object gecerliaysayi)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "Insert INTO ML_"+Sqltext.firmno+"_ICMAL (EMCENTERREF,TOPLAM_HIZMET_MIKTAR,GECERLI_AY_SAYI) VALUES(@param1,@param2,@param3) SELECT @@IDENTITY";
            cmdInsert.Parameters.AddWithValue("@param1", emcenterref);
            cmdInsert.Parameters.AddWithValue("@param2", toplamhizmetmiktar);
            cmdInsert.Parameters.AddWithValue("@param3", gecerliaysayi);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }
        private int IcmalPeriodKaydet(object icmalref,object periodref )
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "Insert INTO ML_"+Sqltext.firmno+"_ICMAL_PERIOD (ICMALREF,PERIODREF) VALUES(@param1,@param2) SELECT @@IDENTITY";
            cmdInsert.Parameters.AddWithValue("@param1", icmalref);
            cmdInsert.Parameters.AddWithValue("@param2", periodref);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }
        private int IcmalPeriodDetayKaydet(object icmalperiodref, object emcenterref,object hizmetmiktar)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "Insert INTO ML_"+Sqltext.firmno+"_ICMAL_PERIOD_DETAY (ICMALPERIODREF,EMCENTERREF,HIZMET_MIKTAR) VALUES(@param1,@param2,@param3) SELECT @@IDENTITY";
            cmdInsert.Parameters.AddWithValue("@param1", icmalperiodref);
            cmdInsert.Parameters.AddWithValue("@param2", emcenterref);
            cmdInsert.Parameters.AddWithValue("@param3", hizmetmiktar);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }
         
        private void tableViewPeriod_ValidateRow(object sender, DevExpress.Xpf.Grid.GridRowValidationEventArgs e)
        {
                   
             
          
        }

        
        private void DeleteCommandBarButtonItem_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            
            ML_005_ICMAL_PERIOD icmalperiod = (ML_005_ICMAL_PERIOD)gridControlPeriod.GetFocusedRow();
            if (icmalperiod != null)
            {
                if ( icmalperiod.ML_005_ICMAL_PERIOD_DETAY.Count()>0)
                {
                    DXMessageBox.Show("Seçili satırın detaylarında kayıt bulundu. Lütfen önce bu kayıtları siliniz.");
                }
                else
                {
                    ML_005_ICMAL_PERIOD icmalperiodsil = icmal.ML_005_ICMAL_PERIOD.Where(p => p.LOGICALREF == icmalperiod.LOGICALREF).FirstOrDefault();
                    icmal.ML_005_ICMAL_PERIOD.Remove(icmalperiodsil);
                  //  maliyetentities.Entry(icmalperiodsil).State = EntityState.Deleted;


                    tableViewPeriod.DeleteRow(tableViewPeriod.FocusedRowHandle);
                    maliyetentities.SaveChanges();
                }
            }
             
               
           
        }

        private void tableViewPeriod_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {
            if (e == null)
            {
                return;
            }
            if(e.OldRow!=null)
            {
              
           
            ML_005_ICMAL_PERIOD icmalperiodold = (ML_005_ICMAL_PERIOD)e.OldRow;
            if (icmalperiodold != null)
            {
                if (icmalperiodold.TOPLAM_HIZMET_MIKTAR != null)
                {
                    if ((decimal)icmalperiodold.TOPLAM_HIZMET_MIKTAR != icmalperiodold.ML_005_ICMAL_PERIOD_DETAY.Sum(p => Convert.ToDecimal(p.HIZMET_MIKTAR)))
                    {

                        tableViewPeriod.FocusedRowHandle = focusedrow;
                        gridControlPeriod.CurrentItem = e.OldRow;
                        gridControlPeriod.CurrentItem = e.OldRow;
                        e.Handled = true;
                        // 
                        return;
                    }
                }
            }
            }
            try
            {

                if (gridControlPeriod.GetFocusedRow() != null)
                {
                    focusedrow = tableViewPeriod.FocusedRowHandle;
                    ML_005_ICMAL_PERIOD icmalperiod = (ML_005_ICMAL_PERIOD)gridControlPeriod.GetFocusedRow();
                    if (icmalperiod != null)
                    {

                        IcmalPeriodDetayDoldur(icmalperiod);

                    }
                    else
                    {
                        // dETAILBindingSource.DataSource = null;
                    }
                }
            }
            catch(Exception ex)
            {
                DXMessageBox.Show(ex.Message);

            }
            
            
        }
        private string kontrol()
        {

            ML_005_ICMAL_PERIOD icmalperiod = (ML_005_ICMAL_PERIOD)gridControlPeriod.GetFocusedRow();
            if (icmalperiod != null)
            {
                decimal? c = icmalperiod.ML_005_ICMAL_PERIOD_DETAY.Sum(p =>  (p.HIZMET_MIKTAR));


                if ( icmalperiod.TOPLAM_HIZMET_MIKTAR != c)
                {
                    return "Hizmet miktar toplamı ünite toplam hizmet miktarı ile uyuşmamaktadır.";
                }
                else if (icmalperiod.ML_005_ICMAL_PERIOD_DETAY.Where(p=>p.EMCENTERREF==icmal.EMCENTERREF).Count()>0)
                {
                    return "Ünite kendine pay veremez.";
                }
                else
                {
                    return "OK";
                }
            }
            else
            {
                return "OK";
            }
            
        }
        private void BtnKaydet_Click(object sender, RoutedEventArgs e)
        {
            if(closeControl())
            {
                this.DialogResult = true;
            }
        }
        private bool closeControl()
        {
            try
            {
                string strkontrol = kontrol();
                if (strkontrol != "OK")
                {
                    DXMessageBox.Show(strkontrol, "Uyarı", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                else
                {
                    kaydet();
                    return true;
                   
                }
            }
            catch (Exception ex)
            {
             
                DXMessageBox.Show(ex.Message);
                return false;
            }
        }
        private void BtnVazgec_Click(object sender, RoutedEventArgs e)
        {
            //this.DialogResult = false;
        }

        private void TableView_ValidateRow(object sender, DevExpress.Xpf.Grid.GridRowValidationEventArgs e)
        {

        }

        private void tableViewPeriodDetay_ValidateRow(object sender, DevExpress.Xpf.Grid.GridRowValidationEventArgs e)
        {  //if (e.Row == null)
        //    {
        //        return;
        //    }

        //    foreach (GridColumn col in gridControlIcmalPeriodDetay.Columns)
        //    {

        //        if (col.Visible == true)
        //        {
        //            object obj = ((DataRowView)e.Row)[col.FieldName];

        //            if (obj == null || obj == DBNull.Value)
        //            {
        //                e.ErrorType = DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical;
        //                e.ErrorContent = string.Format(col.HeaderCaption + "  boş olamaz. Kayıt işlemi iptali için esc tuşuna basınız.");
        //                e.IsValid = false;
        //                e.SetError(e.ErrorContent, e.ErrorType);

        //                e.Handled = false;
        //                return;
        //            }
        //        }
        //    }
        }

        private void tableViewIcmalPeriodDetay_InvalidRowException(object sender, InvalidRowExceptionEventArgs e)
        {

            e.WindowCaption = "Hata";
            e.ExceptionMode = ExceptionMode.NoAction;
            e.ErrorText = "Lütfen seçili alanı boş geçmeyiniz";

        }

        private void GridColumn_Validate(object sender, GridCellValidationEventArgs e)
        {
             
                if (e.Value == null || e.Value == DBNull.Value)
                {

                    e.ErrorType = DevExpress.XtraEditors.DXErrorProvider.ErrorType.Critical;

                    e.ErrorContent = string.Format(e.Column.Header +" boş olamaz");

                    e.IsValid = false;
                    e.SetError(e.ErrorContent, e.ErrorType);

                    return;
                }
            
        }

        private void tableViewIcmalPeriodDetay_InitNewRow(object sender, DevExpress.Xpf.Grid.InitNewRowEventArgs e)
        {
            
        }

        private void tableViewIcmalPeriodDetay_ShownEditor(object sender, DevExpress.Xpf.Grid.EditorEventArgs e)
        {
 
        }

        private void DeleteCommandBarButtonItemDetay_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            if (gridControlPeriod.GetFocusedRow() != null)
            {
                ML_005_ICMAL_PERIOD icmalperiod = (ML_005_ICMAL_PERIOD)gridControlPeriod.GetFocusedRow();
                ML_005_ICMAL_PERIOD_DETAY icmalperioddetay = (ML_005_ICMAL_PERIOD_DETAY)gridControlIcmalPeriodDetay.GetFocusedRow();
                if (icmalperiod != null)
                { 

                    //SqlCommand cmdInsert = new SqlCommand();
                    //cmdInsert.CommandText = "DELETE FROM ML_005_ICMAL_PERIOD_DETAY  WHERE LOGICALREF =@param1 ";
                    //cmdInsert.Parameters.AddWithValue("@param1", icmalperioddetay.LOGICALREF);
                    //object obj = Command.ReturnScalar(cmdInsert);

                   
                     ML_005_ICMAL_PERIOD_DETAY detay  =  icmalperiod.ML_005_ICMAL_PERIOD_DETAY.Where(p => p == icmalperioddetay).FirstOrDefault();
                    icmalperiod.ML_005_ICMAL_PERIOD_DETAY.Remove(detay);
                    
                    maliyetentities.Entry(icmalperioddetay).State = EntityState.Deleted;
                    maliyetentities.SaveChanges();
                    gridkilitle();
                }
                try
                {

                    if (gridControlPeriod.GetFocusedRow() != null)
                    {
                        focusedrow = tableViewPeriod.FocusedRowHandle;
                        int perioddetay = tableViewIcmalPeriodDetay.FocusedRowHandle;
                     
                        if (icmalperiod != null)
                        {
                           
                            IcmalPeriodDetayDoldur(icmalperiod);
                            tableViewIcmalPeriodDetay.FocusedRowHandle = perioddetay;
                        }
                        else
                        {
                            // dETAILBindingSource.DataSource = null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    DXMessageBox.Show(ex.Message);

                }
                //tableViewPeriod_FocusedRowChanged(null,null);
            }
        }

        private void lookupUnite_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            if (icmal != null)
            {
                icmal.EMCENTERREF = (int?)lookupUnite5.EditValue;
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.CommandText = "SELECT AD FROM ML_"+Sqltext.firmno+"_BIRIM  WHERE LOGICALREF =(SELECT BIRIMREF FROM ML_"+Sqltext.firmno+"_UNITE WHERE EMCENTERREF = @param1) ";
                cmdInsert.Parameters.AddWithValue("@param1", icmal.EMCENTERREF);
         
               object obj = Command.ReturnScalar(cmdInsert);
               if (obj != null && obj != DBNull.Value)
               {
                   lblBirim.Content = obj;
               }
               else
               {
                   lblBirim.Content = "";
               }
            }
        }

        private void txtGecerliGunSayi_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            //if (txtGecerliGunSayi.EditValue != null)
            //{
            //    icmal.GECERLI_AY_SAYI =Convert.ToInt32( txtGecerliGunSayi.EditValue);
            //}
        }

        private void txtToplamHizmetMiktar_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            //if (txtToplamHizmetMiktar.EditValue != null)
            //{
            //    icmal.TOPLAM_HIZMET_MIKTAR = Convert.ToDecimal(txtToplamHizmetMiktar.EditValue);
            //    gridkilitle();
            //}
        }

        private void lookupPeriod2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key == Key.Tab)
            {
                if (lookupPeriod2.EditValue != null && lookupPeriod2.EditValue != DBNull.Value)
                {
                    ML_005_ICMAL_PERIOD icmalperiod = new ML_005_ICMAL_PERIOD();
                    icmalperiod.ICMALREF = icmal.LOGICALREF;
                    icmalperiod.PERIODREF = (int?)lookupPeriod2.EditValue;
                    icmalperiod.TOPLAM_HIZMET_MIKTAR = 0;
                    icmal.ML_005_ICMAL_PERIOD.Add(icmalperiod);
                    gridIcmalPeriodDoldur(icmal);
                    lookupPeriod2.EditValue = null;
                    lookupPeriod2.Focus();
                }
            }
        }
        private void gridkilitle( )
        {
           
            
        }
        private void txtHizmetMiktar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter || e.Key ==Key.Tab)
            {
                if (gridControlPeriod.GetFocusedRow() != null)
                {

                    ML_005_ICMAL_PERIOD icmalperiod = (ML_005_ICMAL_PERIOD)gridControlPeriod.GetFocusedRow();
                    if (icmalperiod != null)
                    {

                        ML_005_ICMAL_PERIOD_DETAY icmalperioddetay = new ML_005_ICMAL_PERIOD_DETAY();
                        icmalperioddetay.ICMALPERIODREF = icmalperiod.LOGICALREF;
                        icmalperioddetay.EMCENTERREF = (int?)lookupUnite3.EditValue;
                        icmalperioddetay.HIZMET_MIKTAR = Convert.ToDecimal( txtHizmetMiktar.EditValue);
                        icmalperioddetay.ML_005_ICMAL_PERIOD = icmalperiod;
                        icmalperiod.ML_005_ICMAL_PERIOD_DETAY.Add(icmalperioddetay);
                        maliyetentities.SaveChanges();


                        IcmalPeriodDetayDoldur(icmalperiod);
                        txtHizmetMiktar.EditValue = null;
                        lookupUnite3.EditValue = null;
                        lookupUnite3.Focus();
                        gridkilitle();
                       
                    }
                    else
                    {
                        // dETAILBindingSource.DataSource = null;
                    }
                }
              
            }
        }

        private void tableViewIcmalPeriodDetay_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            gridkilitle();
        }

        private void tableViewPeriod_FocusedRowHandleChanged_1(object sender, FocusedRowHandleChangedEventArgs e)
        {
         

        }

        private void CopyCommandBarButtonItem_ItemClick(object sender, DevExpress.Xpf.Bars.ItemClickEventArgs e)
        {
            ML_005_ICMAL_PERIOD icmalperiod = (ML_005_ICMAL_PERIOD)gridControlPeriod.GetFocusedRow();
            icmalperiodref = icmalperiod.LOGICALREF;

            PeriodDialog periodsec = new PeriodDialog();
            periodsec.WindowStartupLocation = WindowStartupLocation.CenterOwner;
          if (periodsec.ShowDialog()==true)
          {

              SqlCommand cmdInsert = new SqlCommand();
              cmdInsert.CommandText = " INSERT INTO ML_"+Sqltext.firmno+"_ICMAL_PERIOD (ICMALREF,PERIODREF,TOPLAM_HIZMET_MIKTAR) SELECT ICMALREF,@PERIODREF,TOPLAM_HIZMET_MIKTAR FROM ML_"+Sqltext.firmno+"_ICMAL_PERIOD WHERE LOGICALREF = @ICMALPERIODREF ;select SCOPE_IDENTITY()";
              cmdInsert.Parameters.AddWithValue("@PERIODREF", periodsec.periodref);
              cmdInsert.Parameters.AddWithValue("@ICMALPERIODREF", icmalperiodref);
              int newicmalperiodref = Convert.ToInt32(Command.ReturnScalar(cmdInsert));

              cmdInsert = new SqlCommand();
              cmdInsert.CommandText = "INSERT INTO   ML_"+Sqltext.firmno+"_ICMAL_PERIOD_DETAY (ICMALPERIODREF,EMCENTERREF,HIZMET_MIKTAR)        (SELECT @NEWICMALPERIODREF, EMCENTERREF,HIZMET_MIKTAR  FROM ML_"+Sqltext.firmno+"_ICMAL_PERIOD_DETAY WHERE ICMALPERIODREF = @ICMALPERIODREF) ";
              cmdInsert.Parameters.AddWithValue("@ICMALPERIODREF", icmalperiodref);
              cmdInsert.Parameters.AddWithValue("@NEWICMALPERIODREF", newicmalperiodref);
              Convert.ToInt32(Command.ReturnScalar(cmdInsert));

              maliyetentities = new MaliyetEntities(); 
              Yenile();
              gridIcmalPeriodDoldur(icmal);

          }

          



         
      

        }

        private void DXWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (closeControl())
            {
                e.Cancel = false;
            }
            else
            {
                e.Cancel = true;
            }
        }
    }
}
