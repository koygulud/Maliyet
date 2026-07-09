using DevExpress.Xpf.Core;
using DevExpress.Xpf.Editors;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows;

namespace Maliyet.Islemler
{
    /// <summary>
    /// Interaction logic for frmSeedActDialog.xaml
    /// </summary>
    public partial class frmEkimHareketDetay : DXWindow
    {
        bool init = false;
        public bool isgraftentry = false;
        public string planno = ""; 
        public int actline = 0;
        DataTable plannoList = new DataTable();


        Stack<int> stackseedactref = new Stack<int>();
        public frmEkimHareketDetay(int itemref, string branch, DateTime date1,DateTime date2 ,string trcodefilter="")
        {

            InitializeComponent();
          
            dateEditAct1.EditValue = date1;
            dateEditAct2.EditValue = date2;
            string branchfilter = "";
            string emcenterfilter = "";
            if (branch=="-1")
            {
                emcenterfilter = " and SEEDACT.EMCENTERREF IS NULL";
            }
            else
            {
                branchfilter = " and SEEDPLAN.BRANCH = " + branch + "";
            }
            plannoList = Command.ReturnDTable(Sqltext.Planno_Liste("FITAP_H", "GOLDSON", Sqltext.firmno, trcodefilter + " and   SEEDACT.PLANNO IN (SELECT PLNNO FROM FITAP_H.DBO.FT_" +Sqltext.firmno+"_SEEDPLAN SEEDPLAN WHERE SEEDPLAN.ITEMREF = "+itemref+ " "  + branchfilter+ " ) AND SEEDACT.ACTDATE BETWEEN '"+date1.Date.ToString("yyyy-MM-dd")+ "' and '" + date2.Date.ToString("yyyy-MM-dd") + "' "+ emcenterfilter + ""), "");

         
            if (plannoList.Rows.Count == 0)
            {
                txtPlanno.Items.Add(0);
                txtPlanno.SelectedIndex = 0;

            }
            else
            {
                foreach (DataRow dractline in plannoList.Rows)
                {
                    txtPlanno.Items.Add(Convert.ToInt32(dractline[0]));
                }
                
                txtPlanno.SelectedText = actline.ToString();
                txtPlanno.Text = actline.ToString();
            }

        }


        private void ffillseedactline()
        {


            if (documentGroupHeader.SelectedItem == paneDocumentDetail)
            {
                
                lblDate.Visibility = Visibility.Hidden;
                stackseedactref.Clear();
                DataTable dtacts = new DataTable();

                GridSEEDACT.ItemsSource = null;
                if (isgraftentry)
                {
                    dtacts = Command.ReturnDTable(Sqltext.AsiGiris_Hareket("FITAP_H", "GOLDSON", Sqltext.firmno, planno), "");

                }
                else
                {
                    dtacts = Command.ReturnDTable(Sqltext.Planno_Actline_Hareket("FITAP_H", "GOLDSON", Sqltext.firmno, " and   SEEDACT.PLANNO=" + planno + " and ACTLINE IN(" + actline + ") "), "");

                }

                foreach (DataRow dract in dtacts.Rows)
                {
                    stackseedactref.Push(Convert.ToInt32(dract["SEEDACTREF"]));
                }
                GridSEEDACT.ItemsSource = dtacts.DefaultView;
                tableViewSEEDACT.BestFitColumns();
            }
             


        }
    
        private void Window_Loaded_1(object sender, RoutedEventArgs e)
        {
            if (!init)
            {
                txtPlanno.Text = planno; 
               // ffillseedactline();
                init = true;
            }

        }

        
        private void MenuItemEkimDelete_Click(object sender, RoutedEventArgs e)
        {
          
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (txtPlanno.Text != "" && txtActline.Text != "")
            {
                planno = txtPlanno.Text;
                actline = Convert.ToInt32( txtActline.Text);
                ffillseedactline();  
            }

        }

