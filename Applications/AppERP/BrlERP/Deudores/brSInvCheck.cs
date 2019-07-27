using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Deudores
{
    public class brDocsInvCheck : brDocsInvoices
    {
        public brDocsInvCheck()
        {
            _oDal = new DalERP.Deudores.daInvCheck();
        }

        #region GetDetail
        public void GetDetail(Edl256.FullObservableCollection<EdlERP.Deudores.dgInvDesCheck> oCollection, int DocID, string UserLog)
        {
            DalERP.Deudores.daInvCheck oDal = new DalERP.Deudores.daInvCheck();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Deudores.dgInvDesCheck> oEntities = new Edl256.FullObservableCollection<EdlERP.Deudores.dgInvDesCheck>();
                DataTable dt = oDal.GetDetail(DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Deudores.dgInvDesCheck oEntity = new EdlERP.Deudores.dgInvDesCheck();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Item = Bdl256.fnHelper.ConvertToInt32(dr["Item"]);
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CurrencyID = Bdl256.fnHelper.ConvertToInt32(dr["CurrencyID"]);
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustChecID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvinceID = dr["ProvinceID"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.IvaTasaID = Bdl256.fnHelper.ConvertToInt32(dr["IvaTasaID"]);
                    oEntity.IvaTasa = Bdl256.fnHelper.ConvertToDecimal(dr["IvaTasa"]);
                    oEntity.IvaTasaName = dr["IvaTasaName"].ToString().Trim();
                    oEntity.AmountExp = Bdl256.fnHelper.ConvertToDecimal(dr["AmountExp"]);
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
            DalERP.Deudores.daInvCheck oDal = new DalERP.Deudores.daInvCheck();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathTaxes = XmlPath + "/TaxBook/enTaxBook";
                string XmlPathDetail = XmlPath + "/Detail/dgInvDesCheck";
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
            DalERP.Deudores.daInvCheck oDal = new DalERP.Deudores.daInvCheck();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                string XmlPathTaxes = XmlPath + "/TaxBook/enTaxBook";
                string XmlPathDetail = XmlPath + "/Detail/dgInvDesCheck";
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
