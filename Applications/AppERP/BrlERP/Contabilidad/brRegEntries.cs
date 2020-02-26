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
            int subdiaid = oRegEntries.SubDiaID;
            string dateini = Bdl256.fnHelper.DateToYYYYMMDD(oRegEntries.DateIni);
            string dateend = Bdl256.fnHelper.DateToYYYYMMDD(oRegEntries.DateEnd);
            string doctyp = "  ";

            List<EdlERP.dgRegEntries> oHeader = EntriesHeader(subdiaid, doctyp, dateini, dateend, UserLog);
            List<EdlERP.dgRegEntriesDetail> oDetail = EntriesDetail(subdiaid, doctyp, dateini, dateend, UserLog);

            oRegEntries.Entries.AddRange(EntriesHeader(subdiaid, doctyp, dateini, dateend, UserLog));
            oRegEntries.EntriesDetail.AddRange(EntriesDetail(subdiaid, doctyp, dateini, dateend, UserLog));

            var query =
                from account in oDetail
                group account by account.DocID into accountGroup
                select new
                {
                    DocID = accountGroup.Key,
                    AmountDeb = accountGroup.Where(x => x.AccountID != "").Sum(x => x.AmountDeb),
                    AmountHab = accountGroup.Where(x => x.AccountID != "").Sum(x => x.AmountHab)
                };

            foreach (var rec in query)
            {
                foreach (EdlERP.dgRegEntries item in oHeader)
                {
                    if (rec.DocID == item.DocID)
                    {
                        item.AmountDeb = rec.AmountDeb;
                        item.AmountHab = rec.AmountHab;
                        if (item.DocTyp == "CB")
                        {
                            item.Amount = item.AmountDeb;
                        }
                        break;
                    }
                }
            }

            oRegEntries.ResetList();
            oRegEntries.Entries.AddRange(oHeader.OrderByDescending(x => x.Flag).ThenBy(x => x.EntDate).ThenBy(x => x.DocID).ToList());
            oRegEntries.EntriesDetail.AddRange(oDetail.OrderBy(x => x.DocID).ThenByDescending(x => x.IsDebit).ThenBy(x => x.AccountID).ToList());
        }
        #endregion

        #region EntriesHeader
        public List<EdlERP.dgRegEntries> EntriesHeader(int SubDiaID, string DocTyp,
            string DateIni, string DateEnd, string UserLog)
        {
            List<EdlERP.dgRegEntries> oCollection = new List<EdlERP.dgRegEntries>();
            try
            {
                DalERP.daRegEntries oDal = new DalERP.daRegEntries();
                DataTable dt = oDal.EntriesHeader(SubDiaID, DocTyp, DateIni, DateEnd, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgRegEntries oEntity = new EdlERP.dgRegEntries();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.DocTyp = dr["DocTyp"].ToString().Trim();
                    oEntity.EntDate = Bdl256.fnHelper.ConvertToDateTime(dr["EntDate"]);
                    oEntity.EntDesc = dr["EntDesc"].ToString().Trim();
                    oEntity.SubDiaID = Bdl256.fnHelper.ConvertToInt32(dr["SubDiaID"]);
                    oEntity.SubDiaName = dr["SubDiaName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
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

        #region EntriesDetail
        public List<EdlERP.dgRegEntriesDetail> EntriesDetail(int SubDiaID, string DocTyp,
            string DateIni, string DateEnd, string UserLog)
        {
            List<EdlERP.dgRegEntriesDetail> oCollection = new List<EdlERP.dgRegEntriesDetail>();
            try
            {
                DalERP.daRegEntries oDal = new DalERP.daRegEntries();
                DataTable dt = oDal.EntriesDetail(SubDiaID, DocTyp, DateIni, DateEnd, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.dgRegEntriesDetail oEntity = new EdlERP.dgRegEntriesDetail();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.IsDebit = Bdl256.fnHelper.ConvertToBool(dr["IsDebit"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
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
