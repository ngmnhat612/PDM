using System.Collections.Generic;
using PDM.DAL;
using PDM.DTO;

namespace PDM.BLL
{
    public class RecordBLL
    {
        public static List<Record> GetAllRecords()
        {
            return RecordDAL.GetAllRecords();
        }
    }
}
