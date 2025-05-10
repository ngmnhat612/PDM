using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class DocumentTypeBLL
    {
        public static List<DocumentType> GetAllDocumentTypes()
        {
            return DocumentTypeDAL.GetAllDocumentTypes();
        }
    }
}
