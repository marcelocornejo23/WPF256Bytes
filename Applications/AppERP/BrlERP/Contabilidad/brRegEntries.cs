using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP
{
    public class brRegEntries
    {
        #region SetEntries
        public void SetEntries(EdlERP.cmRegEntries oRegEntries, string UserLog)
        {
            string dateini = Bdl256.fnHelper.DateToYYYYMMDD(oRegEntries.DateIni);
            string dateend = Bdl256.fnHelper.DateToYYYYMMDD(oRegEntries.DateEnd);
            List<EdlERP.enRegDocEntry> oCollection = new List<EdlERP.enRegDocEntry>();
            oCollection.AddRange(RegEntries(oRegEntries.SubDiaID, dateini, dateend, UserLog));
            bool IsDebit = false;
            int DocID = 0;
            foreach (EdlERP.enRegDocEntry item in oCollection)
            {
                if (DocID != item.DocID)
                {
                    string entdesc = "";
                    decimal amount = 0;
                    decimal amountvar = oCollection.Where(x => x.DocID == item.DocID).Sum(x => x.AmountTax);
                    decimal amountdeb = item.Amount;
                    decimal amounthab = item.Amount - amountvar;
                    switch (item.SubDiaID)
                    {
                        case 3:
                            entdesc = item.Doc + item.DocLet + Bdl256.fnHelper.StrZero(item.DocPto, 5) + Bdl256.fnHelper.StrZero(item.DocNum, 8) +
                                " (" + Bdl256.fnHelper.StrZero(item.EntityID, 5) + ") " + item.EntityName;
                            amount = item.Doc == "NC" ? item.Amount * -1 : item.Amount;
                            IsDebit = item.Doc == "NC" ? true : false;
                            break;
                    }
                    oRegEntries.Entries.Add(new EdlERP.dgRegEntries()
                    {
                        DocID = item.DocID,
                        EntDate = item.EntDate,
                        EntDesc = entdesc,
                        SubDiaID = item.SubDiaID,
                        SubDiaName = item.SubDiaName,
                        Amount = amount
                    });
                    if (amountdeb > 0)
                    {
                        oRegEntries.EntriesDetail.Add(new EdlERP.dgRegEntriesDetail()
                        {
                            DocID = item.DocID,
                            AccountID = item.AccDeuID,
                            AccountName = item.AccDeuName,
                            Amount = amountdeb,
                            IsDebit = !IsDebit
                        });
                    }
                    if (amounthab > 0)
                    {
                        oRegEntries.EntriesDetail.Add(new EdlERP.dgRegEntriesDetail()
                        {
                            DocID = item.DocID,
                            AccountID = item.AccAcrID,
                            AccountName = item.AccAcrName,
                            Amount = amounthab,
                            IsDebit = IsDebit
                        });
                    }
                    DocID = item.DocID;
                }
                if (item.AmountTax > 0)
                {
                    oRegEntries.EntriesDetail.Add(new EdlERP.dgRegEntriesDetail()
                    {
                        DocID = item.DocID,
                        AccountID = item.TaxAccID,
                        AccountName = item.TaxAccName,
                        Amount = item.AmountTax,
                        IsDebit = IsDebit
                    });
                }
            }
            var query =
                from account in oRegEntries.EntriesDetail
                group account by account.DocID into accountGroup
                select new
                {
                    DocID = accountGroup.Key,
                    AmountDeb = accountGroup.Where(x => x.AccountID != "").Sum(x => x.AmountDeb),
                    AmountHab = accountGroup.Where(x => x.AccountID != "").Sum(x => x.AmountHab)
                };

            foreach (var rec in query)
            {
                foreach (EdlERP.dgRegEntries item in oRegEntries.Entries)
                {
                    if (rec.DocID == item.DocID)
                    {
                        item.AmountDeb = rec.AmountDeb;
                        item.AmountHab = rec.AmountHab;
                        break;
                    }
                }
            }
        }
        #endregion

        #region RegEntries
        public List<EdlERP.enRegDocEntry> RegEntries(int SubDiaID,
            string DateIni, string DateEnd, string UserLog)
        {
            List<EdlERP.enRegDocEntry> oCollection = new List<EdlERP.enRegDocEntry>();
            try
            {
                DalERP.daRegEntries oDal = new DalERP.daRegEntries();
                DataTable dt = oDal.RegEntries(SubDiaID, DateIni, DateEnd, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enRegDocEntry oEntity = new EdlERP.enRegDocEntry();
                    oEntity.SubDiaID = Bdl256.fnHelper.ConvertToInt32(dr["SubDiaID"]);
                    oEntity.SubDiaName = dr["SubDiaName"].ToString().Trim();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocLet = dr["DocLet"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocPto = Bdl256.fnHelper.ConvertToInt32(dr["DocPto"]);
                    oEntity.DocNum = Bdl256.fnHelper.ConvertToInt32(dr["DocNum"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.EntDate = Bdl256.fnHelper.ConvertToDateTime(dr["EntDate"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.AccDeuID = dr["AccDeuID"].ToString().Trim();
                    oEntity.AccDeuName = dr["AccDeuName"].ToString().Trim();
                    oEntity.AccAcrID = dr["AccAcrID"].ToString().Trim();
                    oEntity.AccAcrName = dr["AccAcrName"].ToString().Trim();
                    oEntity.TaxAccID = dr["TaxAccID"].ToString().Trim();
                    oEntity.TaxAccName = dr["TaxAccName"].ToString().Trim();
                    oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oCollection.OrderBy(x => x.EntDate).ThenBy(x => x.DocID).ToList();
        }
        #endregion

        #region UpdEntries
        public int UpdEntries(EdlERP.cmRegEntries oRegEntries, string UserLog)
        {
            DalERP.daRegEntries oDal = new DalERP.daRegEntries();
            int Flag = -1;
            try
            {
                EdlERP.cmRegEntries obj = (EdlERP.cmRegEntries)oRegEntries;
                string XmlEntity = Brl256.brHelper.SerializeINPCToXML(obj);
                string XmlPath = oRegEntries.GetType().Name;
                string XmlPathEntries = XmlPath + "/Entries/dgRegEntries";
                string XmlPathEntriesDetail = XmlPath + "/EntriesDetail/dgRegEntriesDetail";
                Flag = oDal.UpdEntries(XmlPath, XmlEntity,
                    XmlPathEntries, XmlPathEntriesDetail, UserLog);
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
