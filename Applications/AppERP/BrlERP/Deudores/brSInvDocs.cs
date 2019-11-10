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

        #region GetDetail
        public void GetDetail(Edl256.FullObservableCollection<EdlERP.Deudores.dgInvDesDetail> oCollection, int DocID, string UserLog)
        {
            DalERP.Deudores.daInvDes oDal = new DalERP.Deudores.daInvDes();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Deudores.dgInvDesDetail> oEntities = new Edl256.FullObservableCollection<EdlERP.Deudores.dgInvDesDetail>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.dgInvDesDetail oEntity = new EdlERP.Deudores.dgInvDesDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.Description = dr["Description"].ToString().Trim();
                    oEntity.IvaTasaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasaID"]);
                    oEntity.IvaTasa = Bdl256.fnHelper.ConvertToDecimal(dr["IvaTasa"]);
                    oEntity.IvaTasaName = dr["IvaTasaName"].ToString().Trim();
                    oEntity.Price = Bdl256.fnHelper.ConvertToDecimal(dr["Price"]);
                    oEntity.Quantity = Bdl256.fnHelper.ConvertToInt32(dr["Quantity"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Item));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.Deudores.daInvDes oDal = new DalERP.Deudores.daInvDes();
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
                    XmlPathEntry, XmlPathTaxes, XmlPathDetail, UserLog);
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
            DalERP.Deudores.daInvDes oDal = new DalERP.Deudores.daInvDes();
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
                    XmlPathEntry, XmlPathTaxes, XmlPathDetail, UserLog);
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
