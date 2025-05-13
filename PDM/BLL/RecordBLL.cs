using System;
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

        // Thêm hồ sơ mới
        public static bool AddRecord(int userID, string recordCode, string recordName, int recordTypeID, int projectID, string recordStatus, DateTime recordCreationDate, DateTime recordReleaseDate, DateTime recordExpiryDate, int recordVersion, string recordDescription, string recordNote)
        {
            return RecordDAL.AddRecord(userID, recordCode, recordName, recordTypeID, projectID, recordStatus, recordCreationDate, recordReleaseDate, recordExpiryDate, recordVersion, recordDescription, recordNote);
        }
    }
}
