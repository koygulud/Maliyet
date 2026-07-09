using System;
using System.Collections.Generic;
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
        public static string ConnectionString = "Data Source=.;Initial Catalog=" + Sqltext.maliyetdatabase + ";User ID=sa; password=1; connect Timeout = 0;";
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
