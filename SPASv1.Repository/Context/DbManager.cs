using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Common;
using SPASv1.Domain.Model;
using System.Data;

namespace SPASv1.Repository.Context
{
    public class DbManager:IDisposable
    {

        private string dataprovider;
        private string connectionString;
        private bool disposedValue = false;

        private DbProviderFactory factory;
        private DbDataReader dr;
        private DbDataAdapter da;
        private DbCommand cmd;
        private DbConnection conn;
        private string sql;
        private string dataProvider;
        private string SQL;

        public DbManager(string Datasource, string DbPassword)
        {
            dataprovider = "System.Data.OleDb";
            factory = DbProviderFactories.GetFactory(dataprovider);
            //connectionString = @"Provider=Micorsoft.Jet.OLEDB.4.0;Data Source = " + Datasource + ";Persist Security Info=True;Mode=Share Deny Read|Share Deny Write;Jet OLEDB:Database Password =" + DbPassword;
            //connectionString = @"Provider=Micorsoft.Jet.OLEDB.4.0;Data Source = " + Datasource + ";Database Password =" + DbPassword;
            connectionString = @"Provider=Micorsoft.Jet.OLEDB.4.0;Data Source = C:\Users\Marchiam\Desktop\DeCompressor\STA.MA04182017103117A.MDB;Persist Security Info=True;Mode=Share Deny Read|Share Deny Write;Jet OLEDB:Database Password =" + DbPassword;
            conn = factory.CreateConnection();
            conn.ConnectionString = connectionString;
        }

        public DbManager(DBConnectionString _ConnectionString)
        {
            dataProvider = "System.Data.SqlClient";
            factory = DbProviderFactories.GetFactory(_ConnectionString.DBDataProvider); //dataProvider);
            connectionString = @"Data Source=" + _ConnectionString.ServerName +
                                ";Initial Catalog=" + _ConnectionString.DataSource +
                                ";User ID=" + _ConnectionString.UserID +
                                ";Password=" + _ConnectionString.Password +
                                ";Connection TimeOut=600";

            conn = factory.CreateConnection();
            conn.ConnectionString = connectionString;
        }

        //ODBC Connection
        public DbManager(string DataSource, string UserID, string Password)
        {
            dataProvider = "System.Data.Odbc";
            factory = DbProviderFactories.GetFactory(dataProvider);
            connectionString = @"DSN=" + DataSource + ";Uid=" + UserID + ";pwd=" + Password;
            conn = factory.CreateConnection();
            conn.ConnectionString = connectionString;
        }

