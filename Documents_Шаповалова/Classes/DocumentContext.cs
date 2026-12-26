using System;
using System.Collections.Generic;
using System.Data.OleDb;
using Documents_Шаповалова.Model;

namespace Documents_Шаповалова.Classes
{
    public class DocumentContext : Document, IDisposable
    {
        public List<DocumentContext> AllDocuments()
        {
            List<DocumentContext> allDocuments = new List<DocumentContext>();
            OleDbConnection connection = Common.DBConnection.Connection();
            OleDbDataReader dataDocuments =
                Common.DBConnection.Query("SELECT * FROM [Документы]", connection);

            while (dataDocuments.Read())
            {
                DocumentContext newDocument = new DocumentContext();
                newDocument.id = dataDocuments.GetInt32(0);
                newDocument.src = dataDocuments.GetString(1);
                newDocument.name = dataDocuments.GetString(2);
                newDocument.user_id = dataDocuments.GetInt32(3);      // Код ответственного
                newDocument.id_document = dataDocuments.GetInt32(4);
                newDocument.date = dataDocuments.GetDateTime(5);
                newDocument.status = dataDocuments.GetInt32(6);
                newDocument.vector = dataDocuments.GetString(7);
                allDocuments.Add(newDocument);
            }

            Common.DBConnection.CloseConnection(connection);
            return allDocuments;
        }

        public void Save(bool Update = false)
        {
            if (Update)
            {
                OleDbConnection connection = Common.DBConnection.Connection();
                Common.DBConnection.Query(
                    "UPDATE [Документы] SET " +
                    $"[Изображение] = '{this.src}', " +
                    $"[Наименование] = '{this.name}', " +
                    $"[Код ответственного] = {this.user_id}, " +
                    $"[Код документа] = {this.id_document}, " +
                    $"[Дата поступления] = '{this.date:dd.MM.yyyy}', " +
                    $"[Статус] = {this.status}, " +
                    $"[Направление] = '{this.vector}' " +
                    $"WHERE [Код] = {this.id}", connection);
                Common.DBConnection.CloseConnection(connection);
            }
            else
            {
                OleDbConnection connection = Common.DBConnection.Connection();
                Common.DBConnection.Query(
                    "INSERT INTO [Документы] " +
                    "([Изображение], [Наименование], [Код ответственного], [Код документа], " +
                    "[Дата поступления], [Статус], [Направление]) VALUES (" +
                    $"'{this.src}', " +
                    $"'{this.name}', " +
                    $"{this.user_id}, " +
                    $"{this.id_document}, " +
                    $"'{this.date:dd.MM.yyyy}', " +
                    $"{this.status}, " +
                    $"'{this.vector}')", connection);
                Common.DBConnection.CloseConnection(connection);
            }
        }

        public void Delete()
        {
            OleDbConnection connection = Common.DBConnection.Connection();
            Common.DBConnection.Query(
                $"DELETE FROM [Документы] WHERE [Код] = {this.id}", connection);
            Common.DBConnection.CloseConnection(connection);
        }

        public void Dispose() { }
    }
}