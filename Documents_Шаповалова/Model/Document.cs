using System;

namespace Documents_Шаповалова.Model
{
    public class Document
    {
        public int id { get; set; }
        public string src { get; set; }
        public string name { get; set; }
        public int user_id { get; set; }       // ← код ответственного (число)
        public int id_document { get; set; }
        public DateTime date { get; set; }
        public int status { get; set; }
        public string vector { get; set; }
    }
}