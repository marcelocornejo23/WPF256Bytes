using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP
{
    public class brDocsEntry
    {
        #region GetData
        public void GetData(EdlERP.cmDocEntry obj, int SubDiaID, string Doc)
        {
            try
            {
                GetEntry(obj.EntriesDetail, obj.DocID);
                if (SubDiaID != 2)
                {
                    obj.TaxBook = GetTaxes(obj.DocID);
                    List<EdlERP.enTaxes> oTaxes = new List<EdlERP.enTaxes>();
                    oTaxes.AddRange(obj.TaxBook.Select(x => new EdlERP.enTaxes
                    {
                        TaxID = x.TaxID,
                        Name = x.TaxName,
                        ShortName = x.ShortName,
                        Tasa = x.Tasa,
                        TaxTypeID = x.TaxTypeID,
                        General = x.General,
                        AccountID = x.AccountID,
                        AccountName = x.AccountName
                    }).ToList());
                    obj.Taxes = oTaxes;
                    bool isAccDeu = ((SubDiaID == 1 & Doc != "NC") || (SubDiaID == 3 & Doc == "NC")) ? false : true;
                    var result = obj.EntriesDetail.Where(x => obj.Taxes.All(y => y.AccountID != x.AccountID));
                    foreach (EdlERP.enEntriesDetail oEntity in result)
                    {
                        if (oEntity.IsDebit == isAccDeu)
                        {
                            obj.AccDeuID = oEntity.AccountID;
                            obj.AccDeuName = oEntity.AccountName;
                        }
                        else
                        {
                            obj.AccAcrID = oEntity.AccountID;
                            obj.AccAcrName = oEntity.AccountName;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetEntry
        private void GetEntry(Edl256.FullObservableCollection<EdlERP.enEntriesDetail> oCollection, int DocID)
        {
            oCollection.Clear();
            DalERP.daDocsEntry oDal = new DalERP.daDocsEntry();
            try
            {
                Edl256.FullObservableCollection<EdlERP.enEntriesDetail> oEntities = new Edl256.FullObservableCollection<EdlERP.enEntriesDetail>();
                DataTable dt = oDal.GetEntry(DocID);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enEntriesDetail oEntity = new EdlERP.enEntriesDetail();
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.IsDebit = Bdl256.fnHelper.ConvertToBool(dr["IsDebit"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr["Amount"]);
                    oEntity.AlternationIndex = oEntity.IsDebit ? 1 : 0;
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderByDescending(x => x.IsDebit).ThenByDescending(x => x.Amount));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetTaxes
        private List<EdlERP.enTaxBook> GetTaxes(int DocID)
        {
            List<EdlERP.enTaxBook> oEntities = new List<EdlERP.enTaxBook>();
            try
            {
                DalERP.daDocsEntry oDal = new DalERP.daDocsEntry();
                DataTable dt = oDal.GetTaxes(DocID);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.enTaxBook oEntity = new EdlERP.enTaxBook();
                    oEntity.TaxID = Bdl256.fnHelper.ConvertToInt32(dr["TaxID"]);
                    oEntity.TaxTypeID = Bdl256.fnHelper.ConvertToInt32(dr["TaxTypeID"]);
                    oEntity.TaxName = dr["TaxName"].ToString().Trim();
                    oEntity.ShortName = dr["ShortName"].ToString().Trim();
                    oEntity.General = Bdl256.fnHelper.ConvertToBool(dr["General"]);
                    oEntity.AmountGrav = Bdl256.fnHelper.ConvertToDecimal(dr["AmountGrav"]);
                    oEntity.Tasa = Bdl256.fnHelper.ConvertToDecimal(dr["Tasa"]);
                    oEntity.AmountTax = Bdl256.fnHelper.ConvertToDecimal(dr["AmountTax"]);
                    oEntity.AccountID = dr["AccountID"].ToString().Trim();
                    oEntity.AccountName = dr["AccountName"].ToString().Trim();
                    oEntity.Coeficiente = Bdl256.fnHelper.ConvertToDecimal(dr["Coeficiente"]);
                    oEntities.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return oEntities;
        }
        #endregion
    }
}
