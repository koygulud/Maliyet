using DevExpress.Data.Filtering;
using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid;
using DevExpress.Xpf.Grid.LookUp;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows;


namespace Maliyet.Tanımlar
{
    /// <summary>
    /// Interaction logic for frmDagitimHazirlik.xaml
    /// </summary>
    public partial class UniteKaynakListe : BarManager
    {
        bool init = false;
        CriteriaOperator filtercriteria;

        public UniteKaynakListe()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!init)
            {
                init = true;
                lookupdoldur(LookupEditHedefUnite);
                UniteKaynakListeDoldur();

            }
        }


        private void lookupdoldur(LookUpEditSettings lookupedit)
        {
            lookupedit.ItemsSource = Command.ReturnDTable(Sqltext.LookUpSorgu("", "HedefUnite"), "Sorgu");

            lookupedit.DisplayMember = "KOD";
            lookupedit.ValueMember = "LOGICALREF";
        }



        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
              
        }
         
        private void btnPrint_ItemClick(object sender, ItemClickEventArgs e)
        {
            tableViewHeader.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
        }

        private void btnExcel_Click_1(object sender, ItemClickEventArgs e)
        {
            var dlg = new SaveFileDialog();
            //dlg.Filter = "*.xls";
            var result = dlg.ShowDialog();

            if (result == true)
            {
                tableViewHeader.ExportToXls(dlg.FileName + ".xls");
                DXMessageBox.Show("Aktarım Tamamlandı", "", MessageBoxButton.OK, MessageBoxImage.Information);
            }

        }

       
        private void tableViewHeader_ValidateRow(object sender, DevExpress.Xpf.Grid.GridRowValidationEventArgs e)
        {
            
        }
        private void ekle(object emcenterref, object degiskenhesaptipref, object sabithesaptipref, object anaunitetipref, object birimref, object sabitelektrik, object sabityakit, object deporef, object kullanim,object grupref)
        {
            insertUnite(emcenterref, degiskenhesaptipref, sabithesaptipref, anaunitetipref, birimref, sabitelektrik, sabityakit, deporef, kullanim, grupref);
            UniteKaynakListeDoldur();
        }
        private void insertUnite(object emcenterref, object degiskenhesaptipref, object sabithesaptipref, object anaunitetipref, object birimref, object sabitelektrik, object sabityakit, object deporef, object kullanim, object grupref)
        {
             
            SqlCommand cmdSelect = new SqlCommand();
            cmdSelect.CommandText = "SELECT ISNULL(LOGICALREF,0) FROM ML_"+Sqltext.firmno+"_UNITE WHERE EMCENTERREF= @param1 ";
            cmdSelect.Parameters.AddWithValue("@param1", emcenterref);
            int _emcenterref = 0;
            if (emcenterref != null && emcenterref != DBNull.Value)
            {
                _emcenterref = Convert.ToInt32(emcenterref);
            }


            int _degiskenhesaptipref = 0;
            if (degiskenhesaptipref != null && degiskenhesaptipref != DBNull.Value)
            {
                _degiskenhesaptipref = Convert.ToInt32(degiskenhesaptipref);
            }

            int _sabithesaptipref = 0;
            if (sabithesaptipref != null && sabithesaptipref != DBNull.Value)
            {
                _sabithesaptipref = Convert.ToInt32(degiskenhesaptipref);
            }

            int _anaunitetipref = 0;
            if (anaunitetipref != null && anaunitetipref != DBNull.Value)
            {
                _anaunitetipref = Convert.ToInt32(anaunitetipref);
            }

            int _birimref = 0;
            if (birimref != null && birimref != DBNull.Value)
            {
                _birimref = Convert.ToInt32(birimref);
            }


            float _sabitelektrik = 0;
            if (sabitelektrik != null && sabitelektrik != DBNull.Value)
            {
                _sabitelektrik = Convert.ToSingle(sabitelektrik);
            }
            float _sabityakit = 0;
            if (sabityakit != null && sabityakit != DBNull.Value)
            {
                _sabityakit = Convert.ToSingle(sabityakit);
            }

            int _deporef = 0;
            if (deporef != null && deporef != DBNull.Value)
            {
                _deporef = Convert.ToInt32(deporef);
            }
            int _grupref = 0;
            if (grupref != null && grupref != DBNull.Value)
            {
                _grupref = Convert.ToInt32(deporef);
            }
            bool? _kullanim = false;
            if (kullanim != null && kullanim != DBNull.Value)
            {
                _kullanim = Convert.ToBoolean(kullanim);
            }
            int emcentref =Convert.ToInt32( Command.ReturnScalar(cmdSelect));
            if (emcentref < 1)
            {

                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.CommandText = "Insert INTO ML_"+Sqltext.firmno+"_UNITE (EMCENTERREF,DEGISKEN_HESAP_TIPREF,SABIT_HESAP_TIPREF,ANA_UNITE_TIPREF,BIRIMREF,SABIT_ELEKTRIK,SABIT_YAKIT,DEPOREF,KULLANIM,GRUPREF) VALUES(@param1,@param2,@param3,@param4,@param5,@param6,@param7,@param8,@param9,@oaram10) ";
                cmdInsert.Parameters.AddWithValue("@param1", _emcenterref);
                cmdInsert.Parameters.AddWithValue("@param2", _degiskenhesaptipref);
                cmdInsert.Parameters.AddWithValue("@param3", _sabithesaptipref);
                cmdInsert.Parameters.AddWithValue("@param4", _anaunitetipref);
                cmdInsert.Parameters.AddWithValue("@param5", _birimref);
                cmdInsert.Parameters.AddWithValue("@param6", _sabitelektrik);
                cmdInsert.Parameters.AddWithValue("@param7", _sabityakit);
                cmdInsert.Parameters.AddWithValue("@param8", _deporef);
                cmdInsert.Parameters.AddWithValue("@param9", _kullanim);
                cmdInsert.Parameters.AddWithValue("@param10", _grupref);
                //  cmdInsert.Parameters.AddWithValue("@param4", rownumber);
                Command.CommandQuery(cmdInsert);
            }
            else
            {
                SqlCommand cmdUpdate = new SqlCommand();
                cmdUpdate.CommandText = "UPDATE   ML_"+Sqltext.firmno+"_UNITE  SET DEGISKEN_HESAP_TIPREF=@param2,SABIT_HESAP_TIPREF=@param3,ANA_UNITE_TIPREF=@param4,BIRIMREF=@param5,SABIT_ELEKTRIK=@param6,SABIT_YAKIT=@param7,DEPOREF=@param8,KULLANIM=@param9,GRUPREF = @param10 where EMCENTERREF=@param1  ";
                cmdUpdate.Parameters.AddWithValue("@param1", _emcenterref);
                cmdUpdate.Parameters.AddWithValue("@param2", _degiskenhesaptipref);
                cmdUpdate.Parameters.AddWithValue("@param3", _sabithesaptipref);
                cmdUpdate.Parameters.AddWithValue("@param4", _anaunitetipref);
                cmdUpdate.Parameters.AddWithValue("@param5", _birimref);
                cmdUpdate.Parameters.AddWithValue("@param6", _sabitelektrik);
                cmdUpdate.Parameters.AddWithValue("@param7", _sabityakit);
                cmdUpdate.Parameters.AddWithValue("@param8", _deporef);
                cmdUpdate.Parameters.AddWithValue("@param9", _kullanim);
                cmdUpdate.Parameters.AddWithValue("@param10", _grupref);
                //  cmdInsert.Parameters.AddWithValue("@param4", rownumber);
                Command.CommandQuery(cmdUpdate);

            }
        }
        private void UniteKaynakListeDoldur()
        {

            gridControlHeader.ItemsSource = Command.ReturnDTable(Sqltext.UniteListe(" AND ANA_UNITE_TIP.AD IN('Endirekt','Yardımcı','Ana Ünite')"), "Ünite Liste");
            tableViewHeader.BestFitColumns();
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            UniteKaynakListeDoldur();
        }

        private void NewCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
           
        }

        private void EditCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {
         
            UniteKayit unitekayit = new UniteKayit();
            unitekayit.txtUniteKod.EditValue = gridControlHeader.GetFocusedRowCellValue("KOD");
            unitekayit.txtUnite.EditValue = gridControlHeader.GetFocusedRowCellValue("AD");
            //unitekayit.lookUpDepo.EditValue = gridControlHeader.GetFocusedRowCellValue("DEPOREF");
            unitekayit.lookUpDegiskenHesTip.EditValue = gridControlHeader.GetFocusedRowCellValue("DEGISKEN_HESAP_TIPREF");
            unitekayit.lookUpSabitHesTip.EditValue = gridControlHeader.GetFocusedRowCellValue("SABIT_HESAP_TIPREF");
            unitekayit.lookUpAnaUniteTip.EditValue = gridControlHeader.GetFocusedRowCellValue("ANA_UNITE_TIPREF");
            unitekayit.lookUpBirim.EditValue = gridControlHeader.GetFocusedRowCellValue("BIRIMREF");
          
            unitekayit.txtSabitYakit.EditValue = gridControlHeader.GetFocusedRowCellValue("SABIT_YAKIT");
            unitekayit.txtSabitElektrik.EditValue = gridControlHeader.GetFocusedRowCellValue("SABIT_ELEKTRIK");
            unitekayit.checkKullanim.EditValue = gridControlHeader.GetFocusedRowCellValue("KULLANIM");
           
                if ((bool)unitekayit.ShowDialog())
                {   try
                    {
                    int emcenterref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("EMCENTERLOGICALREF"));
                    //object deporef = (int?)unitekayit.lookUpD.EditValue;
                    object degiskenhesaptipref = unitekayit.lookUpDegiskenHesTip.EditValue ;
                    object sabithesaptipref =  unitekayit.lookUpSabitHesTip.EditValue ;
                    object anaunitetipref =  unitekayit.lookUpAnaUniteTip.EditValue ;
                    object birimref = unitekayit.lookUpBirim.EditValue;
                    object grupref = unitekayit.lookUpGrupAd.EditValue;

                    object sabitelektrik = unitekayit.txtSabitElektrik.EditValue;
                    object sabityakit =  unitekayit.txtSabitYakit.EditValue;
                    object kullanim =  unitekayit.checkKullanim.EditValue;
                    ekle(emcenterref, degiskenhesaptipref, sabithesaptipref, anaunitetipref, birimref, sabitelektrik, sabityakit, 0, kullanim, grupref);
                 }
                     catch(Exception ex)
                    {
                        DXMessageBox.Show(ex.Message);
                    }
                }

          
          
            

        }

        private void DeleteCommandBarButtonItem_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void tableViewHeader_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {

            if (gridControlHeader.GetFocusedRowCellValue("EMCENTERREF") != null && gridControlHeader.GetFocusedRowCellValue("EMCENTERREF") != DBNull.Value)
            {
                int logicalref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("EMCENTERREF"));
                gridControlDetail.ItemsSource = Command.ReturnDTable(Sqltext.HedefKaynakUnite(" AND KAYNAKUNITEREF=" + logicalref + "  "), "Hedef Kaynak");
            }
        }

        private void tableViewDetail_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {
            
        }

        private void tableViewDetail_ValidateRow(object sender, DevExpress.Xpf.Grid.GridRowValidationEventArgs e)
        {
            if (e.Row == null)
            {
                return;
            }


            if (((DataRowView)e.Row).IsNew)
            {
                try
                {
                    int kaynakuniteref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("EMCENTERREF"));
                    DataRowView drview = (DataRowView)e.Row;
                    int hedefuniteref = Convert.ToInt32(drview["HEDEFUNITEREF"]);
                    insertKaynakHedefUnite(kaynakuniteref, hedefuniteref);
                }
                catch (Exception ex)
                {
                    DXMessageBox.Show(ex.Message);
                }
                tableViewHeader_FocusedRowChanged(null, null);
            }
            
        }
        private void insertKaynakHedefUnite(int kaynakuniteref,int hedefuniteref)
        {

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "Insert INTO ML_"+Sqltext.firmno+"_KAYNAK_HEDEF_UNITE ( KAYNAKUNITEREF,HEDEFUNITEREF) VALUES(@param1,@param2 ) ";
            cmdInsert.Parameters.AddWithValue("@param1", kaynakuniteref);
            cmdInsert.Parameters.AddWithValue("@param2", hedefuniteref);
            Command.CommandQuery(cmdInsert);
        }
        private void updateKaynakHedefUnite(int kaynakuniteref, int hedefuniteref,int logicalref)
        {

            SqlCommand cmdUpdate = new SqlCommand();
            cmdUpdate.CommandText = "update ML_"+Sqltext.firmno+"_KAYNAK_HEDEF_UNITE set KAYNAKUNITEREF=@param1,HEDEFUNITEREF=@param2 where LOGICALREF = @param3";
            cmdUpdate.Parameters.AddWithValue("@param1", kaynakuniteref);
            cmdUpdate.Parameters.AddWithValue("@param2", hedefuniteref);
            cmdUpdate.Parameters.AddWithValue("@param3", logicalref);
            Command.CommandQuery(cmdUpdate);
        }

        private void tableViewDetail_CellValueChanged(object sender, DevExpress.Xpf.Grid.CellValueChangedEventArgs e)
        {
            if (tableViewDetail.FocusedRowHandle > -1)
            {

                if (DXMessageBox.Show("Kayıtı güncellemek istediğinizden emin misiniz?", "Güncelleme Onayı", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
                {
                    if (gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != null && gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
                    {
                        int kaynakuniteref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("EMCENTERREF"));
                        int hedefuniteref  = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("HEDEFUNITEREF"));
                        int logicalref     = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("LOGICALREF"));

                        updateKaynakHedefUnite(kaynakuniteref, hedefuniteref, logicalref);
                    }
                }
                tableViewHeader_FocusedRowChanged(null, null);
            }
            
        }

        private void tableViewDetail_InitNewRow(object sender, DevExpress.Xpf.Grid.InitNewRowEventArgs e)
        {

        }

        private void DeleteCommandBarButtonDetailItem_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (DXMessageBox.Show("Kayıtı silmek istediğinizden emin misiniz?", "Silme Onayı", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {
                
                if (gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != null && gridControlDetail.GetFocusedRowCellValue("LOGICALREF") != DBNull.Value)
                {
                    int logicalref = Convert.ToInt32(gridControlDetail.GetFocusedRowCellValue("LOGICALREF"));
                    DeleteRotaOperasyon(logicalref);
                }
                tableViewHeader_FocusedRowChanged(null, null);
            }
        }
        private void DeleteRotaOperasyon(int kaynakhedefref)
        {

            SqlCommand cmddelete = new SqlCommand();
            cmddelete.CommandText = "delete from  ML_"+Sqltext.firmno+"_KAYNAK_HEDEF_UNITE   where LOGICALREF = @param1  ";
            cmddelete.Parameters.AddWithValue("@param1", kaynakhedefref);

            Command.CommandQuery(cmddelete);
        }

        private void GridColumn_Loaded(object sender, RoutedEventArgs e)
        {

        }


        private void PART_GridControl_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                int kaynakuniteref = Convert.ToInt32(gridControlHeader.GetFocusedRowCellValue("EMCENTERREF"));

                string filtre = " [LOGICALREF]<>'" + kaynakuniteref + "'";
                filtercriteria = CriteriaOperator.Parse(filtre);
                ((GridControl)(sender)).FilterCriteria = filtercriteria;
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message);
            }
        }




    }
}
