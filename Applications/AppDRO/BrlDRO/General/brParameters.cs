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
                    oEntity.MaxCopies = Bdl256.fnHelper.ConvertToInt32(dp["MaxCopies"]);
                    oEntity.DefCopies = Bdl256.fnHelper.ConvertToInt32(dp["DefCopies"]);
                    oEntity.DifCopies = Bdl256.fnHelper.ConvertToInt32(dp["DifCopies"]);
                    oEntity.PosCopies = Bdl256.fnHelper.ConvertToInt32(dp["PosCopies"]);
                    oEntity.PrintAfterInsert = Bdl256.fnHelper.ConvertToBool(dp["PrintAfterInsert"]);
                    oEntity.PrintAfterUpdate = Bdl256.fnHelper.ConvertToBool(dp["PrintAfterUpdate"]);
                    oEntity.PrintPreview = Bdl256.fnHelper.ConvertToBool(dp["PrintPreview"]);
                    oEntity.SendEMail = Bdl256.fnHelper.ConvertToBool(dp["SendEMail"]);
                    oEntity.RevLet = dp["RevLet"].ToString().Trim();
                    oEntity.RevPto = Bdl256.fnHelper.ConvertToInt32(dp["RevPto"]);
                    oEntity.FavLet = dp["FavLet"].ToString().Trim();
                    oEntity.FavPto = Bdl256.fnHelper.ConvertToInt32(dp["FavPto"]);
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