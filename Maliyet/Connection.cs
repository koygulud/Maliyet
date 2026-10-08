using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Maliyet
{
    class Connection
    {
        // public static string ConnectionString1 = ConfigurationSettings.AppSettings["dbc"];
        //public static string ConnectionString = "Data Source=.;Initial Catalog="+Sqltext.logodatabase+";User ID=sa; password=1;   connect Timeout = 0;";
        // public static string ConnectionString = "Data Source=.;Initial Catalog=MALIYET;User ID=sa;    password=1;    connect Timeout = 1000;  ";
        // Sunucu ve kimlik bilgisi Maliyet.exe.config icindeki "MaliyetBaglanti" kaydindan okunur.
        // Boylece her makine (gelistirme / canli) kendi config dosyasiyla calisir; derleme oncesi
        // satir yorumlamaya gerek kalmaz. Kayit yoksa eski gelistirme varsayilani kullanilir.
        // Veritabani adi ve baglanti zaman asimi her durumda ayni kalir.
        public static string ConnectionString = BaglantiOlustur();

        private static string BaglantiOlustur()
        {
            ConnectionStringSettings ayar = ConfigurationManager.ConnectionStrings["MaliyetBaglanti"];
            string kaynak = (ayar != null && !String.IsNullOrWhiteSpace(ayar.ConnectionString))
                ? ayar.ConnectionString
                : "Data Source=.;User ID=sa; password=1;";
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(kaynak);
            builder.InitialCatalog = Sqltext.maliyetdatabase;
            builder.ConnectTimeout = 0;
            return builder.ConnectionString;
        }
        //public static string ConnectionString = "Data Source=FILE;Initial Catalog=" + Sqltext.maliyetdatabase + ";User ID=sa;connect Timeout = 0;";
        public static SqlConnection sqlcon;
        public static void Connect()
        {
            if (ConnectionString != null)
            {
                sqlcon = new SqlConnection(ConnectionString);
            }
        }

        static Connection()
        {

        }

        public static void Open()
        {
            try
            {
                if (sqlcon.State == ConnectionState.Closed)
                    sqlcon.Open();
                else
                    sqlcon.Close();
            }
            catch (Exception ex)
            {


            } 
        }
        public static void Close()
        {
            if (sqlcon.State == ConnectionState.Open)
                sqlcon.Close();
            else
                sqlcon.Open();
        }


    }
}
