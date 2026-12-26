using System;
using System.Collections.Generic;
using System.Data.OleDb;
using Documents_Шаповалова.Model;

namespace Documents_Шаповалова.Classes
{
    public class ResponsibleContext : Responsible, IDisposable
    {
        public List<ResponsibleContext> AllResponsibles()
        {
            List<ResponsibleContext> list = new List<ResponsibleContext>();
            OleDbConnection connection = Common.DBConnection.Connection();
            OleDbDataReader reader =
                Common.DBConnection.Query("SELECT * FROM [Ответственные]", connection);

            while (reader.Read())
            {
                ResponsibleContext r = new ResponsibleContext();
                r.id = reader.GetInt32(0);
                r.fio = reader.GetString(1);
                list.Add(r);
            }

            Common.DBConnection.CloseConnection(connection);
            return list;
        }

        public void Save(bool Update = false)
        {
            if (Update)
            {
                OleDbConnection connection = Common.DBConnection.Connection();
                Common.DBConnection.Query(
                    "UPDATE [Ответственные] SET " +
                    $"[ФИО] = '{this.fio}' " +
                    $"WHERE [Код] = {this.id}", connection);
                Common.DBConnection.CloseConnection(connection);
            }
            else
            {
                OleDbConnection connection = Common.DBConnection.Connection();
                Common.DBConnection.Query(
                    "INSERT INTO [Ответственные] ([ФИО]) VALUES (" +
                    $"'{this.fio}')", connection);
                Common.DBConnection.CloseConnection(connection);
            }
        }

        public void Delete()
        {
            OleDbConnection connection = Common.DBConnection.Connection();
            Common.DBConnection.Query(
                $"DELETE FROM [Ответственные] WHERE [Код] = {this.id}", connection);
            Common.DBConnection.CloseConnection(connection);
        }

        public void Dispose() { }
    }
}