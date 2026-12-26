using System;
using System.Collections.Generic;

namespace Documents_Шаповалова.Interfaces
{
    public interface IDocument
    {
        void Save(bool Update = false);
        List<Documents_Шаповалова.Classes.DocumentContext> AllDocuments();
        void Delete();
    }
}