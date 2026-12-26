using System;

namespace Documents_Шаповалова.Model
{
    public class Document
    {
        public int id { get; set; }
        public string src { get; set; }
        public string name { get; set; }

        // Вместо string user — код ответственного
        public int user_id { get; set; }

        public int id_document { get; set; }
        public DateTime date { get; set; }
        public int status { get; set; }
        public string vector { get; set; }
    }
}