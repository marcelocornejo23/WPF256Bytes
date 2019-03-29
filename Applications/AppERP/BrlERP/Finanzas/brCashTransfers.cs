using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Finanzas
{
    public class brDocsCashTransfers : BrlERP.Finanzas.brFincBase
    {
        public brDocsCashTransfers()
        {
            _oDal = new DalERP.Finanzas.daCashTransfers();
        }

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.Finanzas.daCashTransfers oDal = new DalERP.Finanzas.daCashTransfers();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathChecP = XmlPath + "/ChecPBook/dgChecPBook";
                string XmlPathTranP = XmlPath + "/TranPBook/dgTranPBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathChecT, XmlPathChecP, 
                    XmlPathTranP, XmlPathCashs, 
                    XmlPathEntry, UserLog);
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
            DalERP.Finanzas.daCashTransfers oDal = new DalERP.Finanzas.daCashTransfers();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathChecT = XmlPath + "/ChecTBook/dgChecTBook";
                string XmlPathChecP = XmlPath + "/ChecPBook/dgChecPBook";
                string XmlPathTranP = XmlPath + "/TranPBook/dgTranPBook";
                string XmlPathCashs = XmlPath + "/CashsBook/dgCashsBook";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathChecT, XmlPathChecP,
                    XmlPathTranP, XmlPathCashs,
                    XmlPathEntry, UserLog);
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