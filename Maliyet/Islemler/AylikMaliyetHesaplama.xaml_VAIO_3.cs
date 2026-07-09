using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Printing;
using Maliyet.Raporlar;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;


namespace Maliyet
{
    /// <summary>
    /// Interaction logic for frmDagitimHazirlik.xaml
    /// </summary>
    public partial class AylikMaliyetHesaplama : BarManager
    {
        bool init = false;
        string period = "";
        DataTable dtPeriod;

        DataTable dtUniteTutar;
        DataTable dtUniteMiktar;
        public AylikMaliyetHesaplama()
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
                pivotHeader.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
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
                    pivotHeader.ExportToXls(dlg.FileName + ".xls");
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


         
            DataTable dtana = new DataTable();
            //and  [Ekim No] IS NOT NULL ORDER BY SIRA

            dtana = Command.ReturnDTable(sqltext.AylikHammaddeMaliyet("004", "  ORDER BY SIRA ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), period), "vML_004_UNITEGIDERDAGILIM");
            pivotHeader.DataSource = dtana;
             
       

            
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            SorguDoldur();
        }
       
        private void PeriodDoldur()
        {
            dtPeriod = Command.ReturnDTable(sqltext.PeriodListe(""), "Period");
            radioComboboxPeriod.ItemsSource = dtPeriod;
            radioComboboxPeriod.DisplayMember = "KOD";
            radioComboboxPeriod.ValueMember = "LOGICALREF";
        }
      
        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            period = dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString()).FirstOrDefault()["KOD"].ToString();
            //SorguDoldur();   
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

        private void radioComboboxUnite_EditValueChanged(object sender, RoutedEventArgs e)
        {

        }

        private void btnTest1_Click(object sender, ItemClickEventArgs e)
        {
            DataTable dtana = new DataTable();

            dtana = Command.ReturnDTable(sqltext.AylikHammaddeMaliyet("004", "  ORDER BY SIRA ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), period), "vML_004_UNITEGIDERDAGILIM");
            pivotHeader.DataSource = dtana;
        }

        private void btnTest2_Click(object sender, ItemClickEventArgs e)
        {
            DataTable dtana = new DataTable();

            dtana = Command.ReturnDTable(sqltext.Test2("  ", Convert.ToInt32(barRadioComboboxPeriod.EditValue), period), "vML_004_UNITEGIDERDAGILIM");
            pivotHeader.DataSource = dtana;
        }

        private int MaliyetHesapOperasyonInsert(string periodkod, string trcode, int iocode, int itemref, decimal miktar, decimal tutar, int lotref, string unitekodu, object EKIMNO, object ACTLINE, object SAFHA)
        {
            if (EKIMNO == null)
            {
                EKIMNO = DBNull.Value;
            }
            if (SAFHA == null)
            {
                SAFHA = DBNull.Value;
            }
            if (ACTLINE == null)
            {
                ACTLINE = DBNull.Value;
            }

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_004_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR  \r\n" +
              ",TUTAR \r\n" +
             ",LOTREF \r\n" +
             ",UNITEKODU \r\n" +
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA \r\n" +
             " ) \r\n" +
             "VALUES (@param1,@param2,@param3, CASE WHEN @param2 = 1 THEN ABS(@param4 ) ELSE ABS(@param4 ) *-1 END  ,CASE WHEN @param2 = 1 THEN ABS(@param5 ) ELSE ABS(@param5 ) *-1 END,@param6,@param7,@param8,@param9,@param10 ) SELECT SCOPE_IDENTITY() \r\n";

            cmdInsert.Parameters.AddWithValue("@param1", trcode);
            cmdInsert.Parameters.AddWithValue("@param2", iocode);
            cmdInsert.Parameters.AddWithValue("@param3", itemref);
            cmdInsert.Parameters.AddWithValue("@param4", miktar);
            cmdInsert.Parameters.AddWithValue("@param5", tutar);
            cmdInsert.Parameters.AddWithValue("@param6", lotref);
            cmdInsert.Parameters.AddWithValue("@param7", unitekodu);
            cmdInsert.Parameters.AddWithValue("@param8", EKIMNO);
            cmdInsert.Parameters.AddWithValue("@param9", ACTLINE);
            cmdInsert.Parameters.AddWithValue("@param10", SAFHA);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }
        private int MaliyetHesapInsert(string periodkod, string trcode, int iocode, int itemref, decimal miktar, decimal tutar, int lotref, object EKIMNO , object ACTLINE , object SAFHA )
        {
            if (EKIMNO == null)
            {
                EKIMNO = DBNull.Value;
            }
            if (SAFHA == null)
            {
                SAFHA = DBNull.Value;
            }
            if (ACTLINE == null)
            {
                ACTLINE = DBNull.Value;
            }

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_004_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR  \r\n" +
              ",TUTAR \r\n" +
             ",LOTREF \r\n" +
         
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA \r\n" +
             " ) \r\n" +
             "VALUES (@param1,@param2,@param3, CASE WHEN @param2 = 1 THEN ABS(@param4 ) ELSE ABS(@param4 ) *-1 END  ,CASE WHEN @param2 = 1 THEN ABS(@param5 ) ELSE ABS(@param5 ) *-1 END,@param6,@param8,@param9,@param10 ) SELECT SCOPE_IDENTITY() \r\n";
 
            cmdInsert.Parameters.AddWithValue("@param1", trcode);
            cmdInsert.Parameters.AddWithValue("@param2", iocode);
            cmdInsert.Parameters.AddWithValue("@param3", itemref);
            cmdInsert.Parameters.AddWithValue("@param4", miktar);
            cmdInsert.Parameters.AddWithValue("@param5", tutar);
            cmdInsert.Parameters.AddWithValue("@param6", lotref);
           // cmdInsert.Parameters.AddWithValue("@param7", unitekodu);
            cmdInsert.Parameters.AddWithValue("@param8", EKIMNO);
            cmdInsert.Parameters.AddWithValue("@param9", ACTLINE);
            cmdInsert.Parameters.AddWithValue("@param10", SAFHA);
            return Convert.ToInt32( Command.ReturnScalar(cmdInsert));
        }

        private int MaliyetHesapInsertUniteli(string periodkod, string trcode, int iocode, int itemref, decimal miktar, decimal tutar, int lotref, object EKIMNO, object ACTLINE,object UNITEKODU ,object SAFHA)
        {
            if (EKIMNO == null)
            {
                EKIMNO = DBNull.Value;
            }
            if (SAFHA == null)
            {
                SAFHA = DBNull.Value;
            }
            if (ACTLINE == null)
            {
                ACTLINE = DBNull.Value;
            }

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_004_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR  \r\n" +
              ",TUTAR \r\n" +
             ",LOTREF \r\n" +
             ",UNITEKODU \r\n" +
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA \r\n" +
             " ) \r\n" +
             "VALUES (@param1,@param2,@param3, CASE WHEN @param2 = 1 THEN ABS(@param4 ) ELSE ABS(@param4 ) *-1 END  ,CASE WHEN @param2 = 1 THEN ABS(@param5 ) ELSE ABS(@param5 ) *-1 END,@param6,@param7,@param8,@param9,@param10 ) SELECT SCOPE_IDENTITY() \r\n";

            cmdInsert.Parameters.AddWithValue("@param1", trcode);
            cmdInsert.Parameters.AddWithValue("@param2", iocode);
            cmdInsert.Parameters.AddWithValue("@param3", itemref);
            cmdInsert.Parameters.AddWithValue("@param4", miktar);
            cmdInsert.Parameters.AddWithValue("@param5", tutar);
            cmdInsert.Parameters.AddWithValue("@param6", lotref);
            cmdInsert.Parameters.AddWithValue("@param7", UNITEKODU);
            cmdInsert.Parameters.AddWithValue("@param8", EKIMNO);
            cmdInsert.Parameters.AddWithValue("@param9", ACTLINE);
            cmdInsert.Parameters.AddWithValue("@param10", SAFHA);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }
     
        private int MaliyetHesapInsertHizli(string periodkod, string girislogicalref, string trcode, string iocode, decimal katsayi)
        {
           

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_004_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR \r\n" +
             ",TUTAR \r\n" +
             ",LOTREF \r\n" +
             ",UNITEKODU \r\n" +
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA \r\n" +
             " ) \r\n" +
             " (SELECT @param1 AS TRCODE,@param2 AS IOCODE   \r\n" +
             ",ITEMREF \r\n" +
             ", CASE WHEN @param2 = 1 THEN ABS(MIKTAR * @param3) ELSE ABS(MIKTAR * @param3) *-1 END  \r\n" +
             ", CASE WHEN @param2 = 1 THEN ABS(TUTAR * @param3) ELSE ABS(TUTAR * @param3) *-1 END \r\n" +
             ",LOTREF \r\n" +
             ",UNITEKODU \r\n" +
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA  FROM [ML_004_MALIYETHESAP_" + periodkod + "] WHERE LOGICAREF = @param4  )  SELECT SCOPE_IDENTITY() \r\n";

            cmdInsert.Parameters.AddWithValue("@param1", trcode);
            cmdInsert.Parameters.AddWithValue("@param2", iocode);
            cmdInsert.Parameters.AddWithValue("@param3", katsayi);
            cmdInsert.Parameters.AddWithValue("@param4", girislogicalref);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }


        private int MaliyetHesapInsertHizli(string periodkod, string girislogicalref, string trcode, string iocode, decimal katsayi, string grupkodu)
        {


            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_004_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR \r\n" +
             ",TUTAR \r\n" +
             ",LOTREF \r\n" +
         
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA \r\n" +
             " ) \r\n" +
             " (SELECT @param1 AS TRCODE,@param2 AS IOCODE   \r\n" +
             ",ITEMREF \r\n" +
             ", CASE WHEN @param2 = 1 THEN ABS(MIKTAR * @param3) ELSE ABS(MIKTAR * @param3) *-1 END  \r\n" +
             ", CASE WHEN @param2 = 1 THEN ABS(TUTAR * @param3) ELSE ABS(TUTAR * @param3) *-1 END \r\n" +
             ",LOTREF \r\n" +
             
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             "," + grupkodu + "  FROM [ML_004_MALIYETHESAP_" + periodkod + "] WHERE LOGICAREF = @param4  )  SELECT SCOPE_IDENTITY() \r\n";


           
            cmdInsert.Parameters.AddWithValue("@param1", trcode);
            cmdInsert.Parameters.AddWithValue("@param2", iocode);
            cmdInsert.Parameters.AddWithValue("@param3", katsayi);
            cmdInsert.Parameters.AddWithValue("@param4", girislogicalref);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }
        private int MaliyetHesapInsertHizli(string periodkod, string girislogicalref, string trcode, string iocode, decimal katsayi,   string grupkodu,string hedefekimnno,string hedefactline="ACTLINE",string   anacustekimno="")
        {

   
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_004_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR \r\n" +
             ",TUTAR \r\n" +
             ",LOTREF \r\n" +
          
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA \r\n" +
             ",KAYNAKEKIMNO ) \r\n" +
             " (SELECT @param1 AS TRCODE,@param2 AS IOCODE   \r\n" +
             ",ITEMREF \r\n" +
             ",CASE WHEN @param2 = 1 THEN ABS(MIKTAR * @param3) ELSE ABS(MIKTAR * @param3) *-1 END \r\n" +
             ", CASE WHEN @param2 = 1 THEN ABS(TUTAR * @param3) ELSE ABS(TUTAR * @param3) *-1 END \r\n" +
             ",LOTREF \r\n" +
          
             ",'" + hedefekimnno + "' \r\n" +
             "," + hedefactline + " \r\n" +
             "," + grupkodu + ",'" + anacustekimno + "' FROM [ML_004_MALIYETHESAP_" + periodkod + "] WHERE LOGICAREF = @param4  )  SELECT SCOPE_IDENTITY() \r\n";

            cmdInsert.Parameters.AddWithValue("@param1", trcode);
            cmdInsert.Parameters.AddWithValue("@param2", iocode);
            cmdInsert.Parameters.AddWithValue("@param3", katsayi);
            cmdInsert.Parameters.AddWithValue("@param4", girislogicalref);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }

        
        private int MaliyetHesapUpdate(string periodkod, int logicalref, decimal  tutar)
        {


            SqlCommand cmdUpdate = new SqlCommand();
            cmdUpdate.CommandText = " \r\n" +
            "UPDATE   [ML_004_MALIYETHESAP_" + periodkod + "] SET Tutar =@param1 where LOGICAREF = @param2";
            cmdUpdate.Parameters.AddWithValue("@param1", tutar);
            cmdUpdate.Parameters.AddWithValue("@param2", logicalref);

            return Convert.ToInt32(Command.ReturnScalar(cmdUpdate));
        }
        private void DonemBasiInsert(DataRow period )
        {


            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "  \r\n" +
            "INSERT INTO    \r\n" +
            "[GOLDSON].[dbo].[ML_004_MALIYETHESAP_"+period["KOD"].ToString()+"]  \r\n" +
            "(  \r\n" +
            "[TRCODE]   \r\n" +
            ",[IOCODE] \r\n" +
            ",[ITEMREF] \r\n" +
            ",[MIKTAR] \r\n" +
            ",[LOTREF] \r\n" +
            ",[TUTAR] \r\n" +
            ",[EKIMNO] \r\n" +
            ",[SAFHA] \r\n" +
            ",[UNITEKODU] \r\n" +
            ")  \r\n" +
  
            "SELECT 0 ,1, [ITEMREF],[Miktar] ,[LOTREF],[Tutar] , '','','A3C001'  \r\n" +
            "FROM [GOLDSON].[dbo].[ML_DBASILOT]";

         
     
            Command.CommandQuery(cmdInsert);


            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =
            "    INSERT INTO [ML_004_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "] \r\n" +
            "(MALIYETHESAPREF,KATEGORI,TUTAR) \r\n" +
            "SELECT LOGICAREF,'D010',TUTAR FROM [ML_004_MALIYETHESAP_" + period["KOD"].ToString() + "] WHERE TRCODE =0 \r\n";
            Command.CommandQuery(cmdInsert);
        }

        private void DonemBasiInsertYariMamul(DataRow period)
        { 
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " EXEC [dbo].[ML_004_DONEMBASIYARIMAMUL_" + period["KOD"].ToString() + "]";
            Command.CommandQuery(cmdInsert);
             
        }
        private void DonemSonuInsert(DataRow period)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "EXEC [ML_004_DONEMSONUHESAPLAMA_" + period["KOD"].ToString() + "]";
            cmdInsert.CommandTimeout = 0;
            Command.CommandQuery(cmdInsert);
        }

        private void MaliyetHesapKategoriInsert(string periodkod, int maliyethesapref, string kategori, decimal tutar)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "]( MALIYETHESAPREF  \r\n" +
             ",KATEGORI \r\n" +

             ",TUTAR \r\n" +

             " ) \r\n" +
             "VALUES (@param1,@param2,  @param3  )\r\n";
            
            cmdInsert.Parameters.AddWithValue("@param1", maliyethesapref);
            cmdInsert.Parameters.AddWithValue("@param2", kategori);
            cmdInsert.Parameters.AddWithValue("@param3", tutar);

