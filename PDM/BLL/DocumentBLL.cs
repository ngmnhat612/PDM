using System.Collections.Generic;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class DocumentBLL
    {
        public static List<Document> GetAllDocuments()
        {
            return DocumentDAL.GetAllDocuments();
        }
    }
}
