using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;

namespace Maliyet.Raporlar
{
    public partial class UniteGiderKalemDagilim : XtraReport
    {
        public UniteGiderKalemDagilim()
        {
            InitializeComponent();
        }

        private void xrPivotGrid1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            xrPivotGrid1.DataSource = Command.ReturnDTable(Sqltext.UniteKategoriToplam( " and [Kaynak Ünite Kodu] ='"+xrLabelUniteKodu.Text+"'" , 1  ),"vML_"+Sqltext.firmno+"_UNITEKATEGORITOPLAM");
            xrPivotGrid1.DataMember = "vML_"+Sqltext.firmno+"_UNITEKATEGORITOPLAM";
        }

        private void xrPivotGrid2_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            xrPivotGrid2.DataSource = Command.ReturnDTable(Sqltext.UniteKategoriToplam("", 1), "vML_"+Sqltext.firmno+"_UNITEKATEGORITOPLAM");
            xrPivotGrid2.DataMember = "vML_"+Sqltext.firmno+"_UNITEKATEGORITOPLAM";
        }

    }
}
