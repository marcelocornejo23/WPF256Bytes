using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace BrlERP.Deudores
{
    public class brDocsPayments : BrlERP.Finanzas.brDocFincBase
    {
        public brDocsPayments()
        {
            _oDal = new DalERP.Deudores.daPayments();
        }

        #region GetAccountsPen
        public void GetAccountsPen(Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices> oCollection, 
            int CustomerID, int InvTypeID , DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            DalERP.Deudores.daPayments oDal = new DalERP.Deudores.daPayments();
            try
            {
                Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices> oEntities = new Edl256.FullObservableCollection<EdlERP.Finanzas.dgInvoices>();
                DataTable dt = oDal.GetAccountsPen(CustomerID, InvTypeID, 
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.Finanzas.dgInvoices oEntity = new EdlERP.Finanzas.dgInvoices();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr["DocID"]);
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.ExpDate = Bdl256.fnHelper.ConvertToDateTime(dr["ExpDate"]);
                    oEntity.FinDate = Bdl256.fnHelper.ConvertToDateTime(dr["FinDate"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountPan = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPan"]);
                    oEntities.Add(oEntity);
                }
                oCollection.AddRange(oEntities.OrderBy(x => x.ExpDate).ThenBy(x=>x.Doc));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}
