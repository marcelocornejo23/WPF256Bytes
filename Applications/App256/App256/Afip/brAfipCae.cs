using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App256.Afip
{
    public class brAfipCae
    {
        public class AfipCAE
        {
            #region Process
            public void Process(bool Testing, List<enInvoice> Invoices, string UserLog)
            {
                try
                {
                    bool ProcOk = true;
                    string Response = "";
                    int index = -1;
                    foreach (enInvoice item in Invoices)
                    {
                        index++;
                        if (item.Cai == "")
                        {
                            WslAfipFElect.enRespuestaCAE RetVal = GetCAE(Testing, item, UserLog);
                            if (RetVal.Autorizado)
                            {
                                item.Cai = RetVal.CAE;
                                item.CaiExp = Bdl256.fnHelper.ConvertToYYYYMMDDDateTime(RetVal.CAEVto);
                                Invoices[index].CbteNro = RetVal.CbteNro;
                                Invoices[index].PtoVta = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipPtoVta"));
                                Invoices[index].Cai = item.Cai;
                                Invoices[index].CaiExp = item.CaiExp;
                            }
                            else
                            {
                                ProcOk = false;
                                if (RetVal.Errores != null)
                                {
                                    Response = "ERRORES: " + Environment.NewLine;
                                    foreach (WslAfipFElect.enRespuestaError err in RetVal.Errores)
                                    {
                                        Response = Response + err.Code + " " + err.Msg + Environment.NewLine;
                                    }
                                }
                                if (RetVal.Observaciones != null)
                                {
                                    Response = Response + "OBSERVACIONES: " + Environment.NewLine;
                                    foreach (WslAfipFElect.enRespuestaObs obs in RetVal.Observaciones)
                                    {
                                        Response = Response + obs.Obs + Environment.NewLine;
                                    }
                                }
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

            #region GetCAE
            private WslAfipFElect.enRespuestaCAE GetCAE(bool Testing, enInvoice Invoice, string UserLog)
            {
                int wsIvaID = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipIvaID").ToString());
                WslAfipFElect.enRespuestaCAE RetVal = new WslAfipFElect.enRespuestaCAE();
                try
                {
                    WslAfipFElect.ClientTest clienttest = new WslAfipFElect.ClientTest(
                       System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                       System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                       System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrlTest"),
                       System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePathTest"),
                        Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCuit"),
                        UserLog);

                    WslAfipFElect.Client client = new WslAfipFElect.Client(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePath"),
                        Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCuit"),
                        UserLog);

                    WslAfipFElect.enFacturas Facturas = new WslAfipFElect.enFacturas();
                    Facturas.Cab.CantReg = 1;
                    Facturas.Cab.PtoVta = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipPtoVta"));

                    #region TipoComprobante
                    switch (wsIvaID)
                    {
                        case 1: // Responsable Inscripto
                            if (Invoice.IvaID < 3)
                            {
                                switch (Invoice.Doc)
                                {
                                    case "FC":
                                        Facturas.Cab.CbteTipo = 1;
                                        break;
                                    case "ND":
                                        Facturas.Cab.CbteTipo = 2;
                                        break;
                                    case "NC":
                                        Facturas.Cab.CbteTipo = 3;
                                        break;
                                    case "RE":
                                        Facturas.Cab.CbteTipo = 4;
                                        break;
                                    case "NV":
                                        Facturas.Cab.CbteTipo = 5;
                                        break;
                                }
                            }
                            else
                            {
                                switch (Invoice.Doc)
                                {
                                    case "FC":
                                        Facturas.Cab.CbteTipo = 6;
                                        break;
                                    case "ND":
                                        Facturas.Cab.CbteTipo = 7;
                                        break;
                                    case "NC":
                                        Facturas.Cab.CbteTipo = 8;
                                        break;
                                    case "RE":
                                        Facturas.Cab.CbteTipo = 9;
                                        break;
                                    case "NV":
                                        Facturas.Cab.CbteTipo = 10;
                                        break;
                                }
                            }
                            break;
                        case 4: // Exento
                            switch (Invoice.Doc)
                            {
                                case "FC":
                                    Facturas.Cab.CbteTipo = 11;
                                    break;
                                case "ND":
                                    Facturas.Cab.CbteTipo = 12;
                                    break;
                                case "NC":
                                    Facturas.Cab.CbteTipo = 13;
                                    break;
                            }
                            break;
                    }
                    #endregion

                    WslAfipFElect.enFacturaDet Det = new WslAfipFElect.enFacturaDet();
                    Det.CbteFch = Invoice.DocDate;
                    Det.FchVtoPago = Invoice.ExpDate;
                    Det.FchServDesde = Det.CbteFch;
                    Det.FchServHasta = Det.FchVtoPago;
                    Det.Concepto = 3;   // productos y servicios
                    Det.DocTipo = 80;
                    Det.DocNro = Invoice.Cuit;
                    Det.CbteDesde = 1;
                    Det.CbteHasta = 1;
                    Det.ImpTotal = Invoice.Amount;
                    Det.ImpTotConc = 0;
                    Det.ImpNeto = Invoice.Amount - Invoice.AmountPIBr;
                    Det.ImpIVA = 0;
                    Det.ImpTrib = Invoice.AmountPIBr;
                    Det.ImpOpEx = 0;
                    Det.MonId = "PES";
                    Det.MonCotiz = (decimal)1;

                    #region Revisar PERCEPCION INGRESOS BRUTOS ENTRE RIOS
                    if (Invoice.AmountPIBr > 0)
                    {
                        WslAfipFElect.enFacturaTributos Trib = new WslAfipFElect.enFacturaTributos();
                        Trib.Id = 7;
                        Trib.Desc = "PERCEPCION INGRESOS BRUTOS ENTRE RIOS";
                        Trib.BaseImp = Invoice.Amount - Invoice.AmountPIBr;
                        Trib.Importe = Invoice.AmountPIBr;
                        Trib.Alic = Math.Round(Trib.Importe * 100 / Trib.BaseImp, 2);
                        Det.Tributos.Add(Trib);
                    }
                    #endregion

                    Facturas.Det.Add(Det);

                    if (Testing)
                        RetVal = clienttest.GetCae(Facturas);
                    else
                        RetVal = client.GetCae(Facturas);
                }
                catch (Exception ex)
                {
                    RetVal.Errores.Add(new WslAfipFElect.enRespuestaError() { Code = "99", Msg = ex.Message });
                }
                return RetVal;
            }
            #endregion
        }

        #region Invoice
        public class enInvoice
        {
            public int InvTypeID { get; set; }
            public int FacTypeID { get; set; }
            public int DocTypeID { get; set; }
            public int PayTypeID { get; set; }
            public string DocLet { get; set; }
            public string Doc { get; set; }
            public int DocPto { get; set; }
            public int DocNum { get; set; }
            public int Trans { get; set; }
            public DateTime DocDate { get; set; }
            public DateTime ExpDate { get; set; }
            public DateTime FinDate { get; set; }
            public int CustomerID { get; set; }
            public int CustPayID { get; set; }
            public long Cuit { get; set; }
            public int IvaID { get; set; }
            public int DaysExp { get; set; }
            public int DaysFin { get; set; }
            public decimal Amount { get; set; }
            public decimal AmountPIBr { get; set; }
            public decimal DiscFinc { get; set; }
            public int Concepto;
            public string Note { get; set; }
            public string NoteHeader { get; set; }
            public string NoteFooter { get; set; }
            public string CreUser { get; set; }
            public DateTime CreDate { get; set; }
            public string Cai { get; set; }
            public DateTime CaiExp { get; set; }
            public int CbteNro { get; set; }
            public int PtoVta { get; set; }
            public decimal AmountPay { get; set; }
            public decimal AmountPan { get; set; }
            public decimal AmountCos { get; set; }
            public int SPersonID { get; set; }
            public int TmpPto { get; set; }
            public int TmpNum { get; set; }
            public bool Repeat { get; set; }
        }
        #endregion
    }
}
