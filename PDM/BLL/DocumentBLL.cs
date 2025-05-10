using System.Collections.Generic;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class DocumentBLL
    {
        public static List<DocumentDataGridViewDTO> GetAllDocuments()
        {
            return DocumentDAL.GetAllDocuments();
        }
    }
}
