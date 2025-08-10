using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;


namespace BrlERP.Finanzas
{
    public class brBankStatements : Brl256.brDocs
    {
        public brBankStatements()
        {
            _oDal = new DalERP.Finanzas.daBankStatements();
        }

        #region GetData
        public override int GetData(List<Edl256.cmBaseINPC> oEntities, string Condition, string UserLog, int UserLevelID, int MaxRecordsUI)
        {
            try
            {
                DataTable dt = _oDal.GetData(Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.cmDocBankStatements oEntity = new EdlERP.Finanzas.cmDocBankStatements();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CurrencyID = Bdl256.fnHelper.ConvertToInt32(dr["CurrencyID"]);
                    oEntity.AmountSRB = Bdl256.fnHelper.ConvertToDecimal(dr["AmountSRB"]);
                    oEntity.AmountSIB = Bdl256.fnHelper.ConvertToDecimal(dr["AmountSIB"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.StdID = dr["StdID"].ToString().Trim();
                    oEntity.StdCauseID = Bdl256.fnHelper.ConvertToInt32(dr["StdCauseID"]);
                    oEntity.StdWFlowID = Bdl256.fnHelper.ConvertToInt32(dr["StdWFlowID"]);
                    oEntity.StdNote = dr["StdNote"].ToString().Trim();
                    oEntity.Detour = dr["Detour"].ToString().Trim();
                    oEntity.DetourID = Bdl256.fnHelper.ConvertToInt32(dr["DetourID"]);
                    oEntity.Complaint = dr["Complaint"].ToString().Trim();
                    oEntity.ComplaintID = Bdl256.fnHelper.ConvertToInt32(dr["ComplaintID"]);
                    oEntity.Ticket = dr["Ticket"].ToString().Trim();
                    oEntity.TicketID = Bdl256.fnHelper.ConvertToInt32(dr["TicketID"]);
                    oEntity.Closed = Bdl256.fnHelper.ConvertToBool(dr["Closed"]);
                    oEntity.CreUser = dr["CreUser"].ToString().Trim();
                    oEntity.CreDate = Bdl256.fnHelper.ConvertToDateTime(dr["CreDate"]);
                    oEntity.UpdUser = dr["UpdUser"].ToString().Trim();
                    oEntity.UpdDate = Bdl256.fnHelper.ConvertToDateTime(dr["UpdDate"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities.Count;
        }
        #endregion

        #region AddData
        public override string AddData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            string RetVal = "";
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathBankB = XmlPath + "/BankBSumm/dgBankBSumm";
                string XmlPathTranT = XmlPath + "/TranTSumm/dgTranTSumm";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                RetVal = oDal.AddData(XmlPath, XmlEntity,
                    XmlPathBankB, XmlPathTranT, XmlPathEntry, UserLog);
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
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            int Flag = -1;
            try
            {
                Edl256.cmDocs obj = (Edl256.cmDocs)oEntity;
                obj.Entity = null;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oEntity.GetType().Name;
                string XmlPathBankB = XmlPath + "/BankBSumm/dgBankBSumm";
                string XmlPathTranT = XmlPath + "/TranTSumm/dgTranTSumm";
                string XmlPathEntry = XmlPath + "/EntriesDetail/enEntriesDetail";
                Flag = oDal.UpdData(XmlPath, XmlEntity,
                    XmlPathBankB, XmlPathTranT, XmlPathEntry, UserLog);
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

        #region GetAmountSIB
        public decimal GetAmountSIB(int BankID, DateTime Date, int DocID, string UserLog)
        {
            decimal RetVal = 0;
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                RetVal = oDal.GetAmountSIB(BankID, Bdl256.fnHelper.DateToYYYYMMDD(Date), DocID, UserLog);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return RetVal;
        }
        #endregion

        #region GetDocsBankBkDocID
        public void GetDocsBankBkDocID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgBankBSumm> oCollection,
            int DocID, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "BankBk";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgBankBSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgBankBSumm>();
                DataTable dt = oDal.GetDataByDocID(Type, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgBankBSumm oEntity = new EdlERP.Finanzas.dgBankBSumm();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.TypeID = Bdl256.fnHelper.ConvertToInt32(dr["TypeID"]);
                    oEntity.TypeName = dr["TypeName"].ToString().Trim();
                    oEntity.Descrip = dr["Descrip"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.IsDebit = Bdl256.fnHelper.ConvertToBool(dr["IsDebit"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCashDpBankID
        public void GetDocsCashDpBankID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oCollection,
            int BankID, int DocID, string Condition, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CashDp";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm>();
                DataTable dt = oDal.GetDataByBankID(Type, BankID, DocID, Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgCashsSumm oEntity = new EdlERP.Finanzas.dgCashsSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.Acre = Bdl256.fnHelper.ConvertToBool(dr["Acre"]);
                    oEntity.Rech = Bdl256.fnHelper.ConvertToBool(dr["Rech"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCashDpDate
        public void GetDocsCashDpDate(Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oCollection,
            int BankID, DateTime Date, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CashDp";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm>();
                DataTable dt = oDal.GetDataByDate(Type, BankID, Bdl256.fnHelper.DateToYYYYMMDD(Date), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgCashsSumm oEntity = new EdlERP.Finanzas.dgCashsSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.BankDate = Date;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCashDpDocID
        public void GetDocsCashDpDocID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oCollection,
            int DocID, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CashDp";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgCashsSumm>();
                DataTable dt = oDal.GetDataByDocID(Type, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgCashsSumm oEntity = new EdlERP.Finanzas.dgCashsSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.CashName = dr["CashName"].ToString().Trim();
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountDebCre = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDebCre"]);
                    oEntity.Acre = oEntity.AmountDebCre >= 0 ? true : false;
                    oEntity.Rech = oEntity.AmountDebCre <= 0 ? true : false;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCheckPBankID
        public void GetDocsCheckPBankID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPSumm> oCollection,
            int BankID, int DocID, string Condition, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CheckP";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPSumm>();
                DataTable dt = oDal.GetDataByBankID(Type, BankID, DocID, Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgChecPSumm oEntity = new EdlERP.Finanzas.dgChecPSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.DepoDate = Bdl256.fnHelper.ConvertToDateTime(dr["DepoDate"]);
                    oEntity.CheckType = dr["CheckType"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.Acre = Bdl256.fnHelper.ConvertToBool(dr["Acre"]);
                    oEntity.Rech = Bdl256.fnHelper.ConvertToBool(dr["Rech"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCheckPDate
        public void GetDocsCheckPDate(Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPSumm> oCollection,
            int BankID, DateTime Date, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CheckP";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPSumm>();
                DataTable dt = oDal.GetDataByDate(Type, BankID, Bdl256.fnHelper.DateToYYYYMMDD(Date), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgChecPSumm oEntity = new EdlERP.Finanzas.dgChecPSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.BankDate = Date;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCheckPDocID
        public void GetDocsCheckPDocID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPSumm> oCollection,
            int DocID, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CheckP";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecPSumm>();
                DataTable dt = oDal.GetDataByDocID(Type, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgChecPSumm oEntity = new EdlERP.Finanzas.dgChecPSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountDebCre = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDebCre"]);
                    oEntity.Acre = oEntity.AmountDebCre <= 0 ? true : false;
                    oEntity.Rech = oEntity.AmountDebCre >= 0 ? true : false;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCheckTBankID
        public void GetDocsCheckTBankID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTSumm> oCollection,
            int BankID, int DocID, string Condition, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CheckT";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTSumm>();
                DataTable dt = oDal.GetDataByBankID(Type, BankID, DocID, Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgChecTSumm oEntity = new EdlERP.Finanzas.dgChecTSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.DepoDate = Bdl256.fnHelper.ConvertToDateTime(dr["DepoDate"]);
                    oEntity.CheckType = dr["CheckType"].ToString().Trim();
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.Acre = Bdl256.fnHelper.ConvertToBool(dr["Acre"]);
                    oEntity.Rech = Bdl256.fnHelper.ConvertToBool(dr["Rech"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCheckTDate
        public void GetDocsCheckTDate(Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTSumm> oCollection,
            int BankID, DateTime Date, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CheckT";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTSumm>();
                DataTable dt = oDal.GetDataByDate(Type, BankID, Bdl256.fnHelper.DateToYYYYMMDD(Date), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgChecTSumm oEntity = new EdlERP.Finanzas.dgChecTSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.DepoDate = Bdl256.fnHelper.ConvertToDateTime(dr["DepoDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.BankDate = Date;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsCheckTDocID
        public void GetDocsCheckTDocID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTSumm> oCollection,
            int DocID, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "CheckT";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgChecTSumm>();
                DataTable dt = oDal.GetDataByDocID(Type, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgChecTSumm oEntity = new EdlERP.Finanzas.dgChecTSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.DepoDate = Bdl256.fnHelper.ConvertToDateTime(dr["DepoDate"]);
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountDebCre = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDebCre"]);
                    oEntity.CityID = Bdl256.fnHelper.ConvertToInt32(dr["CityID"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oEntity.Currency = dr["Currency"].ToString().Trim();
                    oEntity.Acre = oEntity.AmountDebCre >= 0 ? true : false;
                    oEntity.Rech = oEntity.AmountDebCre <= 0 ? true : false;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsExpensBankID
        public void GetDocsExpensBankID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenSumm> oCollection,
            int BankID, DateTime Date, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "Expens";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenSumm>();
                DataTable dt = oDal.GetDataByBankID(Type, BankID, 0, "", UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgExpenSumm oEntity = new EdlERP.Finanzas.dgExpenSumm();
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.BExpName = dr["BExpName"].ToString().Trim();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.AmountExp = Bdl256.fnHelper.ConvertToDecimal(dr["AmountExp"]);
                    oEntity.Cal = Bdl256.fnHelper.ConvertToBool(dr["Cal"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBool(dr["Idc"]);
                    oEntity.Iva = Bdl256.fnHelper.ConvertToBool(dr["Iva"]);
                    oEntity.BankDate = Date;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsExpensDocID
        public void GetDocsExpensDocID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenSumm> oCollection,
            int DocID, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "Expens";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgExpenSumm>();
                DataTable dt = oDal.GetDataByDocID(Type, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgExpenSumm oEntity = new EdlERP.Finanzas.dgExpenSumm();
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.BExpName = dr["BExpName"].ToString().Trim();
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.AmountIva = Bdl256.fnHelper.ConvertToDecimal(dr["AmountIva"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountExp = Bdl256.fnHelper.ConvertToDecimal(dr["AmountExp"]);
                    oEntity.Cal = Bdl256.fnHelper.ConvertToBool(dr["Cal"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBool(dr["Idc"]);
                    oEntity.Iva = Bdl256.fnHelper.ConvertToBool(dr["Iva"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsTransFBankID
        public void GetDocsTransFBankID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranFSumm> oCollection,
            int BankID, int DocID, string Condition, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "TransF";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranFSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranFSumm>();
                DataTable dt = oDal.GetDataByBankID(Type, BankID, DocID, Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgTranFSumm oEntity = new EdlERP.Finanzas.dgTranFSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBool(dr["Idc"]);
                    oEntity.Acre = Bdl256.fnHelper.ConvertToBool(dr["Acre"]);
                    oEntity.Rech = Bdl256.fnHelper.ConvertToBool(dr["Rech"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsTransFDate
        public void GetDocsTransFDate(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranFSumm> oCollection,
            int BankID, DateTime Date, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "TransF";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranFSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranFSumm>();
                DataTable dt = oDal.GetDataByDate(Type, BankID, Bdl256.fnHelper.DateToYYYYMMDD(Date), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgTranFSumm oEntity = new EdlERP.Finanzas.dgTranFSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBool(dr["Idc"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.BankDate = Date;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsTransFDocID
        public void GetDocsTransFDocID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranFSumm> oCollection,
            int DocID, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "TransF";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranFSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranFSumm>();
                DataTable dt = oDal.GetDataByDocID(Type, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgTranFSumm oEntity = new EdlERP.Finanzas.dgTranFSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.TypeID = Bdl256.fnHelper.ConvertToInt32(dr["TypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountDebCre = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDebCre"]);
                    oEntity.Acre = oEntity.AmountDebCre >= 0 ? true : false;
                    oEntity.Rech = oEntity.AmountDebCre <= 0 ? true : false;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsTransPBankID
        public void GetDocsTransPBankID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPSumm> oCollection,
            int BankID, int DocID, string Condition, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "TransP";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPSumm>();
                DataTable dt = oDal.GetDataByBankID(Type, BankID, DocID, Condition, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgTranPSumm oEntity = new EdlERP.Finanzas.dgTranPSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBool(dr["Idc"]);
                    oEntity.Acre = Bdl256.fnHelper.ConvertToBool(dr["Acre"]);
                    oEntity.Rech = Bdl256.fnHelper.ConvertToBool(dr["Rech"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsTransPDate
        public void GetDocsTransPDate(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPSumm> oCollection,
            int BankID, DateTime Date, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "TransP";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPSumm>();
                DataTable dt = oDal.GetDataByDate(Type, BankID, Bdl256.fnHelper.DateToYYYYMMDD(Date), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgTranPSumm oEntity = new EdlERP.Finanzas.dgTranPSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBool(dr["Idc"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.BankDate = Date;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDocsTransPDocID
        public void GetDocsTransPDocID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPSumm> oCollection,
            int DocID, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "TransP";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranPSumm>();
                DataTable dt = oDal.GetDataByDocID(Type, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgTranPSumm oEntity = new EdlERP.Finanzas.dgTranPSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.TypeID = Bdl256.fnHelper.ConvertToInt32(dr["TypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBool(dr["Idc"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountDebCre = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDebCre"]);
                    oEntity.Acre = oEntity.AmountDebCre <= 0 ? true : false;
                    oEntity.Rech = oEntity.AmountDebCre >= 0 ? true : false;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion        

        #region GetDocsTransTDocID
        public void GetDocsTransTDocID(Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranTSumm> oCollection,
            int DocID, string UserLog)
        {
            DalERP.Finanzas.daBankStatements oDal = new DalERP.Finanzas.daBankStatements();
            try
            {
                string Type = "TransT";
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranTSumm> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgTranTSumm>();
                DataTable dt = oDal.GetDataByDocID(Type, DocID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgTranTSumm oEntity = new EdlERP.Finanzas.dgTranTSumm();
                    oEntity.TBankID = Bdl256.fnHelper.ConvertToInt32(dr["TBankID"]);
                    oEntity.BankID = Bdl256.fnHelper.ConvertToInt32(dr["BankID"]);
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.TypeID = Bdl256.fnHelper.ConvertToInt32(dr["TypeID"]);
                    oEntity.TTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TTypeID"]);
                    oEntity.TTypeName = dr["TTypeName"].ToString().Trim();
                    oEntity.BankDate = Bdl256.fnHelper.ConvertToDateTime(dr["BankDate"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.BExpID = Bdl256.fnHelper.ConvertToInt32(dr["BExpID"]);
                    oEntity.Idc = Bdl256.fnHelper.ConvertToBool(dr["Idc"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AmountDebCre = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDebCre"]);
                    oEntity.Note = dr["Note"].ToString().Trim();
                    oEntity.IsLocked = Bdl256.fnHelper.ConvertToBool(dr["IsLocked"]);
                    oEntity.MsgLocked = dr["MsgLocked"].ToString().Trim();
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.BankDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
