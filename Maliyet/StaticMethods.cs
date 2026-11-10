using DevExpress.CodeParser;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Maliyet
{
    public class StaticMethods
    {
        public static void AnacUstBaglanti(string period, string version)
        {
            string query =
            "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + version + "_STCOMPLN_" + period + "', 'U') IS NOT NULL DROP TABLE[ML_"+Sqltext.firmno+"_" + version + "_STCOMPLN_" + period + "] \r\n" +
            "CREATE TABLE[dbo].[ML_"+Sqltext.firmno+"_" + version + "_STCOMPLN_" + period + "]  \r\n" +
            "(  \r\n" +
            "[LOGICALREF][int] IDENTITY(1,1) NOT NULL,   \r\n" +
            "[MAINCREF] [int] NOT NULL,   \r\n" +
            "[LINENO_] [smallint]  \r\n" +
            "NOT NULL,  \r\n" +
            "[STCREF] [int] NOT NULL  \r\n" +
            ") ON[PRIMARY]  \r\n" +
            ";WITH TEMP AS(  \r\n" +
            "SELECT ITEMREF, LINENO_, ORFLINEREF FROM FITAP_H.DBO.FT_"+Sqltext.firmno+"_SEEDPLAN IC WHERE IC.ORFLINEREF IN  \r\n" +
            "(  \r\n" +
            "SELECT ORFLINEREF FROM FITAP_H.DBO.FT_"+Sqltext.firmno+"_SEEDPLAN WHERE PLNNO IN  \r\n" +
            "(  \r\n" +
            "SELECT SEEDACT.PLANNO FROM FITAP_H.DBO.FT_"+Sqltext.firmno+"_SEEDACT SEEDACT WHERE SEEDACT.TRCODE = 10 AND SEEDACT.IOCODE = 1 AND SEEDACT.PLANNO IN  \r\n" +
            "(   \r\n" +
            "SELECT IC2.PLNNO FROM FITAP_H.DBO.FT_"+Sqltext.firmno+"_SEEDPLAN IC2  \r\n" +
            ") AND SEEDACT.ACTDATE  BETWEEN  \r\n" +
            "(SELECT TARIH1 FROM  MALIYET.DBO.ML_"+Sqltext.firmno+"_PERIOD WHERE KOD = '" + period + "') and(SELECT TARIH2 FROM MALIYET.DBO.ML_"+Sqltext.firmno+"_PERIOD WHERE KOD = '" + period + "')  \r\n" +
            ")  \r\n" +
            ")  )   \r\n" +
            "INSERT INTO[dbo].[ML_"+Sqltext.firmno+"_" + version + "_STCOMPLN_" + period + "]  \r\n" +
            "(MAINCREF, STCREF, LINENO_)  \r\n" +
            "SELECT DISTINCT (SELECT IC.ITEMREF FROM TEMP IC WHERE IC.LINENO_ = 1 AND IC.ORFLINEREF = DIS.ORFLINEREF) AS MAINCREF, ITEMREF AS STCREF, CASE   LINENO_ WHEN 2 THEN 1 WHEN 3 THEN 2 END AS LINENO_  \r\n" +
            "FROM TEMP DIS WHERE LINENO_ IN(2,3)  \r\n";



            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = query;
            Command.CommandQuery(cmdInsert);
            //Logging.WriteToLog("TEST");

            query = "INSERT INTO  MALIYET.DBO.[ML_"+Sqltext.firmno+"_" + version + "_STCOMPLN_" + period + "] \r\n" +
           "(MAINCREF, LINENO_, STCREF) \r\n" +
           "SELECT MAINCREF, LINENO_, STCREF FROM FITAP_H.dbo.FT_"+Sqltext.firmno+"_STCOMPLN WHERE STCREF IN \r\n" +
           "( \r\n" +
           "SELECT DISTINCT ITEMREF FROM FITAP_H..FT_"+Sqltext.firmno+"_SEEDPLAN WHERE PLNNO IN \r\n" +
           "( \r\n" +
           "SELECT SEEDACT.PLANNO FROM FITAP_H..FT_"+Sqltext.firmno+"_SEEDACT SEEDACT WHERE SEEDACT.TRCODE = 9 AND SEEDACT.IOCODE = 1 AND SEEDACT.PLANNO IN \r\n" +
           "( \r\n" +
           "SELECT IC2.PLNNO FROM FITAP_H..FT_"+Sqltext.firmno+"_SEEDPLAN IC2 WHERE IC2.LINENO_ = 1 \r\n" +
           ") AND SEEDACT.ACTDATE BETWEEN \r\n" +
           "(SELECT TARIH1 FROM MALIYET.DBO.ML_"+Sqltext.firmno+"_PERIOD WHERE KOD = '" + period + "') and(SELECT TARIH2 FROM  MALIYET.DBO.ML_"+Sqltext.firmno+"_PERIOD WHERE KOD = '" + period + "') \r\n" +
           ") and ITEMREF NOT IN \r\n" +
           "( \r\n" +
           "SELECT STCREF FROM MALIYET.DBO.[ML_"+Sqltext.firmno+"_" + version + "_STCOMPLN_" + period + "] \r\n" +
           ") \r\n" +
           ") \r\n";

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = query;
            Command.CommandQuery(cmdInsert);


            query = "INSERT INTO  MALIYET.DBO.[ML_"+Sqltext.firmno+"_" + version + "_STCOMPLN_" + period + "] \r\n" +
            "(MAINCREF, LINENO_, STCREF) \r\n" +
            "SELECT MAINCREF, LINENO_, STCREF FROM FITAP_H.dbo.FT_"+Sqltext.firmno+"_STCOMPLN WHERE MAINCREF IN \r\n" +
            "( \r\n" +
            "SELECT DISTINCT ITEMREF FROM FITAP_H..FT_"+Sqltext.firmno+"_SEEDPLAN WHERE PLNNO IN \r\n" +
            "( \r\n" +
            "SELECT SEEDACT.PLANNO FROM FITAP_H..FT_"+Sqltext.firmno+"_SEEDACT SEEDACT WHERE SEEDACT.TRCODE = 10 AND SEEDACT.IOCODE = 1 AND SEEDACT.PLANNO IN \r\n" +
            "( \r\n" +
            "SELECT IC2.PLNNO FROM FITAP_H..FT_"+Sqltext.firmno+"_SEEDPLAN IC2 WHERE IC2.LINENO_ = 1 and ORFLINEREF NOT IN (SELECT IC3.ORFLINEREF FROM FITAP_H..FT_"+Sqltext.firmno+"_SEEDPLAN IC3 WHERE IC3.LINENO_> 1)) \r\n" +

            "AND SEEDACT.ACTDATE BETWEEN \r\n" +
            "(SELECT TARIH1 FROM MALIYET.DBO.ML_"+Sqltext.firmno+"_PERIOD WHERE KOD = '" + period + "') and(SELECT TARIH2 FROM  MALIYET.DBO.ML_"+Sqltext.firmno+"_PERIOD WHERE KOD = '" + period + "') \r\n" +
            ")  AND ORFLINEREF NOT IN( \r\n" +

            "SELECT IC3.ORFLINEREF FROM FITAP_H..FT_"+Sqltext.firmno+"_SEEDPLAN IC3 WHERE IC3.LINENO_> 1 \r\n" +
            ") \r\n" +

            ") \r\n";



            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = query;
            Command.CommandQuery(cmdInsert);

            query = "WITH CTE AS \r\n" +
            "( \r\n" +
            "SELECT *, ROW_NUMBER() OVER(PARTITION BY MAINCREF, LINENO_, STCREF ORDER BY  MAINCREF, LINENO_, STCREF) AS RN \r\n" +
            "FROM MALIYET.DBO.[ML_"+Sqltext.firmno+"_" + version + "_STCOMPLN_" + period + "] \r\n" +
            ") \r\n" +

            "DELETE FROM CTE WHERE RN <> 1 \r\n";


            //sadece temmuz-ekim ayı için düzeltme. 05.11.2021



            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = query;
            Command.CommandQuery(cmdInsert);

            query = "UPDATE DIS SET STCREF = ISNULL((SELECT  REF_171 FROM MALIYET.DBO.ITEM_FIX_210_171 FIX WHERE DIS.STCREF = FIX.REF_210), STCREF) FROM MALIYET.DBO.[ML_" + Sqltext.firmno + "_" + version + "_STCOMPLN_" + period + "] DIS \r\n" +
                    "DELETE FROM  MALIYET.DBO.[ML_" + Sqltext.firmno + "_" + version + "_STCOMPLN_" + period + "] WHERE LOGICALREF IN \r\n" +
                    "( \r\n" +
                    "SELECT MAX(LOGICALREF) AS LOGICALREF   FROM MALIYET.DBO.[ML_" + Sqltext.firmno + "_" + version + "_STCOMPLN_" + period + "] GROUP BY MAINCREF, LINENO_ HAVING COUNT(STCREF) > 1 \r\n" +
                    ") \r\n";


            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = query;
            Command.CommandQuery(cmdInsert);



        }



        public static string geciciyarimamultabloolustur(DataRow period, string versiyon,string eskidonem)
        {
            string strError = "";

            SqlCommand cmdInsert = new SqlCommand();
            SqlCommand cmdDelete = new SqlCommand();
            cmdDelete.CommandText = "IF OBJECT_ID('tFT_"+Sqltext.firmno+"_" + versiyon + "_ACT_BY_DATE_MALIYET_" + period["KOD"].ToString() + "', 'IF') IS NOT NULL DROP FUNCTION DBO.[tFT_"+Sqltext.firmno+"_" + versiyon + "_ACT_BY_DATE_MALIYET_" + period["KOD"].ToString() + "]";

            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch (Exception EX)
            {
                Logging.WriteToLog(EX.Message);
            }

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = Sqltext.ACT_BY_DATE_MALIYET_OLUSTUR(""+Sqltext.firmno+"", period["KOD"].ToString(), eskidonem, versiyon);

            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                Logging.WriteToLog(EX.Message);
            }

            cmdInsert = new SqlCommand();
            cmdDelete.CommandText = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch (Exception EX)
            {
                Logging.WriteToLog(EX.Message);
            }
            cmdInsert.CommandText = Sqltext.YariMamulDonemBasi(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon);
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                Logging.WriteToLog(EX.Message);
            }

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "EXEC [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_" + period["KOD"].ToString() + "]";

            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                Logging.WriteToLog(EX.Message);
            }
            if (versiyon == "01")
            {

                cmdDelete.CommandText = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_GERCEKLESEN_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_GERCEKLESEN_" + period["KOD"].ToString() + "]";
                try
                {
                    Command.CommandQuery(cmdDelete);
                }
                catch (Exception EX)
                {
                    Logging.WriteToLog(EX.Message);
                }

                cmdInsert = new SqlCommand();
                cmdInsert.CommandText = Sqltext.YARIMAMULDONEMBASI_GERCEKLESEN(""+Sqltext.firmno+"", period["KOD"].ToString(), eskidonem, versiyon);
                Command.CommandQuery(cmdInsert);

                cmdInsert = new SqlCommand();
                cmdInsert.CommandText = "EXEC [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_GERCEKLESEN_" + period["KOD"].ToString() + "]";
                Command.CommandQuery(cmdInsert);
            }

            else if (versiyon == "02")
            {
                cmdDelete.CommandText = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_PLANLANAN_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_PLANLANAN_" + period["KOD"].ToString() + "]";
                try
                {
                    Command.CommandQuery(cmdDelete);
                }
                catch (Exception EX)
                {
                    Logging.WriteToLog(EX.Message);
                }

                cmdInsert.CommandText = Sqltext.YARIMAMULDONEMBASI_PLANLANAN(""+Sqltext.firmno+"", period["KOD"].ToString(), eskidonem, versiyon);
                try
                {
                    Command.CommandQuery(cmdInsert);
                }
                catch (Exception EX)
                {
                    strError = strError + EX.Message + Environment.NewLine;
                }
                cmdInsert = new SqlCommand();
                cmdInsert.CommandText = "EXEC [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_PLANLANAN_" + period["KOD"].ToString() + "]";
                try
                {
                    Command.CommandQuery(cmdInsert);
                }
                catch (Exception EX)
                {
                    Logging.WriteToLog(EX.Message);
                }
            }
            else if (versiyon == "03")
            {
                cmdDelete.CommandText = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_SAYIM_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_SAYIM_" + period["KOD"].ToString() + "]";
                try
                {
                    Command.CommandQuery(cmdDelete);
                }
                catch (Exception EX)
                {
                    Logging.WriteToLog(EX.Message);
                }

                SqlCommand cmdInsert1 = new SqlCommand();
                cmdInsert1.CommandText = Sqltext.SayımNo(period["KOD"].ToString());
                string sayimNO = Command.ExecuteScalarObject(cmdInsert1).ToString();
                cmdInsert.CommandText = Sqltext.YARIMAMULDONEMBASI_SAYIM(""+Sqltext.firmno+"", period["KOD"].ToString(), eskidonem, versiyon, sayimNO);

                try
                {
                    Command.CommandQuery(cmdInsert);
                }
                catch (Exception EX)
                {
                    Logging.WriteToLog(EX.Message);
                }

                cmdInsert = new SqlCommand();
                cmdInsert.CommandText = "EXEC [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULDONEMBASI_SAYIM_" + period["KOD"].ToString() + "]";

                try
                {
                    Command.CommandQuery(cmdInsert);
                }
                catch (Exception EX)
                {
                    Logging.WriteToLog(EX.Message);
                }
            }


            cmdDelete = new SqlCommand();
            cmdDelete.CommandText = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULKATSAYIOLUSTUR_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULKATSAYIOLUSTUR_" + period["KOD"].ToString() + "]";

            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch (Exception EX)
            {
                Logging.WriteToLog(EX.Message);
            }

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = Sqltext.YARIMAMULKATSAYIOLUSTUR(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon);
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                Logging.WriteToLog(EX.Message);
            }

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "EXEC [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMULKATSAYIOLUSTUR_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                Logging.WriteToLog(EX.Message);
            }

            return strError;
        }
            public static void CreateEnumTable(string period)
            {
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.CommandText = "IF OBJECT_ID('AYSONU_" + period + "', 'U') IS NOT NULL DROP TABLE [AYSONU_" + period + "] \r\n";

                Command.CommandQuery(cmdInsert);

                cmdInsert = new SqlCommand();
                cmdInsert.CommandText = "   CREATE TABLE [dbo].[AYSONU_" + period + "]( \r\n" +
                "	[Tesis] [nvarchar](255) NULL, \r\n" +
                "	[Sera] [nvarchar](255) NULL, \r\n" +
                "	[Masa] [nvarchar](255) NULL, \r\n" +
                "	[Ekim No] [float] NULL, \r\n" +
                "	[Sip# No] [nvarchar](255) NULL, \r\n" +
                "	[Bayi] [nvarchar](255) NULL, \r\n" +
                "	[Fide] [nvarchar](255) NULL, \r\n" +
                "	[Çeşit] [nvarchar](255) NULL, \r\n" +
                "	[Viol] [nvarchar](255) NULL, \r\n" +
                "	[T] [nvarchar](255) NULL, \r\n" +
                "	[Teslim Tar#] [datetime] NULL, \r\n" +
                "	[Sip Miktar] [float] NULL, \r\n" +
                "	[Fide Miktarı] [float] NULL, \r\n" +
                "	[Sayım] [float] NULL \r\n" +
                ") ON [PRIMARY] \r\n" +
                " \r\n";

                Command.CommandQuery(cmdInsert);

             

        }

        public static void CreateUniteVeriTable(string period)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "IF OBJECT_ID('UNITE_VERI_" + period + "', 'U') IS NOT NULL DROP TABLE [UNITE_VERI_" + period + "] \r\n";

            Command.CommandQuery(cmdInsert);

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =
            "CREATE TABLE [dbo].[UNITE_VERI_" + period + "]( \r\n " +
            "	[Ünite Kodu] [nvarchar](255) NULL, \r\n " +
            "	[Hedef Ünite Kodu] [nvarchar](255) NULL, \r\n " +
            "	[Hizmet Miktar] [float] NULL, \r\n " +
            "	[Toplam Hizmet Miktar] [float] NULL, \r\n " +
            "	[Toplam Kontrol] [float] NULL, \r\n " +
            "	[ünite kendine dağıtıyor mu Kontrol] [nvarchar](255) NULL \r\n " +
            ") ON [PRIMARY] \r\n ";


            Command.CommandQuery(cmdInsert);



        }

        public static void CreateDSTable(string period)
        {
                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.CommandText = "IF OBJECT_ID('YARIMAMUL_DS_" + period + "', 'U') IS NOT NULL DROP TABLE [YARIMAMUL_DS_" + period + "] \r\n"; 
                Command.CommandQuery(cmdInsert); 
                cmdInsert = new SqlCommand();
                cmdInsert.CommandText =
                "    CREATE TABLE[dbo].[YARIMAMUL_DS_" + period + "] \r\n " +
                "   ( \r\n " +
                "   [DÖNEM][nvarchar](255) NULL, \r\n " +
                "	[SAFHA] [nvarchar] (255) NULL, \r\n " +
                "	[Ünite Kodu] [nvarchar] (255) NULL, \r\n " +
                "	[ÜRÜN ADI] [nvarchar] (255) NULL, \r\n " +
                "	[Kategori] [nvarchar] (255) NULL, \r\n " +
                "	[ÜRÜN KODU] [nvarchar] (255) NULL, \r\n " +
                "	[TOHUM] [nvarchar] (255) NULL, \r\n " +
                "	[FİDETİP] [nvarchar] (255) NULL, \r\n " +
                "	[ÜRÜN GRUBU] [nvarchar] (255) NULL, \r\n " +
                "	[LOTNO] [nvarchar] (255) NULL, \r\n " +
                "	[EKIMNO] [float] NULL, \r\n " +
                "	[İŞYERİ] [nvarchar] (255) NULL, \r\n " +
                "	[DONEMSONUMIKTAR] [float] NULL, \r\n " +
                "	[DONEMSONUTUTAR] [float] NULL, \r\n " +
                "	[DONEMSONUBIRIMMALIYET] [float] NULL \r\n " +
                "   ) ON[PRIMARY] \r\n ";
            Command.CommandQuery(cmdInsert);
        }

        public static void CreateMalzemeDSTable(string period)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "IF OBJECT_ID('MALZEME_DS_" + period + "', 'U') IS NOT NULL DROP TABLE [MALZEME_DS_" + period + "] \r\n";
            Command.CommandQuery(cmdInsert);
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =
            "    CREATE TABLE[dbo].[MALZEME_DS_" + period + "] \r\n " +
            "   ( \r\n " +
            "   [Malzeme Kodu][nvarchar](255) NULL, \r\n " +
            "	[Malzeme Açıklaması] [nvarchar] (255) NULL, \r\n " +
            "	[Ambar Maliyet Grubu] [nvarchar] (255) NULL, \r\n " + 
            "	[Envanter Miktarı] [float] NULL, \r\n " + 
            "	[Birim] [nvarchar] (255) NULL, \r\n " +
            "	[Ortalama Değer] [float] NULL, \r\n " +
            "	[Envanter Tutarı] [float] NULL \r\n " + 
            "   ) ON[PRIMARY] \r\n ";
            Command.CommandQuery(cmdInsert);
        }




        public static int InsertDataTabletoSql(DataTable masterTable, string period)
        {

     

            string insertqueryprefix = "";
            string insertquerysuffix = "";
            int masterref = 0;
            foreach (DataRow targetRow in masterTable.Rows)
            {
                insertqueryprefix = "INSERT INTO [" + masterTable.TableName + "] (";
                insertquerysuffix = "VALUES ( ";
                List<SqlParameter> parameterList = new List<SqlParameter>();
                foreach (DataColumn colDemand in targetRow.Table.Columns)
                {
                    if (targetRow[colDemand.ColumnName] == null || targetRow[colDemand.ColumnName] == DBNull.Value)
                    {
                        continue;
                    }
                    insertqueryprefix = insertqueryprefix + "[" + colDemand.ColumnName.Trim() + "]" + ",";
                    insertquerysuffix = insertquerysuffix + "@" + colDemand.ColumnName.Replace(" ", "") + ",";
                    parameterList.Add(new SqlParameter("@" + colDemand.ColumnName.Replace(" ", ""), targetRow[colDemand.ColumnName]));
                }
                insertqueryprefix = insertqueryprefix.Remove(insertqueryprefix.Count() - 1, 1) + ")";
                insertquerysuffix = insertquerysuffix.Remove(insertquerysuffix.Count() - 1, 1) + ") ;SELECT SCOPE_IDENTITY()";
                string query = insertqueryprefix + insertquerysuffix;
                SqlCommand insertCommand = new SqlCommand(query);
                insertCommand.Parameters.AddRange(parameterList.ToArray());

                Command.CommandQuery(insertCommand);


            }

            return masterref;
        }

        public static void InsertYARIMAMULDSProc(string period)
        {


            string query = "";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('YARIMAMUL_DS_YEDEK_YUKLE_" + period + "', 'P') IS NOT NULL DROP PROCEDURE [YARIMAMUL_DS_YEDEK_YUKLE_" + period + "]";

            Command.CommandQuery(cmd);


          
              cmd = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('YARIMAMUL_DS_DUZELTME_" + period + "', 'P') IS NOT NULL DROP PROCEDURE [YARIMAMUL_DS_DUZELTME_" + period + "]";

            Command.CommandQuery(cmd);


            query = "";
             cmd = new SqlCommand();
            query = "create PROCEDURE [dbo].[YARIMAMUL_DS_YEDEK_YUKLE_" + period+ "] \r\n" +
            "AS \r\n" +
            "DELETE FROM [dbo].[ML_005_03_MALIYETHESAP_" + period+ "] \r\n" +
            "SET IDENTITY_INSERT [dbo].[ML_005_03_MALIYETHESAP_" + period+ "] ON \r\n" +
            " \r\n" +
            "INSERT INTO [dbo].[ML_005_03_MALIYETHESAP_" + period+ "] \r\n" +
            "           ( \r\n" +
            "		   LOGICAREF,[SOURCEREF] \r\n" +
            "           ,[TRCODE] \r\n" +
            "           ,[IOCODE] \r\n" +
            "           ,[ITEMREF] \r\n" +
            "           ,[MIKTAR] \r\n" +
            "           ,[LOTREF] \r\n" +
            "           ,[TUTAR] \r\n" +
            "           ,[EKIMNO] \r\n" +
            "           ,[ACTLINE] \r\n" +
            "           ,[SAFHA] \r\n" +
            "           ,[UNITEKODU] \r\n" +
            "           ,[KAYNAKEKIMNO] \r\n" +
            "           ,[BRANCH]) \r\n" +
            "     SELECT LOGICAREF,[SOURCEREF] \r\n" +
            "           ,[TRCODE] \r\n" +
            "           ,[IOCODE] \r\n" +
            "           ,[ITEMREF] \r\n" +
            "           ,[MIKTAR] \r\n" +
            "           ,[LOTREF] \r\n" +
            "           ,[TUTAR] \r\n" +
            "           ,[EKIMNO] \r\n" +
            "           ,[ACTLINE] \r\n" +
            "           ,[SAFHA] \r\n" +
            "           ,[UNITEKODU] \r\n" +
            "           ,[KAYNAKEKIMNO] \r\n" +
            "           ,[BRANCH] FROM [dbo].[ML_005_03_MALIYETHESAP_" + period+ "_YEDEK] \r\n" +
            " \r\n" +
            "	  \r\n" +
            "SET IDENTITY_INSERT [dbo].[ML_005_03_MALIYETHESAP_" + period+ "] OFF  \r\n" +
            " \r\n" +
            "DELETE FROM [dbo].[ML_005_03_MALIYETHESAP_KATEGORI_" + period+ "] \r\n" +
            "INSERT INTO [dbo].[ML_005_03_MALIYETHESAP_KATEGORI_" + period+ "] \r\n" +
            "           ([MALIYETHESAPREF] \r\n" +
            "           ,[KATEGORI] \r\n" +
            "           ,[TUTAR]) \r\n" +
            "    SELECT [MALIYETHESAPREF] \r\n" +
            "           ,[KATEGORI] \r\n" +
            "           ,[TUTAR]  FROM [ML_005_03_MALIYETHESAP_KATEGORI_" + period+ "_YEDEK] \r\n" +
            " \r\n";



            cmd = new SqlCommand();
            cmd.CommandText = query;

            Command.CommandQuery(cmd);



            query =  "CREATE  PROCEDURE [dbo].[YARIMAMUL_DS_DUZELTME_" + period+ "]  AS  \r\n" +
            " \r\n" +
            "DECLARE  \r\n" +
            "    @URUNKODU VARCHAR(MAX),  \r\n" +
            "    @ORJTUTAR   DECIMAL, \r\n" +
            "	@YENITUTAR   DECIMAL, \r\n" +
            "	@KATSAYI   FLOAT, \r\n" +
            "	@ITEMREF INT, \r\n" +
            "	@MALIYETHESAPREF INT, \r\n" +
            "	@ISYERI INT   \r\n" +
            "	    \r\n" +
            "	IF OBJECT_ID (N'ML_005_03_MALIYETHESAP_" + period+ "_YEDEK', N'U') IS   NULL   \r\n" +
            "	BEGIN \r\n" +
            "    SELECT * INTO [ML_005_03_MALIYETHESAP_" + period+ "_YEDEK] FROM [ML_005_03_MALIYETHESAP_" + period+ "] \r\n" +
            "	 END  \r\n" +
            "	IF OBJECT_ID (N'ML_005_03_MALIYETHESAP_KATEGORI_" + period+ "_YEDEK', N'U') IS   NULL   \r\n" +
            "	BEGIN \r\n" +
            "    SELECT * INTO [ML_005_03_MALIYETHESAP_KATEGORI_" + period+ "_YEDEK] FROM [ML_005_03_MALIYETHESAP_KATEGORI_" + period+ "] \r\n" +
            "	END \r\n" +
            " \r\n" +
            "	EXEC [YARIMAMUL_DS_YEDEK_YUKLE_" + period+ "] \r\n" +
            "	DECLARE cursor_yarimamul CURSOR \r\n" +
            "	FOR/****** Script for SelectTopNRows command from SSMS  ******/ \r\n" +
            "	SELECT     \r\n" +
            "		   CASE WHEN İşyeri='Merkez' then 0 ELSE 50 END AS ISYERI,EKIMNO  AS  ITEMREF \r\n" +
            "		   ,[ÜRÜN KODU] \r\n" +
            "		  ,[DONEMSONUTUTAR] \r\n" +
            "		  ,ORJTUTAR=(SELECT SUM(ISNULL(TUTAR,0)) FROM  [MALIYET].[dbo].[ML_005_03_MALIYETHESAP_" + period+ "] where EKIMNO =ITEMS.LOGICALREF  and TRCODE =515) \r\n" +
            "		  ,KATSAYI = CAST((CAST([DONEMSONUTUTAR] AS FLOAT) / CAST((SELECT SUM(ISNULL(TUTAR,0)) FROM  [MALIYET].[dbo].[ML_005_03_MALIYETHESAP_" + period+ "] where EKIMNO =ITEMS.LOGICALREF  and TRCODE =515 and BRANCH = CASE WHEN İşyeri='Merkez' then 0 ELSE 50 END) AS FLOAT)) AS float) \r\n" +
            "	  FROM [MALIYET].[dbo].[YARIMAMUL_DS_" + period+ "] INNER JOIN  GOLDSON.dbo.LG_005_ITEMS ITEMS ON ITEMS.CODE=[ÜRÜN KODU]  \r\n" +
            "   \r\n" +
            "	  ORDER BY EKIMNO,ISYERI \r\n" +
            "   \r\n" +
            "		OPEN cursor_yarimamul; \r\n" +
            " \r\n" +
            "		FETCH NEXT FROM cursor_yarimamul INTO  \r\n" +
            "			@ISYERI,@ITEMREF,@URUNKODU,  \r\n" +
            "			@YENITUTAR,@ORJTUTAR,@KATSAYI; \r\n" +
            " \r\n" +
            "		WHILE @@FETCH_STATUS = 0 \r\n" +
            "			BEGIN \r\n" +

            "		   UPDATE [MALIYET].[dbo].[ML_005_03_MALIYETHESAP_" + period+ "]  SET TUTAR = TUTAR * @KATSAYI  where EKIMNO =@ITEMREF and TRCODE =515 AND BRANCH =@ISYERI \r\n" +
            " \r\n" +
            "		   UPDATE [MALIYET].[dbo].[ML_005_03_MALIYETHESAP_KATEGORI_" + period+ "]  SET TUTAR = TUTAR * @KATSAYI  where MALIYETHESAPREF IN  \r\n" +
            "    \r\n" +
            "		   ( \r\n" +
            "		   SELECT IC.LOGICAREF FROM  [MALIYET].[dbo].[ML_005_03_MALIYETHESAP_" + period+ "]   IC where EKIMNO =@ITEMREF and TRCODE =515  AND BRANCH =@ISYERI \r\n" +
            "		   )  \r\n" +
            " \r\n" +
            "		   PRINT 'ITEMREF :' + CAST(@ITEMREF  AS NVARCHAR(10)) + 'İşyeri:' + ' ' +  CAST(@ISYERI  AS NVARCHAR(10))  +' KATSAYI :' +CAST(@KATSAYI AS NVARCHAR(10)) \r\n" +
            " \r\n" +
            " \r\n" +
            "			FETCH NEXT FROM cursor_yarimamul INTO  \r\n" +
            "			@ISYERI,@ITEMREF,@URUNKODU,  \r\n" +
            "			@YENITUTAR,@ORJTUTAR,@KATSAYI; \r\n" +
            "			END; \r\n" +
            " \r\n" +
            "		CLOSE cursor_yarimamul; \r\n" +
            " \r\n" +
            "		DEALLOCATE cursor_yarimamul; \r\n";
            cmd = new SqlCommand();
            cmd.CommandText = query;



            Command.CommandQuery(cmd);
             
            cmd = new SqlCommand();
            cmd.CommandText =  "exec [dbo].[YARIMAMUL_DS_DUZELTME_" + period + "]";  
            Command.CommandQuery(cmd);

        }

        public static void InsertMALZEMEDSProc(string period)
        {


            string query = "";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('MALZEME_DS_YEDEK_YUKLE_" + period + "', 'P') IS NOT NULL DROP PROCEDURE [MALZEME_DS_YEDEK_YUKLE_" + period + "]";

            Command.CommandQuery(cmd);



            cmd = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('MALZEME_DS_DUZELTME_" + period + "', 'P') IS NOT NULL DROP PROCEDURE [MALZEME_DS_DUZELTME_" + period + "]";

            Command.CommandQuery(cmd);


            query = "";
            cmd = new SqlCommand();
            query = "create PROCEDURE [dbo].[MALZEME_DS_YEDEK_YUKLE_" + period + "] \r\n" +
            "AS \r\n" +
            "DELETE FROM [dbo].[ML_005_03_MALIYETHESAP_" + period + "] \r\n" +
            "SET IDENTITY_INSERT [dbo].[ML_005_03_MALIYETHESAP_" + period + "] ON \r\n" +
            " \r\n" +
            "INSERT INTO [dbo].[ML_005_03_MALIYETHESAP_" + period + "] \r\n" +
            "           ( \r\n" +
            "		   LOGICAREF,[SOURCEREF] \r\n" +
            "           ,[TRCODE] \r\n" +
            "           ,[IOCODE] \r\n" +
            "           ,[ITEMREF] \r\n" +
            "           ,[MIKTAR] \r\n" +
            "           ,[LOTREF] \r\n" +
            "           ,[TUTAR] \r\n" +
            "           ,[EKIMNO] \r\n" +
            "           ,[ACTLINE] \r\n" +
            "           ,[SAFHA] \r\n" +
            "           ,[UNITEKODU] \r\n" +
            "           ,[KAYNAKEKIMNO] \r\n" +
            "           ,[BRANCH]) \r\n" +
            "     SELECT LOGICAREF,[SOURCEREF] \r\n" +
            "           ,[TRCODE] \r\n" +
            "           ,[IOCODE] \r\n" +
            "           ,[ITEMREF] \r\n" +
            "           ,[MIKTAR] \r\n" +
            "           ,[LOTREF] \r\n" +
            "           ,[TUTAR] \r\n" +
            "           ,[EKIMNO] \r\n" +
            "           ,[ACTLINE] \r\n" +
            "           ,[SAFHA] \r\n" +
            "           ,[UNITEKODU] \r\n" +
            "           ,[KAYNAKEKIMNO] \r\n" +
            "           ,[BRANCH] FROM [dbo].[ML_005_03_MALIYETHESAP_" + period + "_YEDEK] \r\n" +
            " \r\n" +
            "	  \r\n" +
            "SET IDENTITY_INSERT [dbo].[ML_005_03_MALIYETHESAP_" + period + "] OFF  \r\n" +
            " \r\n" +
            "DELETE FROM [dbo].[ML_005_03_MALIYETHESAP_KATEGORI_" + period + "] \r\n" +
            "INSERT INTO [dbo].[ML_005_03_MALIYETHESAP_KATEGORI_" + period + "] \r\n" +
            "           ([MALIYETHESAPREF] \r\n" +
            "           ,[KATEGORI] \r\n" +
            "           ,[TUTAR]) \r\n" +
            "    SELECT [MALIYETHESAPREF] \r\n" +
            "           ,[KATEGORI] \r\n" +
            "           ,[TUTAR]  FROM [ML_005_03_MALIYETHESAP_KATEGORI_" + period + "_YEDEK] \r\n" +
            " \r\n";



            cmd = new SqlCommand();
            cmd.CommandText = query;

            Command.CommandQuery(cmd);



            query = "CREATE  PROCEDURE [dbo].[MALZEME_DS_DUZELTME_" + period + "]  AS  \r\n" +
            " \r\n" +
            "DECLARE  \r\n" +
            "   @URUNKODU VARCHAR(MAX),  \r\n" +
             "	@MIKTAR   FLOAT, \r\n" +
            "	@TUTAR   DECIMAL, \r\n" + 
            "	@ITEMREF INT, \r\n" +
            "   @LOTREF INT, \r\n" +
            "	@MALIYETHESAPREF INT, \r\n" +
            "	@ISYERI INT   \r\n" +
            "	    \r\n" +
            "	IF OBJECT_ID (N'ML_005_03_MALIYETHESAP_" + period + "_YEDEK', N'U') IS   NULL   \r\n" +
            "	BEGIN \r\n" +
            "    SELECT * INTO [ML_005_03_MALIYETHESAP_" + period + "_YEDEK] FROM [ML_005_03_MALIYETHESAP_" + period + "] \r\n" +
            "	 END  \r\n" +
            "	IF OBJECT_ID (N'ML_005_03_MALIYETHESAP_KATEGORI_" + period + "_YEDEK', N'U') IS   NULL   \r\n" +
            "	BEGIN \r\n" +
            "    SELECT * INTO [ML_005_03_MALIYETHESAP_KATEGORI_" + period + "_YEDEK] FROM [ML_005_03_MALIYETHESAP_KATEGORI_" + period + "] \r\n" +
            "	END \r\n" +
            " \r\n" +
            "	EXEC [MALZEME_DS_YEDEK_YUKLE_" + period + "] \r\n" +
            "   DELETE FROM [ML_005_03_MALIYETHESAP_KATEGORI_" + period + "] WHERE MALIYETHESAPREF IN (SELECT IC.LOGICAREF   FROM [ML_005_03_MALIYETHESAP_" + period + "] IC WHERE TRCODE =15 AND EKIMNO =0 )  \r\n" +
            "   DELETE FROM [ML_005_03_MALIYETHESAP_" + period + "] WHERE TRCODE =15 AND EKIMNO =0  \r\n" +
            "	DECLARE cursor_MALZEME CURSOR \r\n" +
            "	FOR/****** Script for SelectTopNRows command from SSMS  ******/ \r\n" +

            //BURADAKİ SORGU MALZEME TABLOSUNA GÖRE DEĞİŞECEK
            "	SELECT     \r\n" +
            "		   CASE WHEN [Ambar Maliyet Grubu] LIKE '%Adana%' then 50 ELSE 0 END AS ISYERI,ITEMS.LOGICALREF  AS  ITEMREF,CASE WHEN ITEMS.TRACKTYPE=1 THEN ITEMS.LOGICALREF ELSE 0  END    AS  LOTREF, \r\n" +
            	  
            "          [Envanter Miktarı]as [Miktar]  \r\n" +
            "		  ,[Envanter Tutarı] AS [DONEMSONUTUTAR] \r\n" +
           // "		  ,ORJTUTAR=(SELECT SUM(ISNULL(TUTAR,0)) FROM  [MALIYET].[dbo].[ML_005_03_MALIYETHESAP_" + period + "] where ITEMREF =ITEMS.LOGICALREF  and TRCODE =15) \r\n" +
           // "		  ,KATSAYI = CAST((CAST([Envanter Tutarı] AS FLOAT) / CAST((SELECT SUM(ISNULL(TUTAR,0)) FROM  [MALIYET].[dbo].[ML_005_03_MALIYETHESAP_" + period + "] where ITEMREF =ITEMS.LOGICALREF  and TRCODE =15 and BRANCH = CASE WHEN [Ambar Maliyet Grubu] LIKE '%Adana%' then 50 ELSE 0 END) AS FLOAT)) AS float) \r\n" +
            "	  FROM [MALIYET].[dbo].[MALZEME_DS_" + period + "] INNER JOIN  GOLDSON.dbo.LG_005_ITEMS ITEMS ON ITEMS.CODE=[Malzeme Kodu]  \r\n" +
            "   \r\n" +
            "	  ORDER BY ITEMREF,ISYERI \r\n" +
            "   \r\n" +
            "		OPEN cursor_MALZEME; \r\n" +
            " \r\n" +
            "		FETCH NEXT FROM cursor_MALZEME INTO  \r\n" +
            "			@ISYERI,@ITEMREF,@LOTREF,@MIKTAR,  \r\n" +
            "			@TUTAR; \r\n" +
            " \r\n" +
            "		WHILE @@FETCH_STATUS = 0 \r\n" +
            "			BEGIN \r\n" +

            "          INSERT INTO [MALIYET].[dbo].[ML_005_03_MALIYETHESAP_" + period + "] (TRCODE,IOCODE,MIKTAR,ITEMREF,LOTREF,TUTAR,EKIMNO,BRANCH)  \r\n" +
            "          VALUES(15,1,@MIKTAR,@ITEMREF,@LOTREF,@TUTAR,0,@ISYERI)  SELECT @MALIYETHESAPREF =SCOPE_IDENTITY()   \r\n" +
            "           INSERT INTO[MALIYET].[dbo].[ML_005_03_MALIYETHESAP_KATEGORI_" + period + "](MALIYETHESAPREF,KATEGORI,TUTAR) \r\n" +
            "          VALUES(@MALIYETHESAPREF,'D010',@TUTAR) \r\n" +
            
            
            " \r\n" +
            "			FETCH NEXT FROM cursor_MALZEME INTO  \r\n" +
            "			@ISYERI,@ITEMREF,@LOTREF,@MIKTAR,  \r\n" +
            "			@TUTAR; \r\n" +
            "			END; \r\n" +
            " \r\n" +
            "		CLOSE cursor_MALZEME; \r\n" +
            " \r\n" +
            "		DEALLOCATE cursor_MALZEME; \r\n";
            cmd = new SqlCommand();
            cmd.CommandText = query;



            Command.CommandQuery(cmd);

            cmd = new SqlCommand();
            cmd.CommandText = "exec [dbo].[MALZEME_DS_DUZELTME_" + period + "]";
            Command.CommandQuery(cmd);

        }
        public static void InsertFIX_SEEDACT_PERIODIC_Proc(string period,string datestart,string dateend)
        {

            string query = "";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('FIX_SEEDACT_PERIODIC_" + period + "', 'P') IS NOT NULL DROP PROCEDURE [FIX_SEEDACT_PERIODIC_" + period + "]";
            Command.CommandQuery(cmd);

              query = "";

            query = "CREATE PROCEDURE [dbo].[FIX_SEEDACT_PERIODIC_"+ period + "] \r\n" +
            "AS BEGIN \r\n" +
            " \r\n" +
            " \r\n" +
            " \r\n" +
            " UPDATE SEEDACT SET ACTDATE = CAST(INSORTDATE  AS DATE)  FROM FITAP_H.DBO.FT_005_SEEDACT SEEDACT  WHERE YEAR(ACTDATE )=2012 AND PLANNO IN  \r\n" +
            " ( \r\n" +
            " SELECT IC.PLANNO FROM FITAP_H.DBO.FT_005_SEEDACT IC WHERE IC.TRCODE IN(0,10) AND IC.IOCODE = 1 AND IC.ACTDATE >='2021-01-01' \r\n" +
            " ) \r\n" +
            " \r\n" +
            " \r\n" +
            "   DELETE FROM FITAP_H.DBO.FT_005_SEEDACT WHERE GUID IN  \r\n" +
            "( \r\n" +
            "SELECT IC.GUID  FROM FITAP_H.DBO.FT_005_SEEDACT IC WHERE	PLANNO IN  \r\n" +
            "( \r\n" +
            "SELECT IC.PLNNO FROM FITAP_H.DBO.FT_005_SEEDPLAN IC  \r\n" +
            ")  AND TRCODE = 8 \r\n" +
            ")  \r\n" +
            " \r\n" +
            " \r\n" +
            " \r\n" +
            " \r\n" +
            "DELETE FROM GOLDSON.DBO.LG_005_01_STLINE WHERE TRCODE =20 AND DATE_ BETWEEN '" + datestart+ "' AND '" + dateend + "' AND LEFT(SPECODE2,1)='A' AND STOCKREF NOT IN  \r\n" +
            "  \r\n" +
            " ( \r\n" +
            "  \r\n" +
            "SELECT  IC.STOCKREF FROM GOLDSON.DBO.LG_005_01_STLINE IC WHERE IC.DATE_ BETWEEN '" + datestart+ "' AND '" + dateend + "' AND IC.TRCODE =12    AND IC.SOURCEINDEX<50 \r\n" +
            " \r\n" +
            " ) \r\n" +
            " \r\n" +
            "   \r\n" +
            " \r\n" +
            " \r\n" +
            "DELETE FROM GOLDSON.DBO.LG_005_01_STLINE WHERE TRCODE =20 AND DATE_ BETWEEN '" + datestart+ "' AND '" + dateend + "' AND LEFT(SPECODE2,1)='B' AND STOCKREF NOT IN  \r\n" +
            "  \r\n" +
            " ( \r\n" +
            "  \r\n" +
            "SELECT  IC.STOCKREF FROM GOLDSON.DBO.LG_005_01_STLINE IC WHERE IC.DATE_ BETWEEN '" + datestart+ "' AND '" + dateend + "' AND IC.TRCODE =12    AND IC.SOURCEINDEX>=50 \r\n" +
            " \r\n" +
            " ) \r\n" +
            " \r\n" +
            " \r\n" +
            " \r\n" +
            "  \r\n" +
            " \r\n" +
            "DECLARE @PALETREF INT \r\n" +
            "   \r\n" +
            "DECLARE db_cursor CURSOR FOR  \r\n" +
            "SELECT    SEEDACT.PALETREF  FROM FITAP_H.[dbo].FT_005_SEEDACT SEEDACT \r\n" +
            "LEFT JOIN FITAP_H.[dbo].FT_005_SEEDACT SEEDACT0 ON SEEDACT0.PLANNO = SEEDACT.PLANNO AND SEEDACT0.ACTLINE = SEEDACT.ACTLINE AND SEEDACT0.TRCODE =0 AND SEEDACT0.IOCODE = 1 \r\n" +
            "WHERE SEEDACT.TRCODE =0 AND SEEDACT.IOCODE = 4 AND SEEDACT0.LOGICALREF IS NULL \r\n" +
            " \r\n" +
            " \r\n" +
            "OPEN db_cursor   \r\n" +
            "FETCH NEXT FROM db_cursor INTO @PALETREF   \r\n" +
            " \r\n" +
            "WHILE @@FETCH_STATUS = 0   \r\n" +
            "BEGIN   \r\n" +
            "      EXEC  FITAP_H.[dbo].[spFT_005_SEEDACT0_INSERT] @PALETREF \r\n" +
            "      FETCH NEXT FROM db_cursor INTO @PALETREF  \r\n" +
            "END  \r\n" +
            " \r\n" +
            "CLOSE db_cursor   \r\n" +
            " \r\n" +
            "DEALLOCATE db_cursor  \r\n" +
            " \r\n" +
            "END \r\n";
              cmd = new SqlCommand();
            cmd.CommandText = query;
            Command.CommandQuery(cmd);


            Command.ExecuteScalar("EXEC   [dbo].[FIX_SEEDACT_PERIODIC_" + period+"]" );

        }


        public static void InsertUniteVeriProc(string period,string periodref)
        {
             
            string query = "";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('sp_UNITE_VERI_" + period + "', 'P') IS NOT NULL DROP PROCEDURE [sp_UNITE_VERI_" + period + "]"; 
            Command.CommandQuery(cmd);

            query =  
            
            "create PROCEDURE [dbo].[sp_UNITE_VERI_" + period+ "] \r\n" +
            "AS \r\n" +
            "BEGIN \r\n" +
            "DECLARE  \r\n" +
            "    @KAYNAKUNITE VARCHAR(50),   \r\n" +
            "	@TOPLAMHIZMETMIKTAR FLOAT, \r\n" +
            "	@PERIODREF INT, \r\n" +
            "	@ICMALPERIDREF INT, \r\n" +
            "	@ICMALREF INT \r\n" +
            " \r\n" +
            "DELETE FROM  [MALIYET].[dbo].[UNITE_VERI_" + period+ "] WHERE ISNULL( [Hizmet Miktar],0) =0 \r\n" +
            "select @PERIODREF = LOGICALREF from [MALIYET].[dbo].ML_005_PERIOD WHERE KOD = '" + period+ "' \r\n" +
            "DELETE FROM [MALIYET].[dbo].ML_005_ICMAL_PERIOD_DETAY WHERE ICMALPERIODREF IN (SELECT ICMALPERIOD.LOGICALREF FROM  [MALIYET].[dbo].ML_005_ICMAL_PERIOD ICMALPERIOD WHERE ICMALPERIOD.PERIODREF = @PERIODREF)   \r\n" +
            "DELETE FROM [MALIYET].[dbo].ML_005_ICMAL_PERIOD WHERE PERIODREF = @PERIODREF \r\n" +
            "DECLARE cursor_product CURSOR \r\n" +
            "FOR  \r\n" +
            "	SELECT   DISTINCT \r\n" +
            "	 [Ünite Kodu]  \r\n" +
            "	FROM [MALIYET].[dbo].[UNITE_VERI_" + period+ "] \r\n" +
            " \r\n" +
            "	 \r\n" +
            "OPEN cursor_product; \r\n" +
            " \r\n" +
            " \r\n" +
            "FETCH NEXT FROM cursor_product INTO  \r\n" +
            "    @KAYNAKUNITE; \r\n" +
            " \r\n" +
            "WHILE @@FETCH_STATUS = 0 \r\n" +
            "BEGIN \r\n" +
            "         \r\n" +
            "		 \r\n" +
            // 2026-11-10: @ICMALREF her unitede sifirlanir; maliyette karti olmayan unite atlanir
            // (eskiden onceki unitenin kartina yazilirdi). Karti olmayan unite Veri Girisi Yapilmayan Uniteler raporunda kalir.
            "SET @ICMALREF = NULL \r\n" +
            "SELECT @ICMALREF =LOGICALREF FROM MALIYET.dbo.ML_005_ICMAL WHERE EMCENTERREF = (SELECT EMCENTER.LOGICALREF FROM GOLDSON.DBO.LG_005_EMCENTER EMCENTER WHERE EMCENTER.CODE=@KAYNAKUNITE) \r\n" +
            " \r\n" +
            "IF @ICMALREF IS NOT NULL \r\n" +
            "BEGIN \r\n" +
            "INSERT INTO  \r\n" +
            "[MALIYET].[dbo].ML_005_ICMAL_PERIOD \r\n" +
            "(ICMALREF,PERIODREF) \r\n" +
            "VALUES  \r\n" +
            "(@ICMALREF,@PERIODREF) \r\n" +
            " \r\n" +
            "SELECT @ICMALPERIDREF = @@IDENTITY \r\n" +
            " \r\n" +
            "INSERT INTO [MALIYET].[dbo].ML_005_ICMAL_PERIOD_DETAY \r\n" +
            "(ICMALPERIODREF,EMCENTERREF,HIZMET_MIKTAR) \r\n" +
            "   \r\n" +
            " SELECT  @ICMALPERIDREF, (SELECT EMCENTER.LOGICALREF FROM GOLDSON.DBO.LG_005_EMCENTER EMCENTER WHERE EMCENTER.CODE=[Hedef Ünite Kodu]) ,[Hizmet Miktar] FROM [MALIYET].[dbo].[UNITE_VERI_" + period+ "] WHERE [Hizmet Miktar] >0 AND [Ünite Kodu] =@KAYNAKUNITE \r\n" +
            "END \r\n" +
            " \r\n" +
            "FETCH NEXT FROM cursor_product INTO @KAYNAKUNITE; \r\n" +
            "END; \r\n" +
            " \r\n" +
            "CLOSE cursor_product; \r\n" +
            " \r\n" +
            "DEALLOCATE cursor_product; \r\n" +
            " \r\n" +
            " \r\n" +
            " \r\n" +
            "UPDATE ICMAL_PERIOD SET TOPLAM_HIZMET_MIKTAR = ((SELECT SUM(ICMAL_PERIOD_DETAY.HIZMET_MIKTAR) FROM  DBO.ML_005_ICMAL_PERIOD_DETAY ICMAL_PERIOD_DETAY  WHERE ICMAL_PERIOD_DETAY.ICMALPERIODREF =ICMAL_PERIOD.LOGICALREF) ) FROM  [MALIYET].[dbo].ML_005_ICMAL_PERIOD ICMAL_PERIOD WHERE TOPLAM_HIZMET_MIKTAR IS NULL \r\n" +
            " \r\n" +
            " \r\n" +
            "END \r\n";

            cmd = new SqlCommand();
            cmd.CommandText = query;

            Command.CommandQuery(cmd);

            query = " exec [dbo].[sp_UNITE_VERI_" + period + "]";

            cmd = new SqlCommand();
            cmd.CommandText = query;

            Command.CommandQuery(cmd);

           
            Command.ExecuteScalar("EXEC " + Sqltext.logodatabase + "..sp_ML_" + Sqltext.firmno + "_ICMAL_AUTOINSERT " + periodref);



        }

        public static void InsertEnumProc(string period)
            {
            string query = "";
            SqlCommand cmd  = new SqlCommand();
            cmd.CommandText = "IF OBJECT_ID('sp_ML_" + Sqltext.firmno + "_INSERT_ENUM_FROM_EXCEL_" + period + "', 'P') IS NOT NULL DROP PROCEDURE[sp_ML_" + Sqltext.firmno + "_INSERT_ENUM_FROM_EXCEL_" + period + "]";
            
             Command.CommandQuery(cmd);
            

            query = "  create PROCEDURE [dbo].[sp_ML_" + Sqltext.firmno + "_INSERT_ENUM_FROM_EXCEL_" + period + "]   \r\n" +
            "  AS \r\n" +
            "  DECLARE @ENUMNR INT" +
            "  SET @ENUMNR = " + period + " \r\n" +
            "  DELETE FROM FITAP_H.DBO.FT_" + Sqltext.firmno + "_ENUM WHERE TYPE = 2 AND NR = @ENUMNR \r\n" +
            " \r\n" +
            "  INSERT INTO FITAP_H.DBO.FT_" + Sqltext.firmno + "_ENUM \r\n" +
            "  ( \r\n" +
            "  NR, PLANNO, HVIOLQUANTITY,TYPE,   MASAREF,  \r\n" +
            "  AVGQUANTITY, [VIOL], TOTAL,  DEFINITION,  INSERTDATE,  INSERTTIME, ENUMNO,   USERREF,  TRANSFERRED, DELETED,  ORFLINEREF,  ACTLINE,  LOTNO, SAHMAT, GRAFTROOM, COUNTED,  LINENO_,  CIMLENMEODAREF,  TRCODE,  ACTIVE,   BRANCH , PALETREF  \r\n" +
            "   \r\n" +
            "  ) \r\n" +
            "  SELECT  @ENUMNR AS NR,[Ekim No] AS PLANNO,0 AS HVIOLQUANTITY,2 AS TYPE,(SELECT MASA.LOGICALREF FROM FITAP_H.DBO.FT_" + Sqltext.firmno + "_FMASA  MASA INNER JOIN FITAP_H.DBO.FT_" + Sqltext.firmno + "_FODA ODA ON ODA.LOGICALREF = MASA.ODA  INNER JOIN FITAP_H.DBO.FT_" + Sqltext.firmno + "_FSERA SERA ON SERA.LOGICALREF = ODA.SERA WHERE MASA.NAME = MASA AND SERA.NAME = SAYIM.[Sera]) AS MASAREF,  \r\n" +
            "  0 AS AVGQUANTITY,Viol As [VIOL],Sayım as TOTAL,'Excelde aktarım' as DEFINITION,getdate() as INSERTDATE,GETDATE() AS INSERTTIME,@ENUMNR AS ENUMNO, 1 AS USERREF,0 AS TRANSFERRED,0 AS DELETED,NULL AS ORFLINEREF,1 AS ACTLINE,NULL AS LOTNO,NULL AS SAHMAT,NULL AS GRAFTROOM,0 AS COUNTED,NULL AS LINENO_,NULL AS CIMLENMEODAREF,CASE WHEN Fide LIKE '%Aşılı%' then 12 ELSE 2 END AS TRCODE,1 AS ACTIVE,(SELECT MASA.BRANCH FROM FITAP_H.DBO.FT_" + Sqltext.firmno + "_FMASA  MASA INNER JOIN FITAP_H.DBO.FT_" + Sqltext.firmno + "_FODA ODA ON ODA.LOGICALREF = MASA.ODA  INNER JOIN FITAP_H.DBO.FT_" + Sqltext.firmno + "_FSERA SERA ON SERA.LOGICALREF = ODA.SERA WHERE MASA.NAME = MASA AND SERA.NAME = SAYIM.[Sera])  AS BRANCH ,0 AS PALETREF  \r\n" +
            "   \r\n" +
            "  FROM [dbo].AYSONU_" + period+ "  SAYIM WHERE SERA NOT LIKE '%AŞI YAT%' AND SERA NOT LIKE '%ÇİMLEN%' \r\n" +
            "   \r\n" +
            " \r\n" +
            // Asi yatagi satirlarinda Excel "Masa" kolonu ODA adini tasir (ADANA ASI, MANOLYA...).
            // MASAREF ise MASA (GRAFTTABLE) numarasi olmali; eskiden oda numarasi yaziliyordu ve
            // ADANA ASI odasi (3) Merkez/MANOLYA masa 3 ile karisiyordu. Odanin ilk masasi alinir;
            // bosluk/aksan farki ("IŞIKLI ODA" / "ISIKLIODA") eslesmeyi bozmasin diye normalize edilir.
            "  INSERT INTO FITAP_H.DBO.FT_" + Sqltext.firmno + "_ENUM \r\n" +
            "  ( \r\n" +
            "  NR, PLANNO, HVIOLQUANTITY,TYPE,   MASAREF,  \r\n" +
            "      AVGQUANTITY, [VIOL], TOTAL,  DEFINITION,  INSERTDATE,  INSERTTIME, ENUMNO,   USERREF,  TRANSFERRED, DELETED,  ORFLINEREF,  ACTLINE,  LOTNO, SAHMAT, GRAFTROOM, COUNTED,  LINENO_,  CIMLENMEODAREF,  TRCODE,  ACTIVE,   BRANCH , PALETREF  \r\n" +
            "   \r\n" +
            "  ) \r\n" +
            "  SELECT  @ENUMNR AS NR,[Ekim No] AS PLANNO,0 AS HVIOLQUANTITY,2 AS TYPE,(SELECT MIN(GT.LOGICALREF) FROM FITAP_H.DBO.FT_" + Sqltext.firmno + "_GRAFTTABLE GT INNER JOIN FITAP_H.DBO.FT_" + Sqltext.firmno + "_GRAFTROOM ASI ON ASI.LOGICALREF = GT.GRAFTROOMREF WHERE CAST(REPLACE(ASI.NAME,' ','') AS NVARCHAR(200)) COLLATE Latin1_General_CI_AI = CAST(REPLACE(SAYIM.MASA,' ','') AS NVARCHAR(200)) COLLATE Latin1_General_CI_AI)  AS MASAREF,  \r\n" +
            "  0 AS AVGQUANTITY,Viol As [VIOL],Sayım as TOTAL,'Excelde aktarım' as DEFINITION,getdate() as INSERTDATE,GETDATE() AS INSERTTIME,@ENUMNR AS ENUMNO, 1 AS USERREF,0 AS TRANSFERRED,0 AS DELETED,NULL AS ORFLINEREF,1 AS ACTLINE,NULL AS LOTNO,NULL AS SAHMAT,NULL AS GRAFTROOM,0 AS COUNTED,NULL AS LINENO_,null AS CIMLENMEODAREF,11 TRCODE,1 AS ACTIVE,(SELECT TOP 1 GT.BRANCH FROM FITAP_H.DBO.FT_" + Sqltext.firmno + "_GRAFTTABLE GT INNER JOIN FITAP_H.DBO.FT_" + Sqltext.firmno + "_GRAFTROOM ASI ON ASI.LOGICALREF = GT.GRAFTROOMREF WHERE CAST(REPLACE(ASI.NAME,' ','') AS NVARCHAR(200)) COLLATE Latin1_General_CI_AI = CAST(REPLACE(SAYIM.MASA,' ','') AS NVARCHAR(200)) COLLATE Latin1_General_CI_AI ORDER BY GT.LOGICALREF)  AS BRANCH ,0 AS PALETREF  \r\n" +
            "  FROM [dbo].AYSONU_" + period+ "  SAYIM WHERE SERA  LIKE '%AŞI YAT%'   \r\n" +
            "   \r\n" +
            " \r\n" +
            "  INSERT INTO FITAP_H.DBO.FT_" + Sqltext.firmno + "_ENUM \r\n" +
            "  ( \r\n" +
            "  NR, PLANNO, HVIOLQUANTITY,TYPE,   MASAREF,  \r\n" +
            "      AVGQUANTITY, [VIOL], TOTAL,  DEFINITION,  INSERTDATE,  INSERTTIME, ENUMNO,   USERREF,  TRANSFERRED, DELETED,  ORFLINEREF,  ACTLINE,  LOTNO, SAHMAT, GRAFTROOM, COUNTED,  LINENO_,  CIMLENMEODAREF,  TRCODE,  ACTIVE,   BRANCH , PALETREF  \r\n" +
            "   \r\n" +
            "  ) \r\n" +
            "  SELECT  @ENUMNR AS NR,[Ekim No] AS PLANNO,0 AS HVIOLQUANTITY,2 AS TYPE,(SELECT CIM.LOGICALREF FROM FITAP_H.DBO.FT_" + Sqltext.firmno + "_CIMLENMEODA CIM WHERE CIM.NAME = MASA )  AS MASAREF,  \r\n" +
            "  0 AS AVGQUANTITY,Viol As [VIOL],Sayım as TOTAL,'Excelde aktarım' as DEFINITION,getdate() as INSERTDATE,GETDATE() AS INSERTTIME,@ENUMNR AS ENUMNO, 1 AS USERREF,0 AS TRANSFERRED,0 AS DELETED,NULL AS ORFLINEREF,1 AS ACTLINE,NULL AS LOTNO,NULL AS SAHMAT,NULL AS GRAFTROOM,0 AS COUNTED,NULL AS LINENO_,null AS CIMLENMEODAREF,1 TRCODE,1 AS ACTIVE,(SELECT CIM.BRANCH FROM FITAP_H.DBO.FT_" + Sqltext.firmno + "_CIMLENMEODA CIM WHERE CIM.NAME = MASA )  AS BRANCH ,0 AS PALETREF  \r\n" +
            "  FROM [dbo].AYSONU_" + period+ "  SAYIM WHERE SERA  LIKE '%çim%'   \r\n" +
            "   \r\n";
              cmd = new SqlCommand();
            cmd.CommandText = query;

            Command.CommandQuery(cmd);

            query = " exec [dbo].[sp_ML_" + Sqltext.firmno + "_INSERT_ENUM_FROM_EXCEL_" + period + "]";

            cmd = new SqlCommand();
            cmd.CommandText = query;

            Command.CommandQuery(cmd);

        }
        public static string OperasyonKatsayiTablosuOlustur(DataRow period, string versiyon)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "IF OBJECT_ID('ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_OPERASYON_" + period["KOD"].ToString() + "', 'U') IS NOT NULL DROP TABLE[ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_OPERASYON_" + period["KOD"].ToString() + "] \r\n" +
            "CREATE TABLE[dbo].[ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_OPERASYON_" + period["KOD"].ToString() + "]( \r\n" +

            "[Ünite Kodu][varchar](50) NULL, \r\n" +
            "[Kategori Kodu] [varchar](50) NULL, \r\n" +
            "[Tutar] [decimal](38, 12) NULL, \r\n" +
            "[Döviz Tutar] [decimal](38, 12) NULL \r\n" +
            ") ON[PRIMARY] \r\n";
            Command.CommandQuery(cmdInsert);

            string query = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + period["KOD"].ToString() + "', 'U') IS NOT NULL DROP TABLE[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + period["KOD"].ToString() + "] \r\n" +




          " UPDATE OPERASYON SET[Ünite Kodu] = LEFT([Ünite Kodu],3) from[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + period["KOD"].ToString() + "] OPERASYON WHERE \r\n" +
          "LEFT([Ünite Kodu],3) IN \r\n" +
          "( \r\n" +
          "SELECT LEFT(IC.[Ünite Kodu],3) FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_YARIMAMUL_MIKTAR_" + period["KOD"].ToString() + "] IC   \r\n" +
          ")  \r\n" +


          "SELECT* INTO[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + period["KOD"].ToString() + "] FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + period["KOD"].ToString() + "] \r\n" +
          "DELETE FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + period["KOD"].ToString() + "] \r\n" +
          "INSERT INTO[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_" + period["KOD"].ToString() + "] \r\n" +
          "( \r\n" +
          "[Ünite Kodu],[Kategori Kodu], Tutar,[Döviz Tutar] \r\n" +
          ") \r\n" +
          "SELECT[Ünite Kodu],[Kategori Kodu],SUM(Tutar),SUM([Döviz Tutar]) FROM[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_OPERASYON_TEMP_" + period["KOD"].ToString() + "] GROUP BY[Ünite Kodu],[Kategori Kodu] \r\n";

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = query;
            Command.CommandQuery(cmdInsert);

            string strError = "";
            SqlCommand cmdDelete = new SqlCommand();
            cmdDelete.CommandText = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_OPERASYON_KATSAYI_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE[ML_"+Sqltext.firmno+"_" + versiyon + "_OPERASYON_KATSAYI_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch (Exception EX)
            {
                strError = strError + EX.Message + Environment.NewLine;
            }

            cmdInsert = new SqlCommand();


            cmdInsert.CommandText = Sqltext.İscilikSütunu(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon);
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                strError = strError + EX.Message + Environment.NewLine;
            }

            cmdInsert = new SqlCommand();


            cmdInsert.CommandText = Sqltext.EnerjiSütunu(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon);
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                strError = strError + EX.Message + Environment.NewLine;
            }
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = Sqltext.OperasyonKatsayıOluştur(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon);
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                strError = strError + EX.Message + Environment.NewLine;
            }

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "EXEC [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_OPERASYON_KATSAYI_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                strError = strError + EX.Message + Environment.NewLine;
            }



            cmdDelete = new SqlCommand();
            cmdDelete.CommandText = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETINSERT_EKIMHANE_HIZLI_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETINSERT_EKIMHANE_HIZLI_" + period["KOD"].ToString() + "]";
            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch (Exception EX)
            {
                strError = strError + EX.Message + Environment.NewLine;
            }



            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = Sqltext.MALIYETINSERT_EKIMHANE_HIZLI(""+Sqltext.firmno+"", period["KOD"].ToString(), versiyon);
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch (Exception EX)
            {
                strError = strError + EX.Message + Environment.NewLine;
            }
            if (strError == "")
            {
                strError = "OK";
            }
            return strError;
        }

        public static void MaliyetHesapDelete(string periodkod, string versiyon)
        {


            SqlCommand cmdDelete = new SqlCommand();
            cmdDelete.CommandText = " IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + periodkod + "', 'U') IS NOT NULL  DROP TABLE    [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + periodkod + "] ";
            try
            {
                Command.CommandQuery(cmdDelete);
            }
            catch
            {

            }

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "', 'U') IS NOT NULL  DROP TABLE    [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "] ";
            try
            {
                Command.CommandQuery(cmdInsert);
            }
            catch
            {

            }


            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =
            "CREATE TABLE [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "]( \r\n" +
            "[LOGICAREF] [int] IDENTITY(1,1) NOT NULL, \r\n" +
            "[SOURCEREF][int]   NULL,  \r\n" +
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
            "[KAYNAKEKIMNO] [int] NULL,  \r\n" +
            "[BRANCH] [int] NOT NULL,  \r\n" +
            "CONSTRAINT [PK_ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "] PRIMARY KEY CLUSTERED  \r\n" +
            "( \r\n" +
            "[LOGICAREF] ASC \r\n" +
            ")WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY] \r\n" +
            ") ON [PRIMARY] \r\n";


            Command.CommandQuery(cmdInsert);

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =
            "CREATE TABLE [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + periodkod + "]( \r\n" +
            "[MALIYETHESAPREF] [int] NULL, \r\n" +
            "[KATEGORI] [nvarchar](50) NULL, \r\n" +
            "[TUTAR] [decimal](20, 12) NULL \r\n" +
            ") ON [PRIMARY]; \r\n";

            Command.CommandQuery(cmdInsert);



            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =

            "CREATE NONCLUSTERED INDEX [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + periodkod + "_INDEX_01] \r\n" +
            "ON [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + periodkod + "] ([MALIYETHESAPREF]) \r\n" +
            "INCLUDE ([KATEGORI],[TUTAR]) \r\n";


            Command.CommandQuery(cmdInsert);
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =

           "CREATE NONCLUSTERED INDEX [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "_INDEX_01] \r\n" +
            "ON [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "] ([IOCODE],[ACTLINE],[UNITEKODU]) \r\n" +
            " INCLUDE ([LOGICAREF],[TRCODE],[ITEMREF],[MIKTAR],[LOTREF],[TUTAR],[EKIMNO],[SAFHA],BRANCH) \r\n";


            Command.CommandQuery(cmdInsert);

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "CREATE NONCLUSTERED INDEX [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "_INDEX_02]  \r\n" +
            "ON [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "] ([EKIMNO],[ACTLINE])  \r\n" +
            "INCLUDE ([LOGICAREF],[TRCODE],[IOCODE],[ITEMREF],[MIKTAR],[LOTREF],[TUTAR],[SAFHA],[UNITEKODU],BRANCH)  \r\n";

            Command.CommandQuery(cmdInsert);
        }

        public  static void DeleteD010Donembasi(DataRow period, string versiyon)
        {

            SqlCommand cmdUpdate = new SqlCommand();
            cmdUpdate.CommandText =

            "UPDATE [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "] SET TUTAR = 0 WHERE KATEGORI = 'D010' AND MALIYETHESAPREF IN (SELECT LOGICAREF FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "] WHERE  EKIMNO =0 ) ";

            Command.CommandQuery(cmdUpdate);

            cmdUpdate = new SqlCommand();
            cmdUpdate.CommandText = "update [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "] SET TUTAR = (SELECT SUM(ISNULL(IC.TUTAR, 0)) FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "] IC WHERE IC.MALIYETHESAPREF = LOGICAREF ) WHERE LOGICAREF IN  \r\n" +
            "(  \r\n" +
            "SELECT IC2.MALIYETHESAPREF FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "] IC2   \r\n" +
            ")  \r\n";


            Command.CommandQuery(cmdUpdate);


            cmdUpdate = new SqlCommand();
            cmdUpdate.CommandText = "DELETE FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "]  WHERE LOGICAREF IN  \r\n" +
            "(  \r\n" +
            "SELECT IC2.MALIYETHESAPREF FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "] IC2   \r\n" +
            ")  AND TUTAR = 0 AND EKIMNO = 0 \r\n";


            Command.CommandQuery(cmdUpdate);


            cmdUpdate = new SqlCommand();
            cmdUpdate.CommandText = "DELETE FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "]  WHERE MALIYETHESAPREF NOT IN  \r\n" +
            "(  \r\n" +
            "SELECT IC2.LOGICAREF FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "] IC2  \r\n" +
            ")   \r\n";


            Command.CommandQuery(cmdUpdate);



            cmdUpdate = new SqlCommand();
            cmdUpdate.CommandText = "DELETE FROM [ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "]  WHERE LOGICAREF NOT IN  \r\n" +
            "(  \r\n" +
            "SELECT IC2.MALIYETHESAPREF FROM [ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "] IC2  \r\n" +
            ")   \r\n";


            Command.CommandQuery(cmdUpdate);



        }

        public static void DonemBasiInsertBaslangic(DataRow period, string versiyon)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "  \r\n" +
            "INSERT INTO    \r\n" +
            "[MALIYET].[dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "]  \r\n" +
            "(  \r\n" +
            "[TRCODE]   \r\n" +
            ",[IOCODE] \r\n" +
            ",[ITEMREF] \r\n" +
            ",[MIKTAR] \r\n" +
            ",[LOTREF] \r\n" +
            ",[TUTAR] \r\n" +
            ",[EKIMNO] \r\n" +
            ",[SAFHA] \r\n" +
            ",[UNITEKODU],BRANCH \r\n" +
            ")  \r\n" +
            "SELECT 0 ,1, [ITEMREF],[Miktar] ,[LOTREF],[Tutar] , '','',UNITEKOD,BRANCH \r\n" +
            "FROM [MALIYET].[dbo].[ML_"+Sqltext.firmno+"_DONEMBASIMALZEME_" + period["KOD"].ToString() + "]";
            Command.CommandQuery(cmdInsert);
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText =
            "    INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + period["KOD"].ToString() + "] \r\n" +
            "(MALIYETHESAPREF,KATEGORI,TUTAR) \r\n" +
            "SELECT LOGICAREF,'D010',TUTAR FROM [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + period["KOD"].ToString() + "] WHERE TRCODE =0 \r\n";
            Command.CommandQuery(cmdInsert);
        }

        public static void DonemBasiInsertDevreden(DataRow period, string versiyon)
        {

            SqlCommand cmdDelete = new SqlCommand();
            cmdDelete.CommandText = "IF OBJECT_ID('ML_"+Sqltext.firmno+"_" + versiyon + "_DEVREDENDONEMBASINSERT_" + period["KOD"].ToString() + "', 'P') IS NOT NULL DROP PROCEDURE [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_DEVREDENDONEMBASINSERT_" + period["KOD"].ToString() + "]";
            
                Command.CommandQuery(cmdDelete);
            

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = Sqltext.OncekiDonem(period["KOD"].ToString());

            string eskiDonem = Command.ExecuteScalarObject(cmdInsert).ToString();

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = Sqltext.DEVREDENDONEMBASINSERT(""+Sqltext.firmno+"", period["KOD"].ToString(), eskiDonem, versiyon);
            
                Command.CommandQuery(cmdInsert);
             
            

            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = "EXEC  [dbo].[ML_"+Sqltext.firmno+"_" + versiyon + "_DEVREDENDONEMBASINSERT_" + period["KOD"].ToString() + "] ";
            Command.CommandQuery(cmdInsert);
        }

        public static void Lotsuzhesapla(string versiyon, DataRow period)
        {
            // var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
            // DataTable lotsuzStoklar = Command.ReturnDTable(sqltext.LotsuzStoklar("  "), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            DataTable dtGirisHareket;
            DataTable dtCikisHareket;


            //foreach (DataRow drlotsuzStok in lotsuzStoklar.Rows)
            //{
            //Dönem İçi Giriş Hareketler
            // dtCikisHareket = Command.ReturnDTable(sqltext.DonemIciLotsuzHareketCikisDokumu(" AND   STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND TRCODE NOT IN(6) AND  (IOCODE = 4  or TRCODE IN( 2,3)   )  ", period["KOD"].ToString()), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");

            //AND STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])
            dtGirisHareket = Command.ReturnDTable(Sqltext.DonemIciLotsuzHareketDokumu(" AND  STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") AND  STLINE.TRCODE NOT IN(2,3) AND ( STLINE.IOCODE = 1 or  STLINE.TRCODE = 6   )  "), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            //if (dtGirisHareket.Rows.Count == 0)
            //{
            //    continue;
            //}


            foreach (DataRow drHareket in dtGirisHareket.Rows)
            {
                int itemref = 0;
                itemref = Convert.ToInt32(drHareket["ITEMREF"]);
             
                int iocode = 1;
                decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
                decimal tutar = Convert.ToDecimal(drHareket["TUTAR"]);
                int branch = Convert.ToInt32(drHareket["BRANCH"]);

                if (itemref == 110675)
                {
                    Logging.WriteToLog("itemref :" + itemref.ToString() + " MIKTAR" + miktar.ToString() + " tutar:"+ tutar.ToString() + "branch:"+ branch.ToString());
                }
                if (drHareket["TRCODE"].ToString() == "6")
                {
                    miktar = miktar * -1;
                    //tutar = tutar ;
                    int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), versiyon, drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, "", null, null, branch);
                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, "D010", tutar);
                }
                else
                {
                    int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), versiyon, drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, "", null, null, branch);
                    MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, "D010", tutar, iocode);
                }
            }
            
            LotsuzTransferhesapla(versiyon, period);
            //Dönem İçi Çıkış Hareketler
            string sarfsorgu = Sqltext.DonemIciLotsuzHareketCikisDokumu(" AND   STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_" + Sqltext.firmno + "_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") " +
                "AND  (select TARIH2 FROM ML_" + Sqltext.firmno + "_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") AND   STLINE.TRCODE NOT IN(6,20) AND  ( STLINE.IOCODE = 4  or  STLINE.TRCODE IN( 2,3))     ", period["KOD"].ToString(), versiyon);


            Logging.WriteToLog(sarfsorgu);

            dtCikisHareket = Command.ReturnDTable(sarfsorgu, "vML_" + Sqltext.firmno + "_UNITEGIDERDAGILIM"); 
            Logging.WriteToLog("Sarf kayıtları belleğe alındı. "+ dtCikisHareket.Rows.Count +" mevcut kayıt. ");
            if (dtCikisHareket.Rows.Count > 0)
            {
                try
                {
                    foreach (DataRow drHareket in dtCikisHareket.Rows)
                    {
                        int branch = Convert.ToInt32(drHareket["BRANCH"]);

                        DataTable dtGirisBirimFiyat = Command.ReturnDTable(Sqltext.MaliyetHesapGirisBirimMaliyet(" AND  IOCODE = 1  AND BRANCH=" + branch + " AND  ITEMREF = " + Convert.ToInt32(drHareket["ITEMREF"]), period["KOD"].ToString(), versiyon), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
                        if (dtGirisBirimFiyat.Rows.Count == 0)
                        {
                            Logging.WriteToLog("Sarf giriş hareketi yok. 1");
                        }
                        if (dtGirisBirimFiyat.Rows[0]["BirimFiyat"] == DBNull.Value)
                        {
                            Logging.WriteToLog("Sarf giriş hareketi yok. 2");
                        }
                        decimal birimfiyat = Convert.ToDecimal(dtGirisBirimFiyat.Rows[0]["BirimFiyat"]);
                        int iocode = 4;
                        decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]) * -1;
                        decimal tutar = miktar * birimfiyat; // Convert.ToDeecimal(drHareket["TUTAR"]);
                        if (drHareket["URETIM"].ToString() == "0")
                        {

                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), versiyon, "14", iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, "", null, null, branch);
                            //Buraya kategori bazında tutarlar gelecek. lotsuzlar sadece D010 alacak
                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, "D010", tutar);
                        }
                        else if (drHareket["TRCODE"].ToString() == "2" || drHareket["TRCODE"].ToString() == "3")
                        {
                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), versiyon, drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, "", null, null, branch);
                            //Buraya kategori bazında tutarlar gelecek. lotsuzlar sadece D010 alacak
                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, "D010", tutar);
                        }
                        else
                        {
                            int maliyethesapref = MaliyetHesapInsert(period["KOD"].ToString(), versiyon, drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, "", null, null, branch);
                            //Buraya kategori bazında tutarlar gelecek. lotsuzlar sadece D010 alacak
                            MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, "D010", tutar, iocode);
                        }



                    }
                }
                catch  (Exception Ex)
                {
                    Logging.WriteToLog(Ex.Message);
                }
            }

            //Dönem Başı Stoklar Şimdilik yok
            //  dtDonemBasi = Command.ReturnDTable(sqltext.DonemIcıHareketDokumu(" AND STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");

            //foreach (DataRow drHareket in dtHareket.Rows)
            //{
            //    MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), Convert.ToInt32(drlotsuzStok["LOGICALREF"]), Convert.ToDecimal(drHareket["MIKTAR"]), Convert.ToDecimal(drHareket["TUTAR"]));

            //}







        }

        public static void MaliyetHesapKategoriInsert(string periodkod, string versiyon, int maliyethesapref, string kategori, decimal tutar, int iocode)
        {
            //ABS() İPTAL
            //    SqlCommand cmdInsert = new SqlCommand();
            //    cmdInsert.CommandText = " \r\n" +
            //     "INSERT INTO [ML_"+Sqltext.firmno+"_"+versiyon+"_MALIYETHESAP_KATEGORI_" + periodkod + "]( MALIYETHESAPREF  \r\n" +
            //     ",KATEGORI \r\n" +
            //     ",TUTAR \r\n" +
            //     " ) \r\n" +
            //     "VALUES (@param1,@param2, CASE WHEN " + iocode + " = 1 THEN ABS(@param3 ) ELSE ABS(@param3  ) *-1 END )\r\n";

            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + periodkod + "]( MALIYETHESAPREF  \r\n" +
             ",KATEGORI \r\n" +
             ",TUTAR \r\n" +
             " ) \r\n" +
             "VALUES (@param1,@param2,  @param3  )\r\n";

            cmdInsert.Parameters.AddWithValue("@param1", maliyethesapref);
            cmdInsert.Parameters.AddWithValue("@param2", kategori);
            cmdInsert.Parameters.AddWithValue("@param3", tutar);
            Command.CommandQuery(cmdInsert);
        }
        public static void MaliyetHesapKategoriInsert(string periodkod, string versiyon, int maliyethesapref, string kategori, decimal tutar)
        {
            SqlCommand cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_" + periodkod + "]( MALIYETHESAPREF  \r\n" +
             ",KATEGORI \r\n" +

             ",TUTAR \r\n" +

             " ) \r\n" +
             "VALUES (@param1,@param2,  @param3  )\r\n";

            cmdInsert.Parameters.AddWithValue("@param1", maliyethesapref);
            cmdInsert.Parameters.AddWithValue("@param2", kategori);
            cmdInsert.Parameters.AddWithValue("@param3", tutar);

            Command.CommandQuery(cmdInsert);
        }

        public static void LotsuzTransferhesapla(string versiyon, DataRow period)
        {
            //var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
            //DataTable lotsuzStoklar = Command.ReturnDTable(sqltext.LotsuzStoklar("  "), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM"); 
            DataTable dtCikisHareket;
            //Dönem İçi Çıkış Hareketler
            dtCikisHareket = Command.ReturnDTable(Sqltext.DonemIciLotsuzHareketTransferDokumu(" AND   STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") AND   STFICHE.DOCODE LIKE '%TRS%' and WHOUSE.DIVISNR IN (0,50) AND  STLINE.TRCODE   IN(25) AND  (STLINE.IOCODE = 3   )  ", period["KOD"].ToString(), versiyon), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            if (dtCikisHareket.Rows.Count > 0)
            {
                try
                {
                    foreach (DataRow drHareket in dtCikisHareket.Rows)
                    {
                        int branch = Convert.ToInt32(drHareket["BRANCH"]);
                        DataTable dtGirisBirimFiyat = Command.ReturnDTable(Sqltext.MaliyetHesapGirisBirimMaliyet(" AND  IOCODE = 1 AND BRANCH =" + branch + " AND  ITEMREF = " + Convert.ToInt32(drHareket["ITEMREF"]), period["KOD"].ToString(), versiyon), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
                        if (dtGirisBirimFiyat.Rows.Count == 0)
                        {

                        }
                        if (dtGirisBirimFiyat.Rows[0]["BirimFiyat"] == DBNull.Value)
                        {

                        }
                        decimal birimfiyat = Convert.ToDecimal(dtGirisBirimFiyat.Rows[0]["BirimFiyat"]);
                        int iocode = 4;
                        decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]);
                        decimal tutar = miktar * birimfiyat * -1; // Convert.ToDecimal(drHareket["TUTAR"]);
                        miktar = miktar * -1;

                        string unitekodu = "";
                        if (branch == 0)
                        {
                            unitekodu = "A3C001";
                        }
                        else if (branch == 50)
                        {
                            unitekodu = "B3C001";
                        }
                        int maliyethesapref = MaliyetHesapUniteliInsert(period["KOD"].ToString(), versiyon, drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, unitekodu, "", null, null, branch);

                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, "D010", tutar, iocode);
                        iocode = 1;
                        tutar = tutar * -1;
                        miktar = miktar * -1;
                        if (branch == 0)
                        {
                            branch = 50;
                            unitekodu = "B3C001";
                        }
                        else if (branch == 50)
                        {
                            branch = 0;
                            unitekodu = "A3C001";
                        }

                        maliyethesapref = MaliyetHesapUniteliInsert(period["KOD"].ToString(), versiyon, drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, 0, unitekodu, "", null, null, branch);
                        MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, "D010", tutar, iocode);
                    }
                }
                catch (Exception Ex)
                {
                    Logging.WriteToLog(Ex.Message);
                }
            }

        }


        public static int MaliyetHesapUniteliInsert(string periodkod, string versiyon, string trcode, int iocode, int itemref, decimal miktar, decimal tutar, int lotref, object unitekodu, object EKIMNO, object ACTLINE, object SAFHA, int BRANCH)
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
             "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR  \r\n" +
              ",TUTAR \r\n" +
             ",LOTREF \r\n" +
             ",UNITEKODU \r\n" +
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA \r\n" +
             ",BRANCH \r\n" +
             " ) \r\n" +
             "VALUES (@param1,@param2,@param3, @param4 ,@param5,@param6,@param7,@param8,@param9,@param10,@param11 ) SELECT SCOPE_IDENTITY() \r\n";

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
            cmdInsert.Parameters.AddWithValue("@param11", BRANCH);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }
        public static int MaliyetHesapInsert(string periodkod, string versiyon, string trcode, int iocode, int itemref, decimal miktar, decimal tutar, int lotref, object EKIMNO, object ACTLINE, object SAFHA, int BRANCH)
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
             "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR  \r\n" +
              ",TUTAR \r\n" +
             ",LOTREF \r\n" +

             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA \r\n" +
             ",BRANCH \r\n" +
             " ) \r\n" +
             "VALUES (@param1,@param2,@param3, @param4,@param5 ,@param6,@param8,@param9,@param10,@param11 ) SELECT SCOPE_IDENTITY() \r\n";

            //AND @param1 NOT IN (11)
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
            cmdInsert.Parameters.AddWithValue("@param11", BRANCH);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }


        public static int MaliyetHesapUpdateTrcode(string periodkod, string versiyon, int newtrcode, int oldtrcode,  object EKIMNO, object ACTLINE, object SAFHA, int BRANCH)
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
             "UPDATE [ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_" + periodkod + "] SET TRCODE = @NEWTRCODE WHERE TRCODE=@OLDTRCODE AND EKIMNO = @EKIMNO AND ACTLINE = @ACTLINE AND SAFHA = @SAFHA  AND BRANCH = @BRANCH";
           
            //AND @param1 NOT IN (11)
            cmdInsert.Parameters.AddWithValue("@NEWTRCODE", newtrcode);
            cmdInsert.Parameters.AddWithValue("@OLDTRCODE", oldtrcode);
            cmdInsert.Parameters.AddWithValue("@EKIMNO", EKIMNO);
            cmdInsert.Parameters.AddWithValue("@ACTLINE", ACTLINE);
            cmdInsert.Parameters.AddWithValue("@SAFHA", SAFHA);
            cmdInsert.Parameters.AddWithValue("@BRANCH", BRANCH);
            Convert.ToInt32(Command.ReturnScalar(cmdInsert));


            newtrcode = 500 + newtrcode;
            oldtrcode = 500 + oldtrcode;
            cmdInsert = new SqlCommand();
            cmdInsert.CommandText = " \r\n" +
             "UPDATE [ML_" + Sqltext.firmno + "_" + versiyon + "_MALIYETHESAP_" + periodkod + "] SET TRCODE = @NEWTRCODE WHERE TRCODE=@OLDTRCODE AND EKIMNO = @EKIMNO AND ACTLINE = @ACTLINE AND SAFHA = @SAFHA  AND BRANCH = @BRANCH";

            //AND @param1 NOT IN (11)
            cmdInsert.Parameters.AddWithValue("@NEWTRCODE", newtrcode);
            cmdInsert.Parameters.AddWithValue("@OLDTRCODE", oldtrcode);
            cmdInsert.Parameters.AddWithValue("@EKIMNO", EKIMNO);
            cmdInsert.Parameters.AddWithValue("@ACTLINE", ACTLINE);
            cmdInsert.Parameters.AddWithValue("@SAFHA", SAFHA);
            cmdInsert.Parameters.AddWithValue("@BRANCH", BRANCH);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));

        }
        public static int MaliyetHesapInsert(string periodkod, string versiyon, string trcode, int iocode, int itemref, decimal miktar, decimal tutar, int lotref, string unitekodu, object EKIMNO, object ACTLINE, object SAFHA, int BRANCH)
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
             "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR  \r\n" +
              ",TUTAR \r\n" +
             ",LOTREF \r\n" +
             ",UNITEKODU \r\n" +
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA \r\n" +
             ",BRANCH \r\n" +
             " ) \r\n" +
             "VALUES (@param1,@param2,@param3, @param4  ,@param5 ,@param6,@param7,@param8,@param9,@param10,@param11 ) SELECT SCOPE_IDENTITY() \r\n";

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
            cmdInsert.Parameters.AddWithValue("@param11", BRANCH);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }
        public static int MaliyetHesapInsertUniteli(string periodkod, string versiyon, string trcode, int iocode, int itemref, decimal miktar, decimal tutar, int lotref, object EKIMNO, object ACTLINE, string UNITEKODU, object SAFHA, int BRANCH)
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
             "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "]( TRCODE  \r\n" +
             ",IOCODE \r\n" +
             ",ITEMREF \r\n" +
             ",MIKTAR  \r\n" +
              ",TUTAR \r\n" +
             ",LOTREF \r\n" +
             ",UNITEKODU \r\n" +
             ",EKIMNO \r\n" +
             ",ACTLINE \r\n" +
             ",SAFHA,BRANCH \r\n" +
             " ) \r\n" +
             "VALUES (@param1,@param2,@param3,@param4  ,@param5,@param6,@param7,@param8,@param9,@param10,@param11 ) SELECT SCOPE_IDENTITY() \r\n";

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
            cmdInsert.Parameters.AddWithValue("@param11", BRANCH);
            return Convert.ToInt32(Command.ReturnScalar(cmdInsert));
        }

        public static void Lotluhesapla(string versiyon, DataRow period)
        {
            //var period = dtPeriod.AsEnumerable().Where(p => Convert.ToInt32(p["LOGICALREF"]) == Convert.ToInt32(barRadioComboboxPeriod.EditValue)).FirstOrDefault();
            // DataTable lotluStoklar = Command.ReturnDTable(sqltext.LotluStoklar("  "), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            DataTable dtGirisHareket;
            List<int> itemlist = new List<int>();
            //foreach (DataRow drlotluStok in lotluStoklar.Rows)
            //{
            //itemlist.Add(Convert.ToInt32(drlotluStok["LOGICALREF"]));
            //continue;
            //Dönem İçi Giriş Hareketler 
            // dtsayi = Command.ReturnDTable(sqltext.DonemIciLotluHareketDokumuSayi(" and SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  FICHETYPE NOT IN(2,3) AND (IOCODE = 1 or FICHETYPE = 6  or FICHETYPE = 35  ) AND IOCODE NOT IN(2,3) AND ITEMREF = " + Convert.ToInt32(drlotluStok["LOGICALREF"])), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            //dtsayi = Command.ReturnDTable(sqltext.DonemIciLotluHareketDokumuSayi(" and SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND      (FICHETYPE IN( 6,1) AND ITEMREF = " + Convert.ToInt32(drlotluStok["LOGICALREF"])), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            //if (Convert.ToInt32( dtsayi.Rows[0][0]) == 0)
            //{
            //    continue;
            //}  
            //lotluStoklarCikis.Rows.Add(drlotluStok);
            //dtGirisHareket = Command.ReturnDTable(sqltext.DonemIciLotluHareketDokumu(" and SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  FICHETYPE NOT IN(2,3) AND (IOCODE = 1 or FICHETYPE = 6   or FICHETYPE = 35 ) AND IOCODE NOT IN(2,3) AND ITEMREF = " + Convert.ToInt32(drlotluStok["LOGICALREF"])), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            //AND ITEMREF = " + Convert.ToInt32(drlotluStok["LOGICALREF"])   
            //and  SLTRANS.ITEMREF =" + 118986 + "

            if (period["KOD"].ToString() == "Ocak-2018")
            {
                string test = "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_Ocak-2018]  \r\n" +
                              "(TRCODE, IOCODE, ITEMREF, MIKTAR, LOTREF, EKIMNO, TUTAR, UNITEKODU, BRANCH)  \r\n" +
                              "VALUES (1, 1, 104066, 1500, 104066, 0, 0.1, 'B3C001', 50) SELECT SCOPE_IDENTITY() ";

                SqlCommand cmdInsert = new SqlCommand();
                cmdInsert.CommandText = test;
                int maliyethesapref = Convert.ToInt32(Command.ReturnScalar(cmdInsert));

                test = "INSERT INTO [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_KATEGORI_Ocak-2018] \r\n" +
                        "(MALIYETHESAPREF, KATEGORI, TUTAR)  \r\n" +
                        "VALUES  \r\n" +
                        "(" + maliyethesapref + ", 'D010', 0.1)";

                cmdInsert = new SqlCommand();
                cmdInsert.CommandText = test;
                Command.ExecuteScalar(cmdInsert);



            }


            Stopwatch sw = new Stopwatch();
            sw.Start();
            Logging.WriteToLog("<DonemIciLotluHareketDokumu>");
            string sqltext = Sqltext.DonemIciLotluHareketDokumu("AND  SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_" + Sqltext.firmno + "_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") AND  (select TARIH2 FROM ML_" + Sqltext.firmno + "_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") AND      (FICHETYPE IN( 50,6,1,14)) ");
            Logging.WriteToLog(sqltext);
            dtGirisHareket = Command.ReturnDTable(sqltext, "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
           Logging.WriteToLog("</DonemIciLotluHareketDokumu>" + sw.Elapsed.Seconds + " saniye");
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
                int branch = Convert.ToInt32(drHareket["BRANCH"]);
                if (miktar == 0 && tutar == 0)
                {
                    continue;
                }
                //if (miktar > 0 && tutar == 0)
                //{
                //    tutar = 0.01m;
                //}
                string unitekodu = drHareket["UNITEKODU"].ToString();
                if (drHareket["TRCODE"].ToString() == "6" || drHareket["TRCODE"].ToString() == "35" || drHareket["TRCODE"].ToString() == "1")
                {
                    if (drHareket["TRCODE"].ToString() == "6")
                    {
                        miktar = miktar * -1;
                        tutar = tutar * -1;
                    }
                    int maliyethesapref = StaticMethods.MaliyetHesapInsertUniteli(period["KOD"].ToString(), versiyon, "1", iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, lotref, null, null, unitekodu, null, branch);
                    StaticMethods.MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, "D010", tutar);
                }
                else
                {
                    int maliyethesapref = StaticMethods.MaliyetHesapInsertUniteli(period["KOD"].ToString(), versiyon, drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(drHareket["ITEMREF"]), miktar, tutar, lotref, null, null, unitekodu, null, branch);
                    // StaticMethods.MaliyetHesapKategoriInsert(period["KOD"].ToString(), maliyethesapref, "D010", tutar, 1);
                }
                //Burada girişlerle ilgili hiç birşey yapmamışım!!! BUraya çıkıştaki gibi bir işlem lazım.
            }
            //} 

            //Envanter girişi işlemi dışındakiler için burada hesaplama yapılacak.

            //GirisTlTutarLotluHesaplama(period, "");

            //OperasyonMaliyeti(period);

            ////Burada sadece envanter girişi yapılacak
            //GirisTlTutarLotluHesaplama(period, "50");



            //and ITEMREF =" + 118986 + "
            DataTable dtCikisListe = Command.ReturnDTable(Sqltext.AylikGirisHammaddeListesi("   AND ISNULL(LOTREF,0) >0 ", period["KOD"].ToString(), versiyon), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
            foreach (DataRow drHareket in dtCikisListe.Rows)
            {
                if (!itemlist.Contains(Convert.ToInt32(drHareket["ITEMREF"])))
                {
                    itemlist.Add(Convert.ToInt32(drHareket["ITEMREF"]));
                }
            }
            StaticMethods.lotluTransferHesapla(itemlist, period, versiyon);
            StaticMethods.cikisHesapla(itemlist, period, versiyon);
        }


        public static void lotluTransferHesapla(List<int> itemlist, DataRow period, string versiyon)
        {
            foreach (int itemref in itemlist)
            {

                string query = Sqltext.DonemIciLotluTransferDokumu("    AND  SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_" + Sqltext.firmno + "_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") AND  (select TARIH2 FROM ML_" + Sqltext.firmno + "_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") AND      (STFICHE.DOCODE LIKE '%TRS%' OR INVENNO IN(28,78)) AND  FICHETYPE IN ( 25)  AND   SLTRANS.IOCODE IN(3) AND ITEMREF = " + itemref);
                if (itemref == 104121)
                {


                    Logging.WriteToLog("<DonemIcilotluTransferHesapla> ");
                    Logging.WriteToLog(query);
                    Logging.WriteToLog("</DonemIcilotluTransferHesapla> ");

                }
                //Dönem İçi Çıkış Hareketler   TRCODE NOT IN(6) AND  (IOCODE = 4  or TRCODE IN( 2,3)   )
                DataTable dtCikisHareket = Command.ReturnDTable(query, "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
                DataTable dtAylikGirisMiktar = new DataTable();
                DataTable dtUniteTutar = new DataTable();
                //dtCikisHareket = Command.ReturnDTable(sqltext.DonemIciLotluHareketDokumu("  AND   STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND FICHETYPE NOT IN(6) AND  (IOCODE = 4  or FICHETYPE IN( 2,3)   )  AND  STOCKREF = " + Convert.ToInt32(drlotluStok["LOGICALREF"])), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
                if (dtCikisHareket.Rows.Count > 0)
                {
                    try
                    {


                        //DataTable dtGirisBirimFiyat = Command.ReturnDTable(sqltext.MaliyetHesapGirisBirimMaliyet(" AND  LOTREF > 0 and IOCODE = 1  AND  ITEMREF = " + Convert.ToInt32(itemref), period["KOD"].ToString()), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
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

                            //if(miktar >0 && tutar==0)
                            //{
                            //    tutar = 0.01m;
                            //}
                            int branch = 0;
                            if (drHareket["BRANCH"] != null && drHareket["BRANCH"] != DBNull.Value)
                            {
                                branch = Convert.ToInt32(drHareket["BRANCH"].ToString());
                            }
                            string unitekodu = "";
                            if (drHareket["UNITEKODU"] != null && drHareket["UNITEKODU"] != DBNull.Value)
                            {
                                unitekodu = drHareket["UNITEKODU"].ToString();
                                if (drHareket["TRCODE"].ToString() == "2" || drHareket["TRCODE"].ToString() == "3")
                                {
                                    // miktar = miktar * -1;
                                    // tutar = miktar * birimfiyat;
                                }
                            }


                            //Bunu neden koymuşum hiç bir fikrim yok. Bunu kaldırıp bir daha deneyelim bakalım. 31.10.2014
                            //dtTrcode = Command.ReturnDTable(sqltext.MaliyetHesapTrcode(period, "and LOTREF =" + lotref), "TRCODE");
                            //if (dtTrcode.Rows.Count ==1)
                            //{
                            //    if(dtTrcode.Rows[0][0].ToString() =="50")
                            //    {
                            //        MaliyetHesapUpdate(period["KOD"].ToString(), maliyethesapref, 0);
                            //        continue;
                            //    }
                            //}


                            dtAylikGirisMiktar = Command.ReturnDTable(Sqltext.UniteAylikGirisMiktar(period["KOD"].ToString(), versiyon, " AND BRANCH =" + branch + " AND LOTREF=" + lotref.ToString()), "Giriş Miktar");
                            //Ünite kategori bazında tutar bulundu
                            dtUniteTutar = Command.ReturnDTable(Sqltext.UniteAylikCikisTutar(period["KOD"].ToString(), versiyon, " AND BRANCH =" + branch + "  and LOTREF =" + lotref), "Unite Liste Gecici Son Tur");
                            //Ünite Dönem başı ve alış miktarı bulundu


                            //Bu transfer çıkış için
                            int maliyethesapref = StaticMethods.MaliyetHesapInsert(period["KOD"].ToString(), versiyon, drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(itemref), miktar, tutar, lotref, unitekodu, null, null, null, branch);

                            foreach (DataRow drUniteTutar in dtUniteTutar.Rows)
                            {
                                decimal kategoritutar = Convert.ToDecimal(drUniteTutar["Tutar"]);
                                decimal hesaplanantutar = (kategoritutar / Convert.ToDecimal(dtAylikGirisMiktar.Rows[0]["Miktar"])) * miktar;
                                StaticMethods.MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, drUniteTutar["Kategori Kodu"].ToString(), Convert.ToDecimal(hesaplanantutar), iocode);
                            }

                            decimal kategoritoplam = 0;
                            DataTable dtkategoritoplam = Command.ReturnDTable(Sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), versiyon, "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                            if (dtkategoritoplam.Rows.Count == 0)
                            {
                                Logging.WriteToLog("LOTLU Transfer Hata : 1000 LOTREF:" + lotref+" ","ERR");//1000
                            }
                            if (dtkategoritoplam.Rows[0]["Tutar"] == null || dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                            {
                                Logging.WriteToLog("LOTLU Transfer Hata : 1001 LOTREF:" + lotref, "ERR");//1001
                            }

                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                            MaliyetHesapUpdate(period["KOD"].ToString(), versiyon, maliyethesapref, kategoritoplam);

                            //Bu transfer giriş için
                            miktar = miktar * -1;
                            iocode = 1;
                            if (unitekodu == "A3C001")
                            {
                                unitekodu = "B3C001";
                                branch = 50;
                            }
                            else if (unitekodu == "B3C001")
                            {
                                unitekodu = "A3C001";
                                branch = 0;
                            }

                            maliyethesapref = StaticMethods.MaliyetHesapInsert(period["KOD"].ToString(), versiyon, drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(itemref), miktar, tutar, lotref, unitekodu, null, null, null, branch);

                            foreach (DataRow drUniteTutar in dtUniteTutar.Rows)
                            {
                                decimal kategoritutar = Convert.ToDecimal(drUniteTutar["Tutar"]);
                                decimal hesaplanantutar = (kategoritutar / Convert.ToDecimal(dtAylikGirisMiktar.Rows[0]["Miktar"])) * miktar;
                                StaticMethods.MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, drUniteTutar["Kategori Kodu"].ToString(), Convert.ToDecimal(hesaplanantutar), iocode);
                            }

                            kategoritoplam = 0;

                            dtkategoritoplam = Command.ReturnDTable(Sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), versiyon, "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                            if (dtkategoritoplam.Rows.Count == 0)
                            {
                                Logging.WriteToLog("LOTLU Transfer Hata : 1002 LOTREF:" + lotref, "ERR");
                            }
                            if (dtkategoritoplam.Rows[0]["Tutar"] == null || dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                            {
                                Logging.WriteToLog("LOTLU Transfer Hata : 1003 LOTREF:" + lotref);
                            }

                            kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                            MaliyetHesapUpdate(period["KOD"].ToString(), versiyon, maliyethesapref, kategoritoplam);

                        }
                    }
                    catch (Exception ex)
                    {
                        Logging.WriteToLog("LOTLU Transfer Hata : 1"+Sqltext.firmno+" " + ex.Message);
                        // Logging.WriteToLog(ex.Message);
                    }
                }
                //Dönem Başı Stoklar Şimdilik yok
                //  dtDonemBasi = Command.ReturnDTable(sqltext.DonemIcıHareketDokumu(" AND STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");

                //foreach (DataRow drHareket in dtHareket.Rows)
                //{
                //    MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), Convert.ToInt32(drlotsuzStok["LOGICALREF"]), Convert.ToDecimal(drHareket["MIKTAR"]), Convert.ToDecimal(drHareket["TUTAR"]));

                //}






            }
        }

        public static int MaliyetHesapUpdate(string periodkod, string versiyon, int logicalref, decimal tutar)
        {
            SqlCommand cmdUpdate = new SqlCommand();
            cmdUpdate.CommandText = " \r\n" +
            "UPDATE   [ML_"+Sqltext.firmno+"_" + versiyon + "_MALIYETHESAP_" + periodkod + "] SET Tutar =@param1 where LOGICAREF = @param2";
            cmdUpdate.Parameters.AddWithValue("@param1", tutar);
            cmdUpdate.Parameters.AddWithValue("@param2", logicalref);
            return Convert.ToInt32(Command.ReturnScalar(cmdUpdate));
        }


        public static void cikisHesapla(List<int> itemlist, DataRow period, string versiyon)
        {

            foreach (int itemref in itemlist)
            {

                //SLTRANS.ITEMREF NOT IN (102775,102830)
                //Dönem İçi Çıkış Hareketler   TRCODE NOT IN(6) AND  (IOCODE = 4  or TRCODE IN( 2,3)   )


                string query =Sqltext.DonemIciLotluHareketDokumu(" and SLTRANS.DATE_ BETWEEN (select TARIH1 FROM ML_" + Sqltext.firmno + "_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") AND  (select TARIH2 FROM ML_" + Sqltext.firmno + "_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(period["LOGICALREF"]) + ") AND  FICHETYPE NOT IN(6,35) AND (IOCODE = 4 or FICHETYPE IN ( 2,3,7,8)   ) AND (IOCODE NOT IN(2,3)  ) AND ITEMREF = " + itemref);
                if (itemref == 104121)
                { 
                    Logging.WriteToLog("<DonemIciLotluHareketDokumuSarf> ");
                    Logging.WriteToLog(query);
                    Logging.WriteToLog("</DonemIciLotluHareketDokumuSarf> "); 
                }

                DataTable dtCikisHareket = Command.ReturnDTable(query, "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
                DataTable dtAylikGirisMiktar = new DataTable();
                DataTable dtUniteTutar = new DataTable();
                //dtCikisHareket = Command.ReturnDTable(sqltext.DonemIciLotluHareketDokumu("  AND   STLINE.DATE_ BETWEEN (select TARIH1 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND  (select TARIH2 FROM ML_"+Sqltext.firmno+"_PERIOD WHERE LOGICALREF =" + Convert.ToInt32(barRadioComboboxPeriod.EditValue) + ") AND FICHETYPE NOT IN(6) AND  (IOCODE = 4  or FICHETYPE IN( 2,3)   )  AND  STOCKREF = " + Convert.ToInt32(drlotluStok["LOGICALREF"])), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
                if (dtCikisHareket.Rows.Count > 0)
                {

                   

                        //DataTable dtGirisBirimFiyat = Command.ReturnDTable(sqltext.MaliyetHesapGirisBirimMaliyet(" AND  LOTREF > 0 and IOCODE = 1  AND  ITEMREF = " + Convert.ToInt32(itemref), period["KOD"].ToString()), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");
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
                        try
                        {

                            int iocode = 4;
                            int lotref = Convert.ToInt32(drHareket["SLREF"]);

                            int itemreftest = Convert.ToInt32(drHareket["ITEMREF"]);

                            decimal miktar = Convert.ToDecimal(drHareket["MIKTAR"]) * -1;
                            decimal tutar = Convert.ToDecimal(drHareket["TUTAR"]) * -1;
                            //Bazı tohumlardaki çıkışlarda hatalar olduğunda miktarı bulunuyor ancak tutarı 0 oluyor. Bunların giriş hareketleri bulunmadığında hataya sebep olduğu için devreden çıkarıldı.
                            //if (tutar == 0)
                            //{
                            //    tutar = 0.01m;// continue;
                            //}
                            int branch = 0;
                            if (drHareket["BRANCH"] != null && drHareket["BRANCH"] != DBNull.Value)
                            {
                                branch = Convert.ToInt32(drHareket["BRANCH"].ToString());


                            }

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


                            int maliyethesapref = StaticMethods.MaliyetHesapInsert(period["KOD"].ToString(), versiyon, drHareket["TRCODE"].ToString(), iocode, Convert.ToInt32(itemref), miktar, tutar, lotref, unitekodu, null, null, null, branch);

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


                            dtAylikGirisMiktar = Command.ReturnDTable(Sqltext.UniteAylikGirisMiktar(period["KOD"].ToString(), versiyon, " AND BRANCH =" + branch + " AND LOTREF=" + lotref.ToString()), "Giriş Miktar");
                            //Ünite kategori bazında tutar bulundu
                            dtUniteTutar = Command.ReturnDTable(Sqltext.UniteAylikCikisTutar(period["KOD"].ToString(), versiyon, " AND BRANCH =" + branch + "  and LOTREF =" + lotref), "Unite Liste Gecici Son Tur");
                            //Ünite Dönem başı ve alış miktarı bulundu

                            foreach (DataRow drUniteTutar in dtUniteTutar.Rows)
                            {
                                decimal kategoritutar = Convert.ToDecimal(drUniteTutar["Tutar"]) * -1;
                                // TODO : Tohum Sarf Maliyeti Hesaplama Yöntemi Değiştirilecek.
                                decimal hesaplanantutar = (kategoritutar / Convert.ToDecimal(dtAylikGirisMiktar.Rows[0]["Miktar"])) * miktar * -1;
                                StaticMethods.MaliyetHesapKategoriInsert(period["KOD"].ToString(), versiyon, maliyethesapref, drUniteTutar["Kategori Kodu"].ToString(), Convert.ToDecimal(hesaplanantutar), iocode);
                            }

                            decimal kategoritoplam = 0;
                            DataTable dtkategoritoplam = Command.ReturnDTable(Sqltext.UniteKategoriToplamTutar(period["KOD"].ToString(), versiyon, "and MALIYETHESAPREF =" + maliyethesapref), "Unite Liste Gecici Son Tur");
                            if (dtkategoritoplam.Rows.Count == 0)
                            {
                                Logging.WriteToLog("Hata : 1000, ITEMREF: " + itemreftest + " , LOTREF : " + lotref);
                            }
                            else if (dtkategoritoplam.Rows[0]["Tutar"] == null || dtkategoritoplam.Rows[0]["Tutar"] == DBNull.Value)
                            {
                                Logging.WriteToLog("Hata : 1000, ITEMREF: " + itemreftest + " , LOTREF : " + lotref);
                            }
                            else
                            {
                                kategoritoplam = Convert.ToDecimal(dtkategoritoplam.Rows[0]["Tutar"]);
                                MaliyetHesapUpdate(period["KOD"].ToString(), versiyon, maliyethesapref, kategoritoplam);
                            }
                        }
                        catch (Exception ex)
                        {
                            Logging.WriteToLog("Hata : 1000, ITEMREF: " + 103316 + " " + ex.Message);
                        }
                    }
                  
                }
                //Dönem Başı Stoklar Şimdilik yok
                //  dtDonemBasi = Command.ReturnDTable(sqltext.DonemIcıHareketDokumu(" AND STOCKREF = " + Convert.ToInt32(drlotsuzStok["LOGICALREF"])), "vML_"+Sqltext.firmno+"_UNITEGIDERDAGILIM");

                //foreach (DataRow drHareket in dtHareket.Rows)
                //{
                //    MaliyetHesapInsert(period["KOD"].ToString(), drHareket["TRCODE"].ToString(), Convert.ToInt32(drlotsuzStok["LOGICALREF"]), Convert.ToDecimal(drHareket["MIKTAR"]), Convert.ToDecimal(drHareket["TUTAR"]));

                //} 
            }


        }

    }
}