        private void tableViewSEEDACT_CellValueChanged(object sender, DevExpress.Xpf.Grid.CellValueChangedEventArgs e)
        {
            string guid = GridSEEDACT.GetFocusedRowCellValue("GUID").ToString();
            string strupdatefield = "";
            if (e.Column.FieldName == "MIKTAR")
            {
                strupdatefield = "ACTAMOUNT";
            }
            if (e.Column.FieldName == "VIOLMIKTAR")
            {
                strupdatefield = "VIOLMIKTAR";
            }
            if (e.Column.FieldName == "ACTDATE")
            {
                strupdatefield = "ACTDATE";
            }
            if (strupdatefield == "ACTAMOUNT")
            {
                SqlCommand cmdUpdatePalet = new SqlCommand();
                cmdUpdatePalet.CommandText = "UPDATE     FITAP_H.dbo.[FT_"+Sqltext.firmno+"_SEEDACT] SET  MANUALUPDATE = 1  where GUID =@param2 ";
                cmdUpdatePalet.Parameters.AddWithValue("@param1", e.Value);
                cmdUpdatePalet.Parameters.AddWithValue("@param2", guid);
                Command.CommandQuery(cmdUpdatePalet);

                cmdUpdatePalet = new SqlCommand();
                cmdUpdatePalet.CommandText = "UPDATE     FITAP_H.dbo.[FT_" + Sqltext.firmno + "_SEEDACT] SET  " + strupdatefield + " =  CASE WHEN IOCODE IN(1,2) THEN @param1 ELSE @param1 * -1 end where GUID =@param2 ";
                cmdUpdatePalet.Parameters.AddWithValue("@param1", e.Value);
                cmdUpdatePalet.Parameters.AddWithValue("@param2", guid);
                Command.CommandQuery(cmdUpdatePalet);
            }
            else if (strupdatefield == "VIOLMIKTAR")
            {

                SqlCommand cmdUpdatePalet = new SqlCommand();
                cmdUpdatePalet.CommandText = "UPDATE     FITAP_H.dbo.[FT_" + Sqltext.firmno + "_SEEDACT] SET  " + strupdatefield + " =  CASE WHEN IOCODE IN(1,2) THEN @param1 ELSE @param1 * -1 end where GUID =@param2 ";
                cmdUpdatePalet.Parameters.AddWithValue("@param1", e.Value);
                cmdUpdatePalet.Parameters.AddWithValue("@param2", guid);
                Command.CommandQuery(cmdUpdatePalet);
            }
            else
            {
                SqlCommand cmdUpdatePalet = new SqlCommand();
                cmdUpdatePalet.CommandText = "UPDATE     FITAP_H.dbo.[FT_" + Sqltext.firmno + "_SEEDACT] SET " + strupdatefield + " =   @param1  where GUID =@param2 ";
                cmdUpdatePalet.Parameters.AddWithValue("@param1", e.Value);
                cmdUpdatePalet.Parameters.AddWithValue("@param2", guid);
                Command.CommandQuery(cmdUpdatePalet);

            }
            ffillseedactline();
        }

        private void LayoutGroup_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
        }

        private void documentGroupHeader_SelectedItemChanged(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {

        }

        private void MenuItem_Move(object sender, RoutedEventArgs e)
        {
            
        }

      
        private void documentGroupHeader_SelectedItemChanged_1(object sender, DevExpress.Xpf.Docking.Base.SelectedItemChangedEventArgs e)
        {
             
            
        }

        private void txtPlanno_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
          
        }
          

        private void txtPlanno_SelectedIndexChanged(object sender, RoutedEventArgs e)
        {


            if (!isgraftentry&& txtPlanno.Text!="")
            {
                try
                {
                    DataTable dtactlineliste = Command.ReturnDTable(Sqltext.Actline_Liste("", "", Sqltext.firmno, " and SEEDACT.PLANNO=" + txtPlanno.Text + ""), "");
                    txtActline.Items.Clear();
                    if (dtactlineliste.Rows.Count == 0)
                    {
                        txtActline.Items.Add(1);
                        txtActline.SelectedIndex = 0;

                    }
                    else
                    {
                        foreach (DataRow dractline in dtactlineliste.Rows)
                        {
                            txtActline.Items.Add(Convert.ToInt32(dractline[0]));
                        }
                        if (actline == 0)
                        {
                            actline = Convert.ToInt32(dtactlineliste.Rows[0][0]);
                        }
                        txtActline.SelectedText = actline.ToString();
                        txtActline.Text = actline.ToString();
                    }

                    if (txtActline.Items.Count > 1)
                    {
                        string txtAllLines = "";
                        foreach (string text in txtActline.Items)
                        {
                            txtAllLines = txtAllLines + text + ",";
                        }
                        txtAllLines.Remove(txtAllLines.Count() - 1);
                        txtActline.Items.Add(txtAllLines);
                        txtActline.SelectedIndex = txtActline.Items.Count - 1;
                    }
                }
              
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }


        }
    }
}