            Command.CommandQuery(cmdInsert);
        }
        private void MaliyetHesapKategoriInsert(string periodkod, int maliyethesapref,string kategori,decimal tutar,int iocode)
        { 
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "]( MALIYETHESAPREF  \r\n" +
             ",KATEGORI \r\n" +

             ",TUTAR \r\n" +
            
             " ) \r\n" +
             "VALUES (@param1,@param2, CASE WHEN " + iocode + " = 1 THEN ABS(@param3 ) ELSE ABS(@param3  ) *-1 END )\r\n";
           
            cmdInsert.Parameters.AddWithValue("@param1", maliyethesapref);
            cmdInsert.Parameters.AddWithValue("@param2", kategori);
            cmdInsert.Parameters.AddWithValue("@param3", tutar);
     
            Command.CommandQuery(cmdInsert);
        }

          private void MaliyetHesapKategoriInsertHizli(string periodkod, int maliyethesapref,   string girismaliyethesapref,decimal katsayi,int iocode)
        { 
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "]( MALIYETHESAPREF  \r\n" +
             ",KATEGORI \r\n" +
             
             ",TUTAR \r\n" +
            
             " ) \r\n" +
             "(SELECT @param1,(KATEGORI ),CASE WHEN 1=" + iocode + "  then ABS(TUTAR * @param2 ) ELSE  ABS(TUTAR * @param2 ) *-1 END FROM    [ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "] WHERE MALIYETHESAPREF =@param3)  \r\n";
          
  
            cmdInsert.Parameters.AddWithValue("@param1", maliyethesapref);
            cmdInsert.Parameters.AddWithValue("@param2", katsayi);
            cmdInsert.Parameters.AddWithValue("@param3", girismaliyethesapref);
     
            Command.CommandQuery(cmdInsert);
        }

        private void geciciyarimamultabloolustur(DataRow period)
        {  
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "EXEC   [dbo].[ML_004_YARIMAMULGRUPLAMA_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {
            }  
        }

        private void testlerisilmeislemi(DataRow period,string unitekodu)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "DELETE FROM [ML_004_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "] MALIYETHESAPREF IN(SELECT LOGICAREF FROM [ML_004_MALIYETHESAP_" + period["KOD"].ToString() + "] WHERE   UNITEKODU='" + unitekodu + "')";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {
            }
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "DELETE FROM [ML_004_MALIYETHESAP_" + period["KOD"].ToString() + "] WHERE UNITEKODU='" + unitekodu + "'";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {
            }

            //cmdInsert.CommandText = " SELECT * INTO  [ML_004_YARIMAMUL_MIKTAR_" + period["KOD"].ToString() + "]   FROM  [dbo].[tFT_004_ACT_BY_DATE_MALIYET]( (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + period["LOGICALREF"].ToString() + "), (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + period["LOGICALREF"].ToString() + ") )  ORDER BY [Ekim No],ACTLINE,SIRA ";
            //try
            //{
            //    cmdInsert.CommandTimeout = 0;
            //    Command.CommandQuery(cmdInsert);
            //}
            //catch
            //{
            //}

          


        }
        private void topluyarimamulsilmeislemi(DataRow period )
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "DELETE FROM [ML_004_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "] MALIYETHESAPREF IN(SELECT LOGICAREF FROM [ML_004_MALIYETHESAP_" + period["KOD"].ToString() + "] WHERE  ISNULL(SAFHA,0)>0 )";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {
            }
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "DELETE FROM [ML_004_MALIYETHESAP_" + period["KOD"].ToString() + "] WHERE   ISNULL(SAFHA,0)>0";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {
            }

            //cmdInsert.CommandText = " SELECT * INTO  [ML_004_YARIMAMUL_MIKTAR_" + period["KOD"].ToString() + "]   FROM  [dbo].[tFT_004_ACT_BY_DATE_MALIYET]( (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + period["LOGICALREF"].ToString() + "), (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + period["LOGICALREF"].ToString() + ") )  ORDER BY [Ekim No],ACTLINE,SIRA ";
            //try
            //{
            //    cmdInsert.CommandTimeout = 0;
            //    Command.CommandQuery(cmdInsert);
            //}
            //catch
            //{
            //}




        }

        private void yarimamuluretimislemi(DataRow period, string ekimno, string actline,  string grupkodu, decimal ekimmiktar, string trcode,string anacustekimno ="")
        {
            // Dictionary<int, int> refdictionary = new Dictionary<int, int>();
            DataTable dtGirisler = new DataTable();
            List<int> listmaliyethesapref = new List<int>();
            string ekimnofiltre = "";
            if (anacustekimno!="")
            {
                ekimnofiltre = anacustekimno;
            }
            else
            {
                ekimnofiltre = ekimno;
            }
            dtGirisler = Command.ReturnDTable(sqltext.EkimSarflar(ekimnofiltre, actline, grupkodu, period["KOD"].ToString()), "MIKTAR");
            string giristrcode = "";
            if (trcode == "13")
            {
                giristrcode = "12";
            }

            if (trcode == "50")
            {
                giristrcode = "14";
            }
            decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == giristrcode).Sum(c => Convert.ToDecimal(c["MIKTAR"]));
            int itemref = 0;

            foreach (DataRow drGirisler in dtGirisler.Rows)
            {

                //Üretim Miktar neden 0 ona bakmak gerekiyor.
                if (uretimmiktar == 0)
                    return;
                 
                decimal katsayi = ((ekimmiktar) / uretimmiktar);
                katsayi = Math.Abs(katsayi);
                if (drGirisler["TRCODE"].ToString() == giristrcode && anacustekimno=="")
                {
                    MaliyetHesapInsert(period["KOD"].ToString(), trcode, 1, itemref, Math.Abs( ekimmiktar) , 0, 0, ekimno, actline, grupkodu);
                }
                else
                {
                    if(anacustekimno!="")
                    {
                    katsayi = katsayi * -1;
                    int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), drGirisler["LOGICAREF"].ToString(), "5" + trcode, "1", katsayi ,  grupkodu,ekimno);
                    //listmaliyethesapref.Add(maliyethesaprefsarf);
                    // sonuc = Math.Round(sonuc, 4);
                     MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi ,1);
                    }
                    else
                    {
                    int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), drGirisler["LOGICAREF"].ToString(), "5" + trcode, "1",katsayi, grupkodu);
                    //listmaliyethesapref.Add(maliyethesaprefsarf);
                    // sonuc = Math.Round(sonuc, 4);
                    MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi,1);
                    }

                   
                }
            }
        }

        private void yarimamuluretimislemiAsili(DataRow period, string ekimno, string actline, string kaynakunitekodu, string hedefunitekodu, string grupkodu, decimal asimiktar, decimal sarfmiktar, string trcode, string anacustekimno , string anacustactline)
        {
            // Dictionary<int, int> refdictionary = new Dictionary<int, int>();
            DataTable dtGirisler = new DataTable();
            List<int> listmaliyethesapref = new List<int>();
            string ekimnofiltre = "";
            if (anacustekimno != "")
            {
                ekimnofiltre = anacustekimno;
            }
            else
            {
                ekimnofiltre = ekimno;
            }
            dtGirisler = Command.ReturnDTable(sqltext.EkimSarflar(ekimnofiltre, anacustactline, kaynakunitekodu, period["KOD"].ToString()), "MIKTAR");
            string giristrcode = "";
            if (trcode == "13")
            {
                giristrcode = "12";
            }

            if (trcode == "50")
            {
                giristrcode = "14";
            }
            decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == giristrcode).Sum(c => Convert.ToDecimal(c["MIKTAR"]));
            int itemref = 0;

            foreach (DataRow drGirisler in dtGirisler.Rows)
            {

                //Üretim Miktar neden 0 ona bakmak gerekiyor.


                decimal katsayi = ((sarfmiktar) / uretimmiktar);
                katsayi = Math.Abs(katsayi);
                if (drGirisler["TRCODE"].ToString() == giristrcode && anacustekimno == "")
                {
                    MaliyetHesapInsert(period["KOD"].ToString(), trcode, 1, itemref, Math.Abs(asimiktar), 0, 0, ekimno, actline, grupkodu);
                }
                else
                {
                    if (anacustekimno != "")
                    {
                        katsayi = katsayi * -1;
                        int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), drGirisler["LOGICAREF"].ToString(), "5" + trcode, "1", katsayi, grupkodu, ekimno, actline, anacustekimno);
                    
                        MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, 1);
                    }
                    else
                    {
                        int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), drGirisler["LOGICAREF"].ToString(), "5" + trcode, "1", katsayi, hedefunitekodu, grupkodu);
                 
                        MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, 1);
                    }


                }
            }
        }

        //private void yarimamuluretimislemiAsili(DataRow period, string ekimno,string actline ,string kaynakunitekodu, string hedefunitekodu, string grupkodu, decimal ekimmiktar, string anacustekimno)
        //{
        //    List<int> listmaliyethesapref = new List<int>();
        //    Dictionary<int, int> refdictionary = new Dictionary<int, int>();
        //    DataTable dtGirisler = new DataTable();
        //    if (anacustekimno != "")
        //    {
        //        dtGirisler = Command.ReturnDTable(sqltext.EkimSarflarToplam("('" + anacustekimno + "')",actline, kaynakunitekodu), "MIKTAR");

        //    } 
            
        //    decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "12").Sum(c => Convert.ToDecimal(c["MIKTAR"]));
        //    int itemref = 0;
        //    foreach (DataRow drGirisler in dtGirisler.Rows)
        //    {
        //        itemref = Convert.ToInt32(drGirisler["ITEMREF"]);
                

        //        if (drGirisler["TRCODE"].ToString() == "12")
        //        {
        //            if (asitemref>0)
        //            { 
                   
        //            }
                  
        //        }
        //        else
        //        {
        //            Bu sorguda aynı ürün referansı var ise maliyet hesap referansı kategorideki ile aynı olacak.
        //            D010 ise burada miktar gelecek
        //            decimal sarfmiktar = (Convert.ToDecimal(drGirisler["MIKTAR"]) * ekimmiktar / uretimmiktar) ;
        //            if (drGirisler["KATEGORI"].ToString() != "D010")
        //            {
        //                sarfmiktar = 0;
        //            } 
        //            decimal tutar = dtGirisler.AsEnumerable().Where(p => p["KATEGORI"].ToString() == drGirisler["KATEGORI"].ToString() && (p["ITEMREF"].ToString() == itemref.ToString())).Sum(c => Convert.ToDecimal(c["TUTAR"]));// Convert.ToDecimal(drGirisler["TUTAR"]);


        //            decimal tutar = Convert.ToDecimal(drGirisler["TUTAR"]);
        //            decimal sonuc = (((tutar * ekimmiktar) / uretimmiktar)) ;
        //            if (!refdictionary.ContainsKey(itemref))
        //            {
        //                int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, itemref, sarfmiktar, 0, 0, hedefunitekodu, ekimno, grupkodu);
        //                refdictionary.Add(itemref, maliyethesaprefsarf);
        //            } 
        //            MaliyetHesapKategoriInsert(period["KOD"].ToString(), refdictionary[itemref], drGirisler["KATEGORI"].ToString(), sonuc); 



        //            int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, itemref, sarfmiktar, 0, 0, hedefunitekodu, ekimno, actline, grupkodu);
        //            listmaliyethesapref.Add(maliyethesaprefsarf);
        //            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["KATEGORI"].ToString(), sonuc);

                   
        //        }

        //    }
        //    foreach (int maliyethesapref in listmaliyethesapref)
        //    {
        //        decimal kategoritoplamekim = 0;
        //        DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //        kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplamekim);
        //    }

        //    foreach (KeyValuePair<int, int> dict in refdictionary)
        //    {
        //        decimal kategoritoplamekim = 0;
        //        DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
        //        kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //        MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
        //    }

        //}

        //private void yarimamuluretimislemi(DataRow period, string ekimno,string actline,string kaynakunitekodu ,string hedefunitekodu, string grupkodu, decimal ekimmiktar ,string trcode)
        //{


        //   // Dictionary<int, int> refdictionary = new Dictionary<int, int>();
        //    DataTable dtGirisler = new DataTable();
        //    List<int> listmaliyethesapref = new List<int>();
        //    dtGirisler = Command.ReturnDTable(sqltext.EkimSarflarToplam("('" + ekimno + "')", actline, kaynakunitekodu), "MIKTAR");
        //    string giristrcode ="";
        //    if(trcode=="13")
        //    {
        //        giristrcode = "12";
        //    }

        //     if(trcode=="50")
        //    {
        //        giristrcode = "14";
        //    }
        //     decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == giristrcode).Sum(c => Convert.ToDecimal(c["MIKTAR"]));
        //    int itemref = 0;
        //    foreach (DataRow drGirisler in dtGirisler.Rows)
        //    {
        //        itemref = Convert.ToInt32(drGirisler["ITEMREF"]);
              

        //        if (drGirisler["TRCODE"].ToString() ==  giristrcode)
        //        {
        //            MaliyetHesapInsert(period["KOD"].ToString(), trcode, 1, itemref, ekimmiktar, 0, 0, hedefunitekodu, ekimno, actline, grupkodu);
        //        }
        //        else
        //        {

        //            //Bu sorguda aynı ürün referansı var ise maliyet hesap referansı kategorideki ile aynı olacak.
        //            //D010 ise burada miktar gelecek

        //            decimal sarfmiktar = Convert.ToDecimal(drGirisler["MIKTAR"]) * ekimmiktar / uretimmiktar;
        //            if (drGirisler["KATEGORI"].ToString() != "D010")
        //            {
        //                sarfmiktar = 0;
        //            }


        //            //decimal tutar = dtGirisler.AsEnumerable().Where(p => p["KATEGORI"].ToString() == drGirisler["KATEGORI"].ToString() && (p["ITEMREF"].ToString() == itemref.ToString() )).Sum(c => Convert.ToDecimal(c["TUTAR"]));// Convert.ToDecimal(drGirisler["TUTAR"]);


        //            decimal tutar = Convert.ToDecimal(drGirisler["TUTAR"]);
        //            decimal sonuc = ((tutar * ekimmiktar) / uretimmiktar);
        //            sonuc = Math.Round(sonuc, 4);
        //            int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), "5" + trcode, 1, itemref, sarfmiktar, 0, 0, hedefunitekodu, ekimno,actline, grupkodu);
        //            listmaliyethesapref.Add(maliyethesaprefsarf);
        //            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["KATEGORI"].ToString(), sonuc);
        //            //if (!refdictionary.ContainsKey(itemref))
        //            //{
        //            //    int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, itemref, sarfmiktar, 0, 0, hedefunitekodu, ekimno, grupkodu);
        //            //    refdictionary.Add(itemref, maliyethesaprefsarf);
        //            //}

        //             // MaliyetHesapKategoriInsert(period["KOD"].ToString(), refdictionary[itemref], drGirisler["KATEGORI"].ToString(), sonuc);
                    
                  
                  
        //        }

        //    }
        //    foreach (int maliyethesapref in listmaliyethesapref)
        //    {
        //        decimal kategoritoplamekim = 0;
        //        DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //        kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplamekim);
        //    }
        //    //foreach (KeyValuePair<int, int> dict in refdictionary)
        //    //{
        //    //    decimal kategoritoplamekim = 0;
        //    //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
        //    //    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //    //    MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
        //    //}


        //}

        private void yarimamuluretimislemi(DataRow period, string ekimno, string actline, string kaynakunitekodu, string hedefunitekodu, string grupkodu, decimal ekimmiktar, string trcode)
        { 
            // Dictionary<int, int> refdictionary = new Dictionary<int, int>();
            DataTable dtGirisler = new DataTable();
            List<int> listmaliyethesapref = new List<int>();
            if (trcode == "13")
            {
                dtGirisler = Command.ReturnDTable(sqltext.EkimSarflar(ekimno, actline, kaynakunitekodu, period["KOD"].ToString()), "MIKTAR");
            }
            else if(trcode == "16")
            {
                dtGirisler = Command.ReturnDTable(sqltext.EkimTransferler(ekimno, actline, kaynakunitekodu, "16,516", "4", period["KOD"].ToString()), "MIKTAR"); //Çıkış olan transferleri diğer seraya giriş olarak alıyoruz.
            }
            string giristrcode = "";
            if (trcode == "13")
            {
                giristrcode = "12";
            }
            if (trcode == "16")
            {
                giristrcode = "16";
            }
            //if (trcode == "50")
            //{
            //    giristrcode = "14";
            //}
            decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == giristrcode).Sum(c => Convert.ToDecimal(c["MIKTAR"]));
            int itemref = 0;
            
                foreach (DataRow drGirisler in dtGirisler.Rows)
                {

                    //Üretim Miktar neden 0 ona bakmak gerekiyor.
              
                    if (Math.Abs(uretimmiktar) <= 0 && trcode != "16")
                    return;



                    decimal katsayi = ((ekimmiktar) / uretimmiktar);
                   
                    if (drGirisler["TRCODE"].ToString() == giristrcode)
                    {
                        MaliyetHesapInsert(period["KOD"].ToString(), trcode, 1, itemref,Math.Abs( ekimmiktar )  , 0, 0, ekimno, actline, grupkodu);
                    }
                    else
                    {

                        int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), drGirisler["LOGICAREF"].ToString(), "5" + trcode, "1", katsayi, hedefunitekodu, grupkodu);
                        //listmaliyethesapref.Add(maliyethesaprefsarf);
                        // sonuc = Math.Round(sonuc, 4);
                        MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi,1);


                    }

                }
            //foreach (KeyValuePair<int, int> dict in refdictionary)
            //{
            //    decimal kategoritoplamekim = 0;
            //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
            //    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
            //    MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
            //}
        }

      
        private void DonemSonuIslemi(DataRow period, string ekimno, string actline, string unitekodu, string grupkodu, decimal ekimmiktar, string fistipi)
        {

            //fistipi üretime sarf ise 12. Eğer satış ise 7 olacak. 14 ise envanter çıkış
            Dictionary<int, int> refdictionary = new Dictionary<int, int>();
            List<int> listmaliyethesapref = new List<int>();
            DataTable dtGirisler = Command.ReturnDTable(sqltext.EkimGirisler(ekimno, actline, grupkodu, period["KOD"].ToString()), "MIKTAR");
            decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "0").Sum(c => Convert.ToDecimal(c["MIKTAR"]));
            if (uretimmiktar <= 0)
            {
                return;
            }
            int itemref = 0;
            string detayfistipi = "";
            if (fistipi == "15")
            {
                detayfistipi = "515";
            }
           
            decimal katsayi = ((ekimmiktar) / uretimmiktar);
            katsayi = Math.Abs(katsayi)  ;

            if (dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "0").Count() > 0)
            {
                MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 1, itemref, Math.Abs(ekimmiktar) , 0, 0, ekimno, actline, grupkodu);
            }
            foreach (DataRow drGirisler in dtGirisler.Rows)
            {



                if (drGirisler["TRCODE"].ToString() == "13")
                {
                    // MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 4, itemref, Math.Abs( ekimmiktar) *  -1, 0, 0, unitekodu, ekimno, actline, grupkodu);
                }
                else
                {
                    //Bu sorguda aynı ürün referansı var ise maliyet hesap referansı kategorideki ile aynı olacak.
                    //D010 ise burada miktar gelecek
                    //decimal sarfmiktar = Convert.ToDecimal(drGirisler["MIKTAR"]) * ekimmiktar / uretimmiktar;
                    //if (drGirisler["KATEGORI"].ToString() != "D010")
                    //{
                    //    sarfmiktar = 0;
                    //}
                    // decimal tutar = dtGirisler.AsEnumerable().Where(p =>p["TRCODE"] == drGirisler["TRCODE"].ToString()  && p["KATEGORI"].ToString() == drGirisler["KATEGORI"].ToString() && (p["ITEMREF"].ToString() == itemref.ToString() )).Sum(c => Convert.ToDecimal(c["TUTAR"]));// Convert.ToDecimal(drGirisler["TUTAR"]);
                    //OHAAA taaa başladğım noktaya geri döndüm.?????????
                    int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), drGirisler["LOGICAREF"].ToString(), detayfistipi, "1", katsayi);
                    //listmaliyethesapref.Add(maliyethesaprefsarf);
                    // sonuc = Math.Round(sonuc, 4);
                    MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, 1);
                }

            }

            //
            //foreach (int maliyehesapref in listmaliyethesapref)
            //{
            //    decimal kategoritoplamekim = 0;
            //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyehesapref), "Unite Liste Gecici Son Tur");
            //    if (dtkategoritoplamekim.Rows.Count > 0)
            //    {
            //        //17112014_0021 buraya null değer geldi. O ytüzden 0 yazacak.
            //        if (dtkategoritoplamekim.Rows[0]["Tutar"] != DBNull.Value)
            //        {
            //            kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
            //        }

            //    }

            //    MaliyetHesapUpdate(period["KOD"].ToString(), maliyehesapref, kategoritoplamekim);
            //}
            //foreach (KeyValuePair<int, int> dict in refdictionary)
            //{
            //    decimal kategoritoplamekim = 0;
            //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
            //    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
            //    MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
            //}
        }


        //private void yarimamulsarfislemiUnitesiz(DataRow period, string ekimno, string actline, string grupkodu, decimal ekimmiktar, string fistipi)
        //{

        //    //fistipi üretime sarf ise 12. Eğer satış ise 7 olacak. 14 ise envanter çıkış
        //    Dictionary<int, int> refdictionary = new Dictionary<int, int>();
        //    List<int> listmaliyethesapref = new List<int>();
        //    DataTable dtGirisler = Command.ReturnDTable(sqltext.EkimGirislerUnitesiz(ekimno, actline, period["KOD"].ToString()), "MIKTAR");
        //    int iocode = 4;

        //    decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "0" ).Sum(c => Convert.ToDecimal(c["MIKTAR"]));
        //    if (uretimmiktar <= 0)
        //    {
        //        return;
        //    }
        //    int itemref = 0;
        //    string detayfistipi = "";
        //    if (fistipi == "12")
        //    {
        //        detayfistipi = "512";
        //    }
        //    if (fistipi == "16")
        //    {

        //        detayfistipi = "516";
        //    }

        //    if (fistipi == "7")
        //    {
        //        detayfistipi = "507";
        //    }
        //    decimal katsayi = ((ekimmiktar) / uretimmiktar);
        //    katsayi = Math.Abs(katsayi) * -1;

        //    if (dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "0" ).Count() > 0)
        //    {
        //        MaliyetHesapInsertUnitesiz(period["KOD"].ToString(), fistipi, 4, itemref, Math.Abs(ekimmiktar) * -1, 0, 0, ekimno, actline, grupkodu);
        //    }
        //    foreach (DataRow drGirisler in dtGirisler.Rows)
        //    {

        //        if (drGirisler["TRCODE"].ToString() == "13")
        //        {
        //            // MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 4, itemref, Math.Abs( ekimmiktar) *  -1, 0, 0, unitekodu, ekimno, actline, grupkodu);
        //        }
        //        else
        //        {
        //            int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), drGirisler["LOGICAREF"].ToString(), detayfistipi, iocode.ToString(), katsayi);
        //            //listmaliyethesapref.Add(maliyethesaprefsarf);
        //            // sonuc = Math.Round(sonuc, 4);
        //            MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, iocode);


        //        }

        //    }
 
        //}

        private void yarimamulsarfislemi(DataRow period, string ekimno, string actline,  string grupkodu, decimal ekimmiktar, string fistipi)
        {

            //fistipi üretime sarf ise 12. Eğer satış ise 7 olacak. 14 ise envanter çıkış
            Dictionary<int, int> refdictionary = new Dictionary<int, int>();
            List<int> listmaliyethesapref = new List<int>();
            DataTable dtGirisler = Command.ReturnDTable(sqltext.EkimGirisler(ekimno, actline ,grupkodu,period["KOD"].ToString()), "MIKTAR");
            int iocode = 4;

            decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "0" || p["TRCODE"].ToString() == "16").Sum(c => Convert.ToDecimal(c["MIKTAR"]));
            if (uretimmiktar <= 0)
            {
                return;
            }
            int itemref = 0;
            string detayfistipi = "";
            if (fistipi == "12")
            {
                detayfistipi = "512";
            }
            if (fistipi == "16")
            {
              
                detayfistipi = "516";
            }
           
            if (fistipi == "7")
            {   
                detayfistipi = "507";
            }
            decimal katsayi = ((ekimmiktar) / uretimmiktar);
            katsayi = Math.Abs(katsayi) * -1;

            if (dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13" || p["TRCODE"].ToString() == "0" || p["TRCODE"].ToString() == "16").Count() > 0)
            {
                MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 4, itemref, Math.Abs(ekimmiktar) * -1, 0, 0,   ekimno, actline, grupkodu);
            }
            foreach (DataRow drGirisler in dtGirisler.Rows)
            { 
              
                if (drGirisler["TRCODE"].ToString() == "13")
                {
                   // MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 4, itemref, Math.Abs( ekimmiktar) *  -1, 0, 0, unitekodu, ekimno, actline, grupkodu);
                }
                else
                {
                    //Bu sorguda aynı ürün referansı var ise maliyet hesap referansı kategorideki ile aynı olacak.
                    //D010 ise burada miktar gelecek
                    //decimal sarfmiktar = Convert.ToDecimal(drGirisler["MIKTAR"]) * ekimmiktar / uretimmiktar;
                    //if (drGirisler["KATEGORI"].ToString() != "D010")
                    //{
                    //    sarfmiktar = 0;
                    //}
                    // decimal tutar = dtGirisler.AsEnumerable().Where(p =>p["TRCODE"] == drGirisler["TRCODE"].ToString()  && p["KATEGORI"].ToString() == drGirisler["KATEGORI"].ToString() && (p["ITEMREF"].ToString() == itemref.ToString() )).Sum(c => Convert.ToDecimal(c["TUTAR"]));// Convert.ToDecimal(drGirisler["TUTAR"]);

                    //OHAAA taaa başladğım noktaya geri döndüm.?????????


                    int maliyethesaprefsarf = MaliyetHesapInsertHizli(period["KOD"].ToString(), drGirisler["LOGICAREF"].ToString(), detayfistipi, iocode.ToString(), katsayi);
                    //listmaliyethesapref.Add(maliyethesaprefsarf);
                   // sonuc = Math.Round(sonuc, 4);
                    MaliyetHesapKategoriInsertHizli(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["LOGICAREF"].ToString(), katsayi, iocode);


                }

            }

            //
            //foreach (int maliyehesapref in listmaliyethesapref)
            //{
            //    decimal kategoritoplamekim = 0;
            //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyehesapref), "Unite Liste Gecici Son Tur");
            //    if (dtkategoritoplamekim.Rows.Count > 0)
            //    {
            //        //17112014_0021 buraya null değer geldi. O ytüzden 0 yazacak.
            //        if (dtkategoritoplamekim.Rows[0]["Tutar"] != DBNull.Value)
            //        {
            //            kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
            //        }

            //    }

            //    MaliyetHesapUpdate(period["KOD"].ToString(), maliyehesapref, kategoritoplamekim);
            //}
            //foreach (KeyValuePair<int, int> dict in refdictionary)
            //{
            //    decimal kategoritoplamekim = 0;
            //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
            //    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
            //    MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
            //}
        }
        //private void yarimamulsarfislemi(DataRow period, string ekimno,string actline ,string unitekodu, string grupkodu, decimal ekimmiktar,string fistipi)
        //{

        //    //fistipi üretime sarf ise 12. Eğer satış ise 7 olacak. 14 ise envanter çıkış
        //    Dictionary<int, int> refdictionary = new Dictionary<int, int>();
        //    List<int> listmaliyethesapref = new List<int>();
        //    DataTable dtGirisler = Command.ReturnDTable(sqltext.EkimGirislerToplam(ekimno, actline, unitekodu), "MIKTAR");
        //    decimal uretimmiktar = dtGirisler.AsEnumerable().Where(p => p["TRCODE"].ToString() == "13").Sum(c =>Convert.ToDecimal( c["MIKTAR"]));
        //    if(uretimmiktar<=0)
        //    {
        //        return;
        //    }
        //    int itemref = 0;
        //    string detayfistipi = "";
        //    if (fistipi=="12")
        //    {
        //        detayfistipi ="512";
        //    }
        //    if (fistipi == "14")
        //    {
        //        detayfistipi = "514";
        //    }
        //    if (fistipi == "7")
        //    {
        //        detayfistipi = "507";
        //    }

        //    foreach (DataRow drGirisler in dtGirisler.Rows)
        //    {   
        //        itemref =Convert.ToInt32(drGirisler["ITEMREF"]);
                
        //        if(drGirisler["TRCODE"].ToString()=="13" )
        //        {
        //            MaliyetHesapInsert(period["KOD"].ToString(), fistipi, 4, itemref, ekimmiktar, 0, 0, unitekodu, ekimno, actline,grupkodu);
        //        }
        //        else
        //        {   
        //            //Bu sorguda aynı ürün referansı var ise maliyet hesap referansı kategorideki ile aynı olacak.
        //            //D010 ise burada miktar gelecek
        //            decimal sarfmiktar = Convert.ToDecimal(drGirisler["MIKTAR"]) * ekimmiktar / uretimmiktar;
        //            if(drGirisler["KATEGORI"].ToString() !="D010")
        //            {
        //                sarfmiktar = 0;
        //            } 
        //            // decimal tutar = dtGirisler.AsEnumerable().Where(p =>p["TRCODE"] == drGirisler["TRCODE"].ToString()  && p["KATEGORI"].ToString() == drGirisler["KATEGORI"].ToString() && (p["ITEMREF"].ToString() == itemref.ToString() )).Sum(c => Convert.ToDecimal(c["TUTAR"]));// Convert.ToDecimal(drGirisler["TUTAR"]);
                    
        //            //OHAAA taaa başladğım noktaya geri döndüm.?????????
        //            decimal tutar = Convert.ToDecimal(drGirisler["TUTAR"]);
        //            decimal sonuc = ((tutar * ekimmiktar) / uretimmiktar);
        //            //Buradaki koddan dolayı sarflar bozulmuş!.  Ama bunu başka bir hatayı önlemek için koymuştum. Şimdi o hatanın nasıl oluştuğunu bul bakalım!
        //            //if(!refdictionary.ContainsKey(itemref))
        //            //{
        //            //    int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), detayfistipi, 4, itemref, sarfmiktar, 0, 0, unitekodu, ekimno, grupkodu);
        //            //    refdictionary.Add(itemref,maliyethesaprefsarf);                      
        //            //}
        //            //MaliyetHesapKategoriInsert(period["KOD"].ToString(), refdictionary[itemref], drGirisler["KATEGORI"].ToString(), sonuc);
        //            int maliyethesaprefsarf = MaliyetHesapInsert(period["KOD"].ToString(), detayfistipi, 4, itemref, sarfmiktar, 0, 0, unitekodu, ekimno,actline, grupkodu);
        //            listmaliyethesapref.Add(maliyethesaprefsarf);
        //            sonuc = Math.Round(sonuc, 4);
        //            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefsarf, drGirisler["KATEGORI"].ToString(), sonuc);
                  
                 
        //        }
            
        //    }

        //    //
        //    foreach (int maliyehesapref in listmaliyethesapref)
        //    {
        //        decimal kategoritoplamekim = 0;
        //        DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyehesapref), "Unite Liste Gecici Son Tur");
        //        if (dtkategoritoplamekim.Rows.Count>0)
        //        {
        //            //17112014_0021 buraya null değer geldi. O ytüzden 0 yazacak.
        //            if (dtkategoritoplamekim.Rows[0]["Tutar"]!=DBNull.Value)
        //            {
        //                kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //            }
                  
        //        }
    
        //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyehesapref, kategoritoplamekim);
        //    }
        //    //foreach (KeyValuePair<int, int> dict in refdictionary)
        //    //{
        //    //    decimal kategoritoplamekim = 0;
        //    //    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + dict.Value), "Unite Liste Gecici Son Tur");
        //    //    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //    //    MaliyetHesapUpdate(period["KOD"].ToString(), dict.Value, kategoritoplamekim);
        //    //}
        //}

        //private void yarimamulhesapla(DataRow period, string fidetip )
        //{

        //    DataTable dtEkimNolusarfedilenmalzemeler = new DataTable();
        //    DataTable dtToplamsarfedilenmalzemeler = new DataTable();
        //    DataTable dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //    DataTable dtUniteReceteDetay = new DataTable();
        //    DataTable dturetimsarfmiktar = new DataTable();
        //    DataTable dthammaddeKategoriTl = new DataTable();


        //    //Düz fide için dağıtım
        //    DataTable yarimamulcursorgrup = Command.ReturnDTable(sqltext.YariMamulDonemiciGrup("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), fidetip), "vML_004_YARIMAMUL");
        //    foreach (DataRow drgrup in yarimamulcursorgrup.Rows)
        //    {
        //        if (drgrup["GRUPKODU"].ToString() == "1") //Ekimhane ünitesi için işlem
        //        {
        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");

        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip  ))
        //            {
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    //Fidenin kendisini bu satırdan kaldırıldı. Çıkarıp toplu ürün döngüsüne eklendi ve fide yerine kullanılan malzemeler koyuldu. SAFHA Normalde boştu 1 yaptım diğer sorguda sorun olursa bakılacak. 16112014
        //                    MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 1);
        //                    // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
        //                    dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //                    dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND  1=0"), "vML_004_YARIMAMUL"));
        //                    dtToplamsarfedilenmalzemeler = new DataTable();
        //                    DataTable dtEkimNosuzSarfGecici = new DataTable();
        //                    DataTable uretimtarihviol = new DataTable();
        //                    DataTable uretimtarihtoplam = new DataTable();
        //                    uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate("004", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                    foreach (DataRow druretimtarih in uretimtarihviol.Rows)
        //                    {

        //                        uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate("004", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
        //                        //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                        dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));
        //                        foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                        {
        //                           // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
        //                            decimal urunkatsayi = 0;
        //                            DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF ="+fideref+")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
        //                            if (dtreceteKatsayi.Rows.Count > 0)
        //                            {
        //                                urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                            }
        //                            else
        //                            {
        //                                urunkatsayi = 1;
        //                            }

        //                            DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                            decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                            decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(p => Convert.ToDecimal(p[0])));
        //                            decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                            decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                            drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                            drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                            drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                            dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                        }
        //                    }

        //                    dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                    dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum("004", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));

        //                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                    //Ekim Nolu Sarf Edilenler.
        //                    dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                    foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
        //                    {
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 

        //                        string itemref = drSarfMalzeme["STOCKREF"].ToString();
        //                        // Ürünün dönem başı ve sarf edilen miktarları alınıyor
        //                        dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar("004", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
        //                        if (dturetimsarfmiktar.Rows.Count == 0)
        //                        {
        //                            continue;
        //                        }
        //                        if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
        //                        {
        //                            continue;
        //                        }
        //                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

        //                        decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl("004", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
        //                            decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc),1);
        //                        }

        //                        decimal kategoritoplam = 0;
        //                        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                        //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
        //                        if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
        //                        {
        //                            kategoritoplam = 0;
        //                        }
        //                        else
        //                        {
        //                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                        }


        //                        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                    }

        //                    //Ekimhane için operasyon maliyeti : Burada katsayı farklılığı olduğu için 
        //                    decimal toplammiktar = 0;
        //                    decimal ekimmiktar = 0;
        //                    decimal ekimhanesarfmiktar = 0;
        //                    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
        //                    ekimmiktar = Convert.ToDecimal(drEkim["Üretim"]);
        //                    ekimhanesarfmiktar = Convert.ToDecimal(drEkim["Sarf"]);
        //                    int maliyethesaprefekimoperasyon = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                    //Ekim Nolu Sarf Edilenler.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);



        //                    //YariMamulRecete sarf miktarı hesaplanacak. 
        //                    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
        //                    dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                    {
        //                        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                        decimal sonuc = ((tutar / toplammiktar) * ekimmiktar);
        //                        //  Convert.ToDecimal(Math.Round(sonuc, 1))
        //                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                    }

        //                    //UniteGiderListeGeciciSonTurKategoriBazli
        //                    decimal kategoritoplamekim = 0;
        //                    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesaprefekimoperasyon), "Unite Liste Gecici Son Tur");
        //                    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //                    MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesaprefekimoperasyon, kategoritoplamekim);

        //                    //Sarf İşlemi
        //                    if (ekimhanesarfmiktar != 0)
        //                    {
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ekimhanesarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                    }




        //                }
        //            }
        //        }
        //        else if (drgrup["GRUPKODU"].ToString() == "3") //Aşı Yatakları ünitesi için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");
        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip ))
        //            {

        //                //Ürün Sarf İşlemi 
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {


        //                    decimal toplammiktargun = 0;
        //                    decimal toplammiktar = 0;
        //                    decimal ekimmiktargun = 0;
        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"]))) ;
        //                    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"]) ;
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal sarfmiktar = 0;
        //                    sarfmiktar = Convert.ToDecimal(drEkim["Sarf"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    if (amount <= 0 || sarfmiktar == 0)
        //                    {
        //                        continue;
        //                    }
        //                    //Buraya fide üretimi gelecek. Seradaki sarf rakamları kullanılacak. Burada foreach kullanılacak. 
        //                    if (amount > 0)
        //                    {
        //                        object tohumtip = Command.ExecuteScalar(sqltext.TohumTipi(fideref.ToString()));
        //                        string sarfsart = "";
        //                        if (tohumtip.ToString() == "M")
        //                        {
        //                            sarfsart = " and [Ekim No] IN ( select PLNNO from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1)   AND Sarf<0 ";
        //                            DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_004_YARIMAMUL");
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            {
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), "13", drsarfedilenanacveustler["Ekim No"].ToString());
        //                            }

        //                        }
        //                        else if (tohumtip.ToString() == "Ş")
        //                        {
        //                            DataTable uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate("004", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                            //DataTable dtust = Command.ReturnDTable(sqltext.SeedplanItemref(drEkim["Ünite Kodu"].ToString(), "2"), "");
        //                            //if (dtust.Rows.Count > 1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı üstü olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            //DataTable dtanac =  Command.ReturnDTable(sqltext.SeedplanItemref(  drEkim["Ünite Kodu"].ToString(), "3"),"") ;
        //                            //if(dtanac.Rows.Count>1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı anacı olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            DataTable uretimtarihtoplam;
        //                            DataTable anacsarftoplam;
        //                            DataTable ustsarftoplam;
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            decimal toplamuretim = uretimtarihviol.AsEnumerable().Sum(p => Convert.ToDecimal(p["ACTAMOUNT"]));


        //                            //dtust
        //                            //dtanac
        //                            uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimUrunToplamAylik("004", fideref.ToString(),drEkim["Ünite Kodu"].ToString(), Convert.ToInt32(period["LOGICALREF"])), ""); //Bugün aşılanan toplam

        //                            ustsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate("004", fideref,Convert.ToInt32(period["LOGICALREF"]), 1), ""); //sarf edilen toplam
        //                            anacsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate("004", fideref, Convert.ToInt32(period["LOGICALREF"]), 2), ""); //sarf edilen toplam
                                  
        //                            //sarfsart = " and [Ekim No] IN () AND LINENO_>1)   AND Sarf<0 ";
        //                            //DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_004_YARIMAMUL");
        //                            decimal asitoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(c => Convert.ToDecimal(c[0])));
        //                            //decimal usttoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "2").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            //decimal anactoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "3").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            decimal ustmiktar = 0;
        //                            decimal anacmiktar = 0;

        //                            foreach (DataRow drsarfedilenustler in ustsarftoplam.Rows)
        //                            {
        //                                ustmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenustler["Sarf"]) * -1) / asitoplam);

        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ustmiktar, "13", drsarfedilenustler["Ekim No"].ToString());
        //                            }

        //                            foreach (DataRow drsarfedilenanaclar in anacsarftoplam.Rows)
        //                            {
        //                                anacmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenanaclar["Sarf"]) * -1) / asitoplam);
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanaclar["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), anacmiktar, "13", drsarfedilenanaclar["Ekim No"].ToString());
        //                            }

        //                            //    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                            //    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( SPECODE,'') = ''  AND  SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));
        //                            //    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                            //    {
        //                            //        decimal urunkatsayi = 0;
        //                            //        DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
        //                            //        if (dtreceteKatsayi.Rows.Count > 0)
        //                            //        {
        //                            //            urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                            //        }
        //                            //        else
        //                            //        {
        //                            //            urunkatsayi = 1;
        //                            //        }

        //                            //        DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                            //        decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                            //        decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.Rows[0][0]);
        //                            //        decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                            //        decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                            //        drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                            //        drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                            //        drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                            //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                            //    } 
        //                            //    foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            //    {
        //                            //        yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), drsarfedilenanacveustler["Ekim No"].ToString());
        //                            //    }



        //                            // sarfsart = " and [ITEMREF] IN ( select ITEMREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1) AND    AND Sarf<0 ";
        //                        }





        //                        //yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), "A3K002", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 1274, "154034", 0, 0);
        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                            decimal sonuc = ((tutar / toplammiktar) * amount);
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                        }

        //                        //UniteGiderListeGeciciSonTurKategoriBazli
        //                        decimal kategoritoplam = 0;
        //                        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                        kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                    }


        //                    if (sarfmiktar != 0)
        //                    {
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                    }
        //                    //Burada gömülü ekim numarası var neden? Sarfa kontrol gerekiyor. Herşey otomatik sarf oluyor. Şimdilik yorumlandı. 14112014 Bilal
        //                    //yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount);

        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }

        //        }

        //        else //Diğer Üniteler için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");


        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip ))
        //            {

        //                //Ürün Sarf İşlemi


        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    //if (drgrup["GRUPKODU"].ToString() != "2") //Ekimhane ünitesi için işlem
        //                    // {
        //                    //     continue;

        //                    // }

        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) != 159001)
        //                    //{
        //                    //    continue;
        //                    //}
        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) > 159001)
        //                    // {
        //                    //     MessageBox.Show("BİTTİ");
        //                    //     break;
        //                    //}

        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    decimal toplammiktargun = 0;
        //                    decimal ekimmiktargun = 0;
        //                    //decimal toplammiktar = 0;

        //                    //DataTable dttest = yarimamulcursor.AsEnumerable().Where(p => p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && p["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).CopyToDataTable();
        //                    //toplammiktar = dttest.AsEnumerable().Sum(p => Convert.ToDecimal(p["Üretim"]));


        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"])))  ;
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"])  ;
        //                    //Üretim
        //                    if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                        //Bundan bir önceki safhada sarf edilen ürünleri üretime kaydırıyoruz.
        //                        string sarfgrupkodu = "";
        //                        if (fidetip == "F")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "1")
        //                            {
        //                                sarfgrupkodu = "0";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "2")
        //                            {
        //                                sarfgrupkodu = "1";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "2";
        //                            }
        //                        }
        //                        else if (fidetip == "A")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "4")
        //                            {
        //                                sarfgrupkodu = "3";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "4";
        //                            }
        //                        }
        //                        decimal sarf = 0;
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                        {
        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Sarf", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + sarfgrupkodu + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            {
        //                                sarf = Convert.ToDecimal(drsarf["Sarf"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarf * -1, "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }


        //                    //Envanter Giriş
        //                    decimal transfer = 0;
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString());
        //                        //  toplammiktar = dttest.AsEnumerable().Where(p=>Convert.ToDecimal(p["Transfer"])>0).Sum(c => Convert.ToDecimal(c["Transfer"]));
        //                        if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {
        //                            //DataTable sarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drEkim["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");
        //                            //DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && Convert.ToDecimal(p["Transfer"]) < 0).CopyToDataTable();
        //                            //foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            //{
        //                            //    transfer = Convert.ToDecimal(drsarf["Transfer"]) / toplammiktar * amount;
        //                            //    yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarf["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "50");
        //                            //}



        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Transfer", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + drEkim["GRUPKODU"].ToString() + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drtransfer in dtsarfedilencursor.Rows)
        //                            {
        //                                transfer = Convert.ToDecimal(drtransfer["transfer"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }
        //                    //Operasyon Maliyeti
        //                    if (ekimmiktargun > 0)
        //                    {
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) + Convert.ToDecimal(drEkim["Stok"].ToString()) > 0 || Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {

        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                            dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                            {
        //                                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                                decimal sonuc = ((tutar / toplammiktargun) * ekimmiktargun);
        //                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                            }

        //                            //UniteGiderListeGeciciSonTurKategoriBazli
        //                            decimal kategoritoplam = 0;
        //                            DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                            MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);
        //                        }

        //                    }

        //                    //Sarf
        //                    if (Convert.ToDecimal(drEkim["Sarf"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Sarf"].ToString()) * -1;

        //                        //Burada gömülü ekim numarası var neden?
        //                        if (drgrup["GRUPKODU"].ToString() == "5") //Düz fide için satış. Anaç ve üst için sarf.
        //                        {
        //                            object lineno = Command.ExecuteScalar(sqltext.SeedplanLineno(drEkim["Ekim No"].ToString()));
        //                            if (lineno.ToString() == "2" || lineno.ToString() == "3")
        //                            {
        //                                yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");
        //                            }


        //                        }
        //                        else
        //                        {
        //                            yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");

        //                        }
        //                    }
        //                    //Envanter Çıkış
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Çöp"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Çöp"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Satış"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Satış"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "7");
        //                    }




        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }
        //        }
        //        // OperasyonMaliyetiYariMamul(period, "50" + drgrup["GRUPKODU"].ToString(), drgrup["GRUPKODU"].ToString()); //500 Değişebilir. Şuan için yarımamulden gelen tüm satırlarda trcode 500 olarak tanımlı. 
        //    }








        //}
        private void yarimamulDonemSonuhesapla(DataRow period, string fidetip, string sart = "")
        {

            DataTable dtEkimNolusarfedilenmalzemeler = new DataTable();
            DataTable dtToplamsarfedilenmalzemeler = new DataTable();
            DataTable dtEkimNosuzsarfedilenmalzemeler = new DataTable();
            DataTable dtUniteReceteDetay = new DataTable();
            DataTable dturetimsarfmiktar = new DataTable();
            DataTable dthammaddeKategoriTl = new DataTable();


            //Düz fide için dağıtım
            DataTable yarimamulcursorgrup = Command.ReturnDTable(sqltext.YariMamulDonemiciGrup("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), fidetip), "vML_004_YARIMAMUL");
            foreach (DataRow drgrup in yarimamulcursorgrup.Rows)
            {
                DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemSonuToplam("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), sart), "vML_004_YARIMAMUL");
                    foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip))
                    {
                            int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
                            decimal DsSonu = Convert.ToDecimal(drEkim["DsSonu"].ToString());
                            DonemSonuIslemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), DsSonu, "15"); //15 Dönem Sonu anlamına geliyor.

                    }
            }
        }

        private void  yarimamulhesapla(DataRow period, string fidetip ,string sart ="")
        { 

            DataTable dtEkimNolusarfedilenmalzemeler = new DataTable();
            DataTable dtToplamsarfedilenmalzemeler = new DataTable();
            DataTable dtEkimNosuzsarfedilenmalzemeler = new DataTable();
            DataTable dtUniteReceteDetay = new DataTable();
            DataTable dturetimsarfmiktar = new DataTable();
            DataTable dthammaddeKategoriTl = new DataTable();
            //Düz fide için dağıtım

            DataTable dtEkimNosuzSarfGecici = new DataTable();

            //DataTable unitegurubu = Command.ReturnDTable(sqltext.YariMamulUniteler("004", period["KOD"].ToString(), period["LOGICALREF"].ToString()), "vML_004_YARIMAMUL");
            //foreach (DataRow drEkim in unitegurubu.Rows)
            //{
            //    dtEkimNosuzSarfGecici.Merge(Command.ReturnDTable(sqltext.SarfEdilenMalzemeListeAylik("004", " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));
            //}

            DataTable yarimamulcursorgrup = Command.ReturnDTable(sqltext.YariMamulDonemiciGrup("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), fidetip), "vML_004_YARIMAMUL");
            foreach (DataRow drgrup in yarimamulcursorgrup.Rows)
            {
                
                if (drgrup["GRUPKODU"].ToString() == "1") //Ekimhane ünitesi için işlem
                {
                    DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemiciÜniteliToplam("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), sart), "vML_004_YARIMAMUL");                   
                    foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip))
                    {
                        if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
                        {

                            string ekimno = drEkim["Ekim No"].ToString();

                            int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
                            string  grupkodu =  drEkim["STGRPCODE"].ToString();
                            int seeditemref = Convert.ToInt32(drEkim["SEEDITEMREF"].ToString());
                            decimal Stok = Convert.ToDecimal(drEkim["Stok"].ToString());
                            decimal Uretim = Convert.ToDecimal(drEkim["Üretim"].ToString());
                            decimal Transfer = Convert.ToDecimal(drEkim["Transfer"].ToString());
                            decimal Sarf = Convert.ToDecimal(drEkim["Sarf"]);
                            decimal Violsaat = Convert.ToDecimal(drEkim["VIOLSAAT"].ToString());
                            decimal Cop = Convert.ToDecimal(drEkim["Çöp"].ToString());
                            decimal Bedelsiz = Convert.ToDecimal(drEkim["Bedelsiz"].ToString());
                            decimal Satis = Convert.ToDecimal(drEkim["Satış"].ToString());
                            if (Uretim > 0)
                            {
                                int sonuc2 = MaliyetHesapInsertUniteli(period["KOD"].ToString(), "13", 1, fideref, Uretim, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 1);
                            }
                            //Fidenin kendisini bu satırdan kaldırıldı. Çıkarıp toplu ürün döngüsüne eklendi ve fide yerine kullanılan malzemeler koyuldu. SAFHA Normalde boştu 1 yaptım diğer sorguda sorun olursa bakılacak. 16112014
                            if (Uretim > 0)
                            {
                               
                                // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
                             
                                dtEkimNosuzsarfedilenmalzemeler = new DataTable();
                                dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND  1=0"), "vML_004_YARIMAMUL"));
                                dtToplamsarfedilenmalzemeler = new DataTable();
                                //DataTable uretimtarihviol = new DataTable();
                                DataTable uretimtarihtoplam = new DataTable();
                                //Command.ReturnDTable(sqltext.FitapUretimActdate("004", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
                                //foreach (DataRow druretimtarih in uretimtarihviol.Rows)
                                //{
                                    //uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate("004", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
                                    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
                               // YariMamulKatsayiToplam

                                dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.YarimamulKatsayiToplam("004", " AND [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "' AND RECETESPECODE ='" + drEkim["STGRPCODE"].ToString()+"'",period["KOD"].ToString()), "vML_004_YARIMAMUL"));
                                foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                {
                                    // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                                    //


                                    decimal urunkatsayi = 0;
                                    //decimal urunsarftoplam =0;
                                    //decimal katsayitoplam = 0;
                                    //DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulKatsayi("004", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik("004", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_004_YARIMAMUL");
                                    //DataTable dtrecetetoplam = Command.ReturnDTable(sqltext.YariMamulKatsayiToplam("004", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik("004", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_004_YARIMAMUL");
                                    //DataTable dtUrunSarf     = Command.ReturnDTable(sqltext.UrunSarfToplam("004", " AND ITEMREF =" +drEkimNosuzSarfGecici["STOCKREF"].ToString()), "vML_004_YARIMAMUL");
                                  
                                    
                                    //Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");

                                    urunkatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["ANAKATSAYI"]);
                                    //katsayitoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["TOPLAM"]);
                                    //urunsarftoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["MIKTAR"]); //Convert.ToDecimal(dtUrunSarf.Rows[0][0]);
                                    
                                   //}
                                    //else
                                    //{
                                    //    urunkatsayi = 1;
                                    //}
                                
                                    DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                    drEkimNosuzsarfedilentohum["AMOUNT"] = urunkatsayi * Uretim;//urunsarftoplam * (urunkatsayi * Uretim) / katsayitoplam;
                                    drEkimNosuzsarfedilentohum["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"].ToString();
                                    dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                }
                                 //AND [SPECODE2] ='" + drEkim["Ünite Kodu"].ToString() + "' 
                                dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.YarimamulKatsayiEkimNoluToplam("004", " AND SPECODE ='" + drEkim["Ekim No"].ToString() + "'", period["KOD"].ToString()), "vML_004_YARIMAMUL"));
                                if (dtEkimNosuzSarfGecici.Rows.Count > 1)
                                {
                                    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.YarimamulKatsayiEkimNoluToplam("004", " AND SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND [SPECODE2] ='" + drEkim["Ünite Kodu"].ToString() + "' ", period["KOD"].ToString()), "vML_004_YARIMAMUL"));
                                }
                                foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                {
                                    // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                                    //


                                    decimal urunkatsayi = 0;
                                    //decimal urunsarftoplam =0;
                                    //decimal katsayitoplam = 0;
                                    //DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulKatsayi("004", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik("004", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_004_YARIMAMUL");
                                    //DataTable dtrecetetoplam = Command.ReturnDTable(sqltext.YariMamulKatsayiToplam("004", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik("004", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_004_YARIMAMUL");
                                    //DataTable dtUrunSarf     = Command.ReturnDTable(sqltext.UrunSarfToplam("004", " AND ITEMREF =" +drEkimNosuzSarfGecici["STOCKREF"].ToString()), "vML_004_YARIMAMUL");


                                    //Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");

                                    urunkatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["ANAKATSAYI"]);
                                    //katsayitoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["TOPLAM"]);
                                    //urunsarftoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["MIKTAR"]); //Convert.ToDecimal(dtUrunSarf.Rows[0][0]);

                                    //}
                                    //else
                                    //{
                                    //    urunkatsayi = 1;
                                    //}

                                    DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                    drEkimNosuzsarfedilentohum["AMOUNT"] = urunkatsayi * Uretim;//urunsarftoplam * (urunkatsayi * Uretim) / katsayitoplam;
                                    drEkimNosuzsarfedilentohum["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"].ToString();
                                    dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                }
                                
                                decimal toplamuretim = Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam("004", period["KOD"].ToString(), "1", " AND SEEDITEMREF =" + seeditemref), "MIKTAR").Rows[0][0]);
                                dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar("004", " AND TRCODE IN (12) and ITEMREF =" + seeditemref,period["KOD"].ToString()), "MIKTAR");
                                decimal tohumsarfmiktar = 0;
                                if (dturetimsarfmiktar.Rows.Count > 0)
                                {
                                    if (dturetimsarfmiktar.Rows[0]["MIKTAR"] != null || dturetimsarfmiktar.Rows[0]["MIKTAR"] != DBNull.Value)
                                    {
                                        tohumsarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                                    }

                                }

                                if (tohumsarfmiktar != 0)
                                {
                                    decimal tohumsonuc = (tohumsarfmiktar * Uretim) / (toplamuretim);
                                    DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                    drEkimNosuzsarfedilentohum["AMOUNT"] = tohumsonuc;
                                    drEkimNosuzsarfedilentohum["STOCKREF"] = seeditemref;
                                    dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                }

                                //decimal Ekimuretim = Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam("004", period["KOD"].ToString(), "1", " AND [Ekim No] =" + drEkim["Ekim No"].ToString() + " and [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "'"), "MIKTAR").Rows[0][0]);
                                //decimal urunmiktar = Uretim / Ekimuretim;
                                //for (int i = 0; i < dtEkimNolusarfedilenmalzemeler.Rows.Count; i++)
                                //{
                                //    dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"] = Convert.ToDecimal(dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"]) * urunmiktar;
                                //}
                                //dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum("004", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));

                                //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
                                //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                //Ekim Nolu Sarf Edilenler.
                                dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                //dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                                foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
                                {
                                    //YariMamulRecete sarf miktarı hesaplanacak. 

                                    string itemref = drSarfMalzeme["STOCKREF"].ToString();
                                    // Ürünün dönem başı ve sarf edilen miktarları alınıyor
                                    dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar("004", " AND TRCODE IN (12) and ITEMREF =" + itemref,period["KOD"].ToString()), "MIKTAR");
                                    if (dturetimsarfmiktar.Rows.Count == 0)
                                    {
                                        continue;
                                    }
                                    if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
                                    {
                                        continue;
                                    }
                                    int maliyethesapref = MaliyetHesapInsertUniteli(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

                                    decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                                    dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl("004", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString(),period["KOD"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
                                    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                    {
                                        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
                                        decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
                                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
                                    }

                                    decimal kategoritoplam = 0;
                                    DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                                    //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
                                    if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                                    {
                                        kategoritoplam = 0;
                                    }
                                    else
                                    {
                                        kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                                    }


                                    MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

                                }
                                
                                decimal toplammiktar = 0;
                               

                                toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));

                                int maliyethesaprefekimoperasyon = MaliyetHesapInsertUniteli(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

                                //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                                //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
                                // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                                //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                                //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                                //Ekim Nolu Sarf Edilenler.
                                //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);



                                //YariMamulRecete sarf miktarı hesaplanacak. 
                                //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
                                dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString(),period["KOD"].ToString()), "MIKTAR");
                                foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                {
                                    decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
                                    decimal sonuc = ((tutar / toplammiktar) * Uretim);
                                    //  Convert.ToDecimal(Math.Round(sonuc, 1))
                                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
                                }
                            }




                            //Ekim Nolu

                            //if (Uretim > 0)
                            //{
                            //   // int sonuc2 = MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, Uretim, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 1);
                            //    // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");


                            //    dtEkimNosuzsarfedilenmalzemeler = new DataTable();
                            //    dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND  1=0"), "vML_004_YARIMAMUL"));
                            //    dtToplamsarfedilenmalzemeler = new DataTable();
                            //    //DataTable uretimtarihviol = new DataTable();
                            //    DataTable uretimtarihtoplam = new DataTable();
                            //    //Command.ReturnDTable(sqltext.FitapUretimActdate("004", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
                            //    //foreach (DataRow druretimtarih in uretimtarihviol.Rows)
                            //    //{
                            //    //uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate("004", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
                            //    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
                            //    // YariMamulKatsayiToplam

                            //    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.YarimamulKatsayiToplam("004", " AND [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "' AND RECETESPECODE ='" + drEkim["STGRPCODE"].ToString() + "'"), "vML_004_YARIMAMUL"));
                            //    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                            //    {
                            //        // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                            //        //


                            //        decimal urunkatsayi = 0;
                            //        //decimal urunsarftoplam =0;
                            //        //decimal katsayitoplam = 0;
                            //        //DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulKatsayi("004", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik("004", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_004_YARIMAMUL");
                            //        //DataTable dtrecetetoplam = Command.ReturnDTable(sqltext.YariMamulKatsayiToplam("004", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik("004", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_004_YARIMAMUL");
                            //        //DataTable dtUrunSarf     = Command.ReturnDTable(sqltext.UrunSarfToplam("004", " AND ITEMREF =" +drEkimNosuzSarfGecici["STOCKREF"].ToString()), "vML_004_YARIMAMUL");


                            //        //Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");

                            //        urunkatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["ANAKATSAYI"]);
                            //        //katsayitoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["TOPLAM"]);
                            //        //urunsarftoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["MIKTAR"]); //Convert.ToDecimal(dtUrunSarf.Rows[0][0]);

                            //        //}
                            //        //else
                            //        //{
                            //        //    urunkatsayi = 1;
                            //        //}

                            //        DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                            //        drEkimNosuzsarfedilentohum["AMOUNT"] = urunkatsayi * Uretim;//urunsarftoplam * (urunkatsayi * Uretim) / katsayitoplam;
                            //        drEkimNosuzsarfedilentohum["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"].ToString();
                            //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                            //    }

                            //    decimal toplamuretim = Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam("004", period["KOD"].ToString(), "1", " AND SEEDITEMREF =" + seeditemref), "MIKTAR").Rows[0][0]);
                            //    dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar("004", " AND TRCODE IN (12) and ITEMREF =" + seeditemref), "MIKTAR");
                            //    decimal tohumsarfmiktar = 0;
                            //    if (dturetimsarfmiktar.Rows.Count > 0)
                            //    {
                            //        if (dturetimsarfmiktar.Rows[0]["MIKTAR"] != null || dturetimsarfmiktar.Rows[0]["MIKTAR"] != DBNull.Value)
                            //        {
                            //            tohumsarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                            //        }

                            //    }

                            //    if (tohumsarfmiktar != 0)
                            //    {
                            //        decimal tohumsonuc = (tohumsarfmiktar * Uretim) / (toplamuretim);
                            //        DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                            //        drEkimNosuzsarfedilentohum["AMOUNT"] = tohumsonuc;
                            //        drEkimNosuzsarfedilentohum["STOCKREF"] = seeditemref;
                            //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                            //    }

                            //    decimal Ekimuretim = Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam("004", period["KOD"].ToString(), "1", " AND [Ekim No] =" + drEkim["Ekim No"].ToString() + " and [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "'"), "MIKTAR").Rows[0][0]);
                            //    decimal urunmiktar = Uretim / Ekimuretim;
                            //    for (int i = 0; i < dtEkimNolusarfedilenmalzemeler.Rows.Count; i++)
                            //    {
                            //        dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"] = Convert.ToDecimal(dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"]) * urunmiktar;
                            //    }
                            //    //dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum("004", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));

                            //    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
                            //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                            //    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                            //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                            //    //Ekim Nolu Sarf Edilenler.
                            //    dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                            //    dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                            //    foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
                            //    {
                            //        //YariMamulRecete sarf miktarı hesaplanacak. 

                            //        string itemref = drSarfMalzeme["STOCKREF"].ToString();
                            //        // Ürünün dönem başı ve sarf edilen miktarları alınıyor
                            //        dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar("004", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
                            //        if (dturetimsarfmiktar.Rows.Count == 0)
                            //        {
                            //            continue;
                            //        }
                            //        if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
                            //        {
                            //            continue;
                            //        }
                            //        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

                            //        decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                            //        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl("004", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
                            //        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                            //        {
                            //            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
                            //            decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
                            //            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
                            //        }

                            //        decimal kategoritoplam = 0;
                            //        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                            //        //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
                            //        if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                            //        {
                            //            kategoritoplam = 0;
                            //        }
                            //        else
                            //        {
                            //            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                            //        }


                            //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

                            //    }

                            //    decimal toplammiktar = 0;


                            //    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));

                            //    int maliyethesaprefekimoperasyon = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

                            //    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                            //    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
                            //    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                            //    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                            //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                            //    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                            //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                            //    //Ekim Nolu Sarf Edilenler.
                            //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);



                            //    //YariMamulRecete sarf miktarı hesaplanacak. 
                            //    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
                            //    dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
                            //    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                            //    {
                            //        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
                            //        decimal sonuc = ((tutar / toplammiktar) * Uretim);
                            //        //  Convert.ToDecimal(Math.Round(sonuc, 1))
                            //        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
                            //    }
                            //}
                            if (Stok > 0)
                            {
                                //select * from ML_DBASIYARIMAMUL
                            }
                            if (Sarf < 0)
                            {
                                //Sarf İşlemi
                                if (Sarf != 0)
                                {
                                    yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString()  ,drEkim["GRUPKODU"].ToString(), Sarf * -1, "12"); //12 Sarf anlamına geliyor.
                                }
                            }



                        }
                    }
                    //foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip  ))
                    //{
                    //    if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
                    //    {

                    //        string ekimno = drEkim["Ekim No"].ToString();
                            
                    //        int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
                    //        int seeditemref = Convert.ToInt32(drEkim["SEEDITEMREF"].ToString());
                    //        decimal Stok = Convert.ToDecimal(drEkim["Stok"].ToString());
                    //        decimal Uretim = Convert.ToDecimal(drEkim["Üretim"].ToString());
                    //        decimal Transfer = Convert.ToDecimal(drEkim["Transfer"].ToString());
                    //        decimal Sarf = Convert.ToDecimal(drEkim["Sarf"]);                       
                    //        decimal Violsaat = Convert.ToDecimal(drEkim["VIOLSAAT"].ToString());
                    //        decimal Cop = Convert.ToDecimal(drEkim["Çöp"].ToString());
                    //        decimal Bedelsiz = Convert.ToDecimal(drEkim["Bedelsiz"].ToString());
                    //        decimal Satis = Convert.ToDecimal(drEkim["Satış"].ToString());
                          
                    //        //Fidenin kendisini bu satırdan kaldırıldı. Çıkarıp toplu ürün döngüsüne eklendi ve fide yerine kullanılan malzemeler koyuldu. SAFHA Normalde boştu 1 yaptım diğer sorguda sorun olursa bakılacak. 16112014
                    //        if (Uretim > 0)
                    //        {
                    //            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, Uretim, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 1);
                    //            // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
                    //            dtEkimNosuzsarfedilenmalzemeler = new DataTable();
                    //            dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND  1=0"), "vML_004_YARIMAMUL"));
                    //            dtToplamsarfedilenmalzemeler = new DataTable();
                    //            DataTable dtEkimNosuzSarfGecici = new DataTable();
                    //            DataTable uretimtarihviol = new DataTable();
                    //            DataTable uretimtarihtoplam = new DataTable();
                    //            uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate("004", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
                    //            foreach (DataRow druretimtarih in uretimtarihviol.Rows)
                    //            {
                    //                uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate("004", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
                    //                //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
                    //                dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));
                    //                foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                    //                {
                    //                    // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                    //                    decimal urunkatsayi = 0;
                    //                    DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
                    //                    if (dtreceteKatsayi.Rows.Count > 0)
                    //                    {
                    //                        urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
                    //                    }
                    //                    else
                    //                    {
                    //                        urunkatsayi = 1;
                    //                    }

                    //                    DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                    //                    decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
                    //                    decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(p => Convert.ToDecimal(p[0])));
                    //                    decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
                    //                    decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
                    //                    drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
                    //                    drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
                    //                    drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
                    //                    dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
                    //                }
                    //            }


                    //            decimal toplamuretim =Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam("004", period["KOD"].ToString(), "1", " AND SEEDITEMREF =" + seeditemref), "MIKTAR").Rows[0][0]);
                    //            dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar("004", " AND TRCODE IN (12) and ITEMREF =" + seeditemref), "MIKTAR");
                    //            decimal tohumsarfmiktar = 0;
                    //            if(dturetimsarfmiktar.Rows.Count>0)
                    //            {
                    //                if (dturetimsarfmiktar.Rows[0]["MIKTAR"] != null || dturetimsarfmiktar.Rows[0]["MIKTAR"] != DBNull.Value)
                    //                {
                    //                    tohumsarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                    //                }
                                     
                    //            }

                    //            if(tohumsarfmiktar!=0)
                    //            { 
                    //                decimal tohumsonuc = (tohumsarfmiktar * Uretim) / (toplamuretim );
                    //                DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                    //                drEkimNosuzsarfedilentohum["AMOUNT"] = tohumsonuc;
                    //                drEkimNosuzsarfedilentohum["STOCKREF"] = seeditemref;
                    //                dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                    //            }

                    //            decimal Ekimuretim = Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam("004", period["KOD"].ToString(), "1", " AND [Ekim No] =" + drEkim["Ekim No"].ToString() + " and [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString()+"'"), "MIKTAR").Rows[0][0]);
                    //            decimal urunmiktar = Uretim / Ekimuretim;
                    //            for (int i = 0; i < dtEkimNolusarfedilenmalzemeler.Rows.Count;i++ )
                    //            {
                    //                dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"] = Convert.ToDecimal(dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"]) * urunmiktar;
                    //            }
                    //            //dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum("004", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));

                    //            //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
                    //            //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                    //            //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                    //            //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                    //            //Ekim Nolu Sarf Edilenler.
                    //            dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                    //            dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                    //            foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
                    //            {
                    //                //YariMamulRecete sarf miktarı hesaplanacak. 

                    //                string itemref = drSarfMalzeme["STOCKREF"].ToString();
                    //                // Ürünün dönem başı ve sarf edilen miktarları alınıyor
                    //                dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar("004", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
                    //                if (dturetimsarfmiktar.Rows.Count == 0)
                    //                {
                    //                    continue;
                    //                }
                    //                if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
                    //                {
                    //                    continue;
                    //                }
                    //                int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

                    //                decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                    //                dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl("004", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
                    //                foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                    //                {
                    //                    decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
                    //                    decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
                    //                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
                    //                }

                    //                decimal kategoritoplam = 0;
                    //                DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                    //                //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
                    //                if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                    //                {
                    //                    kategoritoplam = 0;
                    //                }
                    //                else
                    //                {
                    //                    kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                    //                }


                    //                MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

                    //            }

                    //            decimal toplammiktar = 0;


                    //            toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));

                    //            int maliyethesaprefekimoperasyon = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

                    //            //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                    //            //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
                    //            // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                    //            //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                    //            //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                    //            //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                    //            //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                    //            //Ekim Nolu Sarf Edilenler.
                    //            //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);



                    //            //YariMamulRecete sarf miktarı hesaplanacak. 
                    //            //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
                    //            dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
                    //            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                    //            {
                    //                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
                    //                decimal sonuc = ((tutar / toplammiktar) * Uretim);
                    //                //  Convert.ToDecimal(Math.Round(sonuc, 1))
                    //                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
                    //            }
                    //        }
                    //        if (Stok > 0)
                    //        { 
                    //            //select * from ML_DBASIYARIMAMUL
                    //        }
                    //        if (Sarf < 0)
                    //        {
                    //            //Sarf İşlemi
                    //            if (Sarf != 0)
                    //            {
                    //                 yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Sarf * -1, "12"); //12 Sarf anlamına geliyor.
                    //            }
                    //        }
                             
                             

                    //    }
                    //}
                }
                else if (drgrup["GRUPKODU"].ToString() == "3") //Aşı Yatakları ünitesi için işlem
                {
                 
                    DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemiciÜniteliToplam("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), sart), "vML_004_YARIMAMUL");
                    
                    foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip ))
                    {
                        int mesaj = 0;
                        //Ürün Sarf İşlemi 
                        try
                        {
                            if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
                            {
                                if (drEkim["Ekim No"].ToString() == "150849")
                                {

                                }

                                decimal toplammiktargun = 0;
                                decimal toplammiktar = 0;

                                toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"])));
                                toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
                                mesaj = 10;
                                decimal Stok = Convert.ToDecimal(drEkim["Stok"].ToString());
                                decimal Uretim = Convert.ToDecimal(drEkim["Üretim"].ToString());
                                decimal Transfer = Convert.ToDecimal(drEkim["Transfer"].ToString());
                                decimal Sarf = Convert.ToDecimal(drEkim["Sarf"]);
                                decimal Violsaat = Convert.ToDecimal(drEkim["VIOLSAAT"].ToString());
                                decimal Cop = Convert.ToDecimal(drEkim["Çöp"].ToString());
                                decimal Bedelsiz = Convert.ToDecimal(drEkim["Bedelsiz"].ToString());
                                decimal Satis = Convert.ToDecimal(drEkim["Satış"].ToString());
                                int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());

                                //Buraya fide üretimi gelecek. Seradaki sarf rakamları kullanılacak. Burada foreach kullanılacak. 
                                if (Uretim > 0)
                                {
                                    object tohumtip = Command.ExecuteScalar(sqltext.TohumTipi(fideref.ToString()));

                                    object ust = Command.ExecuteScalar(sqltext.AnacUstReferans(fideref.ToString(), 1));
                                    object anac = Command.ExecuteScalar(sqltext.AnacUstReferans(fideref.ToString(), 2));
                                    int ustref = Convert.ToInt32(ust);
                                    int anacref = Convert.ToInt32(anac);
                                    //if (tohumtip.ToString() == "M")
                                    //{
                                    //  string  sarfsart = " and [Ekim No] IN ( select PLNNO from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1)   AND Sarf<0 ";
                                    //    DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemiciToplam("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_004_YARIMAMUL");
                                    //    MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, Uretim, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
                                    //    foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
                                    //    {
                                    //        yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]),, "13", drsarfedilenanacveustler["Ekim No"].ToString(), drsarfedilenanacveustler["ACTLINE"].ToString() );
                                    //    }

                                    //}
                                    //else if (tohumtip.ToString() == "Ş")
                                    {
                                        //DataTable uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate("004", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
                                        //DataTable dtust = Command.ReturnDTable(sqltext.SeedplanItemref(drEkim["Ünite Kodu"].ToString(), "2"), "");
                                        //if (dtust.Rows.Count > 1)
                                        //{
                                        //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı üstü olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

                                        //}

                                        //DataTable dtanac =  Command.ReturnDTable(sqltext.SeedplanItemref(  drEkim["Ünite Kodu"].ToString(), "3"),"") ;
                                        //if(dtanac.Rows.Count>1)
                                        //{
                                        //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı anacı olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

                                        //}

                                        DataTable anacuretimtoplam;
                                        DataTable usturetimtoplam;
                                        DataTable anacsarftoplam;
                                        DataTable ustsarftoplam;

                                        MaliyetHesapInsertUniteli(period["KOD"].ToString(), "13", 1, fideref, Uretim, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

                                        //decimal toplamuretim = uretimtarihviol.AsEnumerable().Sum(p => Convert.ToDecimal(p["ACTAMOUNT"]));

                                        mesaj = 20;
                                        //dtust
                                        //dtanac
                                        usturetimtoplam = Command.ReturnDTable(sqltext.FitapUretimUrunToplamAylik("004", ustref.ToString(), period["KOD"].ToString()), ""); //Bugün aşılanan toplam
                                        anacuretimtoplam = Command.ReturnDTable(sqltext.FitapUretimUrunToplamAylik("004", anacref.ToString(), period["KOD"].ToString()), ""); //Bugün aşılanan toplam

                                        ustsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate("004", ustref, "1", period["KOD"].ToString()), ""); //sarf edilen toplam
                                        anacsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate("004", anacref, "2", period["KOD"].ToString()), ""); //sarf edilen toplam
                                        mesaj = 30;
                                        //sarfsart = " and [Ekim No] IN () AND LINENO_>1)   AND Sarf<0 ";
                                        //DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_004_YARIMAMUL");
                                        decimal asiusttoplam = Convert.ToDecimal(usturetimtoplam.AsEnumerable().Sum(c => Convert.ToDecimal(c[0])));
                                        decimal asianactoplam = Convert.ToDecimal(anacuretimtoplam.AsEnumerable().Sum(c => Convert.ToDecimal(c[0])));
                                        //decimal usttoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "2").Sum(c => Convert.ToDecimal(c["Sarf"]));
                                        //decimal anactoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "3").Sum(c => Convert.ToDecimal(c["Sarf"]));
                                        decimal ustmiktar = 0;
                                        decimal anacmiktar = 0;


                                       
                                        foreach (DataRow drsarfedilenustler in ustsarftoplam.Rows)
                                        {
                                            ustmiktar = (Uretim * (Convert.ToDecimal(drsarfedilenustler["Sarf"]) * -1) / asiusttoplam);
                                            // yarimamulsarfislemi(period, drsarfedilenustler["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drsarfedilenustler["GRUPKODU"].ToString(), ustmiktar, "12");
                                            yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Uretim, ustmiktar, "13", drsarfedilenustler["Ekim No"].ToString(), drsarfedilenustler["ACTLINE"].ToString());
                                        }

                                        foreach (DataRow drsarfedilenanaclar in anacsarftoplam.Rows)
                                        {
                                            anacmiktar = (Convert.ToDecimal(Uretim) * (Convert.ToDecimal(drsarfedilenanaclar["Sarf"]) * -1) / asianactoplam);
                                            //yarimamulsarfislemi(period, drsarfedilenustler["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drsarfedilenustler["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenustler["Sarf"]), "12");
                                            //yarimamulsarfislemi(period, drsarfedilenanaclar["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanaclar["Ünite Kodu"].ToString(), drsarfedilenanaclar["GRUPKODU"].ToString(), anacmiktar, "12");
                                            yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanaclar["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Uretim, anacmiktar, "13", drsarfedilenanaclar["Ekim No"].ToString(), drsarfedilenanaclar["ACTLINE"].ToString());
                                        }

                                        //    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
                                        //    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( SPECODE,'') = ''  AND  SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));
                                        //    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                        //    {
                                        //        decimal urunkatsayi = 0;
                                        //        DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
                                        //        if (dtreceteKatsayi.Rows.Count > 0)
                                        //        {
                                        //            urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
                                        //        }
                                        //        else
                                        //        {
                                        //            urunkatsayi = 1;
                                        //        }

                                        //        DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                        //        decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
                                        //        decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.Rows[0][0]);
                                        //        decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
                                        //        decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
                                        //        drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
                                        //        drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
                                        //        drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
                                        //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
                                        //    } 
                                        //    foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
                                        //    {
                                        //        yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), drsarfedilenanacveustler["Ekim No"].ToString());
                                        //    }



                                        // sarfsart = " and [ITEMREF] IN ( select ITEMREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1) AND    AND Sarf<0 ";
                                    }
                                    mesaj = 40;
                                    //decimal Ekimuretim = Convert.ToDecimal(Command.ReturnDTable(sqltext.YariMamulUretimToplam("004", period["KOD"].ToString(), "1", " AND [Ekim No] =" + drEkim["Ekim No"].ToString() + " and [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "'"), "MIKTAR").Rows[0][0]);
                                    //decimal urunmiktar = Uretim / Ekimuretim;
                                    //for (int i = 0; i < dtEkimNolusarfedilenmalzemeler.Rows.Count; i++)
                                    //{
                                    //    dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"] = Convert.ToDecimal(dtEkimNolusarfedilenmalzemeler.Rows[i]["AMOUNT"]) * urunmiktar;
                                    //}

                                    mesaj = 50;
                                    if (Uretim > 0)
                                    {
                                       // MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, Uretim, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 3);
                                        // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");


                                        dtEkimNosuzsarfedilenmalzemeler = new DataTable();
                                        dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND  1=0"), "vML_004_YARIMAMUL"));
                                        dtToplamsarfedilenmalzemeler = new DataTable();
                                       
                                        //DataTable uretimtarihviol = new DataTable();
                                        DataTable uretimtarihtoplam = new DataTable();
                                        //Command.ReturnDTable(sqltext.FitapUretimActdate("004", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
                                        //foreach (DataRow druretimtarih in uretimtarihviol.Rows)
                                        //{
                                        //uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate("004", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
                                        //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 


                                        // YariMamulKatsayiToplam

                                        //dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzemeListeAylik("004", " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));
                                        dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.YarimamulKatsayiToplam("004", " AND [Ünite Kodu] ='" + drEkim["Ünite Kodu"].ToString() + "' AND RECETESPECODE ='" + drEkim["STGRPCODE"].ToString() + "'",period["KOD"].ToString()), "vML_004_YARIMAMUL"));
                                        foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                        {
                                            // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                                            //


                                            decimal urunkatsayi = 0;
                                            //decimal urunsarftoplam =0;
                                            //decimal katsayitoplam = 0;
                                            //DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulKatsayi("004", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik("004", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_004_YARIMAMUL");
                                            //DataTable dtrecetetoplam = Command.ReturnDTable(sqltext.YariMamulKatsayiToplam("004", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik("004", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_004_YARIMAMUL");
                                            //DataTable dtUrunSarf     = Command.ReturnDTable(sqltext.UrunSarfToplam("004", " AND ITEMREF =" +drEkimNosuzSarfGecici["STOCKREF"].ToString()), "vML_004_YARIMAMUL");


                                            //Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");

                                            urunkatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["ANAKATSAYI"]);
                                            //katsayitoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["TOPLAM"]);
                                            //urunsarftoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["MIKTAR"]); //Convert.ToDecimal(dtUrunSarf.Rows[0][0]);

                                            //}
                                            //else
                                            //{
                                            //    urunkatsayi = 1;
                                            //}

                                            DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                            drEkimNosuzsarfedilentohum["AMOUNT"] = urunkatsayi * Uretim;//urunsarftoplam * (urunkatsayi * Uretim) / katsayitoplam;
                                            drEkimNosuzsarfedilentohum["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"].ToString();
                                            dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                        }
                                        //AND [SPECODE2] ='" + drEkim["Ünite Kodu"].ToString() + "' 
                                        dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.YarimamulKatsayiEkimNoluToplam("004", " AND SPECODE ='" + drEkim["Ekim No"].ToString() + "'",period["KOD"].ToString()), "vML_004_YARIMAMUL"));
                                        if(dtEkimNosuzSarfGecici.Rows.Count>1)
                                        {
                                            dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.YarimamulKatsayiEkimNoluToplam("004", " AND SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND [SPECODE2] ='" + drEkim["Ünite Kodu"].ToString() + "' ",period["KOD"].ToString()), "vML_004_YARIMAMUL"));
                                        }
                                        foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                        {
                                            // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                                            //


                                            decimal urunkatsayi = 0;
                                            //decimal urunsarftoplam =0;
                                            //decimal katsayitoplam = 0;
                                            //DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulKatsayi("004", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik("004", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_004_YARIMAMUL");
                                            //DataTable dtrecetetoplam = Command.ReturnDTable(sqltext.YariMamulKatsayiToplam("004", drEkimNosuzSarfGecici["STOCKREF"].ToString(), "SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref, sqltext.SarfEdilenMalzemeUniteListeAylik("004", " and STOCKREF =" + drEkimNosuzSarfGecici["STOCKREF"].ToString() + " AND STLINE.DATE_  BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and ISNULL( STLINE.SPECODE,'') = ''")), "vML_004_YARIMAMUL");
                                            //DataTable dtUrunSarf     = Command.ReturnDTable(sqltext.UrunSarfToplam("004", " AND ITEMREF =" +drEkimNosuzSarfGecici["STOCKREF"].ToString()), "vML_004_YARIMAMUL");


                                            //Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");

                                            urunkatsayi = Convert.ToDecimal(drEkimNosuzSarfGecici["ANAKATSAYI"]);
                                            //katsayitoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["TOPLAM"]);
                                            //urunsarftoplam = Convert.ToDecimal(drEkimNosuzSarfGecici["MIKTAR"]); //Convert.ToDecimal(dtUrunSarf.Rows[0][0]);

                                            //}
                                            //else
                                            //{
                                            //    urunkatsayi = 1;
                                            //}

                                            DataRow drEkimNosuzsarfedilentohum = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                            drEkimNosuzsarfedilentohum["AMOUNT"] = urunkatsayi * Uretim;//urunsarftoplam * (urunkatsayi * Uretim) / katsayitoplam;
                                            drEkimNosuzsarfedilentohum["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"].ToString();
                                            dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilentohum);
                                        }
                                        //dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum("004", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));

                                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
                                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                                        //Ekim Nolu Sarf Edilenler.
                                        dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);


                                        foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
                                        {
                                            //YariMamulRecete sarf miktarı hesaplanacak. 

                                            string itemref = drSarfMalzeme["STOCKREF"].ToString();
                                            // Ürünün dönem başı ve sarf edilen miktarları alınıyor
                                            dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar("004", " AND TRCODE IN (12) and ITEMREF =" + itemref,period["KOD"].ToString()), "MIKTAR");
                                            if (dturetimsarfmiktar.Rows.Count == 0)
                                            {
                                                continue;
                                            }
                                            if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
                                            {
                                                continue;
                                            }
                                            int maliyethesapref = MaliyetHesapInsertUniteli(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

                                            decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                                            dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl("004", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString() ,period["KOD"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
                                            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                            {
                                                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
                                                decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
                                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
                                            }

                                            decimal kategoritoplam = 0;
                                            DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                                            //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
                                            if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                                            {
                                                kategoritoplam = 0;
                                            }
                                            else
                                            {
                                                kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                                            }


                                            MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

                                        }

 
                                     
                                    }

                                    //Aşılı Fide V1 Dağıtım yorumlandı 13122014

                                    //dtEkimNosuzsarfedilenmalzemeler = new DataTable();
                                    //dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND  1=0"), "vML_004_YARIMAMUL"));
                                    //DataTable uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamAylik("004", drEkim["Ünite Kodu"].ToString(), period["LOGICALREF"].ToString()), "");
                                    //DataTable dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzemeToplam("004", " AND STLINE.DATE_ BETWEEN  (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ")  and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));
                                    //foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
                                    //{
                                    //    // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
                                    //    // decimal urunkatsayi = 0;


                                    //    DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
                                    //    decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
                                    //    decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(p => Convert.ToDecimal(p[0])));

                                    //    decimal sonuc = (urunsarfMiktar / uretimtoplam) * (Uretim);
                                    //    drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;

                                    //    drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
                                    //    dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
                                    //}


                                    ////dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");



                                    //mesaj = 60;
                                    ////Aşılı fide d010 dağıtım
                                    //foreach (DataRow drSarfMalzeme in dtEkimNosuzsarfedilenmalzemeler.Rows)
                                    //{
                                    //    //YariMamulRecete sarf miktarı hesaplanacak. 

                                    //    string itemref = drSarfMalzeme["STOCKREF"].ToString();
                                    //    // Ürünün dönem başı ve sarf edilen miktarları alınıyor
                                    //    dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar("004", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
                                    //    if (dturetimsarfmiktar.Rows.Count == 0)
                                    //    {
                                    //        continue;
                                    //    }
                                    //    if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
                                    //    {
                                    //        continue;
                                    //    }
                                    //    int maliyethesaprefasi = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

                                    //    decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
                                    //    dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl("004", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
                                    //    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                    //    {
                                    //        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
                                    //        decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
                                    //        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefasi, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
                                    //    }

                                    //    decimal kategoritoplamasi = 0;
                                    //    DataTable dtkategoritoplamasi = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesaprefasi), "Unite Liste Gecici Son Tur");
                                    //    //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
                                    //    if (dtkategoritoplamasi.Rows[0]["Tutar"] == DBNull.Value)
                                    //    {
                                    //        kategoritoplamasi = 0;
                                    //    }
                                    //    else
                                    //    {
                                    //        kategoritoplamasi = Convert.ToDecimal(dtkategoritoplamasi.Rows[0]["Tutar"]);
                                    //    }


                                    //    MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesaprefasi, kategoritoplamasi);

                                    //}
                                    mesaj = 70;


                                    //yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), "A3K002", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 1274, "154034", 0, 0);
                                    //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());
                                    int maliyethesaprefasi = MaliyetHesapInsertUniteli(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
                                    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                                    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
                                    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                                    //Ekim Nolu Sarf Edilenler.
                                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                    //YariMamulRecete sarf miktarı hesaplanacak. 
                                    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
                                    //Operasyon maliyeti
                                    dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString(),period["KOD"].ToString()), "MIKTAR");
                                    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                    {
                                        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
                                        decimal sonuc = ((tutar / toplammiktar) * Uretim);
                                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefasi, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
                                    }

                                    //UniteGiderListeGeciciSonTurKategoriBazli
                                    decimal kategoritoplamasi = 0;
                                    DataTable dtkategoritoplamasi = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesaprefasi), "Unite Liste Gecici Son Tur");
                                    kategoritoplamasi = Convert.ToDecimal(dtkategoritoplamasi.Rows[0]["Tutar"]);
                                    MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesaprefasi, kategoritoplamasi);

                                }

                                //if (Satis < 0)
                                //{
                                //    yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Sarf * -1, "7"); //12 Sarf anlamına geliyor.
                                //}
                                if (Sarf != 0)
                                {
                                   yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString() , drEkim["GRUPKODU"].ToString(), Sarf * -1, "12"); //12 Sarf anlamına geliyor.
                                }


                                //Burada gömülü ekim numarası var neden? Sarfa kontrol gerekiyor. Herşey otomatik sarf oluyor. Şimdilik yorumlandı. 14112014 Bilal
                                //yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount);

                                //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message + mesaj);
                        }
                      
                    }

                }

                else //Diğer Üniteler için işlem
                {
                  

                    DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemiciToplam("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), sart), "vML_004_YARIMAMUL");
                
              
                    foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip  ))
                    {

                        //Ürün Sarf İşlemi


                        if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
                        {
                            //if (drgrup["GRUPKODU"].ToString() != "2") //Ekimhane ünitesi için işlem
                            // {
                            //     continue;

                            // }

                            //if (Convert.ToInt32(drEkim["Ekim No"]) != 159001)
                            //{
                            //    continue;
                            //}
                            //if (Convert.ToInt32(drEkim["Ekim No"]) > 159001)
                            // {
                            //     MessageBox.Show("BİTTİ");
                            //     break;
                            //}
                       

                            int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
                            decimal Stok = Convert.ToDecimal(drEkim["Stok"].ToString());
                            decimal Uretim = Convert.ToDecimal(drEkim["Üretim"].ToString());
                            decimal Transfer = Convert.ToDecimal(drEkim["Transfer"].ToString());
                            decimal Sarf = Convert.ToDecimal(drEkim["Sarf"]);
                            decimal Violsaat = Convert.ToDecimal(drEkim["VIOLSAAT"].ToString());
                            decimal Cop = Convert.ToDecimal(drEkim["Çöp"].ToString());
                            decimal Bedelsiz = Convert.ToDecimal(drEkim["Bedelsiz"].ToString());
                            decimal Satis = Convert.ToDecimal(drEkim["Satış"].ToString());
                        
                       
                            //decimal toplammiktar = 0;

                            //DataTable dttest = yarimamulcursor.AsEnumerable().Where(p => p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && p["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).CopyToDataTable();
                            //toplammiktar = dttest.AsEnumerable().Sum(p => Convert.ToDecimal(p["Üretim"]));
                            DataTable yarimamuloperasyon = Command.ReturnDTable(sqltext.YariMamulOperasyon("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), sart), "vML_004_YARIMAMUL");
                
                            
                           // decimal UniteViolSaat = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"])));
                         
                            //ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"]);
                            //Üretim
                            if (Uretim > 0)
                            {
                            
                                //Bundan bir önceki safhada sarf edilen ürünleri üretime kaydırıyoruz.
                                string sarfgrupkodu = "";
                                if (fidetip == "F")
                                {
                                    if (drEkim["GRUPKODU"].ToString() == "1")
                                    {
                                        sarfgrupkodu = "0";
                                    }
                                    else if (drEkim["GRUPKODU"].ToString() == "2")
                                    {
                                        sarfgrupkodu = "1";
                                    }
                                    else if (drEkim["GRUPKODU"].ToString() == "5")
                                    {
                                        sarfgrupkodu = "2";
                                    }
                                }
                                else if (fidetip == "A")
                                {
                                    if (drEkim["GRUPKODU"].ToString() == "4")
                                    {
                                        sarfgrupkodu = "3";
                                    }
                                    else if (drEkim["GRUPKODU"].ToString() == "5")
                                    {
                                        sarfgrupkodu = "4";
                                    }
                                }
                                decimal sarf = 0;
                                if (Uretim > 0)
                                {


                                    string detaysart = "";
                                    detaysart = sart + "AND   [Ekim No] ='" + drEkim["Ekim No"].ToString() + "' and ACTLINE =" + drEkim["ACTLINE"].ToString();
                                    DataTable yarimamulcursordetay = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), detaysart), "vML_004_YARIMAMUL");

                                    foreach(DataRow drcursordetay in yarimamulcursordetay.Rows)
                                    {
                                        DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Sarf", "  AND [Ekim No]=" + drcursordetay["Ekim No"].ToString() + " AND ACTLINE=" + drcursordetay["ACTLINE"].ToString() + " AND GRUPKODU = " + sarfgrupkodu + ""), "vML_004_YARIMAMUL");
                                        //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drcursordetay["Ekim No"].ToString() && p["ACTLINE"].ToString() == drcursordetay["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
                                        foreach (DataRow drsarf in dtsarfedilencursor.Rows)
                                        {
                                            sarf = Convert.ToDecimal(drsarf["Sarf"]);
                                            //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
                                            yarimamuluretimislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(), drcursordetay["CIKISUNITE"].ToString(), drcursordetay["Ünite Kodu"].ToString(), drcursordetay["GRUPKODU"].ToString(), sarf * -1, "13");
                                        }
                                    }
                                  
                                }

                                //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

                                //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                                //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
                                // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                                //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                                //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                                //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                                //Ekim Nolu Sarf Edilenler.
                                //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                                //YariMamulRecete sarf miktarı hesaplanacak. 
                                //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
                                //Operasyon maliyeti

                            }


                            //Envanter Giriş
                          
                            //Operasyon Maliyeti
                            if (yarimamuloperasyon.Rows.Count > 0)
                            {
                                foreach(DataRow droperasyon in yarimamuloperasyon.Rows)
                                {
                                    int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0,  drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
                                    dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", droperasyon["Ünite Kodu"].ToString(), period["KOD"].ToString()), "MIKTAR");
                                    decimal UniteViolSaat = Convert.ToDecimal( droperasyon["VIOLSAAT"]);
                                    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
                                    {
                                        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
                                        decimal sonuc = ((tutar / UniteViolSaat) * Violsaat);
                                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
                                    }

                                    //UniteGiderListeGeciciSonTurKategoriBazli
                                    decimal kategoritoplam = 0;
                                    DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                                    kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                                    MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);
                                }
                                
                            }


                            //if (Transfer != 0)
                            //{

                            //    //  toplammiktar = dttest.AsEnumerable().Where(p=>Convert.ToDecimal(p["Transfer"])>0).Sum(c => Convert.ToDecimal(c["Transfer"]));
                            //    string detaysart = "";
                            //    if (Transfer > 0)
                            //    {
                            //        detaysart = sart + "and [Ekim No] ='" + drEkim["Ekim No"].ToString() + "' and ACTLINE =" + drEkim["ACTLINE"].ToString() + " AND Transfer>0 ";
                            //    }
                            //    else
                            //    {
                            //        detaysart = sart + "and [Ekim No] ='" + drEkim["Ekim No"].ToString() + "' and ACTLINE =" + drEkim["ACTLINE"].ToString() + " AND Transfer<0 ";
                            //    }

                            //    DataTable yarimamulcursordetay = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString(), detaysart), "vML_004_YARIMAMUL");

                            //    foreach (DataRow drcursordetay in yarimamulcursordetay.Rows)
                            //    {

                            //        //DataTable sarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drEkim["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");
                            //        //DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && Convert.ToDecimal(p["Transfer"]) < 0).CopyToDataTable();
                            //        //foreach (DataRow drsarf in dtsarfedilencursor.Rows)
                            //        //{
                            //        //    transfer = Convert.ToDecimal(drsarf["Transfer"]) / toplammiktar * amount;
                            //        //    yarimamuluretimislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(), drsarf["Ünite Kodu"].ToString(), drcursordetay["Ünite Kodu"].ToString(), drcursordetay["GRUPKODU"].ToString(), transfer * -1, "50");
                            //        //}


                            //        decimal transfer = 0;
                            //        //DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Transfer", " AND [Ünite Kodu] ='" + drcursordetay["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drcursordetay["Ekim No"].ToString() + " AND ACTLINE=" + drcursordetay["ACTLINE"].ToString() + " AND GRUPKODU = " + drcursordetay["GRUPKODU"].ToString() + " AND GIRISUNITE = '" + drcursordetay["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
                            //        //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drcursordetay["Ekim No"].ToString() && p["ACTLINE"].ToString() == drcursordetay["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
                            //        //foreach (DataRow drtransfer in dtsarfedilencursor.Rows)
                            //        //{
                            //        transfer = Convert.ToDecimal(drcursordetay["transfer"]);
                            //        //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
                            //        if (transfer < 0)
                            //        {
                            //            yarimamulsarfislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(), drcursordetay["Ünite Kodu"].ToString(), drcursordetay["GRUPKODU"].ToString(), transfer, "16");
                            //        }
                            //        else
                            //        {
                            //            yarimamuluretimislemi(period, drcursordetay["Ekim No"].ToString(), drcursordetay["ACTLINE"].ToString(), drcursordetay["CIKISUNITE"].ToString(), drcursordetay["Ünite Kodu"].ToString(), drcursordetay["GRUPKODU"].ToString(), transfer, "16");
                            //        }

                            //        // }

                            //    }


                            //    //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

                            //    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
                            //    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
                            //    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

                            //    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

                            //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                            //    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
                            //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

                            //    //Ekim Nolu Sarf Edilenler.
                            //    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
                            //    //YariMamulRecete sarf miktarı hesaplanacak. 
                            //    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
                            //    //Operasyon maliyeti

                            //}
                            //Sarf
                            if (Sarf < 0)
                            {
                                //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

                                Sarf = Sarf * -1;

                                //Burada gömülü ekim numarası var neden?
                                if (drgrup["GRUPKODU"].ToString() == "5") //Düz fide için satış. Anaç ve üst için sarf.
                                {
                                    object lineno = Command.ExecuteScalar(sqltext.SeedplanLineno(drEkim["Ekim No"].ToString()));
                                    if (lineno.ToString() == "2" || lineno.ToString() == "3")
                                    {
                                        //Serada sarf aşılı üretiminde olsun.
                                        //yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Sarf, "12");
                                    }
                                     
                                }
                                else
                                {
                                    if (drgrup["GRUPKODU"].ToString() == "4") //Düz fide için satış. Anaç ve üst için sarf.
                                    {
                                        
                                    object ekimkontrol = Command.ExecuteScalar(sqltext.UretimKontrol(period["KOD"].ToString(), " and GRUPKODU=5 AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE =" + drEkim["ACTLINE"].ToString()));
                                    if (Convert.ToInt32(ekimkontrol) > 0)
                                    {
                                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString(), Sarf, "12");
                                    }
                                    }
                                    else
                                    {
                                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString() , drEkim["GRUPKODU"].ToString(), Sarf, "12");
                                    }
                                }
                            }
                            //Envanter Çıkış
                            //if (transfer < 0)
                            //{
                            //    //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
                            //    amount = Convert.ToDecimal(drEkim["Transfer"].ToString()) * -1;
                            //    yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
                            //}
                            if (Cop  < 0)
                            {
                                yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString() , drEkim["GRUPKODU"].ToString(), Cop, "14");
                            }
                           
                            

                            //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
                        }
                    }
                }
                // OperasyonMaliyetiYariMamul(period, "50" + drgrup["GRUPKODU"].ToString(), drgrup["GRUPKODU"].ToString()); //500 Değişebilir. Şuan için yarımamulden gelen tüm satırlarda trcode 500 olarak tanımlı. 
            }








        }


        //private void yarimamulhesapla(DataRow period, string fidetip, string ekimno)
        //{

        //    DataTable dtEkimNolusarfedilenmalzemeler = new DataTable();
        //    DataTable dtToplamsarfedilenmalzemeler = new DataTable();
        //    DataTable dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //    DataTable dtUniteReceteDetay = new DataTable();
        //    DataTable dturetimsarfmiktar = new DataTable();
        //    DataTable dthammaddeKategoriTl = new DataTable();


        //    //Düz fide için dağıtım
        //    DataTable yarimamulcursorgrup = Command.ReturnDTable(sqltext.YariMamulDonemiciGrup("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), fidetip), "vML_004_YARIMAMUL");
        //    foreach (DataRow drgrup in yarimamulcursorgrup.Rows)
        //    {
        //        if (drgrup["GRUPKODU"].ToString() == "1") //Ekimhane ünitesi için işlem
        //        {
        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");

        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno) )
        //            {
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());

        //                    decimal  ekimhanesarfmiktar = Convert.ToDecimal(drEkim["Sarf"]);
        //                    //Fidenin kendisini bu satırdan kaldırıldı. Çıkarıp toplu ürün döngüsüne eklendi ve fide yerine kullanılan malzemeler koyuldu. SAFHA Normalde boştu 1 yaptım diğer sorguda sorun olursa bakılacak. 16112014
        //                    if (amount>0)
        //                    {
        //                        MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 1);
        //                        // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
        //                        dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //                        dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND  1=0"), "vML_004_YARIMAMUL"));
        //                        dtToplamsarfedilenmalzemeler = new DataTable();
        //                        DataTable dtEkimNosuzSarfGecici = new DataTable();
        //                        DataTable uretimtarihviol = new DataTable();
        //                        DataTable uretimtarihtoplam = new DataTable();
        //                        uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate("004", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                        foreach (DataRow druretimtarih in uretimtarihviol.Rows)
        //                        {

        //                            uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate("004", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
        //                            //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                            dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));
        //                            foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                            {
        //                                // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
        //                                decimal urunkatsayi = 0;
        //                                DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
        //                                if (dtreceteKatsayi.Rows.Count > 0)
        //                                {
        //                                    urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                                }
        //                                else
        //                                {
        //                                    urunkatsayi = 1;
        //                                }

        //                                DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                                decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                                decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(p => Convert.ToDecimal(p[0])));
        //                                decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                                decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                                drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                                drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                                drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                                dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                            }
        //                        }

        //                        dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                        dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum("004", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
        //                        {
        //                            //YariMamulRecete sarf miktarı hesaplanacak. 

        //                            string itemref = drSarfMalzeme["STOCKREF"].ToString();
        //                            // Ürünün dönem başı ve sarf edilen miktarları alınıyor
        //                            dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar("004", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
        //                            if (dturetimsarfmiktar.Rows.Count == 0)
        //                            {
        //                                continue;
        //                            }
        //                            if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
        //                            {
        //                                continue;
        //                            }
        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

        //                            decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
        //                            dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl("004", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
        //                            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                            {
        //                                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
        //                                decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
        //                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc), 1);
        //                            }

        //                            decimal kategoritoplam = 0;
        //                            DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                            //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
        //                            if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
        //                            {
        //                                kategoritoplam = 0;
        //                            }
        //                            else
        //                            {
        //                                kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                            }


        //                            MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                        }
        //                        decimal toplammiktar = 0;


        //                        toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));

        //                        int maliyethesaprefekimoperasyon = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);



        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                            decimal sonuc = ((tutar / toplammiktar) * amount);
        //                            //  Convert.ToDecimal(Math.Round(sonuc, 1))
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
        //                        }
        //                    }
                            
        //                    if(ekimhanesarfmiktar<0)
        //                    { 
        //                        //Sarf İşlemi
        //                        if (ekimhanesarfmiktar != 0)
        //                        {
        //                            yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ekimhanesarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                        }
        //                    }
                           
        //                }
        //            }
        //        }
        //        else if (drgrup["GRUPKODU"].ToString() == "3") //Aşı Yatakları ünitesi için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");
        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno))
        //            {

        //                //Ürün Sarf İşlemi 
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {


        //                    decimal toplammiktargun = 0;
        //                    decimal toplammiktar = 0;
        //                    decimal ekimmiktargun = 0;
        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"])))  ;
        //                    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"])  ;
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal sarfmiktar = 0;
        //                    sarfmiktar = Convert.ToDecimal(drEkim["Sarf"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    if (amount <= 0 || sarfmiktar == 0)
        //                    {
        //                        continue;
        //                    }
        //                    //Buraya fide üretimi gelecek. Seradaki sarf rakamları kullanılacak. Burada foreach kullanılacak. 
        //                    if (amount > 0)
        //                    {
        //                        object tohumtip = Command.ExecuteScalar(sqltext.TohumTipi(fideref.ToString()));
        //                        string sarfsart = "";
        //                        if (tohumtip.ToString() == "M")
        //                        {
        //                            sarfsart = " and [Ekim No] IN ( select PLNNO from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1)   AND Sarf<0 ";
        //                            DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_004_YARIMAMUL");
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            {
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), "13", drsarfedilenanacveustler["Ekim No"].ToString());
        //                            }

        //                        }
        //                        else if (tohumtip.ToString() == "Ş")
        //                        {
        //                            DataTable uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate("004", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                            //DataTable dtust = Command.ReturnDTable(sqltext.SeedplanItemref(drEkim["Ünite Kodu"].ToString(), "2"), "");
        //                            //if (dtust.Rows.Count > 1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı üstü olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            //DataTable dtanac =  Command.ReturnDTable(sqltext.SeedplanItemref(  drEkim["Ünite Kodu"].ToString(), "3"),"") ;
        //                            //if(dtanac.Rows.Count>1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı anacı olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            DataTable uretimtarihtoplam;
        //                            DataTable anacsarftoplam;
        //                            DataTable ustsarftoplam;
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            decimal toplamuretim = uretimtarihviol.AsEnumerable().Sum(p => Convert.ToDecimal(p["ACTAMOUNT"]));


        //                            //dtust
        //                            //dtanac
        //                            uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimUrunToplamAylik("004", fideref.ToString(), drEkim["Ünite Kodu"].ToString(), Convert.ToInt32(period["LOGICALREF"])), ""); //Bugün aşılanan toplam

        //                            ustsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate("004", fideref, Convert.ToInt32(period["LOGICALREF"]), 1), ""); //sarf edilen toplam
        //                            anacsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate("004", fideref, Convert.ToInt32(period["LOGICALREF"]), 2), ""); //sarf edilen toplam

        //                            //sarfsart = " and [Ekim No] IN () AND LINENO_>1)   AND Sarf<0 ";
        //                            //DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_004_YARIMAMUL");
        //                            decimal asitoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(c => Convert.ToDecimal(c[0])));
        //                            //decimal usttoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "2").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            //decimal anactoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "3").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            decimal ustmiktar = 0;
        //                            decimal anacmiktar = 0;

        //                            foreach (DataRow drsarfedilenustler in ustsarftoplam.Rows)
        //                            {
        //                                ustmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenustler["Sarf"]) * -1) / asitoplam);

        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ustmiktar, "13", drsarfedilenustler["Ekim No"].ToString());
        //                            }

        //                            foreach (DataRow drsarfedilenanaclar in anacsarftoplam.Rows)
        //                            {
        //                                anacmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenanaclar["Sarf"]) * -1) / asitoplam);
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanaclar["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), anacmiktar, "13", drsarfedilenanaclar["Ekim No"].ToString());
        //                            }

        //                            //    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                            //    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( SPECODE,'') = ''  AND  SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));
        //                            //    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                            //    {
        //                            //        decimal urunkatsayi = 0;
        //                            //        DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
        //                            //        if (dtreceteKatsayi.Rows.Count > 0)
        //                            //        {
        //                            //            urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                            //        }
        //                            //        else
        //                            //        {
        //                            //            urunkatsayi = 1;
        //                            //        }

        //                            //        DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                            //        decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                            //        decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.Rows[0][0]);
        //                            //        decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                            //        decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                            //        drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                            //        drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                            //        drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                            //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                            //    } 
        //                            //    foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            //    {
        //                            //        yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), drsarfedilenanacveustler["Ekim No"].ToString());
        //                            //    }



        //                            // sarfsart = " and [ITEMREF] IN ( select ITEMREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1) AND    AND Sarf<0 ";
        //                        }





        //                        //yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), "A3K002", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 1274, "154034", 0, 0);
        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                            decimal sonuc = ((tutar / toplammiktar) * amount);
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
        //                        }

        //                        //UniteGiderListeGeciciSonTurKategoriBazli
        //                        decimal kategoritoplam = 0;
        //                        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                        kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                    }


        //                    if (sarfmiktar != 0)
        //                    {
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                    }
        //                    //Burada gömülü ekim numarası var neden? Sarfa kontrol gerekiyor. Herşey otomatik sarf oluyor. Şimdilik yorumlandı. 14112014 Bilal
        //                    //yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount);

        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }

        //        }

        //        else //Diğer Üniteler için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");


        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno))
        //            {

        //                //Ürün Sarf İşlemi


        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    //if (drgrup["GRUPKODU"].ToString() != "2") //Ekimhane ünitesi için işlem
        //                    // {
        //                    //     continue;

        //                    // }

        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) != 159001)
        //                    //{
        //                    //    continue;
        //                    //}
        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) > 159001)
        //                    // {
        //                    //     MessageBox.Show("BİTTİ");
        //                    //     break;
        //                    //}

        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    decimal toplammiktargun = 0;
        //                    decimal ekimmiktargun = 0;
        //                    //decimal toplammiktar = 0;

        //                    //DataTable dttest = yarimamulcursor.AsEnumerable().Where(p => p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && p["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).CopyToDataTable();
        //                    //toplammiktar = dttest.AsEnumerable().Sum(p => Convert.ToDecimal(p["Üretim"]));


        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"]))) ;
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"]);
        //                    //Üretim
        //                    if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                        //Bundan bir önceki safhada sarf edilen ürünleri üretime kaydırıyoruz.
        //                        string sarfgrupkodu = "";
        //                        if (fidetip == "F")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "1")
        //                            {
        //                                sarfgrupkodu = "0";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "2")
        //                            {
        //                                sarfgrupkodu = "1";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "2";
        //                            }
        //                        }
        //                        else if (fidetip == "A")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "4")
        //                            {
        //                                sarfgrupkodu = "3";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "4";
        //                            }
        //                        }
        //                        decimal sarf = 0;
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                        {
        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Sarf", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + sarfgrupkodu + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            {
        //                                sarf = Convert.ToDecimal(drsarf["Sarf"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarf * -1, "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }


        //                    //Envanter Giriş
        //                    decimal transfer = 0;
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString());
        //                        //  toplammiktar = dttest.AsEnumerable().Where(p=>Convert.ToDecimal(p["Transfer"])>0).Sum(c => Convert.ToDecimal(c["Transfer"]));
        //                        if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {
        //                            //DataTable sarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drEkim["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");
        //                            //DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && Convert.ToDecimal(p["Transfer"]) < 0).CopyToDataTable();
        //                            //foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            //{
        //                            //    transfer = Convert.ToDecimal(drsarf["Transfer"]) / toplammiktar * amount;
        //                            //    yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarf["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "50");
        //                            //}



        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Transfer", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + drEkim["GRUPKODU"].ToString() + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drtransfer in dtsarfedilencursor.Rows)
        //                            {
        //                                transfer = Convert.ToDecimal(drtransfer["transfer"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }
        //                    //Operasyon Maliyeti
        //                    if (ekimmiktargun > 0)
        //                    {
        //                        ekimmiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString() && c["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && c["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"])));
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) + Convert.ToDecimal(drEkim["Stok"].ToString()) > 0 || Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {

        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                            dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                            {
        //                                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                                decimal sonuc = ((tutar / toplammiktargun) * ekimmiktargun);
        //                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc, 1);
        //                            }

        //                            //UniteGiderListeGeciciSonTurKategoriBazli
        //                            decimal kategoritoplam = 0;
        //                            DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                            MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);
        //                        }

        //                    }

        //                    //Sarf
        //                    if (Convert.ToDecimal(drEkim["Sarf"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Sarf"].ToString()) * -1;

        //                        //Burada gömülü ekim numarası var neden?
        //                        if (drgrup["GRUPKODU"].ToString() == "5") //Düz fide için satış. Anaç ve üst için sarf.
        //                        {
        //                            object lineno = Command.ExecuteScalar(sqltext.SeedplanLineno(drEkim["Ekim No"].ToString()));
        //                            if (lineno.ToString() == "2" || lineno.ToString() == "3")
        //                            {
        //                                yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");
        //                            }


        //                        }
        //                        else
        //                        {
        //                            yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");

        //                        }
        //                    }
        //                    //Envanter Çıkış
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Çöp"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Çöp"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Satış"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Satış"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "7");
        //                    }




        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }
        //        }
        //        // OperasyonMaliyetiYariMamul(period, "50" + drgrup["GRUPKODU"].ToString(), drgrup["GRUPKODU"].ToString()); //500 Değişebilir. Şuan için yarımamulden gelen tüm satırlarda trcode 500 olarak tanımlı. 
        //    }








        //}



        //private void yarimamulhesapla(DataRow period, string fidetip,string ekimno)
        //{

        //    DataTable dtEkimNolusarfedilenmalzemeler = new DataTable();
        //    DataTable dtToplamsarfedilenmalzemeler = new DataTable();
        //    DataTable dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //    DataTable dtUniteReceteDetay = new DataTable();
        //    DataTable dturetimsarfmiktar = new DataTable();
        //    DataTable dthammaddeKategoriTl = new DataTable();


        //    //Düz fide için dağıtım
        //    DataTable yarimamulcursorgrup = Command.ReturnDTable(sqltext.YariMamulDonemiciGrup("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), fidetip), "vML_004_YARIMAMUL");
        //    foreach (DataRow drgrup in yarimamulcursorgrup.Rows)
        //    {

        //        if (drgrup["GRUPKODU"].ToString() == "1") //Ekimhane ünitesi için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");

        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno))
        //            {
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    //Fidenin kendisini bu satırdan kaldırıldı. Çıkarıp toplu ürün döngüsüne eklendi ve fide yerine kullanılan malzemeler koyuldu. SAFHA Normalde boştu 1 yaptım diğer sorguda sorun olursa bakılacak. 16112014
        //                    MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), 1);
        //                    // dtUniteReceteDetay = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
        //                    dtEkimNosuzsarfedilenmalzemeler = new DataTable();
        //                    dtEkimNosuzsarfedilenmalzemeler = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND  1=0"), "vML_004_YARIMAMUL"));
        //                    dtToplamsarfedilenmalzemeler = new DataTable();
        //                    DataTable dtEkimNosuzSarfGecici = new DataTable();
        //                    DataTable uretimtarihviol = new DataTable();
        //                    DataTable uretimtarihtoplam = new DataTable();
        //                    uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate("004", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                    foreach (DataRow druretimtarih in uretimtarihviol.Rows)
        //                    {

        //                        uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimToplamActdate("004", drEkim["Ünite Kodu"].ToString(), druretimtarih["ACTDATE"].ToString()), "");
        //                        //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                        dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( STLINE.SPECODE,'') = ''  AND  STLINE.SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));
        //                        foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                        {
        //                            // " + drEkimNosuzSarfGecici["STRGPCODE"].ToString() + "
        //                            decimal urunkatsayi = 0;
        //                            DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF =" + fideref + ")  AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
        //                            if (dtreceteKatsayi.Rows.Count > 0)
        //                            {
        //                                urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                            }
        //                            else
        //                            {
        //                                urunkatsayi = 1;
        //                            }

        //                            DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                            decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                            decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(p => Convert.ToDecimal(p[0])));
        //                            decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                            decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                            drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                            drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                            drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                            dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                        }
        //                    }

        //                    dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                    dtEkimNolusarfedilenmalzemeler.Merge(Command.ReturnDTable(sqltext.SarfEdilenTohum("004", " AND SEEDACT.TRCODE = 0 AND SEEDACT.ACTDATE BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SEEDACT.ACTLINE ='" + drEkim["ACTLINE"].ToString() + "'  AND PLANNO ='" + drEkim["Ekim No"].ToString() + "' AND SEEDITEMREF IS NOT NULL AND EMCENTER.CODE= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));

        //                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                    //Ekim Nolu Sarf Edilenler.
        //                    dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                    foreach (DataRow drSarfMalzeme in dtToplamsarfedilenmalzemeler.Rows)
        //                    {
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 

        //                        string itemref = drSarfMalzeme["STOCKREF"].ToString();
        //                        // Ürünün dönem başı ve sarf edilen miktarları alınıyor
        //                        dturetimsarfmiktar = Command.ReturnDTable(sqltext.UretimSarfMiktar("004", " AND TRCODE IN (12) and ITEMREF =" + itemref), "MIKTAR");
        //                        if (dturetimsarfmiktar.Rows.Count == 0)
        //                        {
        //                            continue;
        //                        }
        //                        if (dturetimsarfmiktar.Rows[0]["MIKTAR"] == null || dturetimsarfmiktar.Rows[0]["MIKTAR"] == DBNull.Value)
        //                        {
        //                            continue;
        //                        }
        //                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "513", 1, Convert.ToInt32(itemref), Convert.ToDecimal(drSarfMalzeme["AMOUNT"]), 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drgrup["GRUPKODU"].ToString());

        //                        decimal sarfmiktar = Convert.ToDecimal(dturetimsarfmiktar.Rows[0]["MIKTAR"]);
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.HammaddeKategoriTl("004", " and  TRCODE IN (12) AND ITEMREF =" + drSarfMalzeme["STOCKREF"].ToString()), "MIKTAR"); //BURADA SIKINTI VAR. TRCODE 12 ile ilgili kayıt olmadığı için trcode 0 alındı.
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["TUTAR"]);
        //                            decimal sonuc = ((tutar / sarfmiktar) * Convert.ToDecimal(drSarfMalzeme["AMOUNT"])); //Burası -1 ile çarpılıyordu ama 
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["KATEGORI"].ToString(), Convert.ToDecimal(sonuc),1);
        //                        }

        //                        decimal kategoritoplam = 0;
        //                        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                        //16112014_1748 Fitapta sarf edilen tohumların bazılarınmın tigerde sarf miktar ve tutarları olmadığı için hata verdi. Burayı şimdilik 0 yaptık.
        //                        if (dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
        //                        {
        //                            kategoritoplam = 0;
        //                        }
        //                        else
        //                        {
        //                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                        }


        //                        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                    }

        //                    //Ekimhane için operasyon maliyeti : Burada katsayı farklılığı olduğu için 
        //                    decimal toplammiktar = 0;
        //                    decimal ekimmiktar = 0;
        //                    decimal ekimhanesarfmiktar = 0;
        //                    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
        //                    ekimmiktar = Convert.ToDecimal(drEkim["Üretim"]);
        //                    ekimhanesarfmiktar = Convert.ToDecimal(drEkim["Sarf"]);
        //                    int maliyethesaprefekimoperasyon = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                    //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                    //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                    // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                    //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                    //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                    //Ekim Nolu Sarf Edilenler.
        //                    //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);



        //                    //YariMamulRecete sarf miktarı hesaplanacak. 
        //                    //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()
        //                    dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                    {
        //                        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                        decimal sonuc = ((tutar / toplammiktar) * ekimmiktar);
        //                        //  Convert.ToDecimal(Math.Round(sonuc, 1))
        //                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesaprefekimoperasyon, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                    }

        //                    //UniteGiderListeGeciciSonTurKategoriBazli
        //                    decimal kategoritoplamekim = 0;
        //                    DataTable dtkategoritoplamekim = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesaprefekimoperasyon), "Unite Liste Gecici Son Tur");
        //                    kategoritoplamekim = Convert.ToDecimal(dtkategoritoplamekim.Rows[0]["Tutar"]);
        //                    MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesaprefekimoperasyon, kategoritoplamekim);

        //                    //Sarf İşlemi
        //                    if (ekimhanesarfmiktar != 0)
        //                    {
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ekimhanesarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                    }




        //                }
        //            }
        //        }
        //        else if (drgrup["GRUPKODU"].ToString() == "3") //Aşı Yatakları ünitesi için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");
        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno))
        //            {

        //                //Ürün Sarf İşlemi 
        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {


        //                    decimal toplammiktargun = 0;
        //                    decimal toplammiktar = 0;
        //                    decimal ekimmiktargun = 0;
        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"]))) / 24;
        //                    toplammiktar = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["Üretim"])));
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"]) / 24;
        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal sarfmiktar = 0;
        //                    sarfmiktar = Convert.ToDecimal(drEkim["Sarf"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    if (amount <= 0 || sarfmiktar == 0)
        //                    {
        //                        continue;
        //                    }
        //                    //Buraya fide üretimi gelecek. Seradaki sarf rakamları kullanılacak. Burada foreach kullanılacak. 
        //                    if (amount > 0)
        //                    {
        //                        object tohumtip = Command.ExecuteScalar(sqltext.TohumTipi(fideref.ToString()));
        //                        string sarfsart = "";
        //                        if (tohumtip.ToString() == "M")
        //                        {
        //                            sarfsart = " and [Ekim No] IN ( select PLNNO from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1)   AND Sarf<0 ";
        //                            DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_004_YARIMAMUL");
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            {
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), "13", drsarfedilenanacveustler["Ekim No"].ToString());
        //                            }

        //                        }
        //                        else if (tohumtip.ToString() == "Ş")
        //                        {
        //                            DataTable uretimtarihviol = Command.ReturnDTable(sqltext.FitapUretimActdate("004", drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString()), "");
        //                            //DataTable dtust = Command.ReturnDTable(sqltext.SeedplanItemref(drEkim["Ünite Kodu"].ToString(), "2"), "");
        //                            //if (dtust.Rows.Count > 1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı üstü olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            //DataTable dtanac =  Command.ReturnDTable(sqltext.SeedplanItemref(  drEkim["Ünite Kodu"].ToString(), "3"),"") ;
        //                            //if(dtanac.Rows.Count>1)
        //                            //{
        //                            //    MessageBox.Show("Beklenmeyen hata. Bir aşılının iki farklı anacı olamaz. Ekim no:" + drEkim["Ünite Kodu"].ToString());

        //                            //}

        //                            DataTable uretimtarihtoplam;
        //                            DataTable anacsarftoplam;
        //                            DataTable ustsarftoplam;
        //                            MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());

        //                            decimal toplamuretim = uretimtarihviol.AsEnumerable().Sum(p => Convert.ToDecimal(p["ACTAMOUNT"]));


        //                            //dtust
        //                            //dtanac
        //                            uretimtarihtoplam = Command.ReturnDTable(sqltext.FitapUretimUrunToplamAylik("004", fideref.ToString(), drEkim["Ünite Kodu"].ToString(), Convert.ToInt32(period["LOGICALREF"])), ""); //Bugün aşılanan toplam

        //                            ustsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate("004", fideref, Convert.ToInt32(period["LOGICALREF"]), 1), ""); //sarf edilen toplam
        //                            anacsarftoplam = Command.ReturnDTable(sqltext.FitapSarfAnacUstToplamActdate("004", fideref, Convert.ToInt32(period["LOGICALREF"]), 2), ""); //sarf edilen toplam

        //                            //sarfsart = " and [Ekim No] IN () AND LINENO_>1)   AND Sarf<0 ";
        //                            //DataTable dtsarfedilenanacveustler = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "5", sarfsart), "vML_004_YARIMAMUL");
        //                            decimal asitoplam = Convert.ToDecimal(uretimtarihtoplam.AsEnumerable().Sum(c => Convert.ToDecimal(c[0])));
        //                            //decimal usttoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "2").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            //decimal anactoplam = anacustsarftoplam.AsEnumerable().Where(p => p["LINENO_"].ToString() == "3").Sum(c => Convert.ToDecimal(c["Sarf"]));
        //                            decimal ustmiktar = 0;
        //                            decimal anacmiktar = 0;

        //                            foreach (DataRow drsarfedilenustler in ustsarftoplam.Rows)
        //                            {
        //                                ustmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenustler["Sarf"]) * -1) / asitoplam);
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), ustmiktar, "13", drsarfedilenustler["Ekim No"].ToString());
        //                            }

        //                            foreach (DataRow drsarfedilenanaclar in anacsarftoplam.Rows)
        //                            {
        //                                anacmiktar = (Convert.ToDecimal(toplamuretim) * (Convert.ToDecimal(drsarfedilenanaclar["Sarf"]) * -1) / asitoplam);
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarfedilenanaclar["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), anacmiktar, "13", drsarfedilenanaclar["Ekim No"].ToString());
        //                            }

        //                            //    //Ekim Nosu olmayan malzemelerin sarflarının dağıtımı. 
        //                            //    dtEkimNosuzSarfGecici = (Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN  convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) AND convert (datetime,  '" + druretimtarih["ACTDATE"] + "' ,104) and ISNULL( SPECODE,'') = ''  AND  SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL"));
        //                            //    foreach (DataRow drEkimNosuzSarfGecici in dtEkimNosuzSarfGecici.Rows)
        //                            //    {
        //                            //        decimal urunkatsayi = 0;
        //                            //        DataTable dtreceteKatsayi = Command.ReturnDTable(sqltext.YariMamulReceteMalzeme("004", " and ITEMREF IN( SELECT LOGICALREF FROM LG_004_ITEMS WHERE STGRPCODE IN (SELECT STGRPCODE FROM LG_004_ITEMS WHERE LOGICALREF = " + drEkimNosuzSarfGecici["STOCKREF"].ToString() + ") ) AND OPERASYON.GRUPKODU ='" + drEkim["GRUPKODU"].ToString() + "'  AND RECETE.SPECODE = 'Domates_171' AND 20140401 > (2014+YIL1)*10000+AY1*100+GUN1 AND 20140430 <(2014+YIL2)*10000+AY2*100+GUN2"), "vML_004_YARIMAMUL");
        //                            //        if (dtreceteKatsayi.Rows.Count > 0)
        //                            //        {
        //                            //            urunkatsayi = Convert.ToDecimal(dtreceteKatsayi.Rows[0]["MIKTAR"]);
        //                            //        }
        //                            //        else
        //                            //        {
        //                            //            urunkatsayi = 1;
        //                            //        }

        //                            //        DataRow drEkimNosuzsarfedilenmalzemeler = dtEkimNosuzsarfedilenmalzemeler.NewRow();
        //                            //        decimal urunsarfMiktar = Convert.ToDecimal(drEkimNosuzSarfGecici["AMOUNT"]);
        //                            //        decimal uretimtoplam = Convert.ToDecimal(uretimtarihtoplam.Rows[0][0]);
        //                            //        decimal gunlukekimmiktar = Convert.ToDecimal(druretimtarih["ACTAMOUNT"]);
        //                            //        decimal sonuc = (urunsarfMiktar / uretimtoplam) * (gunlukekimmiktar * Convert.ToDecimal(urunkatsayi));
        //                            //        drEkimNosuzsarfedilenmalzemeler["AMOUNT"] = sonuc;
        //                            //        drEkimNosuzsarfedilenmalzemeler["DATE_"] = drEkimNosuzSarfGecici["DATE_"];
        //                            //        drEkimNosuzsarfedilenmalzemeler["STOCKREF"] = drEkimNosuzSarfGecici["STOCKREF"];
        //                            //        dtEkimNosuzsarfedilenmalzemeler.Rows.Add(drEkimNosuzsarfedilenmalzemeler);
        //                            //    } 
        //                            //    foreach (DataRow drsarfedilenanacveustler in dtsarfedilenanacveustler.Rows)
        //                            //    {
        //                            //        yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), drsarfedilenanacveustler["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenanacveustler["Sarf"]), drsarfedilenanacveustler["Ekim No"].ToString());
        //                            //    }



        //                            // sarfsart = " and [ITEMREF] IN ( select ITEMREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where ORFLINEREF IN ( select ORFLINEREF from FITAP_H_MALIYET.DBO.FT_004_SEEDPLAN where PLNNO ='" + drEkim["Ekim No"].ToString() + "' ) AND LINENO_>1) AND    AND Sarf<0 ";
        //                        }





        //                        //yarimamuluretimislemiAsili(period, drEkim["Ekim No"].ToString(), "A3K002", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 1274, "154034", 0, 0);
        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti
        //                        dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                        foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                        {
        //                            decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                            decimal sonuc = ((tutar / toplammiktar) * amount);
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                        }

        //                        //UniteGiderListeGeciciSonTurKategoriBazli
        //                        decimal kategoritoplam = 0;
        //                        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                        kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

        //                    }


        //                    if (sarfmiktar != 0)
        //                    {
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarfmiktar * -1, "12"); //12 Sarf anlamına geliyor.
        //                    }
        //                    //Burada gömülü ekim numarası var neden? Sarfa kontrol gerekiyor. Herşey otomatik sarf oluyor. Şimdilik yorumlandı. 14112014 Bilal
        //                    //yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount);

        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }

        //        }

        //        else //Diğer Üniteler için işlem
        //        {

        //            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drgrup["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");


        //            foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == ekimno))
        //            {

        //                //Ürün Sarf İşlemi


        //                if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
        //                {
        //                    //if (drgrup["GRUPKODU"].ToString() != "2") //Ekimhane ünitesi için işlem
        //                    // {
        //                    //     continue;

        //                    // }

        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) != 159001)
        //                    //{
        //                    //    continue;
        //                    //}
        //                    //if (Convert.ToInt32(drEkim["Ekim No"]) > 159001)
        //                    // {
        //                    //     MessageBox.Show("BİTTİ");
        //                    //     break;
        //                    //}

        //                    int fideref = Convert.ToInt32(drEkim["ITEMREF"].ToString());
        //                    decimal amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                    decimal toplammiktargun = 0;
        //                    decimal ekimmiktargun = 0;
        //                    //decimal toplammiktar = 0;

        //                    //DataTable dttest = yarimamulcursor.AsEnumerable().Where(p => p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && p["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).CopyToDataTable();
        //                    //toplammiktar = dttest.AsEnumerable().Sum(p => Convert.ToDecimal(p["Üretim"]));


        //                    toplammiktargun = Convert.ToDecimal(yarimamulcursor.AsEnumerable().Where(c => c["Ünite Kodu"].ToString() == drEkim["Ünite Kodu"].ToString()).Sum(p => Convert.ToDecimal(p["VIOLSAAT"]))) / 24;
        //                    ekimmiktargun = Convert.ToDecimal(drEkim["VIOLSAAT"]) / 24;
        //                    //Üretim
        //                    if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Üretim"].ToString());
        //                        //Bundan bir önceki safhada sarf edilen ürünleri üretime kaydırıyoruz.
        //                        string sarfgrupkodu = "";
        //                        if (fidetip == "F")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "1")
        //                            {
        //                                sarfgrupkodu = "0";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "2")
        //                            {
        //                                sarfgrupkodu = "1";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "2";
        //                            }
        //                        }
        //                        else if (fidetip == "A")
        //                        {
        //                            if (drEkim["GRUPKODU"].ToString() == "4")
        //                            {
        //                                sarfgrupkodu = "3";
        //                            }
        //                            else if (drEkim["GRUPKODU"].ToString() == "5")
        //                            {
        //                                sarfgrupkodu = "4";
        //                            }
        //                        }
        //                        decimal sarf = 0;
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) > 0)
        //                        {
        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Sarf", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + sarfgrupkodu + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            {
        //                                sarf = Convert.ToDecimal(drsarf["Sarf"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), sarf  , "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }


        //                    //Envanter Giriş
        //                    decimal transfer = 0;
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                    {
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString());
        //                        //  toplammiktar = dttest.AsEnumerable().Where(p=>Convert.ToDecimal(p["Transfer"])>0).Sum(c => Convert.ToDecimal(c["Transfer"]));
        //                        if (Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {
        //                            //DataTable sarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), drEkim["GRUPKODU"].ToString()), "vML_004_YARIMAMUL");
        //                            //DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == drEkim["GRUPKODU"].ToString() && Convert.ToDecimal(p["Transfer"]) < 0).CopyToDataTable();
        //                            //foreach (DataRow drsarf in dtsarfedilencursor.Rows)
        //                            //{
        //                            //    transfer = Convert.ToDecimal(drsarf["Transfer"]) / toplammiktar * amount;
        //                            //    yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drsarf["Ünite Kodu"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "50");
        //                            //}



        //                            DataTable dtsarfedilencursor = Command.ReturnDTable(sqltext.YariMamulDonemiciMiktarlar("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(), "Transfer", " AND [Ünite Kodu] ='" + drEkim["CIKISUNITE"].ToString() + "' AND [Ekim No]=" + drEkim["Ekim No"].ToString() + " AND ACTLINE=" + drEkim["ACTLINE"].ToString() + " AND GRUPKODU = " + drEkim["GRUPKODU"].ToString() + " AND GIRISUNITE = '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                            //  DataTable dtsarfedilencursor = sarfedilencursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == fidetip && p["Ekim No"].ToString() == drEkim["Ekim No"].ToString() && p["ACTLINE"].ToString() == drEkim["ACTLINE"].ToString() && p["GRUPKODU"].ToString() == sarfgrupkodu && Convert.ToDecimal(p["Sarf"]) < 0).CopyToDataTable();
        //                            foreach (DataRow drtransfer in dtsarfedilencursor.Rows)
        //                            {
        //                                transfer = Convert.ToDecimal(drtransfer["transfer"]);
        //                                //sarf = Convert.ToDecimal(drsarf["Sarf"]) / toplammiktar * amount;
        //                                yarimamuluretimislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["CIKISUNITE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), transfer * -1, "13");
        //                            }
        //                        }

        //                        //MaliyetHesapInsert(period["KOD"].ToString(), "13", 1, fideref, amount, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["GRUPKODU"].ToString());

        //                        //Ekim nolu kısım yorumlandı çünkü ekimhane dışında ekim bazlı bir giriş yok.
        //                        //dtEkimNolusarfedilenmalzemeler = Command.ReturnDTable(sqltext.SarfEdilenMalzeme("004", " AND STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") and SPECODE ='" + drEkim["Ekim No"].ToString() + "' AND SPECODE2= '" + drEkim["Ünite Kodu"].ToString() + "'"), "vML_004_YARIMAMUL");
        //                        // dtToplamsarfedilenmalzemeler.Merge(dtEkimNolusarfedilenmalzemeler);

        //                        //dtEkimNosuzsarfedilenmalzemeler. Bu kısımda reçeteye bakılıyordu ancak mantık değişti.

        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //Bu kısımda ekim nosu olmayan ve o günb içinde kullanıulan ürünler olacak.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);

        //                        //Ekim Nolu Sarf Edilenler.
        //                        //dtToplamsarfedilenmalzemeler.Merge(dtEkimNosuzsarfedilenmalzemeler);
        //                        //YariMamulRecete sarf miktarı hesaplanacak. 
        //                        //UNITEKODU='"+drEkim["Ünite Kodu"].ToString()+
        //                        //Operasyon maliyeti

        //                    }
        //                    //Operasyon Maliyeti
        //                    if (ekimmiktargun > 0)
        //                    {
        //                        if (Convert.ToDecimal(drEkim["Üretim"].ToString()) + Convert.ToDecimal(drEkim["Stok"].ToString()) > 0 || Convert.ToDecimal(drEkim["Transfer"].ToString()) > 0)
        //                        {

        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "-1", 1, -1, 0, 0, 0, drEkim["Ünite Kodu"].ToString(), drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString());
        //                            dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", drEkim["Ünite Kodu"].ToString()), "MIKTAR");
        //                            foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //                            {
        //                                decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //                                decimal sonuc = ((tutar / toplammiktargun) * ekimmiktargun);
        //                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), sonuc,1);
        //                            }

        //                            //UniteGiderListeGeciciSonTurKategoriBazli
        //                            decimal kategoritoplam = 0;
        //                            DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //                            MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);
        //                        }

        //                    }

        //                    //Sarf
        //                    if (Convert.ToDecimal(drEkim["Sarf"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Sarf"].ToString());

        //                        //Burada gömülü ekim numarası var neden?
        //                        if (drgrup["GRUPKODU"].ToString() == "5") //Düz fide için satış. Anaç ve üst için sarf.
        //                        {
        //                            object lineno = Command.ExecuteScalar(sqltext.SeedplanLineno(drEkim["Ekim No"].ToString()));
        //                            if (lineno.ToString() == "2" || lineno.ToString() == "3")
        //                            {
        //                                yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");
        //                            }


        //                        }
        //                        else
        //                        {
        //                            yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "12");

        //                        }
        //                    }
        //                    //Envanter Çıkış
        //                    if (Convert.ToDecimal(drEkim["Transfer"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Transfer"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Çöp"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 
        //                        amount = Convert.ToDecimal(drEkim["Çöp"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "14");
        //                    }
        //                    if (Convert.ToDecimal(drEkim["Satış"].ToString()) < 0)
        //                    {
        //                        //Buraya fide üretimi gelecek. Ekimhanedeki sarf rakamları kullanılacak. 

        //                        amount = Convert.ToDecimal(drEkim["Satış"].ToString()) * -1;
        //                        yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), amount, "7");
        //                    }




        //                    //yarimamulsarfislemi(period, "162977", drEkim["Ünite Kodu"].ToString(), drEkim["GRUPKODU"].ToString(), 2730);
        //                }
        //            }
        //        }
        //        // OperasyonMaliyetiYariMamul(period, "50" + drgrup["GRUPKODU"].ToString(), drgrup["GRUPKODU"].ToString()); //500 Değişebilir. Şuan için yarımamulden gelen tüm satırlarda trcode 500 olarak tanımlı. 
        //    }








        //}


        private void GirisTlTutarLotluHesaplama(DataRow period,string trcode)
        {

            //DataTable dtLotUniteMiktar = Command.ReturnDTable(sqltext.DonemIciLotluAmbarliHareketDokumu(" and   SLTRANS.INVENNO <> 0 AND SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  FICHETYPE NOT IN(2,3) AND (IOCODE = 1 or FICHETYPE = 6   ) AND IOCODE NOT IN(2,3) AND ITEMREF = " + itemref), "MALIYET");
            string sart = " and IOCODE=1 and LOTREF > 0 and TRCODE NOT IN (0,1, -1, 50)   ";

            if (trcode == "50" )
            {
                sart = " and IOCODE=1 and LOTREF > 0 and TRCODE   IN (50)   ";
            }
            
            DataTable dtHareketTablo = Command.ReturnDTable(sqltext.DonemIciHareketDokumu(sart,period["KOD"].ToString()), "MALIYET");
            if (dtHareketTablo.Rows.Count == 0)
            {
                return;
            }
             

            foreach (DataRow drHareketSatir in dtHareketTablo.Rows)
            {
                int maliyethesapref = Convert.ToInt32(drHareketSatir["LOGICAREF"]);
                int lotref = Convert.ToInt32(drHareketSatir["LOTREF"]);
            
              
                string drtrcode =  drHareketSatir["TRCODE"].ToString();
 
                  
                //and TRCODE NOT IN(-1,50)
                decimal miktar = Convert.ToDecimal(drHareketSatir["MIKTAR"]);
                DataTable dtAylikGirisMiktar = Command.ReturnDTable(sqltext.UniteAylikGirisMiktar(period["KOD"].ToString(), " AND LOTREF=" + lotref.ToString()), "Giriş Miktar");
                //Ünite kategori bazında tutar bulundu
                dtUniteTutar = Command.ReturnDTable(sqltext.UniteAylikCikisTutar(period["KOD"].ToString(), "  and LOTREF =" + lotref), "Unite Liste Gecici Son Tur");
                //Ünite Dönem başı ve alış miktarı bulundu
                //if(  Convert.ToDecimal(dtAylikGirisMiktar.Rows[0]["Miktar"]) == miktar )
                //{ 
                //    continue;
                //}
                foreach (DataRow drUniteTutar in dtUniteTutar.Rows)
                {
                    decimal kategoritutar = Convert.ToDecimal(drUniteTutar["Tutar"]);
                    decimal hesaplanantutar = (kategoritutar / (Convert.ToDecimal(dtAylikGirisMiktar.Rows[0]["Miktar"]) - miktar)) * miktar;
                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drUniteTutar["Kategori Kodu"].ToString(), Convert.ToDecimal(hesaplanantutar),1);
                }
                if(dtUniteTutar.Rows.Count>0)
                {
                    DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                    decimal kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                    MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);
                }
         

              }
        }


        private void OperasyonMaliyeti( DataRow period)
        {
 
            //DataTable dtLotUniteMiktar = Command.ReturnDTable(sqltext.DonemIciLotluAmbarliHareketDokumu(" and   SLTRANS.INVENNO <> 0 AND SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  FICHETYPE NOT IN(2,3) AND (IOCODE = 1 or FICHETYPE = 6   ) AND IOCODE NOT IN(2,3) AND ITEMREF = " + itemref), "MALIYET");
            DataTable dtLotUniteMiktar = Command.ReturnDTable(sqltext.DonemIciLotluAmbarliHareketDokumu(" and TRCODE IN (0,1,31) and LOTREF > 0    " ,period["KOD"].ToString()), "MALIYET");
            if (dtLotUniteMiktar.Rows.Count == 0)
            {
                return;
            }

            //Ünite kategori bazında tutar bulundu
            //if (dtUniteTutar==null)
            //{
            //    dtUniteTutar = Command.ReturnDTable(sqltext.UniteAylikTutar(period, "A3C001"), "Unite Liste Gecici Son Tur");
            //}
            //if (dtUniteMiktar == null)
            //{
            //    dtUniteMiktar = Command.ReturnDTable(sqltext.UniteAylikMiktar(period, " and UNITEKODU ='A3C001' AND LOTREF >0 and TRCODE IN (0,1,31)"), "Unite Aylik");
            //}
            //Ünite Dönem başı ve alış miktarı bulundu
            foreach (DataRow drHareket in dtLotUniteMiktar.Rows)
            {
                int itemref = Convert.ToInt32(drHareket["ITEMREF"]);
                int iocode = 1;
                decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
                decimal tutar = 0;
                int lotref = Convert.ToInt32(drHareket["LOTREF"]);

                int maliyethesapref = MaliyetHesapInsertUniteli(period["KOD"].ToString(), "-1", iocode, itemref, 0, tutar, lotref, drHareket["UNITEKODU"].ToString(), null, null, null);
                
                //Ünite kategori bazında tutar bulundu
                dtUniteTutar = Command.ReturnDTable(sqltext.UniteAylikTutar(period["KOD"].ToString(), drHareket["UNITEKODU"].ToString(), period["KOD"].ToString()), "Unite Liste Gecici Son Tur");
                //Ünite Dönem başı ve alış miktarı bulundu
                dtUniteMiktar = Command.ReturnDTable(sqltext.UniteAylikMiktar(period["KOD"].ToString(), " and UNITEKODU ='" + drHareket["UNITEKODU"].ToString() + "' and ISNULL(LOTREF,0) >0 AND TRCODE IN (0,1,31)"), "Unite Aylik");
                
                foreach (DataRow drUniteTutar in dtUniteTutar.Rows)
                {
                    decimal kategoritutar = Convert.ToDecimal(drUniteTutar["Tutar"]);
                    decimal hesaplanantutar = (kategoritutar / Convert.ToDecimal(dtUniteMiktar.Rows[0]["Miktar"])) * miktar;
                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drUniteTutar["Kategori Kodu"].ToString(), Convert.ToDecimal(hesaplanantutar), iocode);
                }
                decimal kategoritoplam =0;

                DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF ="+maliyethesapref), "Unite Liste Gecici Son Tur");
                kategoritoplam =Convert.ToDecimal( dtkategoritoplam.Rows[0]["Tutar"]);
                MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);


            }
        }

        //private void OperasyonMaliyetiYariMamul(DataRow period,string trcode,string safha)
        //{ 
        //    DataTable dtLotUniteMiktar = Command.ReturnDTable(sqltext.DonemIciLotluAmbarliHareketDokumu(" and TRCODE IN ('"+trcode+"')"), "MALIYET");
        //    if (dtLotUniteMiktar.Rows.Count == 0)
        //    {
        //        return;
        //    }


        //    foreach (DataRow drHareket in dtLotUniteMiktar.Rows)
        //    {
        //        int itemref = Convert.ToInt32(drHareket["ITEMREF"]);
        //        int iocode = 1;
        //        decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
        //        decimal tutar = 0;
        //        int lotref = Convert.ToInt32(drHareket["LOTREF"]);

        //        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), trcode, iocode, itemref, miktar, tutar, lotref, drHareket["UNITEKODU"].ToString(), -1, safha);

        //        //Ünite kategori bazında tutar bulundu
        //        dtUniteTutar = Command.ReturnDTable(sqltext.UniteAylikTutar(period, drHareket["UNITEKODU"].ToString()), "Unite Liste Gecici Son Tur");
        //        //Ünite Dönem başı ve alış miktarı bulundu
        //        dtUniteMiktar = Command.ReturnDTable(sqltext.UniteAylikMiktar(period, " and UNITEKODU ='" + drHareket["UNITEKODU"].ToString() + "' and TRCODE IN (" + trcode + ")"), "Unite Aylik");
        //        if (dtUniteMiktar.Rows.Count>0)
        //        {

        //        if (Convert.ToDecimal(dtUniteMiktar.Rows[0]["Miktar"])>0)
        //        {
        //            foreach (DataRow drUniteTutar in dtUniteTutar.Rows)
        //            {
        //                decimal kategoritutar = Convert.ToDecimal(drUniteTutar["Tutar"]);
        //                decimal hesaplanantutar = (kategoritutar / Convert.ToDecimal(dtUniteMiktar.Rows[0]["Miktar"])) * miktar;
        //                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drUniteTutar["Kategori Kodu"].ToString(), Convert.ToDecimal(hesaplanantutar));
        //            }
        //        }
        //        }
        //        decimal  kategoritoplam = 0;

        //        DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //        kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);


        //    }
        //}
        private void Lotluhesapla()
        {
            var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
           // DataTable lotluStoklar = Command.ReturnDTable(sqltext.LotluStoklar("  "), "vML_004_UNITEGIDERDAGILIM");
            DataTable dtGirisHareket;
          
             List<int> itemlist = new List<int>();
            //foreach (DataRow drlotluStok in lotluStoklar.Rows)
            //{
                //itemlist.Add(Convert.ToInt32(drlotluStok["LOGICALREF"]));
                //continue;
                //Dönem İçi Giriş Hareketler 
               // dtsayi = Command.ReturnDTable(sqltext.DonemIciLotluHareketDokumuSayi(" and SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  FICHETYPE NOT IN(2,3) AND (IOCODE = 1 or FICHETYPE = 6  or FICHETYPE = 35  ) AND IOCODE NOT IN(2,3) AND ITEMREF = " + Convert.ToInt32(drlotluStok["LOGICALREF"])), "vML_004_UNITEGIDERDAGILIM");
                //dtsayi = Command.ReturnDTable(sqltext.DonemIciLotluHareketDokumuSayi(" and SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND      (FICHETYPE IN( 6,1) AND ITEMREF = " + Convert.ToInt32(drlotluStok["LOGICALREF"])), "vML_004_UNITEGIDERDAGILIM");
                //if (Convert.ToInt32( dtsayi.Rows[0][0]) == 0)
                //{
                //    continue;
                //}
                
 

           
                 //lotluStoklarCikis.Rows.Add(drlotluStok);
                 //dtGirisHareket = Command.ReturnDTable(sqltext.DonemIciLotluHareketDokumu(" and SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  FICHETYPE NOT IN(2,3) AND (IOCODE = 1 or FICHETYPE = 6   or FICHETYPE = 35 ) AND IOCODE NOT IN(2,3) AND ITEMREF = " + Convert.ToInt32(drlotluStok["LOGICALREF"])), "vML_004_UNITEGIDERDAGILIM");
                 //AND ITEMREF = " + Convert.ToInt32(drlotluStok["LOGICALREF"])   
                dtGirisHareket = Command.ReturnDTable(sqltext.DonemIciLotluHareketDokumu(" and SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND      (FICHETYPE IN( 50,6,1,14)) "), "vML_004_UNITEGIDERDAGILIM");
            
                 foreach (DataRow drHareket in dtGirisHareket.Rows)
                {
                    //if (!itemlist.Contains(Convert.ToInt32(drHareket["ITEMREF"])))
                    //{
                    //    itemlist.Add(Convert.ToInt32(drHareket["ITEMREF"]));
                    //}
                  
                    int iocode = 1;
                    decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
                    decimal tutar = Convert.ToDecimal(drHareket["TUTAR"]);
                    int lotref = Convert.ToInt32(drHareket["SLREF"]);
                  
                    string unitekodu =  drHareket["UNITEKODU"].ToString() ;
                    if (drHareket["TRCODE"].ToString() == "6" || drHareket["TRCODE"].ToString() == "35" || drHareket["TRCODE"].ToString() == "1" )
                    {
                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "1", iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, lotref, null, null, null);
                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar);
                    }
                    else
                    {
                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, lotref, null, null, null);
                       // MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar, 1);
                    }
                    //Burada girişlerle ilgili hiç birşey yapmamışım!!! BUraya çıkıştaki gibi bir işlem lazım.
                }
            //} 

            //Envanter girişi işlemi dışındakiler için burada hesaplama yapılacak.
            GirisTlTutarLotluHesaplama(period,"");
            OperasyonMaliyeti(period);
            //Burada sadece envanter girişi yapılacak
            GirisTlTutarLotluHesaplama(period,"50");


            DataTable dtCikisListe = Command.ReturnDTable(sqltext.AylikGirisHammaddeListesi("  AND ISNULL(LOTREF,0) >0 ", period["KOD"].ToString()), "vML_004_UNITEGIDERDAGILIM");
           foreach (DataRow drHareket in dtCikisListe.Rows)
           {
               if (!itemlist.Contains(Convert.ToInt32(drHareket["ITEMREF"])))
               {
                 itemlist.Add(Convert.ToInt32(drHareket["ITEMREF"]));
               }
           }
      

            cikisHesapla(itemlist, period);
        }




        private void cikisHesapla(List<int> itemlist, DataRow period)
        {

            foreach (int itemref in itemlist)
            {
                //if (itemref != 102944)
                //{
                //    continue;
                //}
                //Dönem İçi Çıkış Hareketler   TRCODE NOT IN(6) AND  (IOCODE = 4  or TRCODE IN( 2,3)   )
                 DataTable   dtCikisHareket = Command.ReturnDTable(sqltext.DonemIciLotluHareketDokumu(" and SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  FICHETYPE NOT IN(6,35) AND (IOCODE = 4 or FICHETYPE IN ( 2,3)   ) AND IOCODE NOT IN(2,3) AND ITEMREF = " + itemref), "vML_004_UNITEGIDERDAGILIM");
                  DataTable dtAylikGirisMiktar = new DataTable();
                
                //dtCikisHareket = Command.ReturnDTable(sqltext.DonemIciLotluHareketDokumu("  AND   STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND FICHETYPE NOT IN(6) AND  (IOCODE = 4  or FICHETYPE IN( 2,3)   )  AND  STOCKREF = " + Convert.ToInt32(drlotluStok["LOGICALREF"])), "vML_004_UNITEGIDERDAGILIM");
                if (dtCikisHareket.Rows.Count > 0)
                {

                    try
                    {


                        //DataTable dtGirisBirimFiyat = Command.ReturnDTable(sqltext.MaliyetHesapGirisBirimMaliyet(" AND  LOTREF > 0 and IOCODE = 1  AND  ITEMREF = " + Convert.ToInt32(itemref), period["KOD"].ToString()), "vML_004_UNITEGIDERDAGILIM");
                        //if (dtGirisBirimFiyat.Rows.Count == 0)
                        //{
                        //    continue;

                        //}
                        //if (dtGirisBirimFiyat.Rows[0]["BirimFiyat"] == DBNull.Value)
                        //{

                        //}
                        //decimal birimfiyat = Convert.ToDecimal(dtGirisBirimFiyat.Rows[0]["BirimFiyat"]);
                        foreach (DataRow drHareket in dtCikisHareket.Rows)
                        {
                            int iocode = 4;
                            int lotref = Convert.ToInt32(drHareket["SLREF"]);
                           
                            decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
                            decimal tutar = Convert.ToDecimal(drHareket["TUTAR"]);


                            string unitekodu = "";
                            if (drHareket["UNITEKODU"] != null && drHareket["UNITEKODU"] != DBNull.Value)
                            {
                                unitekodu = drHareket["UNITEKODU"].ToString();

                                if (drHareket["TRCODE"].ToString() == "2" || drHareket["TRCODE"].ToString() == "3")
                                {
                                    miktar = miktar * -1;
                                    // tutar = miktar * birimfiyat;
                                }

                            }

                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(itemref), miktar, tutar, lotref,null,null,null);

                            //Bunu neden koymuşum hiç bir fikrim yok. Bunu kaldırıp bir daha deneyelim bakalım. 31.10.2014
                            // dtTrcode = Command.ReturnDTable(sqltext.MaliyetHesapTrcode(period, "and LOTREF =" + lotref), "TRCODE");
                            //if (dtTrcode.Rows.Count ==1)
                            //{

                            //    if(dtTrcode.Rows[0][0].ToString() =="50")
                            //    {
                            //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, 0);
                            //        continue;
                            //    }
                            //}


                            dtAylikGirisMiktar = Command.ReturnDTable(sqltext.UniteAylikGirisMiktar(period["KOD"].ToString(), " AND LOTREF=" + lotref.ToString()), "Giriş Miktar");
                            //Ünite kategori bazında tutar bulundu
                            dtUniteTutar = Command.ReturnDTable(sqltext.UniteAylikCikisTutar(period["KOD"].ToString(), "and LOTREF =" + lotref), "Unite Liste Gecici Son Tur");
                            //Ünite Dönem başı ve alış miktarı bulundu
                             
                            foreach (DataRow drUniteTutar in dtUniteTutar.Rows)
                            {
                                decimal kategoritutar = Convert.ToDecimal(drUniteTutar["Tutar"]);
                                decimal hesaplanantutar = (kategoritutar / Convert.ToDecimal(dtAylikGirisMiktar.Rows[0]["Miktar"])) * miktar;
                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, drUniteTutar["Kategori Kodu"].ToString(), Convert.ToDecimal(hesaplanantutar), iocode);
                            }

                            decimal kategoritoplam = 0;

                            DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                            if (dtkategoritoplam.Rows.Count == 0)
                            {
                                // MessageBox.Show("Hata : 1000");
                            }
                            if (dtkategoritoplam.Rows[0]["Tutar"] == null || dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                            {
                                //MessageBox.Show("Hata : 1000");
                            }

                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                            MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, kategoritoplam);

                        }
                    }
                    catch (Exception ex)
                    {
                        // MessageBox.Show(ex.Message);
                    }
                }
                //Dönem Başı Stoklar Şimdilik yok
                //  dtDonemBasi = Command.ReturnDTable(sqltext.DonemIcıHareketDokumu(" AND STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])), "vML_004_UNITEGIDERDAGILIM");

                //foreach (DataRow drHareket in dtHareket.Rows)
                //{
                //    MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), Convert.ToInt32(drlotsuzStok["LOGICALREF"]), Convert.ToDecimal(drHareket["MIKTAR"]), Convert.ToDecimal(drHareket["TUTAR"]));

                //}






            }


        }

        private void Lotsuzhesapla()
        {
            var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
           // DataTable lotsuzStoklar = Command.ReturnDTable(sqltext.LotsuzStoklar("  "), "vML_004_UNITEGIDERDAGILIM");
            DataTable dtGirisHareket;
            DataTable dtCikisHareket;


            //foreach (DataRow drlotsuzStok in lotsuzStoklar.Rows)
            //{
                //Dönem İçi Giriş Hareketler

               //AND STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])
                dtGirisHareket = Command.ReturnDTable(sqltext.DonemIciLotsuzHareketDokumu(" AND  STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  TRCODE NOT IN(2,3) AND (IOCODE = 1 or TRCODE = 6   )  "), "vML_004_UNITEGIDERDAGILIM");
                //if (dtGirisHareket.Rows.Count == 0)
                //{
                //    continue;
                //}
                foreach (DataRow drHareket in dtGirisHareket.Rows)
                {
                    int iocode = 1;
                    decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
                    decimal tutar = Convert.ToDecimal(drHareket["TUTAR"]);
                    if (drHareket["TRCODE"].ToString() == "6")
                    {

                        miktar = miktar * -1;
                        tutar = tutar * -1;
                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, "",null,null );
                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar);
                    }
                    else
                    {

                        int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, "", null, null );
                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar, iocode);
                    }

                }

                //Dönem İçi Çıkış Hareketler
                dtCikisHareket = Command.ReturnDTable(sqltext.DonemIciLotsuzHareketCikisDokumu(" AND   STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND TRCODE NOT IN(6) AND  (IOCODE = 4  or TRCODE IN( 2,3)   )  ", period["KOD"].ToString()), "vML_004_UNITEGIDERDAGILIM");
                if (dtCikisHareket.Rows.Count > 0)
                {
                    try
                    {

                        
                        foreach (DataRow drHareket in dtCikisHareket.Rows)
                        {

                            DataTable dtGirisBirimFiyat = Command.ReturnDTable(sqltext.MaliyetHesapGirisBirimMaliyet(" AND  IOCODE = 1  AND  ITEMREF = " + Convert.ToInt32(drHareket["ITEMREF"]), period["KOD"].ToString()), "vML_004_UNITEGIDERDAGILIM");
                            if (dtGirisBirimFiyat.Rows.Count == 0)
                            {

                            }
                            if (dtGirisBirimFiyat.Rows[0]["BirimFiyat"] == DBNull.Value)
                            {

                            }
                            decimal birimfiyat = Convert.ToDecimal(dtGirisBirimFiyat.Rows[0]["BirimFiyat"]);
                            int iocode = 4;
                            decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);

                            decimal tutar = miktar * birimfiyat; // Convert.ToDecimal(drHareket["TUTAR"]);
                            if (drHareket["URETIM"].ToString() == "0")
                            {
                                miktar = miktar * -1;
                                tutar = miktar * birimfiyat;
                                int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), "14", iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, "", null, null);
                                 //Buraya kategori bazında tutarlar gelecek. lotsuzlar sadece D010 alacak
                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar);
                            }
                            else   if (drHareket["TRCODE"].ToString() == "2" || drHareket["TRCODE"].ToString() == "3")
                            {

                                miktar = miktar * -1;
                                tutar = miktar * birimfiyat;
                                int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, "", null, null);
                                //Buraya kategori bazında tutarlar gelecek. lotsuzlar sadece D010 alacak
                                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar);
                            }
                            else
                            {
                                int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, "", null, null);
 
                                //Buraya kategori bazında tutarlar gelecek. lotsuzlar sadece D010 alacak
                                MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar, iocode);

                            }



                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }

                //Dönem Başı Stoklar Şimdilik yok
                //  dtDonemBasi = Command.ReturnDTable(sqltext.DonemIcıHareketDokumu(" AND STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])), "vML_004_UNITEGIDERDAGILIM");

                //foreach (DataRow drHareket in dtHareket.Rows)
                //{
                //    MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), Convert.ToInt32(drlotsuzStok["LOGICALREF"]), Convert.ToDecimal(drHareket["MIKTAR"]), Convert.ToDecimal(drHareket["TUTAR"]));

                //}



            



        }

        //private void Lotsuzhesapla()
        //{
        //        var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
        //        DataTable lotsuzStoklar = Command.ReturnDTable(sqltext.LotsuzStoklar("  "), "vML_004_UNITEGIDERDAGILIM");
        //        DataTable dtGirisHareket;
        //        DataTable dtCikisHareket;
                

        //        foreach (DataRow drlotsuzStok in lotsuzStoklar.Rows)
        //        {
        //            //Dönem İçi Giriş Hareketler


        //            dtGirisHareket = Command.ReturnDTable(sqltext.DonemIciLotsuzHareketDokumu(" AND  STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  TRCODE NOT IN(2,3) AND (IOCODE = 1 or TRCODE = 6   )  AND STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])), "vML_004_UNITEGIDERDAGILIM");
        //            //if (dtGirisHareket.Rows.Count == 0)
        //            //{
        //            //    continue;
        //            //}
        //            foreach (DataRow drHareket in dtGirisHareket.Rows)
        //            {
        //                int iocode = 1;
        //                decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
        //                decimal tutar = Convert.ToDecimal(drHareket["TUTAR"]);
        //                if (drHareket["TRCODE"].ToString() == "6")
        //                {
                            
        //                    miktar = miktar *-1;
        //                    tutar = tutar * -1;
        //                    int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drlotsuzStok["LOGICALREF"]), miktar, tutar, 0, "", null, null, null);
        //                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar);
        //                }
        //                else
        //                {

        //                    int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drlotsuzStok["LOGICALREF"]), miktar, tutar, 0, "", null, null, null);
        //                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar, iocode);
        //                }
                      
        //            }

        //            //Dönem İçi Çıkış Hareketler
        //            dtCikisHareket = Command.ReturnDTable(sqltext.DonemIciLotsuzHareketDokumu(" AND   STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_004_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND TRCODE NOT IN(6) AND  (IOCODE = 4  or TRCODE IN( 2,3)   )  AND  STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])), "vML_004_UNITEGIDERDAGILIM");
        //            if (dtCikisHareket.Rows.Count > 0)
        //            { 
        //                try
        //                { 
                             
        //                    DataTable dtGirisBirimFiyat = Command.ReturnDTable(sqltext.MaliyetHesapGirisBirimMaliyet(" AND  IOCODE = 1  AND  ITEMREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"]), period["KOD"].ToString()), "vML_004_UNITEGIDERDAGILIM");
        //                    if( dtGirisBirimFiyat.Rows.Count==0)
        //                    {
 
        //                    }
        //                    if(dtGirisBirimFiyat.Rows[0]["BirimFiyat"] ==DBNull.Value)
        //                    {

        //                    }
        //                    decimal birimfiyat = Convert.ToDecimal(dtGirisBirimFiyat.Rows[0]["BirimFiyat"]);
        //                    foreach (DataRow drHareket in dtCikisHareket.Rows)
        //                    {

        //                        int iocode = 4;
        //                        decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
        //                        decimal tutar = Convert.ToDecimal(drHareket["TUTAR"]);
        //                        if (drHareket["TRCODE"].ToString() == "2" || drHareket["TRCODE"].ToString() == "3")
        //                        {

        //                            miktar = miktar * -1;
        //                            tutar = miktar * birimfiyat;
        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drlotsuzStok["LOGICALREF"]), miktar, tutar, 0, "", null, null, null);


        //                            //Buraya kategori bazında tutarlar gelecek. lotsuzlar sadece D010 alacak
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar);
        //                        }
        //                        else
        //                        {
        //                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drlotsuzStok["LOGICALREF"]), miktar, tutar, 0, "", null, null, null);


        //                            //Buraya kategori bazında tutarlar gelecek. lotsuzlar sadece D010 alacak
        //                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar, iocode);

        //                        }
                       

 
        //                    }
        //                }
        //                catch (Exception ex)
        //                {
        //                    MessageBox.Show(ex.Message);
        //                }
        //            }

        //            //Dönem Başı Stoklar Şimdilik yok
        //          //  dtDonemBasi = Command.ReturnDTable(sqltext.DonemIcıHareketDokumu(" AND STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])), "vML_004_UNITEGIDERDAGILIM");

        //            //foreach (DataRow drHareket in dtHareket.Rows)
        //            //{
        //            //    MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), Convert.ToInt32(drlotsuzStok["LOGICALREF"]), Convert.ToDecimal(drHareket["MIKTAR"]), Convert.ToDecimal(drHareket["TUTAR"]));

        //            //}



        //        }

             
          
        //}


        //private void kategoriTlKaydet(string period,string unite, decimal toplammiktar, decimal birimmiktar, int maliyethesapref)
        //{
        //    DataTable dthammaddeKategoriTl = Command.ReturnDTable(sqltext.UniteGiderListeGeciciSonTurKategoriBazli("004", unite), "MIKTAR");
        //    foreach (DataRow drhammaddeKategoriTl in dthammaddeKategoriTl.Rows)
        //    {
        //        decimal tutar = Convert.ToDecimal(drhammaddeKategoriTl["Tutar"]);
        //        decimal sonuc = ((tutar / toplammiktar) * birimmiktar);
        //        MaliyetHesapKategoriInsert(period, maliyethesapref, drhammaddeKategoriTl["Kategori Kodu"].ToString(), Convert.ToDecimal(Math.Round(sonuc, 1)),);
        //    }
        //    //UniteGiderListeGeciciSonTurKategoriBazli
        //    decimal kategoritoplam = 0;
        //    DataTable dtkategoritoplam = Command.ReturnDTable(sqltext.UniteKategoriToplamTutar(period, "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
        //    kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
        //    MaliyetHesapUpdate(period, maliyethesapref, kategoritoplam);

        //}

        private void btnRepeat_ItemClick(object sender, ItemClickEventArgs e)
        {



      
           //  DXSplashScreen.Show<LoadingWindow>();
            try
            { 
                    Stopwatch sw = new Stopwatch();
                    sw.Start();
                    var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
                    MaliyetHesapDelete(period["KOD"].ToString());
                    DonemBasiInsert(period);
                    DonemBasiInsertYariMamul(period);
                    Lotsuzhesapla();
                    Lotluhesapla();
                    geciciyarimamultabloolustur(period);
                    yarimamulhesapla(period, "F");
                    //DataTable sarftoplam = Command.ReturnDTable(sqltext.FitapSarfEdilecekAnacUst("004", period["KOD"].ToString()), ""); //sarf edilen toplam
                    //foreach (DataRow drsarfedilenustler in sarftoplam.Rows)
                    //{
                    //    yarimamulsarfislemi(period, drsarfedilenustler["Ekim No"].ToString(), drsarfedilenustler["ACTLINE"].ToString(), drsarfedilenustler["Ünite Kodu"].ToString(), drsarfedilenustler["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenustler["Sarf"]), "12");
                    //}
                    //yarimamulhesapla(period, "A");



                   // yarimamulsatis( period);
                   
                   //yarimamulDonemSonuhesapla(period, "F");
                   //yarimamulDonemSonuhesapla(period, "A");

                   //DonemSonuInsert(period);
              
               

                  sw.Stop();
                  MessageBox.Show(sw.Elapsed.Minutes.ToString());
         
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message);

            }
           finally 
            {
          //   DXSplashScreen.Close();
            }

           
        }

        private void yarimamulsatis(DataRow period)
        {
            DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulSatis("004", period["KOD"].ToString() ), "vML_004_YARIMAMUL");
            foreach (DataRow drEkim in yarimamulcursor.Rows)
            {

                decimal satis = Convert.ToDecimal(drEkim["SATIS"]);
                yarimamulsarfislemi(period, drEkim["Ekim No"].ToString(), drEkim["ACTLINE"].ToString(), drEkim["GRUPKODU"].ToString(), satis * -1, "7"); //12 Sarf anlamına geliyor.
            }
        }

        private void MaliyetHesapDelete(string periodkod)
        { 
            SqlCommand cmdDelete = new SqlCommand();
            cmdDelete.CommandText = " IF OBJECT_ID('ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "', 'U') IS NOT NULL  DROP TABLE    [ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "] ";
            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch
            {
            }

            SqlCommand  cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " IF OBJECT_ID('ML_004_MALIYETHESAP_" + periodkod + "', 'U') IS NOT NULL  DROP TABLE    [ML_004_MALIYETHESAP_" + periodkod + "] ";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {
            }


            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =  
            "CREATE TABLE [dbo].[ML_004_MALIYETHESAP_" + periodkod + "]( \r\n" +
            "[LOGICAREF] [int] IDENTITY(1,1) NOT NULL, \r\n" +
            "[TRCODE] [int] NULL, \r\n" +
            "[IOCODE] [int] NULL, \r\n" +
            "[ITEMREF] [int] NULL, \r\n" +
            "[MIKTAR] [decimal](20, 12) NULL, \r\n" +
            "[LOTREF] [int] NULL, \r\n" +
            "[TUTAR] [decimal](20, 12) NULL, \r\n" +
            "[EKIMNO] [int] NULL, \r\n" +
            "[ACTLINE] [int] NULL, \r\n" +
            "[SAFHA] [nvarchar](50) NULL, \r\n" +
            "[UNITEKODU] [nvarchar](50) NULL, \r\n" + 
            "[KAYNAKEKIMNO] [int] NULL  \r\n" +
            "CONSTRAINT [PK_ML_004_MALIYETHESAP_" + periodkod + "] PRIMARY KEY CLUSTERED  \r\n" +
            "( \r\n" +
            "[LOGICAREF] ASC \r\n" +
            ")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY] \r\n" +
            ") ON [PRIMARY] \r\n";
             

            Command.CommandQuery(cmdInsert);

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =
            "CREATE TABLE [dbo].[ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "]( \r\n" +
            "[MALIYETHESAPREF] [int] NULL, \r\n" +
            "[KATEGORI] [nvarchar](50) NULL, \r\n" +
            "[TUTAR] [decimal](20, 12) NULL \r\n" +
            ") ON [PRIMARY]; \r\n";

            Command.CommandQuery(cmdInsert);



                cmdInsert = new SqlCommand();
                cmdInsert.CommandText =

                "CREATE NONCLUSTERED INDEX [ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "_INDEX_01] \r\n" +
                "ON [dbo].[ML_004_MALIYETHESAP_KATEGORI_" + periodkod + "] ([MALIYETHESAPREF]) \r\n" +
                "INCLUDE ([KATEGORI],[TUTAR]) \r\n";
            

            Command.CommandQuery(cmdInsert);



             

                cmdInsert = new SqlCommand();
                cmdInsert.CommandText =

               "CREATE NONCLUSTERED INDEX [ML_004_MALIYETHESAP_" + periodkod + "_INDEX_01] \r\n" +
                "ON [dbo].[ML_004_MALIYETHESAP_" + periodkod + "] ([IOCODE],[ACTLINE],[UNITEKODU]) \r\n" +
                " INCLUDE ([LOGICAREF],[TRCODE],[ITEMREF],[MIKTAR],[LOTREF],[TUTAR],[EKIMNO],[SAFHA]) \r\n";
            

            Command.CommandQuery(cmdInsert);
             
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "CREATE NONCLUSTERED INDEX [ML_004_MALIYETHESAP_" + periodkod + "_INDEX_02]  \r\n" +
            "ON [dbo].[ML_004_MALIYETHESAP_" + periodkod + "] ([EKIMNO],[ACTLINE])  \r\n" +
            "INCLUDE ([LOGICAREF],[TRCODE],[IOCODE],[ITEMREF],[MIKTAR],[LOTREF],[TUTAR],[SAFHA],[UNITEKODU])  \r\n";
 
            Command.CommandQuery(cmdInsert);

 
 
            


              
        }

        private void btnRepeat_ItemYariMamulClick(object sender, ItemClickEventArgs e)
        {
            if (DXMessageBox.Show("Yarı Mamul Hesaplama", "Test", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {

                Stopwatch sw = new Stopwatch();
                sw.Start();
                var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
                  //geciciyarimamultabloolustur(period);

               
                 string strerror = "";
                      DataTable dttest = new DataTable();
                   string ekimfiltre ="";
                    // barTextUnite.EditValue ="A3F007";

                   
                    if(barTextEkimNo.EditValue!=null)
                    {
                        if (barTextEkimNo.EditValue.ToString() == "NULL")
                        {
                            ekimfiltre = "NULL";
                        }
                        else
                        {
                           ekimfiltre =  "and   [Ekim No]= "+ barTextEkimNo.EditValue.ToString() ;
                        }
                  
                    }

                    if(ekimfiltre=="NULL")
                    {
                        if (barTextUnite.EditValue!=null)
                        {
                            string eksart = "";
                            if (barTextEkSart.EditValue!=null)
                            {
                                eksart = barTextEkSart.EditValue.ToString();
                            }
                            testlerisilmeislemi(period, barTextUnite.EditValue.ToString());
                            yarimamulhesapla(period, barTextFidetip.EditValue.ToString(), " and   [Ünite Kodu]=  '" + barTextUnite.EditValue + "' " + eksart);
                   
                        }

                        else
                        {
                            yarimamulhesapla(period, barTextFidetip.EditValue.ToString(), "");
                        }
                       
                        strerror = "dttest";
                    }
                    else
                    {

                     testlerisilmeislemi(period, barTextUnite.EditValue.ToString());
                    DataTable yarimamulcursor = Command.ReturnDTable(sqltext.YariMamulDonemici("004", period["KOD"].ToString(), period["LOGICALREF"].ToString(),"3" , " and [Ünite Kodu] ='"+barTextUnite.EditValue+"' "+ekimfiltre), "vML_004_YARIMAMUL");
                    foreach (DataRow drEkim in yarimamulcursor.AsEnumerable().Where(p => p["FIDETIP"].ToString() == barTextFidetip.EditValue.ToString()))
                    {
                        
                       
                        if (drEkim["Ekim No"] != null && drEkim["Ekim No"] != DBNull.Value)
                        {
                            string ekimno = drEkim["Ekim No"].ToString();

                            try
                            {

                            strerror = "yarimamulhesapla";
                            yarimamulhesapla(period, barTextFidetip.EditValue.ToString(), " and   [Ünite Kodu]=  '" + barTextUnite.EditValue + "'  and [Ekim No] ='" + ekimno + "'");
                           
                            dttest = Command.ReturnDTable("select FARK from [ML_004_OPERASYONMALIYETDENGE_" + period["KOD"].ToString() + "]  WHERE UNITEKODU ='" + barTextUnite.EditValue + "'", "vML_004_YARIMAMUL");
                            strerror = "dttest";
                            if(dttest.Rows[0]["FARK"].ToString()!="0")
                            {
                                MessageBox.Show(ekimno);
                            }
                            }
                            catch (Exception EX)
                            {
                                MessageBox.Show(ekimno + " " +strerror +" " + EX.Message);
                            }
                            testlerisilmeislemi(period, barTextUnite.EditValue.ToString());
                        }
                    }

                    }




                 sw.Stop();
                 MessageBox.Show(sw.Elapsed.Minutes.ToString());

            }
        }

        private void btnYenile_Click(object sender, ItemClickEventArgs e)
        {
            pivotHeader.DataSource = Command.ReturnDTable(sqltext.MaliyetHesapRapor("", ""),"");
        }

        private void btnGirisLotluTl_Click(object sender, ItemClickEventArgs e)
        {
            var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
            DataTable sarftoplam = Command.ReturnDTable(sqltext.FitapSarfEdilecekAnacUst("004", period["KOD"].ToString()), ""); //sarf edilen toplam
            foreach (DataRow drsarfedilenustler in sarftoplam.Rows)
            {
                yarimamulsarfislemi(period, drsarfedilenustler["Ekim No"].ToString(), drsarfedilenustler["ACTLINE"].ToString() , drsarfedilenustler["GRUPKODU"].ToString(), Convert.ToDecimal(drsarfedilenustler["Sarf"]), "12");
            }

            //DonemBasiInsertYariMamul(period);
            //GirisTlTutarLotluHesaplama(period, "");
            //
            //List<int> itemlist = new List<int>();
            //itemlist.Add(103243);
            //cikisHesapla(itemlist, period);
            //DonemSonuInsert(period);
            //yarimamulhesapla(period, "F", "164801");
            //yarimamulhesapla(period, "F");

            //GirisTlTutarLotluHesaplama(period, "");
          //  OperasyonMaliyeti(period);
            //Burada sadece envanter girişi yapılacak
            //GirisTlTutarLotluHesaplama(period, "50");
           // List<int> itemlist = new List<int>();
            //itemlist.Add(102944);
            //cikisHesapla(itemlist, period); 

           // yarimamulsarfislemi(period, "153618", "A3E002", "1", 15330);
            //yarimamuluretimislemi(period, "162977", "A3E002", "A3F001", "2", 15330);
        }

        private void btnRepeat_ItemYariMamulAsiliClick(object sender, ItemClickEventArgs e)
        {
            if (DXMessageBox.Show("Aşılı Yarı Mamul Hesaplama", "Test", MessageBoxButton.OKCancel, MessageBoxImage.Question) == MessageBoxResult.OK)
            {
                var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
                topluyarimamulsilmeislemi(period);
                yarimamulhesapla(period, "F");
                yarimamulhesapla(period, "A");
                DonemSonuInsert(period);
            }
           
        }

    }
}
