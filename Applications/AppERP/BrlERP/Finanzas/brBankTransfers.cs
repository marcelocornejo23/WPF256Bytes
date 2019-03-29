using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Finanzas
{
    public class brDocsBankTransfers : BrlERP.Finanzas.brFincBase
    {
        public brDocsBankTransfers()
        {
            _oDal = new DalERP.Finanzas.daBankTransfers();
        }

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.Finanzas.daBankTransfers oDal = new DalERP.Finanzas.daBankTransfers();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathTranP = XmlPath + "/TranPBook/dgTranPBook";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathTranP, XmlPathEntry, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region UpdData
        public override int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.Finanzas.daBankTransfers oDal = new DalERP.Finanzas.daBankTransfers();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathTranP = XmlPath + "/TranPBook/dgTranPBook";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathTranP, XmlPathEntry, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                oDal = null;
            }
            return Flag;
        }
        #endregion
    }
}