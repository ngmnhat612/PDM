using System.Collections.Generic;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class RecordTypeBLL
    {
        public static List<RecordType> GetAllRecordTypes()
        {
            return RecordTypeDAL.GetAllRecordTypes();
        }
    }
}
