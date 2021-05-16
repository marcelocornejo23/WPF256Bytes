using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BrlERP
{
    public class brStdDoc
    {
        #region GetList
        public List<EdlERP.enStdDoc> GetList(string DocTyp, string UserLog)
        {
            List<EdlERP.enStdDoc> oEntities = new List<EdlERP.enStdDoc>();
            try
            {
                DalERP.daStdDoc oDal = new DalERP.daStdDoc();
                DataTable dt = oDal.GetList(DocTyp, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enStdDoc oEntity = new EdlERP.enStdDoc();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.Name = dr["Name"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion
    }
}
