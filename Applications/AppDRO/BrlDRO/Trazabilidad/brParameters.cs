using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace BrlDRO
{
    public class brRegsSNTParameters
    {
        #region GetData
        public void GetData(EdlDRO.cmSNTParameters oEntity, string UserLog)
        {
            try
            {
                DalDRO.daRegsSNTParameters oDal = new DalDRO.daRegsSNTParameters();
                DataTable dt = oDal.GetData(UserLog);
                if (dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];
                    oEntity.Gln = dr["Gln"].ToString().Trim();
                    oEntity.GS1CodeCant = dr["GS1CodeCant"].ToString().Trim();
                    oEntity.GS1CodePack = dr["GS1CodePack"].ToString().Trim();
                    oEntity.GS1CodeSerie = dr["GS1CodeSerie"].ToString().Trim();
                    oEntity.SNTPassword = dr["SNTPassword"].ToString().Trim();
                    oEntity.SNTMaxTransmits = Bdl256.fnHelper.ConvertToInt32(dr["SNTMaxTransmits"]);
                    oEntity.SNTDateIni = Bdl256.fnHelper.ConvertToDateTime(dr["SNTDateIni"]);
                    oEntity.SNTShipments= Bdl256.fnHelper.ConvertToBool(dr["SNTShipments"]);
                    oEntity.SNTUnlock = Bdl256.fnHelper.ConvertToBool(dr["SNTUnlock"]);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public void UpdData(EdlDRO.cmSNTParameters oEntity, string UserLog)
        {
            try
            {
                DalDRO.daRegsSNTParameters oDal = new DalDRO.daRegsSNTParameters();
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                oDal.UpdData(XmlPath, XmlEntity, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}