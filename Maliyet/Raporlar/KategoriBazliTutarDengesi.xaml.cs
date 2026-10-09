using DevExpress.Xpf.Bars;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid;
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
    public partial class KategoriBazliTutarDengesi : BarManager
    {
        bool init = false;
        string period = "";
        DataTable dtPeriod;
        public KategoriBazliTutarDengesi()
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
               VersiyonDoldur();

            }
        }

         
        private void VersiyonDoldur()
        {

            radioComboboxVersiyon.ItemsSource = Command.ReturnDTable(Sqltext.VersiyonListe(""), "Period");
            radioComboboxVersiyon.DisplayMember = "ACIKLAMA";
            radioComboboxVersiyon.ValueMember = "KOD";

        }


        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
              
        }
         
        private void btnPrint_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (tabView.SelectedItem.Name == pnlSatinAlma.Name)
            {
                pivotControlHeader.ShowPrintPreviewDialog(((MainWindow)(Window.GetWindow(this))));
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
                    pivotControlHeader.ExportToXls(dlg.FileName + ".xls");
                }
               else if (tabView.SelectedItem.Name ==pnlTutarDengeDetay.Name)
                {
                    tableViewHeader.ExportToXls(dlg.FileName + ".xls");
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
            if (barRadioComboboxVersiyon.EditValue == null)
            {
                DXMessageBox.Show("Lütfen Versiyon Seçiniz");
                return;
            }
            Dictionary<string, string> dictsatirtip = new Dictionary<string, string>();
            dictsatirtip.Add("A Db Stok", " and  (TRCODE IN (0,500) ) ");
            dictsatirtip.Add("B Satınalma", " and TRCODE  IN(1,6)  ");
            dictsatirtip.Add("C Operasyon Maliyeti", " and TRCODE   IN (-1) ");
           // dictsatirtip.Add("Üretim", " and  TRCODE =13 AND  IOCODE = 1");
            dictsatirtip.Add("D Duruş Giderleri", " and 1=0 "); // TRCODE NOT IN (7,8)
            dictsatirtip.Add("E Envanter Giriş", " and TRCODE IN (50)  AND  IOCODE = 1");
            dictsatirtip.Add("F Envanter Çıkış", " and ((TRCODE IN (14,36,51) AND IOCODE = 4) )"); // TRCODE NOT IN (7,8) Çöp, SARF
            dictsatirtip.Add("G Hammadde Satış", " and (TRCODE IN (7)    ) AND IOCODE =4");//TRCODE IN (7,8)                                                                //dictsatirtip.Add("Ek Maliyet", " and 1=0");
            dictsatirtip.Add("H Çöp", " and (TRCODE IN (514) )  ");//TRCODE IN (7,8)
            dictsatirtip.Add("I Çimlenme Kaybı", " and (TRCODE IN (511) or TRCODE IN (11)  )  ");//TRCODE IN (7,8)

            dictsatirtip.Add("J Satış", " and (TRCODE IN (507)    ) AND IOCODE =4");//TRCODE IN (7,8)
            dictsatirtip.Add("K Paz.ve Satış Gid.", " and 1=0 "); // TRCODE NOT IN (7,8)
            dictsatirtip.Add("L Genel Yönetim", " and 1=0 "); // TRCODE NOT IN (7,8)
            dictsatirtip.Add("L2 Sayım Düzeltmesi", " and TRCODE IN (590) "); // D2: DS stoku 0 olan yarimamulde kalan tutarin kapatilmasi
            //dictsatirtip.Add("Üretime Sarf", "  and (TRCODE IN (512) or TRCODE IN (12)  ) AND IOCODE =4");
            dictsatirtip.Add("M Ds Stok", " and  TRCODE IN (15,515) "); // TRCODE NOT IN (7,8)
           
            decimal dbstok=0;
            decimal Satinalma=0;
            decimal Durus=0;
            decimal Operasyon=0;
            decimal EnvanterGiris=0;
            decimal EnvanterCikis=0;
            decimal HammaddeSatıs = 0;
            decimal Cöp = 0;
            decimal CimlenmeKaybi = 0;
            decimal Satis=0;
            decimal PazarlamaveSatis=0;
            decimal GenelYonetim = 0;
            decimal DsStok = 0;
            decimal SayimDuzeltme = 0;

            var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
            DataTable dtKategori = Command.ReturnDTable(Sqltext.KategoriListe(period["KOD"].ToString()), "Period");
            DataTable dtsonuc = new DataTable();
            DataTable dtsonuc2 = new DataTable();
            if (tabView.SelectedItem == pnlSatinAlma)
            {
                foreach (DataRow drkategori in dtKategori.Rows)
                {
                    dbstok = 0;
                    Satinalma = 0;
                    Durus = 0;
                    Operasyon = 0;
                    EnvanterGiris = 0;
                    EnvanterCikis = 0;
                    Satis = 0;
                    Cöp = 0;
                    HammaddeSatıs = 0;
                    CimlenmeKaybi = 0;
                    PazarlamaveSatis = 0;
                    GenelYonetim = 0;
                    DsStok = 0;
                    SayimDuzeltme = 0;
                    foreach (KeyValuePair<string, string> satirtip in dictsatirtip)
                    {

                        if (satirtip.Key == "D Duruş Giderleri")
                        {
                            dtsonuc2 = (Command.ReturnDTable(Sqltext.DurusGiderleri(period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), drkategori[0].ToString(), satirtip.Key), "Period"));
                            if (dtsonuc2.Rows.Count > 0)
                            {
                                Durus = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                            }
                            dtsonuc.Merge(dtsonuc2, true, MissingSchemaAction.Add);
                        }
                        else if (satirtip.Key == "K Paz.ve Satış Gid.")
                        {
                            dtsonuc2 = (Command.ReturnDTable(Sqltext.PazarlamaveSatis(period["KOD"].ToString(), drkategori[0].ToString(), satirtip.Key, barRadioComboboxVersiyon.EditValue.ToString()), "Period"));
                            if (dtsonuc2.Rows.Count > 0)
                            {
                                PazarlamaveSatis = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                            }
                            dtsonuc.Merge(dtsonuc2, true, MissingSchemaAction.Add);
                        }
                        else if (satirtip.Key == "L Genel Yönetim")
                        {
                            dtsonuc2 = (Command.ReturnDTable(Sqltext.GenelYonetim(period["KOD"].ToString(), drkategori[0].ToString(), satirtip.Key, period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString() ), "Period"));
                            if (dtsonuc2.Rows.Count > 0)
                            {
                                GenelYonetim = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                            }
                            dtsonuc.Merge(dtsonuc2, true, MissingSchemaAction.Add);
                        }
                        else if (satirtip.Key == "H Çöp")
                        {
                            dtsonuc2 = (Command.ReturnDTable(Sqltext.DengeRaporKategori(period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), drkategori[0].ToString(), satirtip.Key, satirtip.Value), "Period"));
                            if (dtsonuc2.Rows.Count > 0)
                            {
                                Cöp = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                            }
                            dtsonuc.Merge(dtsonuc2, true, MissingSchemaAction.Add);
                        }
                        else if (satirtip.Key == "G Hammadde Satış")
                        {
                            dtsonuc2 = (Command.ReturnDTable(Sqltext.DengeRaporKategori(period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), drkategori[0].ToString(), satirtip.Key, satirtip.Value), "Period"));
                            if (dtsonuc2.Rows.Count > 0)
                            {
                                HammaddeSatıs = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                            }
                            dtsonuc.Merge(dtsonuc2, true, MissingSchemaAction.Add);
                        }
                        
                        else if (satirtip.Key == "I Çimlenme Kaybı")
                        {
                            dtsonuc2 = (Command.ReturnDTable(Sqltext.DengeRaporKategori(period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), drkategori[0].ToString(), satirtip.Key, satirtip.Value), "Period"));
                            if (dtsonuc2.Rows.Count > 0)
                            {
                                CimlenmeKaybi = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                            }
                            dtsonuc.Merge(dtsonuc2, true, MissingSchemaAction.Add);
                        }
                        else if (satirtip.Key == "J Satış")
                        {
                            dtsonuc2 = (Command.ReturnDTable(Sqltext.DengeRaporKategori(period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), drkategori[0].ToString(), satirtip.Key, satirtip.Value), "Period"));
                            if (dtsonuc2.Rows.Count > 0)
                            {
                                Satis = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                            }
                            dtsonuc.Merge(dtsonuc2, true, MissingSchemaAction.Add);
                        }
                        //else if (satirtip.Key == "Üretime Sarf")
                        //{
                        //    dtsonuc2 = (Command.ReturnDTable(sqltext.DengeRaporKategori(period["KOD"].ToString(), drkategori[0].ToString(), satirtip.Key, satirtip.Value), "Period"));

                        //    dtsonuc.Merge(dtsonuc2, true, MissingSchemaAction.Add);
                        //}
                        else if (satirtip.Key == "C Operasyon Maliyeti")
                        {
                            dtsonuc2 = Command.ReturnDTable(Sqltext.OperasyonKategoriToplam(period["KOD"].ToString(), satirtip.Value, drkategori[0].ToString(), satirtip.Key, barRadioComboboxVersiyon.EditValue.ToString()), "Period");
                            if (dtsonuc2.Rows.Count > 0)
                            {
                                Operasyon = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                            }
                            dtsonuc.Merge(dtsonuc2, true, MissingSchemaAction.Add);
                        }
                        else
                        {
                            dtsonuc2 = Command.ReturnDTable(Sqltext.KategoriToplam(period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), satirtip.Value, drkategori[0].ToString(), satirtip.Key), "Period");
                            if (dtsonuc2.Rows.Count > 0)
                            {
                                if (satirtip.Key == "A Db Stok")
                                {
                                    dbstok = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                                }
                                else if (satirtip.Key == "B Satınalma")
                                {
                                    Satinalma = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                                }

                                else if (satirtip.Key == "C Operasyon Maliyeti")
                                {
                                    Operasyon = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                                }
                                else if (satirtip.Key == "E Envanter Giriş")
                                {
                                    EnvanterGiris = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                                }

                                else if (satirtip.Key == "F Envanter Çıkış")
                                {
                                    EnvanterCikis = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                                }

                                else if (satirtip.Key == "K Paz.ve Satış Gid.")
                                {
                                    PazarlamaveSatis = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                                }

                                else if (satirtip.Key == "L Genel Yönetim")
                                {
                                    GenelYonetim = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                                }

                                else if (satirtip.Key == "L2 Sayım Düzeltmesi")
                                {
                                    SayimDuzeltme = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                                }

                                else if (satirtip.Key == "M Ds Stok")
                                {
                                    DsStok = Convert.ToDecimal(dtsonuc2.Rows[0]["TUTAR"]);
                                }
                            }

                            dtsonuc.Merge(dtsonuc2, true, MissingSchemaAction.Add);
                        }
                        //gridControlHeader.Columns.Add(column);

                    }

                    DataRow dr = dtsonuc.NewRow();
                    dr["KATEGORI"] = drkategori[0].ToString();
                    dr["SATIRTIPI"] = "N Fark";
                    dr["TUTAR"] = dbstok + Satinalma + Operasyon + Durus + EnvanterGiris + EnvanterCikis + Cöp+CimlenmeKaybi + HammaddeSatıs + Satis + PazarlamaveSatis + GenelYonetim + SayimDuzeltme - DsStok;
                    dtsonuc.Rows.Add(dr); 
                }
                pivotControlHeader.DataSource = dtsonuc;
            }
            DataTable dtSonucDetay = new DataTable();
            DataTable dtSonucDetay2 = new DataTable();
            if (tabView.SelectedItem== pnlTutarDengeDetay)
            {
                //foreach (DataRow drkategori in dtKategori.Rows)
                //{
                    dtSonucDetay2 = (Command.ReturnDTable(Sqltext.KATEGORIDETAYTUTARDENGE(period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), "D010"), "Period"));
                    if (dtSonucDetay.Rows.Count > 0)
                    {
                       
                    }
                    dtSonucDetay.Merge(dtSonucDetay2, true, MissingSchemaAction.Add);
                  
                //}
                gridControlHeader.ItemsSource = dtSonucDetay;
              
            }
           
                
           //DataTable dtFark =dtsonuc.AsEnumerable().CopyToDataTable();


            // for(int i=0;i<dtsonuc.Rows.Count;i++)
            // {
            //     DataRow dr = dtsonuc.NewRow();
            //     dr["KATEGORI"]  = dtsonuc.Rows[i]["KATEGORI"].ToString();
            //     dr["SATIRTIPI"] = "12 Fark";
            //     dr["TUTAR"]     = dtsonuc;
            //     dtsonuc.Rows.Add(dr);

            // }

           
            //pivotControlHeader.RetrieveFields();
            
            // TRCODE NOT IN (12,7,8)  AND TRCODE < 500 and IOCODE = 4 
       
             
             
                 
             //   gridControlHeader.ItemsSource = Command.ReturnDTable(sqltext.DonemIciSarflar("", Convert.ToInt32(barRadioComboboxPeriod.EditValue)), "Sorgu");
         
          
        }

        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {
            SorguDoldur();
        }
        private void PeriodDoldur()
        {
            dtPeriod = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            radioComboboxPeriod.ItemsSource = Command.ReturnDTable(Sqltext.PeriodListe(""), "Period");
            radioComboboxPeriod.DisplayMember = "KOD";
            radioComboboxPeriod.ValueMember   = "LOGICALREF";
 
        }

        private void radioComboboxIslem_EditValueChanged(object sender, RoutedEventArgs e)
        {
            period = dtPeriod.AsEnumerable().Where(p => p["LOGICALREF"].ToString() == barRadioComboboxPeriod.EditValue.ToString()).FirstOrDefault()["KOD"].ToString();
            //SorguDoldur();       
        }

        private void tabView_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
           
        }

        private void tableViewHeader_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
            DataTable dtsonuc = new DataTable();
            if(tableViewHeader.FocusedRowHandle>-1)
            {
                object kategorikodu = null;
                object urunkodu = null;
                
                urunkodu = gridControlHeader.GetFocusedRowCellValue("ITEMCODE");
                kategorikodu = gridControlHeader.GetFocusedRowCellValue("KATEGORIKODU");
                if(urunkodu!=null && urunkodu!=DBNull.Value)
                {
                    if (tabView.SelectedItem == pnlTutarDengeDetay)
                    {
                        gridControlDetail.ItemsSource = (Command.ReturnDTable(Sqltext.URUNDETAYTUTARDENGE(period["KOD"].ToString(), barRadioComboboxVersiyon.EditValue.ToString(), kategorikodu.ToString(), urunkodu.ToString()), "Period")); ;
                        gridControlDetail.ExpandAllGroups();
                    } 
                }
               
            }
            
        }
    }
}
