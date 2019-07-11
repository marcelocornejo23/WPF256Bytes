using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace BrlDRO
{
    public class brParameters : Brl256.brParameters
    {
        public brParameters()
        {
            _oDal = new DalDRO.daParameters();
        }

        #region GetParameters
        public override Edl256.enParameters GetParameters(string Condition)
        {
            string DocTyp = Condition.Substring(0, 2);
            EdlDRO.enParameters oEntity = new EdlDRO.enParameters();
            try
            {
                DataTable dt = _oDal.GetParameters(DocTyp);
                if (dt.Rows.Count > 0)
                {
                    DataRow dp = dt.Rows[0];
                    oEntity.PrintFormName = dp["PrintFormName"].ToString().Trim();
                    oEntity.PDFPrinter = Bdl256.fnHelper.ConvertToBool(dp["PDFPrinter"]);
                    oEntity.Copies = Bdl256.fnHelper.ConvertToInt32(dp["Copies"]);
                    oEntity.CopDif = Bdl256.fnHelper.ConvertToInt32(dp["CopDif"]);
                    oEntity.PrintAfterInsert = Bdl256.fnHelper.ConvertToBool(dp["PrintAfterInsert"]);
                    oEntity.PrintAfterUpdate = Bdl256.fnHelper.ConvertToBool(dp["PrintAfterUpdate"]);
                    oEntity.PrintPreview = Bdl256.fnHelper.ConvertToBool(dp["PrintPreview"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntity;
        }
        #endregion
    }
}