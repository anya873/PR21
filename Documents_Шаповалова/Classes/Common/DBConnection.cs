using System;
using System.Data.OleDb;

namespace Documents_Шаповалова.Classes.Common
{
    public class DBConnection
    {
        public static readonly string Path =
            @"C:\Users\Student-A502.PERMAVIAT\Desktop\pr21\Documents_Шаповалова\Database.accdb";

        public static OleDbConnection Connection()
        {
            OleDbConnection oleDbConnection = new OleDbConnection(
                "Provider=Microsoft.ACE.OLEDB.12.0; Data Source=" + Path);
            oleDbConnection.Open();
            return oleDbConnection;
        }

        public static OleDbDataReader Query(string query, OleDbConnection connection)
        {
            return new OleDbCommand(query, connection).ExecuteReader();
        }

        public static void CloseConnection(OleDbConnection connection)
        {
            connection.Close();
        }
    }
}