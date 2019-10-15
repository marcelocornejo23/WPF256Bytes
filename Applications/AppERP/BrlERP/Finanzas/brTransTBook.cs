using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brTransTBook
    {
        #region RepDataPend
        public List<EdlERP.rpTransTPend> RepDataPend(int BankID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpTransTPend> oCollection = new List<EdlERP.rpTransTPend>();
            try
            {
                DalERP.daTransTBook oDal = new DalERP.daTransTBook();
                DataTable dt = oDal.RepDataPend(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpTransTPend oEntity = new EdlERP.rpTransTPend();
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankDate = (DateTime)dr["BankDate"];
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.DocI = dr["DocI"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Received = dr["Received"].ToString().Trim();
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion

        #region RepDataBook
        public List<EdlERP.rpTransTBook> RepDataBook(int BankID, int CustomerID, int SPersonID,
            DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            List<EdlERP.rpTransTBook> oCollection = new List<EdlERP.rpTransTBook>();
            try
            {
                DalERP.daTransTBook oDal = new DalERP.daTransTBook();
                DataTable dt = oDal.RepDataBook(BankID, CustomerID, SPersonID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.rpTransTBook oEntity = new EdlERP.rpTransTBook();
                    oEntity.BankDate = (DateTime)dr["BankDate"];
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.DocI = dr["DocI"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.DocO = dr["DocO"].ToString().Trim();
                    oEntity.CustomerID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.CustomerName = dr["CustomerName"].ToString().Trim();
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.SPersonID = Bdl256.fnHelper.ConvertToInt32(dr["SPersonID"]);
                    oEntity.SPersonName = dr["SPersonName"].ToString().Trim();
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection;
        }
        #endregion
    }

    public class brRegsTransT
    {
        #region GetData
        public int GetData(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranTBook> oCollection, 
            int BankID, DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranTBook> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranTBook>();
                DalERP.daRegsTransT oDal = new DalERP.daRegsTransT();
                DataTable dt = oDal.GetData(BankID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgTranTBook oEntity = new EdlERP.Finanzas.dgTranTBook();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.Received = dr["Received"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
                oEntities = null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection.Count;
        }
        #endregion

        #region UpdData
        public int UpdData(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranTBook> oCollection, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalERP.daRegsTransT oDal = new DalERP.daRegsTransT();
                string XmlCollection = Brl256.brHelper.SerializeObjectToXML(oCollection);
                string XmlPath = "ArrayOfDgTranTBook/dgTranTBook";
                Flag = oDal.UpdData(XmlPath, XmlCollection, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return Flag;
        }
        #endregion
    }
}
