using DevExpress.Xpf.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;

namespace Maliyet
{
    class Command
    {



        private static SqlCommand Komut;
        static Command()
        {
            try
            {
                Connection.Connect();
            }
            catch (Exception)
            {

                DXMessageBox.Show("Bağlıntı Kurulamadı");
            }

        }

        ~Command()
        {

        }
        public static void Yoket()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();


        }
        public static DataSet DatasetRead(string Query, string Table)
        {
            DataSet ds = new DataSet();
            SqlDataAdapter da = new SqlDataAdapter(Query, Connection.sqlcon);
            da.Fill(ds, Table);
            return ds;
        }
        public static int ReturnCode(string TableName, string col)
        {
            string query = " select isnull(max(convert(integer," + col + ")),0) +1 from " + TableName;
            int cod = Command.ReturnScalar(query);
            return cod;

        }

        public static int ReturnScalar(string sql)
        {
            int Result = 0;
            try
            {
                Connection.Open();
                Komut = new SqlCommand(sql, Connection.sqlcon);
                Result = (int)Komut.ExecuteScalar();
            }
            catch (Exception ex) { }
            finally
            {
                Connection.Close();
            }
            return Result;
        }
        public static MemoryStream ReturnMemoryStream(SqlCommand cmd)
        {
            MemoryStream memoryStream = new MemoryStream();
            Connection.Open();
            try
            {
                using (SqlConnection cn = new SqlConnection(Connection.ConnectionString))
                {
                    cn.Open();
                    cmd.Connection = cn;
                    using (var sqlQueryResult = cmd.ExecuteReader())
                        if (sqlQueryResult != null)
                        {
                            sqlQueryResult.Read();
                            var blob = new Byte[(sqlQueryResult.GetBytes(0, 0, null, 0, int.MaxValue))];
                            sqlQueryResult.GetBytes(0, 0, blob, 0, blob.Length);
                            //using (var fs = new MemoryStream(memoryStream, FileMode.Create, FileAccess.Write)) {
                            memoryStream.Write(blob, 0, blob.Length);
                            //}
                        }
                }
                //Connection.Open();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                //Connection.Close();
            }
            return memoryStream;
        }

        public static object ReturnScalar(SqlCommand cmd)
        {
            object Result = null;
            try
            {
                using (SqlConnection cn = new SqlConnection(Connection.ConnectionString))
                {

                    cn.Open();
                    cmd.Connection = cn;
                    Result = cmd.ExecuteScalar();
                }
                //Connection.Open();

            }
            catch  
            {
                throw  ;
            }
            finally
            {
                //Connection.Close();
            }
            return Result;
        }

        public static void DataFiil(DataTable dt, string Query)
        {
            SqlDataAdapter da = new SqlDataAdapter(Query, Connection.sqlcon);
            da.Fill(dt);

        }
        public static SqlDataAdapter ReturnAdapter(string Query)
        {
            SqlDataAdapter da = new SqlDataAdapter(Query, Connection.sqlcon);
            return da;

        }
        public static DataTable ReturnTable(string Query)
        {

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(Query, Connection.sqlcon);
            da.Fill(dt);
            return dt;
        }
        public static DataTable ReturnTable(SqlCommand command)
        {
            command.Connection = Connection.sqlcon;
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(command);
            da.Fill(dt);
            return dt;
        }
        public static string Bossas(object Deger)
        {
            string sonuc;
            if (Deger == null || Deger.ToString().Length == 0)
                sonuc = "";
            sonuc = Deger.ToString();
            return sonuc;
        }

        public static Int32 Bossai(object Deger)
        {
            Int32 sonuc = 0;
            if (Deger == null || Deger.ToString().Length == 0)
                sonuc = 0;
            else
                sonuc = Convert.ToInt32(Deger);
            return sonuc;
        }
         
        public static void GuncellemeTBDC(int Tip, SqlDataAdapter da, DataTable dt, SqlCommand sorgu)
        {
            if (Tip == 0)
            {
                sorgu.Connection = Connection.sqlcon;
                da.SelectCommand = sorgu;
                da.Fill(dt);
            }
            if (Tip == 1)
            {
                dt.Clear();
                sorgu.Connection = Connection.sqlcon;
                da.SelectCommand = sorgu;
                da.Fill(dt);

            }

        }

       
        public static object ReturnObject(string sql)
        {
            object Result = 0;
            try
            {
                Connection.Open();

                Komut = new SqlCommand(sql, Connection.sqlcon);
                Komut.CommandTimeout = 0;
                Result = Komut.ExecuteScalar();
            }
            catch  { throw;}
            finally { Connection.Close(); }
            return Result;
        }

        public static ArrayList ReturnArray(string sql)
        {
            ArrayList arr = new ArrayList();
            try
            {
                Connection.Open();
                Komut = new SqlCommand(sql, Connection.sqlcon);
                SqlDataReader dr = Komut.ExecuteReader();
                int Colum = dr.FieldCount;
                while (dr.Read())
                {
                    for (int i = 0; i < Colum; i++)
                    {
                        arr.Add(dr[i]);
                    }
                }
            }
            catch (Exception ex) { }
            finally { Connection.Close(); }
            return arr;
        }
        public static void guncelle(int id)
        {

        }
        public static int ReturnRef(string TableName)
        {
            string query = " SELECT  ISNULL(MAX(LASTREF),0) + 1 FROM " + TableName;
            int id = Command.ReturnScalar(query);
            SetRef(TableName, id);
            return id;
        }
        public static void SetRef(string TableName, int id)
        {
            string query = " update " + TableName + " set LASTREF = " + id.ToString() + " WHERE id=1";
            Command.CommandQuery(query);
        }

