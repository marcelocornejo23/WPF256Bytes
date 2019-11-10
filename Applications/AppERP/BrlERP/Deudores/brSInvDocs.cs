using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Deudores
{
    public class brDocsInvDocs : brDocsInvoices
    {
        public brDocsInvDocs()
        {
            _oDal = new DalERP.Deudores.daInvDocs();
        }

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.Deudores.daInvDocs oDal = new DalERP.Deudores.daInvDocs();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathTaxes = XmlPath + "/TaxBook/enTaxBook";
                string XmlPathDetail = XmlPath + "/Detail/dgInvDesDetail";
                RetVal = oDal.AddData(XmlPath, XmlEntity, 
                    XmlPathEntry, XmlPathTaxes, UserLog);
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
            DalERP.Deudores.daInvDocs oDal = new DalERP.Deudores.daInvDocs();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathTaxes = XmlPath + "/TaxBook/enTaxBook";
                string XmlPathDetail = XmlPath + "/Detail/dgInvDesDetail";
                Flag = oDal.UpdData(XmlPath, XmlEntity, 
                    XmlPathEntry, XmlPathTaxes, UserLog);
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
