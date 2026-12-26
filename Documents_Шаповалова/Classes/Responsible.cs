using System.Collections.Generic;
using System.Data.OleDb;

namespace Documents_Шаповалова.Classes
{
    public class Responsible
    {
        public int id { get; set; }
        public string fio { get; set; }

        public List<Responsible> AllResponsibles()
        {
            List<Responsible> list = new List<Responsible>();
            OleDbConnection connection = Common.DBConnection.Connection();
            OleDbDataReader reader =
                Common.DBConnection.Query("SELECT * FROM [Ответственные]", connection);

            while (reader.Read())
            {
                Responsible r = new Responsible();
                r.id = reader.GetInt32(0);
                r.fio = reader.GetString(1);
                list.Add(r);
            }

            Common.DBConnection.CloseConnection(connection);
            return list;
        }
    }
}