        public static int ReturnOda(string TableName)
        {
            string query = " SELECT  ISNULL(MAX(ODAREF),0) + 1 FROM " + TableName;
            int id = Command.ReturnScalar(query);
            SetOda(TableName, id);
            return id;
        }
        public static void SetOda(string TableName, int id)
        {
            string query = " update " + TableName + " set ODAREF = " + id.ToString() + " WHERE ID=1";
            Command.CommandQuery(query);
        }
        //CARİ
        public static int Returncar(string TableName)
        {
            string query = " SELECT  ISNULL(MAX(CARINO),0) + 1 FROM " + TableName;
            int id = Command.ReturnScalar(query);
            SetRef(TableName, id);
            return id;
        }

        public static void Setcar(string TableName, int id)
        {
            string query = " update " + TableName + " set CARINO = " + id.ToString() + " WHERE ID=1";
            Command.CommandQuery(query);
        }


        public static int ReturnCari(string TableName, string col)
        {
            string query = " select isnull(MAX(CONVERT(INTEGER,RIGHT(" + col + ",11))),0) + 1 from " + TableName + "";
            int cod = ReturnScalar(query);
            return cod;

        }
        public static int CommandQuery(string sql)
        {
            int s = 0;
            try
            {
                if (sql != "")
                {
                    //Connection.Open();
                    using (SqlConnection cn = new SqlConnection(Connection.ConnectionString))
                    {
                        cn.Open();
                        Komut = new SqlCommand(sql, cn);
                        s = Komut.ExecuteNonQuery();

                    }


                }
            }
            catch (Exception ex)
            {
                DXMessageBox.Show("Bağlantı hatası : " + ex.Message);
            }
            finally
            { //Connection.Close();
            }
            return s;
        }
        public static object ExecuteScalar(string sql)
        {
            object s = null;
            try
            {
                if (sql != "")
                {
                    //Connection.Open();
                    using (SqlConnection cn = new SqlConnection(Connection.ConnectionString))
                    {
                        cn.Open();
                        Komut = new SqlCommand(sql, cn);
                        s = Komut.ExecuteScalar();

                    }


                }
            }
            catch (Exception ex)
            {
                DXMessageBox.Show("Bağlantı hatası : " + ex.Message);
            }
            finally
            { //Connection.Close();
            }
            return s;
        }

        public static int CommandQuery(SqlCommand cmd)
        {
            int s = 0;
            try
            {
                using (SqlConnection cn = new SqlConnection(Connection.ConnectionString))
                {
                    cmd.Connection = cn;
                    cn.Open();
                    cmd.CommandTimeout = 0;
                    s = cmd.ExecuteNonQuery();

                }


           }
            catch (Exception ex)
            {
              DXMessageBox.Show("Bağlantı hatası : " + ex.Message+ " " +cmd.CommandText);
            }
            //finally { Connection.Close(); }
            return s;
        }
        public static object ExecuteScalarObject(SqlCommand cmd)
        {
            object s = 0;
            try
            {
                using (SqlConnection cn = new SqlConnection(Connection.ConnectionString))
                {
                    cmd.Connection = cn;
                    cn.Open();
                    s = cmd.ExecuteScalar();

                }


            }
            catch (Exception ex)
            {
                DXMessageBox.Show("Bağlantı hatası : " + ex.Message);
            }
            finally { Connection.Close(); }
            return s;
        }
        public static int ExecuteScalar(SqlCommand cmd)
        {
            int s = 0;
            try
            {
                using (SqlConnection cn = new SqlConnection(Connection.ConnectionString))
                {
                    cmd.Connection = cn;
                    cn.Open();
                    s = Convert.ToInt32( cmd.ExecuteScalar());

                }


            }
            catch (Exception ex)
            {
                DXMessageBox.Show("Bağlantı hatası : " + ex.Message);
            }
            finally { Connection.Close(); }
            return s;
        }
        
        public static int ReturnPartiNo(string TableName, string col)
        {
            string query = " select isnull(MAX(CONVERT(INTEGER,RIGHT(" + col + ",6))),0) + 1 from " + TableName + " ";
            int cod = ReturnScalar(query);
            return cod;

        }
        public static int ReturnIrsaliye(string TableName, string col)
        {
            string query = " select isnull(MAX(CONVERT(INTEGER,RIGHT(" + col + ",6))),0) + 1 from " + TableName + " ";
            int cod = ReturnScalar(query);
            return cod;

        }
       
        private static SqlDataAdapter Adap;
        public static DataTable ReturnDTable(string sql, string TableName)
        {

            using (SqlConnection cn = new SqlConnection(Connection.ConnectionString))
            {

                DataTable dt = new DataTable(TableName);
                try
                {
                    Adap = new SqlDataAdapter(sql, cn);

                    Adap.SelectCommand.CommandTimeout = 0;
                    Adap.Fill(dt);
                }
                catch (Exception ex)
                {
                    DXMessageBox.Show(ex.Message);
                }
                return dt;
            }
        }
        public static DataTable ReturnDTableWithProcedure(SqlCommand cmd, string TableName)
        {

            using (SqlConnection cn = new SqlConnection(Connection.ConnectionString))
            {
                cmd.Connection = cn;

                DataTable dt = new DataTable(TableName);
                try
                {
                    Adap = new SqlDataAdapter(cmd);

                    Adap.SelectCommand.CommandTimeout = 0;

                    Adap.Fill(dt);
                }
                catch (Exception ex)
                {
                    DXMessageBox.Show(ex.Message);
                }
                return dt;
            }
        }
        
    }
}
