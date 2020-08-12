using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BrlERP.Deudores
{
    public class brAccountControl
    {
        #region GetData
        public void GetData(EdlERP.Deudores.cmAccountControl obj, string UserLog)
        {
            try
            {
                GetDataInv(obj.Facturas, obj.CustomerID, obj.DateIni, obj.DateEnd, UserLog);
                if (obj.Facturas.Count == 0) obj.Facturas.Add(new EdlERP.General.dgMensual());
                GetDataPay(obj.Pagos, obj.CustomerID, obj.DateIni, obj.DateEnd, UserLog);
                if (obj.Pagos.Count == 0) obj.Pagos.Add(new EdlERP.General.dgMensual());
                GetDataPen(obj.Pendientes, obj.CustomerID, obj.LimCredDay, obj.GenDaysTol, UserLog);
                GetDataChe(obj.Cheques, obj.CustomerID, UserLog);
                GetDataExp(obj.Imputaciones, obj.CustomerID, obj.LimCredDay, obj.DateIni, obj.DateEnd, UserLog);

                EdlERP.General.dgMensual oPlazos = new EdlERP.General.dgMensual()
                {
                    ENE = obj.Imputaciones.Where(x => x.PayDate.Month == 01 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 01 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 01 & x.IsValPay).Count(),
                    FEB = obj.Imputaciones.Where(x => x.PayDate.Month == 02 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 02 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 02 & x.IsValPay).Count(),
                    MAR = obj.Imputaciones.Where(x => x.PayDate.Month == 03 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 03 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 03 & x.IsValPay).Count(),
                    ABR = obj.Imputaciones.Where(x => x.PayDate.Month == 04 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 04 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 04 & x.IsValPay).Count(),
                    MAY = obj.Imputaciones.Where(x => x.PayDate.Month == 05 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 05 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 05 & x.IsValPay).Count(),
                    JUN = obj.Imputaciones.Where(x => x.PayDate.Month == 06 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 06 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 06 & x.IsValPay).Count(),
                    JUL = obj.Imputaciones.Where(x => x.PayDate.Month == 07 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 07 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 07 & x.IsValPay).Count(),
                    AGO = obj.Imputaciones.Where(x => x.PayDate.Month == 08 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 08 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 08 & x.IsValPay).Count(),
                    SEP = obj.Imputaciones.Where(x => x.PayDate.Month == 09 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 09 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 09 & x.IsValPay).Count(),
                    OCT = obj.Imputaciones.Where(x => x.PayDate.Month == 10 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 10 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 10 & x.IsValPay).Count(),
                    NOV = obj.Imputaciones.Where(x => x.PayDate.Month == 11 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 11 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 11 & x.IsValPay).Count(),
                    DIC = obj.Imputaciones.Where(x => x.PayDate.Month == 12 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 12 & x.IsValPay).Sum(x => x.DaysDue) / obj.Imputaciones.Where(x => x.PayDate.Month == 12 & x.IsValPay).Count()
                };

                EdlERP.General.dgMensual oPagos = new EdlERP.General.dgMensual()
                {
                    ENE = obj.Imputaciones.Where(x => x.PayDate.Month == 01 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 01 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 01 & x.IsValPay).Count(),
                    FEB = obj.Imputaciones.Where(x => x.PayDate.Month == 02 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 02 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 02 & x.IsValPay).Count(),
                    MAR = obj.Imputaciones.Where(x => x.PayDate.Month == 03 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 03 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 03 & x.IsValPay).Count(),
                    ABR = obj.Imputaciones.Where(x => x.PayDate.Month == 04 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 04 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 04 & x.IsValPay).Count(),
                    MAY = obj.Imputaciones.Where(x => x.PayDate.Month == 05 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 05 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 05 & x.IsValPay).Count(),
                    JUN = obj.Imputaciones.Where(x => x.PayDate.Month == 06 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 06 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 06 & x.IsValPay).Count(),
                    JUL = obj.Imputaciones.Where(x => x.PayDate.Month == 07 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 07 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 07 & x.IsValPay).Count(),
                    AGO = obj.Imputaciones.Where(x => x.PayDate.Month == 08 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 08 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 08 & x.IsValPay).Count(),
                    SEP = obj.Imputaciones.Where(x => x.PayDate.Month == 09 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 09 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 09 & x.IsValPay).Count(),
                    OCT = obj.Imputaciones.Where(x => x.PayDate.Month == 10 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 10 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 10 & x.IsValPay).Count(),
                    NOV = obj.Imputaciones.Where(x => x.PayDate.Month == 11 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 11 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 11 & x.IsValPay).Count(),
                    DIC = obj.Imputaciones.Where(x => x.PayDate.Month == 12 & x.IsValPay).Count() == 0 ? 0 : obj.Imputaciones.Where(x => x.PayDate.Month == 12 & x.IsValPay).Sum(x => x.DaysVal) / obj.Imputaciones.Where(x => x.PayDate.Month == 12 & x.IsValPay).Count()
                };
                obj.Plazos.Add(oPagos);

                EdlERP.General.dgMenFlag oComparativa = new EdlERP.General.dgMenFlag();
                for (int i = 1; i < 15; i++)
                {
                    switch (i)
                    {
                        case 1:
                            oComparativa.FlagENE = obj.Facturas[0].ENE + obj.Pagos[0].ENE == 0 ? "white" : oPagos.ENE <= oPlazos.ENE ? "green" : oPagos.ENE - obj.LimCredDay <= oPlazos.ENE ? "yellow" : "red";
                            break;
                        case 2:
                            oComparativa.FlagFEB = obj.Facturas[0].FEB + obj.Pagos[0].FEB == 0 ? "white" : oPagos.FEB <= oPlazos.FEB ? "green" : oPagos.FEB - obj.LimCredDay <= oPlazos.FEB ? "yellow" : "red";
                            break;
                        case 3:
                            oComparativa.FlagMAR = obj.Facturas[0].MAR + obj.Pagos[0].MAR == 0 ? "white" : oPagos.MAR <= oPlazos.MAR ? "green" : oPagos.MAR - obj.LimCredDay <= oPlazos.MAR ? "yellow" : "red";
                            break;
                        case 4:
                            oComparativa.FlagABR = obj.Facturas[0].ABR + obj.Pagos[0].ABR == 0 ? "white" : oPagos.ABR <= oPlazos.ABR ? "green" : oPagos.ABR - obj.LimCredDay <= oPlazos.ABR ? "yellow" : "red";
                            break;
                        case 5:
                            oComparativa.FlagMAY = obj.Facturas[0].MAY + obj.Pagos[0].MAY == 0 ? "white" : oPagos.MAY <= oPlazos.MAY ? "green" : oPagos.MAY - obj.LimCredDay <= oPlazos.MAY ? "yellow" : "red";
                            break;
                        case 6:
                            oComparativa.FlagJUN = obj.Facturas[0].JUN + obj.Pagos[0].JUN == 0 ? "white" : oPagos.JUN <= oPlazos.JUN ? "green" : oPagos.JUN - obj.LimCredDay <= oPlazos.JUN ? "yellow" : "red";
                            break;
                        case 7:
                            oComparativa.FlagJUL = obj.Facturas[0].JUL + obj.Pagos[0].JUL == 0 ? "white" : oPagos.JUL <= oPlazos.JUL ? "green" : oPagos.JUL - obj.LimCredDay <= oPlazos.JUL ? "yellow" : "red";
                            break;
                        case 8:
                            oComparativa.FlagAGO = obj.Facturas[0].AGO + obj.Pagos[0].AGO == 0 ? "white" : oPagos.AGO <= oPlazos.AGO ? "green" : oPagos.AGO - obj.LimCredDay <= oPlazos.AGO ? "yellow" : "red";
                            break;
                        case 9:
                            oComparativa.FlagSEP = obj.Facturas[0].SEP + obj.Pagos[0].SEP == 0 ? "white" : oPagos.SEP <= oPlazos.SEP ? "green" : oPagos.SEP - obj.LimCredDay <= oPlazos.SEP ? "yellow" : "red";
                            break;
                        case 10:
                            oComparativa.FlagOCT = obj.Facturas[0].OCT + obj.Pagos[0].OCT == 0 ? "white" : oPagos.OCT <= oPlazos.OCT ? "green" : oPagos.OCT - obj.LimCredDay <= oPlazos.OCT ? "yellow" : "red";
                            break;
                        case 11:
                            oComparativa.FlagNOV = obj.Facturas[0].NOV + obj.Pagos[0].NOV == 0 ? "white" : oPagos.NOV <= oPlazos.NOV ? "green" : oPagos.NOV - obj.LimCredDay <= oPlazos.NOV ? "yellow" : "red";
                            break;
                        case 12:
                            oComparativa.FlagDIC = obj.Facturas[0].DIC + obj.Pagos[0].DIC == 0 ? "white" : oPagos.DIC <= oPlazos.DIC ? "green" : oPagos.DIC - obj.LimCredDay <= oPlazos.DIC ? "yellow" : "red";
                            break;
                        case 13:
                            oComparativa.FlagTOT = "white";
                            break;
                        case 14:
                            oComparativa.FlagPRO = oPlazos.PRO + oPagos.PRO == 0 ? "white" : oPagos.PRO <= oPlazos.PRO ? "green" : oPagos.PRO - obj.LimCredDay <= oPlazos.PRO ? "yellow" : "red";
                            break;
                    }
                }
                //for (int i = 1; i < 15; i++)
                //{
                //    switch (i)
                //    {
                //        case 1:
                //            oComparativa.FlagENE = oPlazos.ENE + oPagos.ENE == 0 ? "white" : oPagos.ENE <= oPlazos.ENE ? "green" : oPagos.ENE - obj.LimCredDay <= oPlazos.ENE ? "yellow" : "red";
                //            break;
                //        case 2:
                //            oComparativa.FlagFEB = oPlazos.FEB + oPagos.FEB == 0 ? "white" : oPagos.FEB <= oPlazos.FEB ? "green" : oPagos.FEB - obj.LimCredDay <= oPlazos.FEB ? "yellow" : "red";
                //            break;
                //        case 3:
                //            oComparativa.FlagMAR = oPlazos.MAR + oPagos.MAR == 0 ? "white" : oPagos.MAR <= oPlazos.MAR ? "green" : oPagos.MAR - obj.LimCredDay <= oPlazos.MAR ? "yellow" : "red";
                //            break;
                //        case 4:
                //            oComparativa.FlagABR = oPlazos.ABR + oPagos.ABR == 0 ? "white" : oPagos.ABR <= oPlazos.ABR ? "green" : oPagos.ABR - obj.LimCredDay <= oPlazos.ABR ? "yellow" : "red";
                //            break;
                //        case 5:
                //            oComparativa.FlagMAY = oPlazos.MAY + oPagos.MAY == 0 ? "white" : oPagos.MAY <= oPlazos.MAY ? "green" : oPagos.MAY - obj.LimCredDay <= oPlazos.MAY ? "yellow" : "red";
                //            break;
                //        case 6:
                //            oComparativa.FlagJUN = oPlazos.JUN + oPagos.JUN == 0 ? "white" : oPagos.JUN <= oPlazos.JUN ? "green" : oPagos.JUN - obj.LimCredDay <= oPlazos.JUN ? "yellow" : "red";
                //            break;
                //        case 7:
                //            oComparativa.FlagJUL = oPlazos.JUL + oPagos.JUL == 0 ? "white" : oPagos.JUL <= oPlazos.JUL ? "green" : oPagos.JUL - obj.LimCredDay <= oPlazos.JUL ? "yellow" : "red";
                //            break;
                //        case 8:
                //            oComparativa.FlagAGO = oPlazos.AGO + oPagos.AGO == 0 ? "white" : oPagos.AGO <= oPlazos.AGO ? "green" : oPagos.AGO - obj.LimCredDay <= oPlazos.AGO ? "yellow" : "red";
                //            break;
                //        case 9:
                //            oComparativa.FlagSEP = oPlazos.SEP + oPagos.SEP == 0 ? "white" : oPagos.SEP <= oPlazos.SEP ? "green" : oPagos.SEP - obj.LimCredDay <= oPlazos.SEP ? "yellow" : "red";
                //            break;
                //        case 10:
                //            oComparativa.FlagOCT = oPlazos.OCT + oPagos.OCT == 0 ? "white" : oPagos.OCT <= oPlazos.OCT ? "green" : oPagos.OCT - obj.LimCredDay <= oPlazos.OCT ? "yellow" : "red";
                //            break;
                //        case 11:
                //            oComparativa.FlagNOV = oPlazos.NOV + oPagos.NOV == 0 ? "white" : oPagos.NOV <= oPlazos.NOV ? "green" : oPagos.NOV - obj.LimCredDay <= oPlazos.NOV ? "yellow" : "red";
                //            break;
                //        case 12:
                //            oComparativa.FlagDIC = oPlazos.DIC + oPagos.DIC == 0 ? "white" : oPagos.DIC <= oPlazos.DIC ? "green" : oPagos.DIC - obj.LimCredDay <= oPlazos.DIC ? "yellow" : "red";
                //            break;
                //        case 13:
                //            oComparativa.FlagTOT = "white";
                //            break;
                //        case 14:
                //            oComparativa.FlagPRO = oPlazos.PRO + oPagos.PRO == 0 ? "white" : oPagos.PRO <= oPlazos.PRO ? "green" : oPagos.PRO - obj.LimCredDay <= oPlazos.PRO ? "yellow" : "red";
                //            break;
                //    }
                //}
                obj.Comparativa.Add(oComparativa);

                //var result = obj.Imputaciones.GroupBy(x => x.PayDate.Month, (key, values) => new { Mes = key, Plazo = values.Sum(x => x.DaysVal) / values.Count() }).ToList();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDataInv
        private void GetDataInv(Edl256.FullObservableCollection<EdlERP.General.dgMensual> oCollection,
            int CustomerID, DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            try
            {
                DalERP.Deudores.daAccountControl oDal = new DalERP.Deudores.daAccountControl();
                DataTable dt = oDal.GetDataInv(CustomerID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.General.dgMensual oEntity = new EdlERP.General.dgMensual();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.EntityName = dr["CustomerName"].ToString().Trim();
                    oEntity.ENE = Bdl256.fnHelper.ConvertToDecimal(dr["ENE"]);
                    oEntity.FEB = Bdl256.fnHelper.ConvertToDecimal(dr["FEB"]);
                    oEntity.MAR = Bdl256.fnHelper.ConvertToDecimal(dr["MAR"]);
                    oEntity.ABR = Bdl256.fnHelper.ConvertToDecimal(dr["ABR"]);
                    oEntity.MAY = Bdl256.fnHelper.ConvertToDecimal(dr["MAY"]);
                    oEntity.JUN = Bdl256.fnHelper.ConvertToDecimal(dr["JUN"]);
                    oEntity.JUL = Bdl256.fnHelper.ConvertToDecimal(dr["JUL"]);
                    oEntity.AGO = Bdl256.fnHelper.ConvertToDecimal(dr["AGO"]);
                    oEntity.SEP = Bdl256.fnHelper.ConvertToDecimal(dr["SEP"]);
                    oEntity.OCT = Bdl256.fnHelper.ConvertToDecimal(dr["OCT"]);
                    oEntity.NOV = Bdl256.fnHelper.ConvertToDecimal(dr["NOV"]);
                    oEntity.DIC = Bdl256.fnHelper.ConvertToDecimal(dr["DIC"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDataPay
        private void GetDataPay(Edl256.FullObservableCollection<EdlERP.General.dgMensual> oCollection,
            int CustomerID, DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            try
            {
                DalERP.Deudores.daAccountControl oDal = new DalERP.Deudores.daAccountControl();
                DataTable dt = oDal.GetDataPay(CustomerID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.General.dgMensual oEntity = new EdlERP.General.dgMensual();
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["CustomerID"]);
                    oEntity.EntityName = dr["CustomerName"].ToString().Trim();
                    oEntity.ENE = Bdl256.fnHelper.ConvertToDecimal(dr["ENE"]);
                    oEntity.FEB = Bdl256.fnHelper.ConvertToDecimal(dr["FEB"]);
                    oEntity.MAR = Bdl256.fnHelper.ConvertToDecimal(dr["MAR"]);
                    oEntity.ABR = Bdl256.fnHelper.ConvertToDecimal(dr["ABR"]);
                    oEntity.MAY = Bdl256.fnHelper.ConvertToDecimal(dr["MAY"]);
                    oEntity.JUN = Bdl256.fnHelper.ConvertToDecimal(dr["JUN"]);
                    oEntity.JUL = Bdl256.fnHelper.ConvertToDecimal(dr["JUL"]);
                    oEntity.AGO = Bdl256.fnHelper.ConvertToDecimal(dr["AGO"]);
                    oEntity.SEP = Bdl256.fnHelper.ConvertToDecimal(dr["SEP"]);
                    oEntity.OCT = Bdl256.fnHelper.ConvertToDecimal(dr["OCT"]);
                    oEntity.NOV = Bdl256.fnHelper.ConvertToDecimal(dr["NOV"]);
                    oEntity.DIC = Bdl256.fnHelper.ConvertToDecimal(dr["DIC"]);
                    oCollection.Add(oEntity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDataExp
        private void GetDataExp(List<EdlERP.General.dgPaymentExp> oCollection,
            int CustomerID, int LimCredDay, DateTime DateIni, DateTime DateEnd, string UserLog)
        {
            try
            {
                #region GetDataDoc
                DalERP.Deudores.daAccountControl oDal = new DalERP.Deudores.daAccountControl();
                DataTable dt0 = oDal.GetDataDoc(CustomerID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                List<EdlERP.General.enPaymentDoc> oColDoc = new List<EdlERP.General.enPaymentDoc>();
                foreach (DataRow dr0 in dt0.Rows)
                {
                    EdlERP.General.enPaymentDoc oEntity = new EdlERP.General.enPaymentDoc();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr0["DocID"]);
                    oEntity.PayDate = Bdl256.fnHelper.ConvertToDateTime(dr0["PayDate"]);
                    oEntity.PayNum = Bdl256.fnHelper.ConvertToInt32(dr0["PayNum"]);
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr0["CustomerID"]);
                    oEntity.DocInv = dr0["DocInv"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr0["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr0["DueDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr0["Amount"]);
                    oColDoc.Add(oEntity);
                }
                #endregion

                #region GetDataVal
                DataTable dt1 = oDal.GetDataVal(CustomerID,
                    Bdl256.fnHelper.DateToYYYYMMDD(DateIni),
                    Bdl256.fnHelper.DateToYYYYMMDD(DateEnd), UserLog);
                List<EdlERP.General.enPaymentVal> oColVal = new List<EdlERP.General.enPaymentVal>();
                foreach (DataRow dr1 in dt1.Rows)
                {
                    EdlERP.General.enPaymentVal oEntity = new EdlERP.General.enPaymentVal();
                    oEntity.DocID = Bdl256.fnHelper.ConvertToInt32(dr1["DocID"]);
                    oEntity.DocVal = dr1["DocVal"].ToString().Trim();
                    oEntity.ValDate = Bdl256.fnHelper.ConvertToDateTime(dr1["ValDate"]);
                    oEntity.PagDate = Bdl256.fnHelper.ConvertToDateTime(dr1["PagDate"]);
                    oEntity.Amount = Bdl256.fnHelper.ConvertToDecimal(dr1["Amount"]);
                    oColVal.Add(oEntity);
                }
                #endregion

                #region Imputaciones
                List<EdlERP.General.dgPaymentExp> oImputaciones = new List<EdlERP.General.dgPaymentExp>();
                foreach (EdlERP.General.enPaymentDoc item in oColDoc.OrderBy(x => x.DueDate))
                {
                    decimal valor = 0;
                    foreach (var vals in oColVal.Where(x => x.DocID == item.DocID & x.Amount > x.Imputado).OrderBy(x => x.ValDate))
                    {
                        valor = item.Amount - item.Imputado <= vals.Amount - vals.Imputado ? item.Amount - item.Imputado : vals.Amount - vals.Imputado;
                        item.Imputado += valor;
                        vals.Imputado += valor;
                        oImputaciones.Add(new EdlERP.General.dgPaymentExp()
                        {
                            LimCredDay = LimCredDay,
                            PayDate = item.PayDate,
                            PayNum = item.PayNum,
                            EntityID = item.EntityID,
                            DocInv = item.DocInv,
                            DocDate = item.DocDate,
                            DueDate = item.DueDate,
                            DocVal = vals.DocVal,
                            ValDate = vals.ValDate,
                            PagDate = vals.PagDate,
                            Amount = valor
                        });
                        if (item.Amount == item.Imputado)
                        {
                            break;
                        }
                    }
                }
                oCollection.AddRange(oImputaciones.OrderBy(x => x.PayDate).ThenBy(x => x.PayNum).ThenBy(x => x.DueDate).ToList());
                #endregion
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDataPen
        private void GetDataPen(Edl256.FullObservableCollection<EdlERP.General.dgPendientes> oCollection,
            int CustomerID, int LimCredDay, int GenDaysTol, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<EdlERP.General.dgPendientes> oCol = new Edl256.FullObservableCollection<EdlERP.General.dgPendientes>();
                DalERP.Deudores.daAccountControl oDal = new DalERP.Deudores.daAccountControl();
                DataTable dt = oDal.GetDataPen(CustomerID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.General.dgPendientes oEntity = new EdlERP.General.dgPendientes();
                    oEntity.LimCredDay = LimCredDay;
                    oEntity.GenDaysTol = GenDaysTol;
                    oEntity.EntityID = Bdl256.fnHelper.ConvertToInt32(dr["EntityID"]);
                    oEntity.EntityName = dr["EntityName"].ToString().Trim();
                    oEntity.Doc = dr["Doc"].ToString().Trim();
                    oEntity.DocDate = Bdl256.fnHelper.ConvertToDateTime(dr["DocDate"]);
                    oEntity.DueDate = Bdl256.fnHelper.ConvertToDateTime(dr["DueDate"]);
                    oEntity.FinDate = Bdl256.fnHelper.ConvertToDateTime(dr["FinDate"]);
                    oEntity.TolDate = Bdl256.fnHelper.ConvertToDateTime(dr["TolDate"]);
                    oEntity.DiscFinc = Bdl256.fnHelper.ConvertToDecimal(dr["DiscFinc"]);
                    oEntity.AmountDoc = Bdl256.fnHelper.ConvertToDecimal(dr["AmountDoc"]);
                    oEntity.AmountPay = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPay"]);
                    oEntity.AmountPan = Bdl256.fnHelper.ConvertToDecimal(dr["AmountPan"]);
                    oCol.Add(oEntity);
                }
                oCollection.AddRange(oCol.OrderBy(x => x.DueDate).ThenBy(x => x.Doc));
                decimal AmountDeu = 0;
                foreach (EdlERP.General.dgPendientes item in oCollection)
                {
                    AmountDeu += item.AmountFin;
                    item.AmountDeu = AmountDeu;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region GetDataChe
        private void GetDataChe(Edl256.FullObservableCollection<EdlERP.General.dgCheques> oCollection,
            int CustomerID, string UserLog)
        {
            try
            {
                Edl256.FullObservableCollection<EdlERP.General.dgCheques> oCol = new Edl256.FullObservableCollection<EdlERP.General.dgCheques>();
                DalERP.Deudores.daAccountControl oDal = new DalERP.Deudores.daAccountControl();
                DataTable dt = oDal.GetDataChe(CustomerID, UserLog);
                foreach (DataRow dr in dt.Rows)
                {
                    EdlERP.General.dgCheques oEntity = new EdlERP.General.dgCheques();
                    oEntity.BankID = Convert.ToInt32(dr["BankID"].ToString());
                    oEntity.BankName = dr["BankName"].ToString().Trim();
                    oEntity.CheckNum = dr["CheckNum"].ToString().Trim();
                    oEntity.Amount = Convert.ToDecimal(dr["Amount"].ToString());
                    oEntity.CheckDate = Bdl256.fnHelper.ConvertToDateTime(dr["CheckDate"]);
                    oEntity.CityName = dr["CityName"].ToString().Trim();
                    oEntity.ProvCode = dr["ProvCode"].ToString().Trim();
                    oCol.Add(oEntity);
                }
                oCollection.AddRange(oCol.OrderBy(x => x.CheckDate));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region UpdData
        public int UpdData(Edl256.cmBaseINPC oEntity, string UserLog)
        {
            int Flag = -1;
            try
            {
                DalERP.Deudores.daAccountControl oDal = new DalERP.Deudores.daAccountControl();
                string XmlEntity = Brl256.brHelper.SerializeObjectToXML(oEntity);
                string XmlPath = oEntity.GetType().Name;
                Flag = oDal.UpdData(XmlPath, XmlEntity, UserLog);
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
