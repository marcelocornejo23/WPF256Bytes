using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace FacEClip.BDL
{
    public class brSInvDes 
    {
        DAL.daInvDes _oDal;
        public brSInvDes()
        {
            _oDal = new DAL.daInvDes();
        }

        #region GetData
        public List<EDL.enInvAuth> GetData(List<EDL.enInvAuth> oCollection, string UserLog)
        {
            List<EDL.enInvAuth> RetVal = new List<EDL.enInvAuth>();
            try
            {
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfEnInvAuth/enInvAuth";
                DAL.daInvDes oDal = new DAL.daInvDes();
                DataTable dt = oDal.GetData(XmlPath, XmlCollection, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EDL.enInvAuth oEnt = new EDL.enInvAuth();
                    oEnt.TmpNum = Bdl256.fnHelper.ConvertToInt32(dr["TmpNum"]);
                    oEnt.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEnt.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEnt.Cai = dr["Cai"].ToString().Trim();
                    oEnt.CaiExp = Bdl256.fnHelper.ConvertToDateTime(dr["CaiExp"]);
                    oEnt.DBSave = Bdl256.fnHelper.ConvertToBool(dr["DBSave"]);
                    RetVal.Add(oEnt);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region AddData
        public int AddData(EDL.enFacturas oEntity, string UserLog)
        {
            DAL.daInvDes oDal = new DAL.daInvDes();
            int RetVal = 0;
            try
            {
                EDL.enFacturas obj = (EDL.enFacturas)oEntity;
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathInvoices = XmlPath + "/Invoices/enInvoice";
                string XmlPathCustomers = XmlPath + "/Customers/enCustomer";
                string XmlPathCities = XmlPath + "/Cities/enCitie";
                string XmlPathDetails = XmlPath + "/Details/enInvDesDetail";
                string XmlPathProdFav = XmlPath + "/ProdFav/enInvDesProduct";
                string XmlPathProducts = XmlPath + "/Products/enProduct";
                string XmlPathChecks = XmlPath + "/Cheques/enCheque";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathInvoices, XmlPathCustomers, XmlPathCities, 
                    XmlPathDetails, XmlPathProdFav, XmlPathProducts, 
                    XmlPathChecks, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion
    }
}
