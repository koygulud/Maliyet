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
    public partial class IcmalRaporu : BarManager
    {
        bool init = false;
        public bool dialog = false;
        public int periodint = 0;
        public string period = "";
        public string versiyon = "";
        public string itemcode = "";
        public int ekimno = 0;
        public string safha="";

        DataTable dtPeriod;
        string mainfilter = "";
        string filter = "";
        Dictionary<string, string> dictsatirtip = new Dictionary<string, string>();
        public IcmalRaporu()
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
                    VersiyonDoldur();
                    if(dialog)
                    {
                       // MessageBox.Show("Ekim No" + ekimno.ToString());
                        lookupPeriod.EditValue = periodint; 
                        lookupVersiyon.EditValue = versiyon;
                        lookupItem.EditValue = itemcode;
                        lookupPlanno.EditValue = ekimno;
                        lookupOperation.EditValue = safha;
                        refresh();
                    } 
                }
            }
            catch(Exception ex)
            {
                DXMessageBox.Show(ex.Message);
            }
        }
        private void VersiyonDoldur()
        {
            DataTable  dtVersiyon = Command.ReturnDTable(Sqltext.VersiyonListe(""), "Period");
            lookupVersiyon.ItemsSource = dtVersiyon;
            lookupVersiyon.DisplayMember = "ACIKLAMA";
            lookupVersiyon.ValueMember = "KOD";
        }

        private void PeriodDoldur()
        {
            dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            lookupPeriod.ItemsSource = dtPeriod;
            lookupPeriod.DisplayMember = "KOD";
            lookupPeriod.ValueMember = "LOGICALREF";
        }

        private void lookupPeriod_EditValueChanged(object sender, RoutedEventArgs e)
        {
            period = dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == lookupPeriod.EditValue.ToString()).FirstOrDefault()["KOD"].ToString(); 
        }
  
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        { 
            refresh();
        }
        private void refresh()
        {
            string groupplanno = "";
            dictsatirtip = new Dictionary<string, string>();
            dictsatirtip.Add("Db Stok", " and TRCODE =0 and IOCODE = 1");
            dictsatirtip.Add("Satınalma", " and TRCODE =1 and IOCODE = 1");
            dictsatirtip.Add("Üretim", " and  TRCODE =13 AND  IOCODE = 1");
            dictsatirtip.Add("Envanter Giriş", " and TRCODE IN (50)  AND  IOCODE = 1");
            dictsatirtip.Add("Ek Maliyet", " and 1=0");
            dictsatirtip.Add("Operasyon Maliyeti", " and TRCODE   IN (-1)  AND  IOCODE = 1");
            dictsatirtip.Add("Satış", " and TRCODE IN (7,8) AND IOCODE =4");//TRCODE IN (7,8)
            dictsatirtip.Add("Üretime Sarf", " and ( TRCODE = 12) AND IOCODE =4 ");
            dictsatirtip.Add("Envanter Çıkış", " and TRCODE IN (14) AND IOCODE = 4 "); // TRCODE NOT IN (7,8)
            dictsatirtip.Add("Çimlenme Kaybı", " and TRCODE IN (11) AND IOCODE = 4 ");
            dictsatirtip.Add("Ds Stok", " and TRCODE IN (15) AND IOCODE = 1 ");
            // TRCODE NOT IN (12,7,8)  AND TRCODE < 500 and IOCODE = 4 
            filter = "";
            if (lookupPeriod.EditValue == null)
            {
                MessageBox.Show("Lütfen period seçiniz.");
                return;
            }
            if (lookupItem.EditValue == null)
            {
                MessageBox.Show("Lütfen ürün seçiniz.");
                return;
            }
            else
            {
                filter = filter + " and ITEMS.CODE= '" + lookupItem.EditValue.ToString() + "'";
            }
            if (F(lookupItem.EditValue.ToString()) == "F" || F(lookupItem.EditValue.ToString()) == "A")
            {
                if (lookupPlanno.EditValue == null)
                {
                    groupplanno = "";
                }
                else
                {
                    groupplanno = " MALIYETHESAP.EKIMNO,";
                    filter = "";
                    filter = filter + " and MALIYETHESAP.EKIMNO= '" + lookupPlanno.EditValue.ToString() + "'";
                }

                if (lookupOperation.EditValue == null)
                {
                    MessageBox.Show("Lütfen operasyon seçiniz.");
                    return;

                }
                else
                {
                    filter = filter + " and UNITEGRUP.DEFINITION_ = '" + lookupOperation.EditValue.ToString() + "'";
                }
            }

            if (F(lookupItem.EditValue.ToString()) == "T")
            {
                if (lookupLot.EditValue == null)
                {
                    MessageBox.Show("Lütfen lot seçiniz.");
                    return;

                }
                else
                {
                    filter = filter + " and SERILOTN.CODE = '" + lookupLot.EditValue.ToString() + "'";
                }
            }


            DataTable dtGrid = new DataTable();
            DataTable dttemp = new DataTable();

            if (lookupOperation.EditValue != null)
            {
                colKALEM.Visible = true;
                colMIKTAR.Visible = true;
                dictsatirtip["Üretim"] = "  and  TRCODE IN(13) AND  IOCODE = 1 ";
                dtGrid = Command.ReturnDTable(Sqltext.IcmalRaporGrup(" and 1= 0 ", "A", "", period, lookupVersiyon.EditValue.ToString()), "Period");
                foreach (KeyValuePair<string, string> keyvaluesatirtip in dictsatirtip)
                {
                    if (keyvaluesatirtip.Key == "Db Stok")
                    {
                        dttemp = Command.ReturnDTable(Sqltext.IcmalRaporGrupYariMamul(filter, keyvaluesatirtip.Key, keyvaluesatirtip.Value, "500", "1", period, lookupVersiyon.EditValue.ToString(), groupplanno), "Period");
                    }
                    else if (keyvaluesatirtip.Key == "Üretim")
                    {
                        dttemp = Command.ReturnDTable(Sqltext.IcmalRaporGrupYariMamul(filter, keyvaluesatirtip.Key, keyvaluesatirtip.Value, "513", "1", period, lookupVersiyon.EditValue.ToString(), groupplanno), "Period");
                    }
                    else if (keyvaluesatirtip.Key == "Üretime Sarf")
                    {
                        dttemp = Command.ReturnDTable(Sqltext.IcmalRaporGrupYariMamul(filter, keyvaluesatirtip.Key, keyvaluesatirtip.Value, "512", "4", period, lookupVersiyon.EditValue.ToString(), groupplanno), "Period");
                    }
                    else if (keyvaluesatirtip.Key == "Satış")
                    {
                        dttemp = Command.ReturnDTable(Sqltext.IcmalRaporGrupYariMamul(filter, keyvaluesatirtip.Key, keyvaluesatirtip.Value, "507", "4", period, lookupVersiyon.EditValue.ToString(), groupplanno), "Period");
                    }
                    else if (keyvaluesatirtip.Key == "Envanter Çıkış")
                    {
                        dttemp = Command.ReturnDTable(Sqltext.IcmalRaporGrupYariMamul(filter, keyvaluesatirtip.Key, keyvaluesatirtip.Value, "514", "4", period, lookupVersiyon.EditValue.ToString(), groupplanno), "Period");
                    }
                    else if (keyvaluesatirtip.Key == "Çimlenme Kaybı")
                    {
                        dttemp = Command.ReturnDTable(Sqltext.IcmalRaporGrupYariMamul(filter, keyvaluesatirtip.Key, keyvaluesatirtip.Value, "511", "4", period, lookupVersiyon.EditValue.ToString(), groupplanno), "Period");
                    }
                    else if (keyvaluesatirtip.Key == "Envanter Giriş")
                    {
                        dttemp = Command.ReturnDTable(Sqltext.IcmalRaporGrupYariMamul(filter, keyvaluesatirtip.Key, keyvaluesatirtip.Value, "550", "1", period, lookupVersiyon.EditValue.ToString(), groupplanno), "Period");
                    }
                    else if (keyvaluesatirtip.Key == "Ds Stok")
                    {
                        dttemp = Command.ReturnDTable(Sqltext.IcmalRaporGrupYariMamul(filter, keyvaluesatirtip.Key, keyvaluesatirtip.Value, "515", "1", period, lookupVersiyon.EditValue.ToString(), groupplanno), "Period");
                    }
                    else
                    {
                        dttemp = Command.ReturnDTable(Sqltext.IcmalRaporGrupYariMamul(filter, keyvaluesatirtip.Key, keyvaluesatirtip.Value, period, lookupVersiyon.EditValue.ToString(), groupplanno), "Period");
                    }

                    if (dttemp.Rows.Count == 0)
                    {
                        dttemp = Command.ReturnDTable(Sqltext.IcmalRaporBos(keyvaluesatirtip.Key), "Period");
                    }
                    dtGrid.Merge(dttemp, false, MissingSchemaAction.Ignore);
                }

                gridMain.ItemsSource = dtGrid;
            }
            else
            {
                colKALEM.Visible = false;
                colMIKTAR.Visible = false;
                dtGrid = Command.ReturnDTable(Sqltext.IcmalRaporGrup(" and 1= 0 ", "A", "", period, lookupVersiyon.EditValue.ToString()), "Period");
                foreach (KeyValuePair<string, string> keyvaluesatirtip in dictsatirtip)
                {
                    dttemp = Command.ReturnDTable(Sqltext.IcmalRaporGrup(filter, keyvaluesatirtip.Key, keyvaluesatirtip.Value, period, lookupVersiyon.EditValue.ToString()), "Period");
                    if (dttemp.Rows.Count == 0)
                    {
                        dttemp = Command.ReturnDTable(Sqltext.IcmalRaporBos(keyvaluesatirtip.Key), "Period");
                    }
                    dtGrid.Merge(dttemp, false, MissingSchemaAction.Ignore);
                }


                gridMain.ItemsSource = dtGrid;
                tableViewMain.BestFitColumns();
            }
        }

        private void lookupPeriod_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
            period = dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == lookupPeriod.EditValue.ToString()).FirstOrDefault()["KOD"].ToString();
            
            lookupItem.DisplayMember = "AD";
            lookupItem.ValueMember = "KOD";
            period = dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == lookupPeriod.EditValue.ToString()).FirstOrDefault()["KOD"].ToString();
        }

        private void lookupItem_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
            string itemcode = "";
            if(lookupItem.EditValue ==null || lookupItem.EditValue == DBNull.Value)
            {
                return;
            }

            lookupPlanno.EditValue = null;
            lookupLot.EditValue = null;
            lookupOperation.EditValue = null;
            itemcode = lookupItem.EditValue.ToString();

            if(F(itemcode)=="F" || F(itemcode)=="A")
            {

                DataTable dtPlanno = Command.ReturnDTable(Sqltext.IcmalRaporDistinct(" AND MALIYETHESAP.EKIMNO IS NOT NULL AND ITEMS.CODE ='" + itemcode + "'", " MALIYETHESAP.EKIMNO AS EKIMNO", period, lookupVersiyon.EditValue.ToString()), "Period");
                lookupPlanno.ItemsSource = dtPlanno;
                lookupPlanno.DisplayMember = "EKIMNO";
                lookupPlanno.ValueMember = "EKIMNO";
            }
            if (F(itemcode) == "T")
            {

                DataTable dtlot = Command.ReturnDTable(Sqltext.IcmalRaporDistinct(" AND SERILOTN.CODE IS NOT NULL AND ITEMS.CODE ='" + itemcode + "'", " SERILOTN.CODE AS LOTNO", period, lookupVersiyon.EditValue.ToString()), "Period");
                lookupLot.ItemsSource = dtlot;
                lookupLot.DisplayMember = "LOTNO";
                lookupLot.ValueMember = "LOTNO"; 
            }

            DataTable dtItem = Command.ReturnDTable(Sqltext.IcmalRaporDistinct(" AND UNITEGRUP.DEFINITION_ IS NOT NULL", " UNITEGRUP.DEFINITION_ AS SAFHAADI ", period, lookupVersiyon.EditValue.ToString()), "Period");
            lookupOperation.ItemsSource = dtItem;
            lookupOperation.DisplayMember = "SAFHAADI";
            lookupOperation.ValueMember = "SAFHAADI";
             
        }

        private void lookupPlanno_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
            DataTable dtItem = Command.ReturnDTable(Sqltext.IcmalRaporDistinct(" AND UNITEGRUP.DEFINITION_ IS NOT NULL", " UNITEGRUP.DEFINITION_ AS SAFHAADI ", period, lookupVersiyon.EditValue.ToString()), "Period");
            lookupOperation.ItemsSource = dtItem;
            lookupOperation.DisplayMember = "SAFHAADI";
            lookupOperation.ValueMember = "SAFHAADI"; 
        }
        private string F(string itemcode)
        {

            if (itemcode.Substring(0, 2) == "01"  )
            {
                return "F";
            }

            if (itemcode.Substring(0, 2) == "02")
            {
                return "A";
            }

            if (itemcode.Substring(0, 2) == "03")
            {
                return "T";
            }
            return "";
          
        }

        private void lookupOperation_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
           
        }

        private void TableView_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {

        }

        private void TableViewMain_FocusedRowChanged(object sender, DevExpress.Xpf.Grid.FocusedRowChangedEventArgs e)
        {
            gridDetail.ItemsSource = null;
            if(gridMain.GetFocusedRowCellValue("SATIRTIPI")==null || gridMain.GetFocusedRowCellValue("SATIRTIPI")==DBNull.Value  )
            {
                return;
            }
            if (gridMain.GetFocusedRowCellValue("BRANCH2") == null || gridMain.GetFocusedRowCellValue("BRANCH2") == DBNull.Value)
            {
                return;
            }
            string linetype = gridMain.GetFocusedRowCellValue("SATIRTIPI").ToString();
            string Branch = gridMain.GetFocusedRowCellValue("BRANCH2").ToString();
            if(Branch=="")
            {
                return;
            }
            if(   colKALEM.Visible )
            {
               
                string actline = "1";
                if (linetype == "Db Stok")
                {
                   
                    string linefilter = "and TRCODE IN (500) ";
                    string filter1 = " AND MALIYETHESAP.BRANCH="+Branch+"  and MALIYETHESAP.EKIMNO= '" + lookupPlanno.EditValue + "' AND MALIYETHESAP.ACTLINE =" + actline + " and UNITEGRUP.DEFINITION_ = '" + lookupOperation.EditValue + "'";
                    if (gridMain.GetFocusedRowCellValue("UNITEKODU") != null && gridMain.GetFocusedRowCellValue("UNITEKODU") != DBNull.Value)
                    {
                        filter1 = filter1 + "AND MALIYETHESAP.UNITEKODU='" + gridMain.GetFocusedRowCellValue("UNITEKODU").ToString() + "'";
                    }
                    DataTable dtGridDetail = Command.ReturnDTable(Sqltext.IcmalRaporKategoriUretim(filter1, linefilter, period, lookupVersiyon.EditValue.ToString()), "Period");
                    gridDetail.ItemsSource = dtGridDetail;
                }
                else if (linetype=="Üretim")
                {
                    //string actline = gridMain.GetFocusedRowCellValue("ACTLINE").ToString();
                    string linefilter = "and TRCODE IN (513) ";
                    string filter1 = " AND MALIYETHESAP.BRANCH=" + Branch + "  and  MALIYETHESAP.EKIMNO= '" + lookupPlanno.EditValue + "' AND MALIYETHESAP.ACTLINE ="+ actline + " and UNITEGRUP.DEFINITION_ = '" + lookupOperation.EditValue + "'";
                 
                    DataTable dtGridDetail = Command.ReturnDTable(Sqltext.IcmalRaporKategoriUretim(filter1, linefilter, period, lookupVersiyon.EditValue.ToString()), "Period");
                    gridDetail.ItemsSource = dtGridDetail;
                }
                else if (linetype == "Envanter Giriş")
                {
                    /// string actline = gridMain.GetFocusedRowCellValue("ACTLINE").ToString();
                    string linefilter = "and TRCODE IN (512) ";
                    string filter1 = " AND MALIYETHESAP.BRANCH=" + Branch + "  and MALIYETHESAP.EKIMNO= '" + lookupPlanno.EditValue + "'  AND MALIYETHESAP.ACTLINE =" + actline + "  and UNITEGRUP.DEFINITION_ = '" + lookupOperation.EditValue + "'";
                  
                    DataTable dtGridDetail = Command.ReturnDTable(Sqltext.IcmalRaporKategoriUretim(filter1, linefilter, period, lookupVersiyon.EditValue.ToString()), "Period");
                    gridDetail.ItemsSource = dtGridDetail;
                }
                else if (linetype == "Satış")
                {
                    //string actline = gridMain.GetFocusedRowCellValue("ACTLINE").ToString();
                    string linefilter = "and TRCODE IN (507) ";
                    string filter1 = "AND MALIYETHESAP.BRANCH=" + Branch + "  and MALIYETHESAP.EKIMNO= '" + lookupPlanno.EditValue + "' AND MALIYETHESAP.ACTLINE =" + actline + "  and UNITEGRUP.DEFINITION_ = '" + lookupOperation.EditValue + "'";
                    if (gridMain.GetFocusedRowCellValue("UNITEKODU") != null && gridMain.GetFocusedRowCellValue("UNITEKODU") != DBNull.Value)
                    {
                        filter1 = filter1 + "AND MALIYETHESAP.UNITEKODU='" + gridMain.GetFocusedRowCellValue("UNITEKODU").ToString() + "'";
                    }
                    DataTable dtGridDetail = Command.ReturnDTable(Sqltext.IcmalRaporKategoriUretim(filter1, linefilter, period, lookupVersiyon.EditValue.ToString()), "Period");
                    gridDetail.ItemsSource = dtGridDetail;
                }
                else if (linetype == "Envanter Çıkış")
                {
                   // string actline = gridMain.GetFocusedRowCellValue("ACTLINE").ToString();
                    string linefilter = "and TRCODE IN (514) ";
                    string filter1 = "AND MALIYETHESAP.BRANCH=" + Branch + "  and MALIYETHESAP.EKIMNO= '" + lookupPlanno.EditValue + "' AND MALIYETHESAP.ACTLINE =" + actline + "  and UNITEGRUP.DEFINITION_ = '" + lookupOperation.EditValue + "'";
                    
                    DataTable dtGridDetail = Command.ReturnDTable(Sqltext.IcmalRaporKategoriUretim(filter1, linefilter, period, lookupVersiyon.EditValue.ToString()), "Period");
                    gridDetail.ItemsSource = dtGridDetail;
                }
                else if (linetype == "Çimlenme Kaybı")
                {
                   // string actline = gridMain.GetFocusedRowCellValue("ACTLINE").ToString();
                    string linefilter = "and TRCODE IN (511) ";
                    string filter1 = "AND MALIYETHESAP.BRANCH=" + Branch + "  and MALIYETHESAP.EKIMNO= '" + lookupPlanno.EditValue + "' AND MALIYETHESAP.ACTLINE =" + actline + "  and UNITEGRUP.DEFINITION_ = '" + lookupOperation.EditValue + "'";
                    if (gridMain.GetFocusedRowCellValue("UNITEKODU") != null && gridMain.GetFocusedRowCellValue("UNITEKODU") != DBNull.Value)
                    {
                        filter1 = filter1 + "AND MALIYETHESAP.UNITEKODU='" + gridMain.GetFocusedRowCellValue("UNITEKODU").ToString() + "'";
                    }
                    DataTable dtGridDetail = Command.ReturnDTable(Sqltext.IcmalRaporKategoriUretim(filter1, linefilter, period, lookupVersiyon.EditValue.ToString()), "Period");
                    gridDetail.ItemsSource = dtGridDetail;
                }
                else if (linetype == "Ds Stok")
                {
                    //string actline = gridMain.GetFocusedRowCellValue("ACTLINE").ToString();
                    string linefilter = "and TRCODE IN (515) ";
                    string filter1 = "AND MALIYETHESAP.BRANCH=" + Branch + "  and MALIYETHESAP.EKIMNO= '" + lookupPlanno.EditValue + "' AND MALIYETHESAP.ACTLINE =" + actline + "  and UNITEGRUP.DEFINITION_ = '" + lookupOperation.EditValue + "'";
                    if (gridMain.GetFocusedRowCellValue("UNITEKODU") != null && gridMain.GetFocusedRowCellValue("UNITEKODU") != DBNull.Value)
                    {
                        filter1 = filter1 + "AND MALIYETHESAP.UNITEKODU='" + gridMain.GetFocusedRowCellValue("UNITEKODU").ToString() + "'";
                    }
                    DataTable dtGridDetail = Command.ReturnDTable(Sqltext.IcmalRaporKategoriUretim(filter1, linefilter, period,  lookupVersiyon.EditValue.ToString()), "Period");
                    gridDetail.ItemsSource = dtGridDetail;
                }
                else
                {
                    
                    string linefilter = dictsatirtip[linetype].ToString();
                    string branch = "AND MALIYETHESAP.BRANCH=" + Branch  ;
                    if (gridMain.GetFocusedRowCellValue("UNITEKODU") != null && gridMain.GetFocusedRowCellValue("UNITEKODU") != DBNull.Value)
                    {
                        branch = branch + "AND MALIYETHESAP.UNITEKODU='" + gridMain.GetFocusedRowCellValue("UNITEKODU").ToString() + "'";
                    }
                    DataTable dtGridDetail = Command.ReturnDTable(Sqltext.IcmalRaporKategori(filter, linefilter, period, lookupVersiyon.EditValue.ToString(), branch), "Period");
                    gridDetail.ItemsSource = dtGridDetail;
                }
              
            }
            else
            { 
                string linefilter = dictsatirtip[linetype].ToString();
                string branch = "AND MALIYETHESAP.BRANCH=" + Branch;
                if (gridMain.GetFocusedRowCellValue("UNITEKODU") != null && gridMain.GetFocusedRowCellValue("UNITEKODU") != DBNull.Value)
                {
                    branch = branch + "AND MALIYETHESAP.UNITEKODU='" + gridMain.GetFocusedRowCellValue("UNITEKODU").ToString()+"'";
                }
                DataTable dtGridDetail = Command.ReturnDTable(Sqltext.IcmalRaporKategori(filter, linefilter, period,  lookupVersiyon.EditValue.ToString(), branch), "Period");
                gridDetail.ItemsSource = dtGridDetail;
            }
           
        }

        private void lookupVersiyon_EditValueChanged(object sender, DevExpress.Xpf.Editors.EditValueChangedEventArgs e)
        {
            DataTable dtItem = Command.ReturnDTable(Sqltext.IcmalRaporDistinct(" AND ITEMS.LOGICALREF IS NOT NULL", " ITEMS.CODE AS KOD , ITEMS.NAME AS AD ,ITEMS.LOGICALREF", period, lookupVersiyon.EditValue.ToString()), "Period");

            lookupItem.ItemsSource = dtItem;
        }
    }
}
