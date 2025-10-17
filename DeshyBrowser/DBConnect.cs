using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;
using System.Diagnostics;
using System.Data;
using DBService.ORMProvider;
using System.IO;
using System.Security.Cryptography;
using DeshyBrowser;

namespace DBService
{

    //sealed 類別不可以被繼承
    public sealed class DBConnect
    {
        private string ERROR_CODE = "0";
        private string ERROR_TEXT = "Successfully";
        private int nOpenCount = 0;
        private static MySqlConnection connection;
        private string server;
        private string database;
        private string uid;
        private string password;
        private string port;
        private static string connectionString;
        public static string strKey = "12345678";
        public static string strIV = "Edward.K";
        private static string dbSetting;

        public static string selectdbname = "";

        public static string DBSETTING        

        {
            //get{return dbSetting;}
            set
            {
                dbSetting = value;
                Instance.Connection();
            }
        }

        
        private void Connection()
        {
            
            server = "58.114.80.69";            
            string get_Env = "el5data";            
            database = get_Env;
            uid = "root2";
            password = "pwdch@3307@654321";
            port = "3307";       
           
            connectionString = "SERVER=" + server + ";" + "DATABASE=" +
            database + ";" + "UID=" + uid + ";" + "PASSWORD=" + password + ";" + "PORT=" + port + ";Convert Zero Datetime=True";
            Debug.WriteLine(connectionString);
            string uri = connectionString;
            try
            {
                connection = new MySqlConnection(uri);
            }
            catch (Exception ex)
            {
                ERROR_CODE = "201";
                Debug.WriteLine(ex.ToString());
            }
        }


        DBConnect()
        {
            if (connection == null)
            {
                Connection();
            }


        }

        ~DBConnect()
        {
            if (connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
            }


        }

        class DBConnectNested
        {
            static DBConnectNested()
            {

            }

            internal static readonly DBConnect instance = new DBConnect();
        }


        public static DBConnect Instance
        {
            get
            {

                return DBConnectNested.instance;
            }
        }




        public ConnectionState State { get { return connection.State; } }




        public bool Open()
        {
            bool success = false;
            nOpenCount++;
            try
            {
                if (connection.State == ConnectionState.Closed)
                    connection.Open();
                success = true;
            }
            catch (Exception ex)
            {
                ERROR_CODE = "202";
                Debug.WriteLine(ERROR_CODE);
                return false;
            }
            return success;
        }


        public bool Close()
        {
            bool rntVal = false;
            nOpenCount--;
            if (nOpenCount > 0)
                return rntVal;
            try
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
                rntVal = true;
            }
            catch (Exception ex)
            {
                ERROR_CODE = "203";
                Debug.Write(ERROR_CODE);
                rntVal = false;
            }
            return rntVal;
        }




        public DataTable GetDataTableFromSQL(string strSQL)
        {
            DataSet ds = null;
            ds = ExecuteQuery(strSQL);
            if (ds.Tables.Count > 0)
            {
                return ds.Tables[0];
            }
            else
            {
                return null;
            }
        }