        //SQL Server - MySQL Connection
        public DbManager(string DBDataProvider,
                         string ServerName,
                         string DataSource,
                         string UserID,
                         string Password)
        {
            switch (DBDataProvider)
            {
                case "System.Data.SqlClient":
                    {
                        dataProvider = "System.Data.SqlClient";
                        factory = DbProviderFactories.GetFactory(dataProvider);
                        connectionString = @"Data Source=" + ServerName +
                                            ";Initial Catalog=" + DataSource +
                                            ";User ID=" + UserID +
                                            ";Password=" + Password +
                                            ";Connection TimeOut=600";

                        conn = factory.CreateConnection();
                        conn.ConnectionString = connectionString;
                    }
                    break;

                case "MySql.Data.MySqlClient":
                    {
                        dataProvider = "MySql.Data.MySqlClient";
                        factory = DbProviderFactories.GetFactory(dataProvider);
                        connectionString = @"Server=" + ServerName +
                                            ";Database=" + DataSource +
                                            ";Uid=" + UserID +
                                            ";Pwd=" + Password +
                                            ";Connection TimeOut=1200000";
                        conn = factory.CreateConnection();
                        conn.ConnectionString = connectionString;
                    }
                    break;

                default:
                    {
                        dataProvider = string.Empty;
                        factory = DbProviderFactories.GetFactory(dataProvider);
                        connectionString = string.Empty;
                        conn = factory.CreateConnection();
                        conn.ConnectionString = connectionString;
                    }
                    break;

            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        private void openConnection()
        {
            try
            {
                conn.Open();
            }
            catch (InvalidOperationException InvalidOperationException)
            {

                throw new Exception(InvalidOperationException.Message, InvalidOperationException.InnerException);
            }
        }

        private void closeConnection()
        {
            try
            {
                conn.Close();
            }
            catch (InvalidOperationException InvalidOperationException)
            {

                throw new Exception(InvalidOperationException.Message, InvalidOperationException.InnerException);
            }
        }
        private void initializedCommand()
        {
            try
            {
                cmd = factory.CreateCommand();
                cmd.Connection = conn;
                cmd.CommandText = sql;
                cmd.CommandTimeout = 0;
            }
            catch (DbException sqlExceptionErr)
            {

                throw new Exception(sqlExceptionErr.Message, sqlExceptionErr.InnerException);
            }
        }

        private void initializedAdapter()
        {
            try
            {
                da = factory.CreateDataAdapter();
                da.SelectCommand = cmd;
            }
            catch (DbException DbException)
            {

                throw new Exception(DbException.Message, DbException.InnerException);
            }
        }

        public void ExecuteQuery(string sqlQuery)
        {
            try
            {
                sql = sqlQuery;
                openConnection();
                initializedCommand();
                cmd.ExecuteNonQuery();
            }
            catch (DbException sqlError)
            {

                throw new Exception(sqlError.Message, sqlError.InnerException);
            }
            finally
            {
                closeConnection();
                cmd.Dispose();
                cmd = null;

            }
        }

        public enum DatabaseProvider
        {
            SqlClient = 1,
            MySqlClient = 2,
            ODBC = 3,
            OleDb = 4
        }


        #region Private Methods

        private void OpenConnection()
        {
            try
            {
                conn.Open();
            }
            catch (InvalidOperationException InvalidOperationExceptionErr)
            {
                throw new Exception(InvalidOperationExceptionErr.Message, InvalidOperationExceptionErr.InnerException);
            }
        }

        private void CloseConnection()
        {
            try
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();

            }
            catch (InvalidOperationException InvalidOperationExceptionErr)
            {
                throw new Exception(InvalidOperationExceptionErr.Message, InvalidOperationExceptionErr.InnerException);
            }

        }

        private void InitializeCommand()
        {
            if (cmd == null)
            {
                try
                {
                    cmd = factory.CreateCommand();
                    cmd.Connection = conn;
                    cmd.CommandText = SQL;
                    cmd.CommandTimeout = 1000;
                }
                catch (DbException sqlExceptionErr)
                {
                    throw new Exception(sqlExceptionErr.Message, sqlExceptionErr.InnerException);
                }

            }
        }

        private void InitializeDataAdapter()
        {
            try
            {
                da = factory.CreateDataAdapter();
                da.SelectCommand = cmd;
            }
            catch (DbException sqlExceptionErr)
            {
                throw new Exception(sqlExceptionErr.Message, sqlExceptionErr.InnerException);
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposedValue)
            {
                if (disposing == true)
                {
                    if (dr != null)
                    {
                        dr.Close();
                        dr = null;
                    }

                    if (da != null)
                    {
                        da.Dispose();
                        da = null;
                    }

                    if (cmd != null)
                    {
                        cmd.Dispose();
                        cmd = null;
                    }

                    if (conn != null)
                    {
                        conn.Close();
                        conn = null;
                    }

                    if (factory != null)
                    {
                        factory = null;
                    }
                }
            }
        }

        #endregion

        #region Public Functions

        public DataTable FetchData(string SQLQuery)
        {
            DataTable dt = new DataTable();

            try
            {
                SQL = SQLQuery;
                OpenConnection();
                InitializeCommand();
                InitializeDataAdapter();
                da.Fill(dt);
                return dt;
            }
            catch (DbException sqlExceptionErr)
            {
                throw new Exception(sqlExceptionErr.Message, sqlExceptionErr.InnerException);
            }
            finally
            {
                CloseConnection();

                cmd.Dispose();
                cmd = null;

                da.Dispose();
                da = null;

                dt.Dispose();
                dt = null;
            }

        }

        public string FetchScalar(string SQLQuery)
        {
            try
            {
                SQL = SQLQuery;
                OpenConnection();
                InitializeCommand();
                dr = cmd.ExecuteReader();
                if (dr.Read() == true)
                {
                    return dr[0].ToString();
                }
                else
                {
                    return string.Empty;
                }
            }
            catch (DbException SqlExceptionErr)
            {
                throw new Exception(SqlExceptionErr.Message, SqlExceptionErr.InnerException);
            }
            finally
            {
                dr = null;
                CloseConnection();
                cmd.Dispose();
                cmd = null;
            }
        }

        public bool RecordExist(string SQLQuery)
        {
            try
            {
                SQL = SQLQuery;
                OpenConnection();
                InitializeCommand();
                dr = cmd.ExecuteReader();
                if (dr.HasRows == true)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (DbException SqlExceptionErr)
            {
                throw new Exception(SqlExceptionErr.Message, SqlExceptionErr.InnerException);
            }
            finally
            {
                CloseConnection();

                cmd.Dispose();
                cmd = null;

                dr.Close();
                dr = null;

            }
        }

        #endregion
    }
}
