using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Docking;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;


namespace Maliyet
{
    /// <summary>
    /// Interaction logic for frmDagitimHazirlik.xaml
    /// </summary>
    public partial class GiderAnaUniteDagitim : BarManager
    {
        bool init = false;
        DataTable dtOranListe = new DataTable();
        DataTable dtUniteGider = new DataTable();
        SqlCommand cmdInsert = new SqlCommand();
        DataTable dtSonuc ;
        DataTable dtPeriod;
        string donem = "";
        public GiderAnaUniteDagitim()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
            if (!init)
            {
                init = true;
                PeriodDoldur();
                SorguDoldur();
                //ComboDoldur();
                
            }
        }
        private void ComboDoldur()
        {
            if (donem != "")
            {
                
                    cmbItem.Items.Clear();
                    ComboBoxItem item = new ComboBoxItem();
                    int tur = 0;
                    item.Tag = tur;
                    item.Content = "Tur " + tur;
                    cmbItem.Items.Add(item);
                    DataTable dt = Command.ReturnDTable(Sqltext.UniteGiderTurListe(donem), "Unite Liste");
                    foreach (DataRow dr in dt.Rows)
                    {
                        item = new ComboBoxItem();
                        tur = Convert.ToInt32(dr["TUR"]);
                        item.Tag = tur;
                        item.Content = "Tur " + tur;
                        cmbItem.Items.Add(item);
                    }
                }
        }
     




        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
              
        }
         
        private void btnPrint_ItemClick(object sender, ItemClickEventArgs e)
        {

            if (tabView.SelectedItem.Name == pnlOzetUniteGider.Name)
            {
                pivotControlUniteGider.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this)))); ;
            }
            else if (tabView.SelectedItem.Name == pnlUniteGiderleri.Name)
            {
                tableViewUniteGiderleri.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this)))); ;
            }
            else if (tabView.SelectedItem.Name == pnlKaynakHedefUnite.Name)
            {
                pivotControlHeader3.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this)))); ;
            }
                

             
            
        }

        private void btnExcel_Click_1(object sender, ItemClickEventArgs e)
        {
            var dlg = new SaveFileDialog();
            //dlg.Filter = "*.xls";
            var result = dlg.ShowDialog();

            if (result == true)
            {
                if (tabView.SelectedItem.Name == pnlOzetUniteGider.Name)
                {
                    pivotControlUniteGider.ExportToXlsx(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlUniteGiderleri.Name)
                {
                    tableViewUniteGiderleri.ExportToXlsx(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlKaynakHedefUnite.Name)
                {
                    pivotControlHeader3.ExportToXlsx(dlg.FileName + ".xls");
                }
                else if (tabView.SelectedItem.Name == pnlUnitePaylari.Name)
                {
                    tableViewUniteHizmetPay.ExportToXlsx(dlg.FileName + ".xls");
                }


            }

            DXMessageBox.Show("Aktarım Tamamlandı", "", MessageBoxButton.OK, MessageBoxImage.Information);
          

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


           //pivotControlHeader.DataSource = Command.ReturnDTable(sqltext.PivotTest("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Dönem Sonu Stok");
             
            //pivotControlHeader2.DataSource = Command.ReturnDTable(sqltext.PivotTestDagilim("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Dönem Sonu Stok");
            dtOranListe = Command.ReturnDTable(Sqltext.KaynakHedefUniteOran("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "");
            pivotControlHeader3.DataSource = dtOranListe;

            if (tabView.SelectedItem.Name == pnlUniteGiderleri.Name)
            {
                 dtUniteGider = Command.ReturnDTable(Sqltext.UniteGiderListe("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Unite Liste");
                 gridControlUniteGiderleri.ItemsSource = dtUniteGider;
                 tableViewUniteGiderleri.BestFitColumns();
            }

             DataTable dtUnitePay = new DataTable();
             dtUnitePay = Command.ReturnDTable(Sqltext.UnitePayListe("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Unite Liste");
             gridControlUniteHizmetPay.ItemsSource = dtUnitePay;
             tableViewUniteHizmetPay.BestFitColumns();
            
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            MaliyetDagitimGeciciOlustur(donem);
            SorguDoldur();
            ComboDoldur();
            pnlOzetUniteGiderDoldur();
        }
        private void PeriodDoldur()
        {
            dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            radioComboboxPeriod.ItemsSource = dtPeriod;
            radioComboboxPeriod.DisplayMember = "KOD";
            radioComboboxPeriod.ValueMember   = "LOGICALREF";

             
        }

        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            donem = dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString()).FirstOrDefault()["KOD"].ToString();
            //SorguDoldur();   
           
        
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

        private void Dagit()
        { 
            MaliyetDagitimGeciciDelete(donem);
            cmbItem.ItemsSource = null;
            cmbItem.Items.Clear();
            dtSonuc = dtUniteGider.Copy();
            string err = "0";
            DataTable dtHedefUnite = Command.ReturnDTable(Sqltext.UniteGiderListeDagitim("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Unite Liste");   
            ComboBoxItem item = new ComboBoxItem();
            item.Tag = 0;
            string kategorikodu = "";
            item.Content = "Tur 0";
            cmbItem.Items.Add(item);
            dtSonuc.Rows.Clear();
            decimal oran = 0;
            decimal tutar = 0;
            decimal DovizTutar = 0;
            int tursayi = 1;
            List<DataRow> rowcollectionOranListe = dtOranListe.AsEnumerable().ToList();
            MaliyetDagitimGeciciInsert03Tur0(donem, Convert.ToInt32(barRadioComboboxPeriod.EditValue));
            
            while (true)
            {

                try
                {                
                    for (int j = 0; j < dtHedefUnite.Rows.Count; j++)
                    {


                        //    if (tursayi==2)
                        //    {

                        //        if(dtHedefUnite.Rows[j]["Başlangıç Ünite Kodu"] !=null && dtHedefUnite.Rows[j]["Başlangıç Ünite Kodu"] !=DBNull.Value )
                        //        {
                        //              if(dtHedefUnite.Rows[j]["Başlangıç Ünite Kodu"].ToString() =="A2B001")
                        //              {

                        //              }

                        //        }

                        //    }

                        //string kaynakunitekodu2 = dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString();
                        //if (kaynakunitekodu2 == "B3C002")
                        //{

                        //}

                        //if (dtHedefUnite.Rows[j]["Ünite Tipi"].ToString() != "03")
                        //{ 
                        //string kaynakunitekodu1 = dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString(); 
                        //if (dtOranListe.AsEnumerable().Where(p => p["KAYNAK ÜNİTE KODU"].ToString() == p["HEDEF ÜNİTE KODU"].ToString()).Count() > 0)
                        //{
                        //    string str = dtOranListe.AsEnumerable().Where(p => p["KAYNAK ÜNİTE KODU"].ToString() == p["HEDEF ÜNİTE KODU"].ToString()).FirstOrDefault()["HEDEF ÜNİTE KODU"].ToString();
                        //    MessageBox.Show("Kaynak ünite kodu ile hedef ünite kodu aynı. Lütfen farklı bir kaynak ünite kodu seçiniz. İşlem iptal edildi. Hedef ünite kodu :" + str);
                        //    return;
                        //}

                        //if (dtOranListe.AsEnumerable().Where(p => p["KAYNAK ÜNİTE KODU"].ToString() == dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString()).Count() > 0)
                        //{ 
                        err = "10";
                                var varOran = rowcollectionOranListe.Where(p => p["KAYNAK ÜNİTE KODU"].ToString() == dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString());
                                foreach (DataRow droran in varOran)
                                {
                                    kategorikodu = dtHedefUnite.Rows[j]["Kategori Kodu"].ToString();

                                    if (kategorikodu.Contains("D"))
                                    {
                                        oran = Convert.ToDecimal(droran["DEĞİŞKEN_ORAN_HESAP"]);

                                    }
                                    else if (kategorikodu.Contains("S"))
                                    {
                                        oran = Convert.ToDecimal(droran["SABİT_ORAN_HESAP"]); 
                                    }
                                     err = "20";
                                    tutar = (Convert.ToDecimal(dtHedefUnite.Rows[j]["Tutar"]) * oran);
                                    err = "21";
                                    if(dtHedefUnite.Rows[j]["Döviz Tutar"] !=DBNull.Value)
                                    {
                                       DovizTutar = (Convert.ToDecimal(dtHedefUnite.Rows[j]["Döviz Tutar"]) * oran);
                                    }
                                    else
                                    {
                                        DovizTutar = 0;
                                    }
                                    //DataRow drsonuc = dtSonuc.NewRow();
                                    //drsonuc["Kaynak Ünite Kodu"] = droran["HEDEF ÜNİTE KODU"]; // A3 -> Yeni sorgulama
                                    // drsonuc["Hedef Ünite Kodu"] = droran["KAYNAK ÜNİTE KODU"];  //A3 ün Kimden Adldığı
                                    //drsonuc["Ünite Tipi"] = droran["HEDEF ÜNİTE TİPİ"];
                                    //if (tursayi == 1)
                                    //{
                                    //    string kaynakunitekodu = droran["KAYNAK ÜNİTE KODU"].ToString();
                                    //    drsonuc["Başlangıç Ünite Kodu"] = kaynakunitekodu;
                                    //}
                                    //else
                                    //{
                                    //    string baslangicUniteKodu = dtHedefUnite.Rows[j]["Başlangıç Ünite Kodu"].ToString();
                                    //    drsonuc["Başlangıç Ünite Kodu"] = baslangicUniteKodu;
                                    //}
                                    //drsonuc["Kategori Kodu"] = kategorikodu;
                                    //drsonuc["Tutar"] = tutar;
                                    //drsonuc["Döviz Tutar"] = DovizTutar;
                                    err = "30";
                            object HEDEFUNITE = droran["HEDEF ÜNİTE KODU"];
                                    MaliyetDagitimGeciciInsert(donem, droran["HEDEF ÜNİTE KODU"].ToString(), kategorikodu, droran["HEDEF ÜNİTE TİPİ"].ToString(), tutar, DovizTutar, tursayi, droran["KAYNAK ÜNİTE KODU"].ToString(),0);
                                    
                                }
                           // }
                            //else
                            //{

                               // string str = dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString();
                               // string kategorikodu = dtHedefUnite.Rows[j]["Kategori Kodu"].ToString();
                               // DataRow drsonuc = dtSonuc.NewRow();
                               // drsonuc["Kaynak Ünite Kodu"] = dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString();
                               //// drsonuc["Başlangıç Ünite Kodu"] = dtHedefUnite.Rows[j]["Başlangıç Ünite Kodu"].ToString();
                               // drsonuc["Hedef Ünite Kodu"] = dtHedefUnite.Rows[j]["KAYNAK ÜNİTE KODU"];
                               // drsonuc["Kategori Kodu"] = kategorikodu;
                               // drsonuc["Ünite Tipi"] = dtHedefUnite.Rows[j]["Ünite Tipi"].ToString(); ;
                               // drsonuc["Tutar"] = Convert.ToDecimal(dtHedefUnite.Rows[j]["Tutar"]);
                               // drsonuc["Döviz Tutar"] = Convert.ToDecimal(dtHedefUnite.Rows[j]["Döviz Tutar"]);
                               // MaliyetDagitimGeciciInsert(donem, drsonuc["Kaynak Ünite Kodu"].ToString(), drsonuc["Kategori Kodu"].ToString(), drsonuc["Ünite Tipi"].ToString(), 0, 0, tursayi, drsonuc["Hedef Ünite Kodu"].ToString(),1);


                            //}
                        //}
                        //else
                        //{
                   
                        //    //string kategorikodu = dtHedefUnite.Rows[j]["Kategori Kodu"].ToString();
                        //    //DataRow drsonuc = dtSonuc.NewRow();
                        //    //drsonuc["Kaynak Ünite Kodu"] = dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString();
                        //    ////drsonuc["Başlangıç Ünite Kodu"] = dtHedefUnite.Rows[j]["Başlangıç Ünite Kodu"].ToString();
                        //    //drsonuc["Hedef Ünite Kodu"] = dtHedefUnite.Rows[j]["KAYNAK ÜNİTE KODU"];
                        //    //drsonuc["Kategori Kodu"] = kategorikodu;
                        //    //drsonuc["Ünite Tipi"] = dtHedefUnite.Rows[j]["Ünite Tipi"].ToString(); ;
                        //    //drsonuc["Tutar"] = Convert.ToDecimal(dtHedefUnite.Rows[j]["Tutar"]);
                        //    //drsonuc["Döviz Tutar"] = Convert.ToDecimal(dtHedefUnite.Rows[j]["Döviz Tutar"]);
                        //    //MaliyetDagitimGeciciInsert(donem, drsonuc["Kaynak Ünite Kodu"].ToString(),   drsonuc["Kategori Kodu"].ToString(), drsonuc["Ünite Tipi"].ToString(), Convert.ToDecimal(drsonuc["Tutar"]), Convert.ToDecimal(drsonuc["Döviz Tutar"]), tursayi, drsonuc["Hedef Ünite Kodu"].ToString(),1);


                        //    kategorikodu = dtHedefUnite.Rows[j]["Kategori Kodu"].ToString();
                        
                        //    //drsonuc["Kaynak Ünite Kodu"] = dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString();
                        //    //drsonuc["Başlangıç Ünite Kodu"] = dtHedefUnite.Rows[j]["Başlangıç Ünite Kodu"].ToString();
                        //    //drsonuc["Hedef Ünite Kodu"] = dtHedefUnite.Rows[j]["KAYNAK ÜNİTE KODU"];
                        //    //drsonuc["Kategori Kodu"] = kategorikodu;
                        //    //drsonuc["Ünite Tipi"] = dtHedefUnite.Rows[j]["Ünite Tipi"].ToString(); ;
                        //    //drsonuc["Tutar"] = Convert.ToDecimal(dtHedefUnite.Rows[j]["Tutar"]);
                        //    //drsonuc["Döviz Tutar"] = Convert.ToDecimal(dtHedefUnite.Rows[j]["Döviz Tutar"]);
                        //    MaliyetDagitimGeciciInsert(donem, dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString(), kategorikodu, dtHedefUnite.Rows[j]["Ünite Tipi"].ToString(), Convert.ToDecimal(dtHedefUnite.Rows[j]["Tutar"]), Convert.ToDecimal(dtHedefUnite.Rows[j]["Döviz Tutar"]), tursayi, dtHedefUnite.Rows[j]["KAYNAK ÜNİTE KODU"].ToString(), 1);

                        //}

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + err);
                    return;
                }


                //var invoices = tbl_Excel.AsEnumerable().Where(p => strFatno.Contains(p["Fatura No"].ToString())).GroupBy(x => new { NUMBER1 = x.Field<object>("Fatura No"), DOC_NUMBER1 = x.Field<object>("Belge No"), ARP_CODE1 = x.Field<object>("Müşteri Kodu"), DATE1 = Convert.ToDateTime(x.Field<object>("Tarih")), DIVISNR1 = x.Field<string>("İşyeri No"), SALES_PER1 = x.Field<string>("Satış Elemanı") }).Select(q => new { NUMBER = q.First().Field<object>("Fatura No"), DOC_NUMBER = q.First().Field<object>("Belge No"), DATE = Convert.ToDateTime(q.First().Field<string>("Tarih")), DIVISNR = q.First().Field<string>("İşyeri No"), ARP_CODE = q.First().Field<object>("Müşteri Kodu"), SALES_PER = q.First().Field<object>("Satış Elemanı"), DISCOUNT = q.Sum(s =>Convert.ToDouble(s.Field<object>("İskonto(YTL)"))) });




                MaliyetDagitimGeciciInsert03(donem, tursayi);
                dtHedefUnite = Command.ReturnDTable(Sqltext.UniteGiderListeGecici(donem, tursayi), "Unite Liste Gecici");
               
                item = new ComboBoxItem();

                item.Tag = tursayi;

                item.Content = "Tur " + tursayi;

                cmbItem.Items.Add(item);
                tursayi++;
                int test = dtHedefUnite.AsEnumerable().Where(p => (p["Ünite Tipi"].ToString() != "03")).Count();
                if (dtHedefUnite.AsEnumerable().Where(p => (p["Ünite Tipi"].ToString() != "03")).Count() < 1)
                {
                    break;
                }

            }



        }

        private void btnDagitim_Click(object sender, RoutedEventArgs e)
        {
            if (DXMessageBox.Show("Mevcut kayıtlar yenileri ile güncellenecektir. Ünite giderlerini başlatmak istediğinizden emin misiniz?", "", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
            { 
                return;
            }

            DataTable dtKontrol = Command.ReturnDTable(Sqltext.BaglantisizUniteListe("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Unite Liste Gecici");
            if (dtKontrol.Rows.Count>0)
            {
                DXMessageBox.Show("Veri girişi yapılmamış üniteler bulundu. Lüften Raporlar bölümünde Veri Girişi Yapılmayan Üniteler raporunu kontrol ediniz. İşlem iptal edildi.");
                    return;
            }

            DXSplashScreen.Show<LoadingWindow>();
            try
            {
                Dagit();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            DXSplashScreen.Close();


            // while (true)
            //{
            //    dtSonuc.Rows.Clear();
            //    for (int j = 0; j < dtHedefUnite.Rows.Count; j++)
            //    {
            //        if (dtHedefUnite.Rows[j]["Ünite Tipi"].ToString() != "03"  && Convert.ToDecimal(dtHedefUnite.Rows[j]["Tutar"]) > 0.0001m)
            //        {
            //            string kaynakunitekodu1 = dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString();
            //            if (dtOranListe.AsEnumerable().Where(p => p["KAYNAK ÜNİTE KODU"].ToString() == p["HEDEF ÜNİTE KODU"].ToString()).Count() > 0)
            //            {


            //            }
            //            if (dtOranListe.AsEnumerable().Where(p => p["KAYNAK ÜNİTE KODU"].ToString() == dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString()).Count() > 0)
            //            {
            //                DataTable dtOran = dtOranListe.AsEnumerable().Where(p => p["KAYNAK ÜNİTE KODU"].ToString() == dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString()).CopyToDataTable();
            //                foreach (DataRow droran in dtOran.Rows)
            //                {
            //                    string kategorikodu = dtHedefUnite.Rows[j]["Kategori Kodu"].ToString();
            //                    if (droran != null)
            //                    {
            //                        if (kategorikodu.Contains("D"))
            //                        {
            //                            oran = Convert.ToDecimal(droran["DEĞİŞKEN ORAN"]);

            //                        }
            //                        else if (kategorikodu.Contains("S"))
            //                        {
            //                            oran = Convert.ToDecimal(droran["SABİT ORAN"]);

            //                        }

            //                        Tutar = (Convert.ToDecimal(dtHedefUnite.Rows[j]["Tutar"]) * oran) / 100;

            //                        DataRow drsonuc = dtSonuc.NewRow();
            //                        drsonuc["Kaynak Ünite Kodu"] = droran["HEDEF ÜNİTE KODU"];
                                   
            //                        drsonuc["Ünite Tipi"] = droran["HEDEF ÜNİTE TİPİ"];
            //                        if (i == 0)
            //                        {
            //                            string kaynakunitekodu = droran["KAYNAK ÜNİTE KODU"].ToString();
            //                            drsonuc["Başlangıç Ünite Kodu"] = kaynakunitekodu;
            //                        }
            //                        else
            //                        {
            //                            string baslangicUniteKodu = dtHedefUnite.Rows[j]["Başlangıç Ünite Kodu"].ToString();
            //                            drsonuc["Başlangıç Ünite Kodu"] = baslangicUniteKodu;

            //                        }
            //                        drsonuc["Kategori Kodu"] = kategorikodu;
            //                        drsonuc["Tutar"] = Tutar;
            //                        dtSonuc.Rows.Add(drsonuc);
            //                    }
            //                }
            //            }
            //        }
            //        else
            //        {
            //            string kategorikodu = dtHedefUnite.Rows[j]["Kategori Kodu"].ToString();
            //            DataRow drsonuc = dtSonuc.NewRow();
            //            drsonuc["Kaynak Ünite Kodu"] = dtHedefUnite.Rows[j]["Kaynak Ünite Kodu"].ToString();
            //            drsonuc["Başlangıç Ünite Kodu"] = dtHedefUnite.Rows[j]["Başlangıç Ünite Kodu"].ToString();
            //            drsonuc["Kategori Kodu"] = kategorikodu;
            //            drsonuc["Ünite Tipi"] = dtHedefUnite.Rows[j]["Ünite Tipi"].ToString(); ;
            //            drsonuc["Tutar"] = Convert.ToDecimal(dtHedefUnite.Rows[j]["Tutar"]);
            //            dtSonuc.Rows.Add(drsonuc);

            //        }
            //    }
               
            //    if (dtSonuc.Rows.Count > 0)
            //    {
            //        i++;
            //        item = new ComboBoxItem();

            //        item.Tag = dtSonuc.Copy();

            //        item.Content = "Tur " + i;
            //        cmbItem.Items.Add(item);
            //    }

            //     //var invoices = tbl_Excel.AsEnumerable().Where(p => strFatno.Contains(p["Fatura No"].ToString())).GroupBy(x => new { NUMBER1 = x.Field<object>("Fatura No"), DOC_NUMBER1 = x.Field<object>("Belge No"), ARP_CODE1 = x.Field<object>("Müşteri Kodu"), DATE1 = Convert.ToDateTime(x.Field<object>("Tarih")), DIVISNR1 = x.Field<string>("İşyeri No"), SALES_PER1 = x.Field<string>("Satış Elemanı") }).Select(q => new { NUMBER = q.First().Field<object>("Fatura No"), DOC_NUMBER = q.First().Field<object>("Belge No"), DATE = Convert.ToDateTime(q.First().Field<string>("Tarih")), DIVISNR = q.First().Field<string>("İşyeri No"), ARP_CODE = q.First().Field<object>("Müşteri Kodu"), SALES_PER = q.First().Field<object>("Satış Elemanı"), DISCOUNT = q.Sum(s =>Convert.ToDouble(s.Field<object>("İskonto(YTL)"))) });


            //    var invoices = dtSonuc.AsEnumerable().GroupBy(x => new { NUMBER1 = x.Field<object>("Kaynak Ünite Kodu"), DOC_NUMBER1 = x.Field<object>("Başlangıç Ünite Kodu") }).;

            //       dtHedefUnite = dtSonuc.Copy();
            //    if ( dtSonuc.AsEnumerable().Where(p => (p["Ünite Tipi"].ToString() !="03") && Convert.ToDecimal(p["Tutar"])>0.0001m).Count()<1)
            //    {
            //        break;
            //    }
             
            //}

           
            
        }
        private void MaliyetDagitimGeciciInsert03(string periodkod,int tur)
        {

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "]( [Kaynak Ünite Kodu]   \r\n" +

            ",[Kategori Kodu] \r\n" +
            ",[Ünite Tipi] \r\n" +
            ",[Tutar] \r\n" +
            ",Tur,[Hedef Ünite Kodu],[Döviz Tutar],FINAL) \r\n" +
            "SELECT [Kaynak Ünite Kodu]   \r\n" +

            ",[Kategori Kodu] \r\n" +
            ",[Ünite Tipi] \r\n" +
            ",[Tutar] \r\n" +
            ","+ tur + ",[Hedef Ünite Kodu],[Döviz Tutar],FINAL FROM [ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "] WHERE [Ünite Tipi] ='03' AND TUR=" + (tur - 1) + "  ";
            Command.CommandQuery(cmdInsert);

        }

        private void MaliyetDagitimGeciciInsert03Tur0(string periodkod,int periodref)
        {

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "]( [Kaynak Ünite Kodu]   \r\n" +

            ",[Kategori Kodu] \r\n" +
            ",[Ünite Tipi] \r\n" +
            ",[Tutar] \r\n" +
            ",Tur,[Hedef Ünite Kodu],[Döviz Tutar],FINAL) \r\n" +
            "select \r\n" +
             "[Kaynak Ünite Kodu]=EMCENTER.CODE , \r\n" +
             "[Kategori Kodu]=EMUHACC.SPECODE,\r\n" +
             "[Ünite Tipi]=EMCENTER.SPECODE,  \r\n" +
             "Tutar=SUM(CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET),\r\n" +
             "1 as Tur ,\r\n" +
             "[Hedef Ünite Kodu] = '',\r\n" +
             "[Döviz Tutar]=SUM((CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET) / NULLIF(EXCHANGE.RATES1,0)),\r\n" +


             "0 AS FINAL  \r\n" +
             "FROM  " + Sqltext.logodatabase + ".dbo.LG_"+Sqltext.firmno+"_01_EMFLINE EMFLINE \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".dbo.LG_"+Sqltext.firmno+"_EMUHACC EMUHACC ON EMUHACC.LOGICALREF=EMFLINE.ACCOUNTREF \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".dbo.LG_"+Sqltext.firmno+"_01_ACCDISTDETLN ACCDISTDETLN ON ACCDISTDETLN.PREVLINEREF =EMFLINE.LOGICALREF \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".dbo.LG_"+Sqltext.firmno+"_01_EMFICHE EMFICHE ON EMFICHE.LOGICALREF = EMFLINE.ACCFICHEREF \r\n" +
             "LEFT OUTER JOIN " + Sqltext.logodatabase + ".dbo.LG_"+Sqltext.firmno+"_EMCENTER EMCENTER ON EMCENTER.LOGICALREF=ACCDISTDETLN.CENTERREF \r\n" +
             "LEFT OUTER JOIN  " + Sqltext.logodatabase + ".dbo.LG_EXCHANGE_" + Sqltext.firmno + " EXCHANGE ON crtype = 1 and EDATE = EMFLINE.DOCDATE  \r\n" +
             "WHERE ISNULL(EMCENTER.SPECODE,'') = '03'  and EMFLINE.CANCELLED=0   AND EMFLINE.STATUS=0 AND ( EMUHACC.CODE LIKE '720%' OR EMUHACC.CODE LIKE '730%' ) AND EMFICHE.DATE_ BETWEEN  (SELECT TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ") AND  (SELECT TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF = " + periodref + ")  \r\n" +
             "GROUP BY EMCENTER.LOGICALREF,EMUHACC.SPECODE, EMCENTER.CODE, EMCENTER.SPECODE HAVING SUM(ABS(CASE WHEN ACCDISTDETLN.TSIGN=0 THEN 1 ELSE -1 END*CREDEBNET))>0.0001  \r\n";




            Command.CommandQuery(cmdInsert);

        }


          private void MaliyetDagitimGeciciInsert(string periodkod, string kaynakunitekodu,   string kategorikodu, string unitetipi, decimal tutar, decimal doviztutar, int tur, string hedefunitekodu,int final)
        {

        
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_"+periodkod+"]( [Kaynak Ünite Kodu]   \r\n" +
           
            ",[Kategori Kodu] \r\n" +
            ",[Ünite Tipi] \r\n" +
            ",[Tutar] \r\n" +
            ",[TUR],[Hedef Ünite Kodu],[Döviz Tutar],FINAL) \r\n" +
             "VALUES (@param1, @param3,@param4,@param5,@param6,@param7,@param8,@param9)\r\n";


            cmdInsert.Parameters.AddWithValue("@param1", kaynakunitekodu);
 
            cmdInsert.Parameters.AddWithValue("@param3", kategorikodu);
            cmdInsert.Parameters.AddWithValue("@param4", unitetipi);
            cmdInsert.Parameters.AddWithValue("@param5", tutar);
            cmdInsert.Parameters.AddWithValue("@param6", tur);
            cmdInsert.Parameters.AddWithValue("@param7", hedefunitekodu);
            cmdInsert.Parameters.AddWithValue("@param8", doviztutar);
            cmdInsert.Parameters.AddWithValue("@param9", final);
            Command.CommandQuery(cmdInsert);
        }


        private void MaliyetDagitimGeciciDelete(string periodkod)
        {


            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " IF OBJECT_ID('ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "', 'U') IS NOT NULL  DROP TABLE    [ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "] ";

            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {
            }
            // (18, 12)-> 38,30 oldu
            cmdInsert = new SqlCommand();
            //cmdInsert.CommandText =
            //"CREATE TABLE [dbo].[ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "]( \r\n" +
            //"[Kaynak Ünite Kodu] [varchar](50) NULL, \r\n"+
            //"[Kaynak Ünite Açıklaması] [varchar](50) NULL, \r\n"+
            //"[Kategori Kodu] [varchar](50) NULL, \r\n"+
            //"[Kategori Adı] [varchar](50) NULL, \r\n" +
            //"[Tutar] [decimal](18, 12) NULL, \r\n" +
            //"[Tutar USD] [decimal](18, 12)NULL, \r\n" +
            //"[EMCENTERREF] [int] NULL, \r\n" +
            //"[Ünite Tipi] [varchar](50) NULL,\r\n" +
            ////"[Başlangıç Ünite Kodu] [varchar](50) NOT NULL, \r\n" +
            //"[TUR] [int] NULL, \r\n" +
            //"[Hedef Ünite Kodu] [varchar](50) NULL, \r\n" +
            //"[Döviz Tutar] [decimal](18, 12) NULL, \r\n" +
            //"[FINAL] [int] NULL \r\n" +
            //") ON [PRIMARY]";


            //// (18, 12)-> 38,30 oldu
            ///
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =
            "CREATE TABLE [dbo].[ML_" + Sqltext.firmno + "_MALIYETDAGITIMGECICI_" + periodkod + "]( \r\n" +
            "[Kaynak Ünite Kodu] [varchar](50) NULL, \r\n" +
            "[Kaynak Ünite Açıklaması] [varchar](50) NULL, \r\n" +
            "[Kategori Kodu] [varchar](50) NULL, \r\n" +
            "[Kategori Adı] [varchar](50) NULL, \r\n" +
            "[Tutar] [decimal](29, 22) NULL, \r\n" +
            "[Tutar USD] [decimal](29, 22)NULL, \r\n" +
            "[EMCENTERREF] [int] NULL, \r\n" +
            "[Ünite Tipi] [varchar](50) NULL,\r\n" +
            //"[Başlangıç Ünite Kodu] [varchar](50) NOT NULL, \r\n" +
            "[TUR] [int] NULL, \r\n" +
            "[Hedef Ünite Kodu] [varchar](50) NULL, \r\n" +
            "[Döviz Tutar] [decimal](29, 22) NULL, \r\n" +
            "[FINAL] [int] NULL \r\n" +
            ") ON [PRIMARY]";

            Command.CommandQuery(cmdInsert); 

        }
        private void MaliyetDagitimGeciciOlustur(string periodkod)
        {


            
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =
            " IF OBJECT_ID('ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "', 'U') IS NULL  CREATE TABLE [dbo].[ML_"+Sqltext.firmno+"_MALIYETDAGITIMGECICI_" + periodkod + "]( \r\n" +
            "[Kaynak Ünite Kodu] [varchar](50) NULL, \r\n" +
            "[Kaynak Ünite Açıklaması] [varchar](50) NULL, \r\n" +
            "[Kategori Kodu] [varchar](50) NULL, \r\n" +
            "[Kategori Adı] [varchar](50) NULL, \r\n" +
            "[Tutar] [decimal](18, 12) NULL, \r\n" +
            "[Tutar USD] [decimal](18, 12) NULL, \r\n" +
            "[EMCENTERREF] [int] NULL, \r\n" +
            "[Ünite Tipi] [varchar](50) NULL,\r\n" +
           // "[Başlangıç Ünite Kodu] [varchar](50) NOT NULL, \r\n" +
            "[TUR] [int] NULL, \r\n" +
            "[Hedef Ünite Kodu] [varchar](50) NULL, \r\n" +
            "[Döviz Tutar] [decimal](18, 12) NULL, \r\n" +
            "[FINAL] [int] NULL \r\n" +
            ") ON [PRIMARY]";

            Command.CommandQuery(cmdInsert);

        }

        private void cmbItem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbItem.SelectedIndex >= 0)
            {
                ComboBoxItem comboitem = ((ComboBoxItem)cmbItem.SelectedItem);
                int i =Convert.ToInt32(comboitem.Tag);
               if (i==0)
               {
                 gridControlUniteGiderleri.ItemsSource =   Command.ReturnDTable(Sqltext.UniteGiderListe("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Unite Liste");
               }
               else
               {
                   gridControlUniteGiderleri.ItemsSource = Command.ReturnDTable(Sqltext.UniteGiderListeGeciciListe(donem, Convert.ToInt32(comboitem.Tag)), "Unite Liste Gecici"); 
               }
            }
        }
        private void pnlOzetUniteGiderDoldur()
        {
            if (donem!="")
            {
                pivotControlUniteGider.DataSource = Command.ReturnDTable(Sqltext.UniteGiderListeGeciciSonTur(donem), "Unite Liste Gecici Son Tur");
            }
        }
        private void pnlOzetUniteGider_Loaded(object sender, RoutedEventArgs e)
        {
            pnlOzetUniteGiderDoldur();
        }
        private void btn_UniteClick(object sender, ItemClickEventArgs e)
        {
            try
            {
                if (barRadioComboboxPeriod.EditValue == null)
                {
                    DXMessageBox.Show("Lütfen Period Seçiniz");
                    return;
                }

                DataTable dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
                DataRow period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();

                StaticMethods.CreateUniteVeriTable(period["KOD"].ToString());
                int rownum = InsertDataFromExcel("UNITE_VERI", period["KOD"].ToString());
                StaticMethods.InsertUniteVeriProc(period["KOD"].ToString(), period["LOGICALREF"].ToString());


                DXMessageBox.Show("Ünite veri yükleme tamamlandı. " + rownum + " satır kayıt yüklendi.");
            }
            catch (Exception ex)
            {
                DXMessageBox.Show(ex.Message);
            }
        }
        private int InsertDataFromExcel(string prefix, string period)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            openFileDialog1.FileName = "*.xls";
            if ((bool)openFileDialog1.ShowDialog())
            {
                try
                {
                    DataTable tbl_Excel = new DataTable();
                    OleDbConnection conn = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source='" + openFileDialog1.FileName + "';Excel 12.0 Xml;HDR=Yes;");
                    conn.Open();
                    DataTable dt = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                    string tabloadi = "Liste$";// dt.Rows[0]["TABLE_NAME"].ToString(); 
                    OleDbDataAdapter adp;
                    adp = new OleDbDataAdapter("SELECT *  FROM [" + tabloadi + "]", conn);
                    adp.Fill(tbl_Excel);
                    tbl_Excel.TableName = prefix + "_" + period + "";
                    StaticMethods.InsertDataTabletoSql(tbl_Excel, period);
                    return tbl_Excel.Rows.Count;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return 0;
                }

            }
            return 0;
        }

    }
}