        public string TextToDB(string strValue)
        {
            if (!string.IsNullOrEmpty(strValue))
            {
                if (strValue.Contains("'"))
                {
                    strValue = strValue.Replace("'", "''");
                }
                if (strValue.Contains("\""))
                {
                    strValue = strValue.Replace("\"", @"""");
                }
                return strValue.Trim();
            }
            return null;
        }

        public string TextToDB1(string strValue)
        {
            if (!string.IsNullOrEmpty(strValue))
            {                
                if (strValue.Contains(@"\"))
                {
                    strValue = strValue.Replace(@"\", @"/");
                }
                return strValue.Trim();
            }
            return null;
        }

        public string TextToDB2(string strValue)
        {
            if (!string.IsNullOrEmpty(strValue))
            {
                if (strValue.Contains(@"\"))
                {
                    strValue = strValue.Replace(@"\", @"\\");
                }
                return strValue.Trim();
            }
            return null;
        }

        public DataSet ExecuteQuery(string strSQL)
        {


            MySqlCommand CMD = null;
            DataSet ds = null;
            MySqlDataAdapter da = null;

            try
            {
                ds = new DataSet();
                da = new MySqlDataAdapter(strSQL, connection);

                da.Fill(ds);
            }
            catch (Exception ex)
            {

                if (ds.Tables.Count > 0)
                {
                    ds.Tables[0].Rows.Clear();
                }
                Debug.Write(ex.Message.ToString());
            }
            finally
            {
                if (CMD != null)
                    CMD.Dispose();
            }
            return ds;
        }


        public string ErrorCode
        {
            get
            {
                return ERROR_CODE;
            }
            set
            {
                ERROR_CODE = value;
            }
        }

        public string ErrorText
        {
            get
            {
                return ERROR_TEXT;
            }
            set
            {
                ERROR_TEXT = value;
            }
        }

        public void ExecuteNoQuery(string strSQL)
        {

            ERROR_CODE = "0";
            ERROR_TEXT = "Successfully";
            MySqlCommand cmd = new MySqlCommand();
            MySqlTransaction tran = null;
            try
            {
                if (connection.State == ConnectionState.Closed)
                    connection.Open();
                tran = connection.BeginTransaction();
            }
            catch (Exception ex)
            {
                ERROR_CODE = "-1";
                return;
            }
            cmd.Connection = connection;
            cmd.Transaction = tran;

            try
            {

                //strSQL = "insert into clothes(商品型號,商品名稱,尺寸1) Values ('901099','GORUN2','10');";
                string strCombo = "START TRANSACTION; " + strSQL + " COMMIT;";
                cmd.CommandText = strCombo;
                cmd.ExecuteNonQuery();
                tran.Commit();
            }
            catch (MySqlException ex)
            {
                ERROR_CODE = ex.Number.ToString();
                ERROR_TEXT = ex.Message;
                tran.Rollback();
            }
            finally
            {
                if (cmd != null)
                    cmd.Dispose();
            }
        }

        public IDataReader ExecuteQuery(string Statement, Dictionary<string, object> Parameters)
        {
            try
            {
                MySqlCommand cmd = new MySqlCommand(Statement, connection);
                MySqlDataReader reader = null;
                if (Parameters != null)
                {
                    foreach (var param in Parameters)
                    {
                        var name = param.Key.StartsWith("@") ? param.Key : "@" + param.Key;
                        var val = param.Value ?? DBNull.Value;
                        if (cmd.Parameters.Contains(name))
                            cmd.Parameters[name].Value = val;
                        else
                            cmd.Parameters.AddWithValue(name, val);
                    }
                }
                reader = cmd.ExecuteReader();
                return reader;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }




        public DBConnectTransaction BeginTransaction()
        {
            ERROR_CODE = "0";
            ERROR_TEXT = "Successfully";
            DBConnectTransaction Trans = new DBConnectTransaction();
            MySqlTransaction trans = null;
            try
            {
                trans = connection.BeginTransaction();
                Trans.trans = trans;
            }
            catch (MySqlException ex)
            {
                ERROR_CODE = ex.Number.ToString();
                ERROR_TEXT = ex.Message;
                return null;
            }
            return Trans;
        }

        public void CommitTransaction(DBConnectTransaction Trans)
        {
            ERROR_CODE = "0";
            ERROR_TEXT = "Successfully";
            try
            {
                Trans.trans.Commit();
            }
            catch (MySqlException ex)
            {
                ERROR_CODE = ex.Number.ToString();
                ERROR_TEXT = ex.Message;
                Trans.trans.Rollback();
            }
            Trans.trans = null;
        }

        public void RollbackTransaction(DBConnectTransaction Trans)
        {
            ERROR_CODE = "0";
            ERROR_TEXT = "Successfully";
            if (Trans.trans == null)
            {
                ERROR_CODE = "1";
                return;
            }
            try
            {
                if (Trans.trans.Connection != null)
                {
                    Trans.trans.Rollback();
                }
            }
            catch (MySqlException ex)
            {
                ERROR_CODE = ex.Number.ToString();
                ERROR_TEXT = ex.Message;
                Trans.trans.Rollback();
            }
            Trans.trans = null;
        }

        public void ExecuteSQL(DBConnectTransaction Trans, string strSQL)
        {
            ERROR_CODE = "0";
            ERROR_TEXT = "Successfully";
            MySqlCommand cmd = new MySqlCommand();

            cmd.Connection = connection;
            cmd.Transaction = Trans.trans;

            try
            {
                cmd.CommandText = "DECLARE dummy VARCHAR2(1); temp VARCHAR2(256); BEGIN " + Environment.NewLine + strSQL + Environment.NewLine + " END;";
                cmd.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                ERROR_CODE = ex.Number.ToString();
                ERROR_TEXT = ex.Message;
                Trans.trans.Rollback();
            }
            finally
            {
                if (cmd != null)
                    cmd.Dispose();
            }
        }

        public DataSet ExecuteQueryAndAck(string strSQL)
        {
            DataSet ds = ExecuteQuery(strSQL);
            if (ds.Tables[0].Rows.Count == 0)
            {
                Debug.Write("查無資料\nNo record!" + "WARNING");

            }
            return ds;
        }

        public IEnumerable<T> SqlQuery<T>(string SqlString, Dictionary<string, object> Parameters) where T : new()
        {
            IDataReader IDR = null;
            try
            {
                ObjectBinding ObjectBinding = new ObjectBinding();

                IDR = ExecuteQuery(SqlString, Parameters);
                while (IDR.Read())
                {
                    T entity = new T();
                    ObjectBinding.DoObjectBinding<T>(ref IDR, ref entity);
                    yield return entity;
                }
            }
            finally
            {
                if (IDR != null)
                {
                    IDR.Close();
                    IDR.Dispose();
                }
            }
        }

        public IEnumerable<T> SqlScalar<T>(string Statement, Dictionary<string, object> Parameters)
        {
            IDataReader IDR = null;
            try
            {
                ObjectBinding ObjectBinding = new ObjectBinding();

                IDR = ExecuteQuery(Statement, Parameters);
                while (IDR.Read())
                {
                    T entity = (T)(IDR[0]);
                    yield return entity;
                }
            }
            finally
            {
                if (IDR != null)
                {
                    IDR.Close();
                    IDR.Dispose();
                }
            }
        }

        public DataTable GetInversedDataTable(DataTable table, string columnX,params string[] columnsToIgnore)
        {
            //Create a DataTable to Return
            DataTable returnTable = new DataTable();

            if (columnX == "")
                columnX = table.Columns[0].ColumnName;

            //Add a Column at the beginning of the table

            returnTable.Columns.Add(columnX);

            //Read all DISTINCT values from columnX Column in the provided DataTale
            List<string> columnXValues = new List<string>();

            //Creates list of columns to ignore
            List<string> listColumnsToIgnore = new List<string>();
            if (columnsToIgnore.Length > 0)
                listColumnsToIgnore.AddRange(columnsToIgnore);

            if (!listColumnsToIgnore.Contains(columnX))
                listColumnsToIgnore.Add(columnX);

            foreach (DataRow dr in table.Rows)
            {
                string columnXTemp = dr[columnX].ToString();
                //Verify if the value was already listed
                if (!columnXValues.Contains(columnXTemp))
                {
                    //if the value id different from others provided, add to the list of 
                    //values and creates a new Column with its value.
                    columnXValues.Add(columnXTemp);
                    returnTable.Columns.Add(columnXTemp);
                }
                else
                {
                    //Throw exception for a repeated value
                    throw new Exception("The inversion used must have " +
                                        "unique values for column " + columnX);
                }
            }

            //Add a line for each column of the DataTable

            foreach (DataColumn dc in table.Columns)
            {
                if (!columnXValues.Contains(dc.ColumnName) &&
                    !listColumnsToIgnore.Contains(dc.ColumnName))
                {
                    DataRow dr = returnTable.NewRow();
                    dr[0] = dc.ColumnName;
                    returnTable.Rows.Add(dr);
                }
            }

            //Complete the datatable with the values
            for (int i = 0; i < returnTable.Rows.Count; i++)
            {
                for (int j = 1; j < returnTable.Columns.Count; j++)
                {
                    returnTable.Rows[i][j] =
                      table.Rows[j - 1][returnTable.Rows[i][0].ToString()].ToString();
                }
            }

            return returnTable;
        }


        public DataTable GetInversedDataTable(DataTable table, string columnX,string columnY, string columnZ, string nullValue, bool sumValues)
        {
            //Create a DataTable to Return
            DataTable returnTable = new DataTable();

            if (columnX == "")
                columnX = table.Columns[0].ColumnName;

            //Add a Column at the beginning of the table
            returnTable.Columns.Add(columnY);


            //Read all DISTINCT values from columnX Column in the provided DataTale
            List<string> columnXValues = new List<string>();

            foreach (DataRow dr in table.Rows)
            {

                string columnXTemp = dr[columnX].ToString();
                if (!columnXValues.Contains(columnXTemp))
                {
                    //Read each row value, if it's different from others provided, add to 
                    //the list of values and creates a new Column with its value.
                    columnXValues.Add(columnXTemp);
                    returnTable.Columns.Add(columnXTemp);
                }
            }

            //Verify if Y and Z Axis columns re provided
            if (columnY != "" && columnZ != "")
            {
                //Read DISTINCT Values for Y Axis Column
                List<string> columnYValues = new List<string>();

                foreach (DataRow dr in table.Rows)
                {
                    if (!columnYValues.Contains(dr[columnY].ToString()))
                        columnYValues.Add(dr[columnY].ToString());
                }

                //Loop all Column Y Distinct Value
                foreach (string columnYValue in columnYValues)
                {
                    //Creates a new Row
                    DataRow drReturn = returnTable.NewRow();
                    drReturn[0] = columnYValue;
                    //foreach column Y value, The rows are selected distincted
                    DataRow[] rows = table.Select(columnY + "='" + columnYValue + "'");

                    //Read each row to fill the DataTable
                    foreach (DataRow dr in rows)
                    {
                        string rowColumnTitle = dr[columnX].ToString();

                        //Read each column to fill the DataTable
                        foreach (DataColumn dc in returnTable.Columns)
                        {
                            if (dc.ColumnName == rowColumnTitle)
                            {
                                //If Sum of Values is True it try to perform a Sum
                                //If sum is not possible due to value types, the value 
                                // displayed is the last one read
                                if (sumValues)
                                {
                                    try
                                    {
                                        drReturn[rowColumnTitle] =
                                             Convert.ToDecimal(drReturn[rowColumnTitle]) +
                                             Convert.ToDecimal(dr[columnZ]);
                                    }
                                    catch
                                    {
                                        drReturn[rowColumnTitle] = dr[columnZ];
                                    }
                                }
                                else
                                {
                                    drReturn[rowColumnTitle] = dr[columnZ];
                                }
                            }
                        }
                    }
                    returnTable.Rows.Add(drReturn);
                }
            }
            else
            {
                throw new Exception("The columns to perform inversion are not provided");
            }

            //if a nullValue is provided, fill the datable with it
            if (nullValue != "")
            {
                foreach (DataRow dr in returnTable.Rows)
                {
                    foreach (DataColumn dc in returnTable.Columns)
                    {
                        if (dr[dc.ColumnName].ToString() == "")
                            dr[dc.ColumnName] = nullValue;
                    }
                }
            }

            return returnTable;
        }


        public bool ExecuteCmd(string Statement, Dictionary<string, object> Parameters)
        {
            MySqlCommand CMD = null;
            try
            {
                CMD = new MySqlCommand(Statement, connection);
                if (Parameters != null)
                {
                    foreach (var kv in Parameters)
                    {
                        var name = kv.Key.StartsWith("@") ? kv.Key : "@" + kv.Key;
                        var val = kv.Value ?? DBNull.Value;

                        if (CMD.Parameters.Contains(name))
                            CMD.Parameters[name].Value = val;       // 已存在就覆寫，避免重複加入例外
                        else
                            CMD.Parameters.AddWithValue(name, val); // 一般情況用 AddWithValue
                    }
                }
                CMD.CommandText = "DECLARE dummy VARCHAR2(1); temp VARCHAR2(256); BEGIN " + Environment.NewLine + Statement + Environment.NewLine + " END;";
                CMD.ExecuteReader();
                return true;
            }
            catch (Exception ex)
            {
                ERROR_CODE = "204";
                return false;
            }
            finally
            {
                if (CMD != null)
                    CMD.Dispose();
            }
        }



        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="_strQ"></param>
        /// <returns></returns>
        public static string Encrypt(string _strQ)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(_strQ);
            MemoryStream ms = new MemoryStream();
            DESCryptoServiceProvider tdes = new DESCryptoServiceProvider();
            CryptoStream encStream = new CryptoStream(ms, tdes.CreateEncryptor(Encoding.UTF8.GetBytes(strKey), Encoding.UTF8.GetBytes(strIV)), CryptoStreamMode.Write);
            encStream.Write(buffer, 0, buffer.Length);
            encStream.FlushFinalBlock();
            return Convert.ToBase64String(ms.ToArray()).Replace("+", "%");
        }
        /// <summary>
        /// 解密
        /// </summary>
        /// <param name="_strQ"></param>
        /// <returns></returns>
        public static string Decrypt(string _strQ)
        {
            _strQ = _strQ.Replace("%", "+");
            byte[] buffer = Convert.FromBase64String(_strQ);
            MemoryStream ms = new MemoryStream();
            DESCryptoServiceProvider tdes = new DESCryptoServiceProvider();
            CryptoStream encStream = new CryptoStream(ms, tdes.CreateDecryptor(Encoding.UTF8.GetBytes(strKey), Encoding.UTF8.GetBytes(strIV)), CryptoStreamMode.Write);
            encStream.Write(buffer, 0, buffer.Length);
            encStream.FlushFinalBlock();
            return Encoding.UTF8.GetString(ms.ToArray());
        }

    }


    public class DBConnectTransaction
    {
        public MySqlTransaction trans { get; set; }
    }
}
