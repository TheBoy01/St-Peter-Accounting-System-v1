using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Common;
using System.Data;
using System.Data.OleDb;

namespace SPASv1.Repository.Utility
{
    public class MSExcelDBManager
    {
        #region Private Member Variables

        //private string dataProvider;
        private string connectionString;

        //private StringBuilder SQL;
        //private DbDataReader dr;
        //private DbDataAdapter da;
        //private DbCommand cmd;
        //private DbConnection conn;
        //private DbProviderFactory factory;

        #endregion

        //private void OpenConnection()
        //{
        //    try
        //    {
        //        conn.Open();
        //    }
        //    catch (InvalidOperationException InvalidOperationExceptionErr)
        //    {
        //        throw new Exception(InvalidOperationExceptionErr.Message, InvalidOperationExceptionErr.InnerException);
        //    }
        //}

        //private void CloseConnection()
        //{
        //    try
        //    {
        //        if (conn.State == ConnectionState.Open)
        //            conn.Close();

        //    }
        //    catch (InvalidOperationException InvalidOperationExceptionErr)
        //    {
        //        throw new Exception(InvalidOperationExceptionErr.Message, InvalidOperationExceptionErr.InnerException);
        //    }

        //}

        //private void InitializeCommand()
        //{
        //    if (cmd == null)
        //    {
        //        try
        //        {
        //            cmd = factory.CreateCommand();
        //            cmd.Connection = conn;
        //            cmd.CommandText = SQL.ToString();
        //            cmd.CommandTimeout = 1000;
        //        }
        //        catch (DbException sqlExceptionErr)
        //        {
        //            throw new Exception(sqlExceptionErr.Message, sqlExceptionErr.InnerException);
        //        }

        //    }
        //}

        //public void ExecuteQuery(string SQLQuery)
        //{
        //    try
        //    {
        //        SQL = SQLQuery;
        //        OpenConnection();
        //        InitializeCommand();
        //        //cmd.Prepare();
        //        //cmd.CommandTimeout = 5000;
        //        cmd.ExecuteNonQuery();
        //    }
        //    catch (DbException SqlExceptionErr)
        //    {
        //        throw new Exception(SqlExceptionErr.Message, SqlExceptionErr.InnerException);
        //    }
        //    finally
        //    {
        //        CloseConnection();

        //        cmd.Dispose();
        //        cmd = null;
        //    }
        //}

        //private void InitializeDataAdapter()
        //{
        //    try
        //    {
        //        da = factory.CreateDataAdapter();
        //        da.SelectCommand = cmd;
        //    }
        //    catch (DbException sqlExceptionErr)
        //    {
        //        throw new Exception(sqlExceptionErr.Message, sqlExceptionErr.InnerException);
        //    }
        //}

        public MSExcelDBManager(string DataSource)
        {
            //connectionString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + @DataSource + ";Extended Properties='Excel 8.0;IMEX=1;';";

            //dataProvider = "System.Data.OleDb";
            //factory = DbProviderFactories.GetFactory(dataProvider);
            //connectionString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + @DataSource + ";Extended Properties=Excel 8.0;";
            //conn = factory.CreateConnection();
            //conn.ConnectionString = connectionString;

            connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + @DataSource + ";Extended Properties=Excel 12.0 Xml;"; //HDR=YES;IMEX=1;';
        }

        public DataTable FetchData(StringBuilder SQLQuery)
        {
            DataTable _dt = new DataTable();
            OleDbConnection _conn = new OleDbConnection(connectionString);
            OleDbCommand _cmd;
            OleDbDataAdapter _adapter;

            try
            {
                _conn.Open();
                _cmd = new OleDbCommand(SQLQuery.ToString(), _conn);
                _adapter = new OleDbDataAdapter();
                _adapter.SelectCommand = _cmd;
                _adapter.Fill(_dt);
                _adapter.Dispose();
                _cmd.Dispose();

                return _dt;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
            finally
            {
                _conn.Close();
            }


            //try
            //{
            //    conn = factory.CreateConnection(); //
            //    conn.ConnectionString = connectionString; //

            //    SQL = SQLQuery;
            //    OpenConnection();
            //    InitializeCommand();
            //    InitializeDataAdapter();
            //    da.Fill(dt);
            //    return dt;
            //}
            //catch (DbException sqlExceptionErr)
            //{
            //    throw new Exception(sqlExceptionErr.Message, sqlExceptionErr.InnerException);
            //}
            //finally
            //{
            //    CloseConnection();

            //    cmd.Dispose();
            //    cmd = null;

            //    da.Dispose();
            //    da = null;

            //    dt.Dispose();
            //    dt = null;
            //}

        }
    }
}
