using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FacEClip
{
    public class AfipCAE
    {
        #region Process
        public void Process(List<EDL.enInvoice> Invoices)
        {
            try
            {
                int index = -1;
                foreach (EDL.enInvoice item in Invoices)
                {
                    index++;
                    if (item.Cai == "")
                    {
                        EdlSRV.ServiceLog SrvLog = new EdlSRV.ServiceLog();
                        SrvLog.ServiceID = Program.Service.ServiceID;
                        SrvLog.Params = item.Doc + item.DocLet + Bdl256.fnHelper.StrZero(item.DocPto, 5) + Bdl256.fnHelper.StrZero(item.DocNum, 8) + Environment.NewLine +
                            "CLIENTE: " + Bdl256.fnHelper.StrZero(item.CustomerID, 5) + Environment.NewLine +
                            "CUIT: " + item.Cuit + Environment.NewLine +
                            "FECHA: " + item.DocDate.ToShortDateString() + Environment.NewLine +
                            "IMPORTE PERIB: " + item.AmountPIBr.ToString() + Environment.NewLine +
                            "IMPORTE TOTAL: " + item.Amount.ToString();
                        SrvLog.Msg = "";
                        SrvLog.Response = "";
                        SrvLog.ProcOk = true;

                        WslAfipFElect.enRespuestaCAE RetVal = GetCAE(item);
                        if (RetVal.Autorizado)
                        {
                            if (string.IsNullOrEmpty(RetVal.CAE.Trim()))
                            {
                                SrvLog.ProcOk = false;
                                SrvLog.Response = "NO SE OBTUVO EL CAE PARA ESTE COMPROBANTE";
                            }
                            else
                            {
                                item.Cai = RetVal.CAE;
                                item.CaiExp = Bdl256.fnHelper.ConvertToYYYYMMDDDateTime(RetVal.CAEVto);
                                Invoices[index].CbteNro = RetVal.CbteNro;
                                Invoices[index].PtoVta = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipPtoVta"));
                                Invoices[index].CbteTipo = RetVal.CbteTipo;
                                SrvLog.Response = "CAE: " + item.Cai + Environment.NewLine +
                                    "CAEVTO: " + RetVal.CAEVto + Environment.NewLine +
                                    "CBTENRO: " + Bdl256.fnHelper.StrZero(item.CbteNro, 8) + Environment.NewLine +
                                    "CBTETIPO: " + Bdl256.fnHelper.StrZero(item.CbteTipo, 3);
                            }
                        }
                        else
                        {
                            SrvLog.ProcOk = false;
                            if (RetVal.Errores != null)
                            {
                                SrvLog.Response = "ERRORES: " + Environment.NewLine;
                                foreach (WslAfipFElect.enRespuestaError err in RetVal.Errores)
                                {
                                    SrvLog.Response = SrvLog.Response + err.Code + " " + err.Msg + Environment.NewLine;
                                }
                            }
                            if (RetVal.Observaciones != null)
                            {
                                SrvLog.Response = SrvLog.Response + "OBSERVACIONES: " + Environment.NewLine;
                                foreach (WslAfipFElect.enRespuestaObs obs in RetVal.Observaciones)
                                {
                                    SrvLog.Response = SrvLog.Response + obs.Obs + Environment.NewLine;
                                }
                            }
                        }

                        BrlSRV.brServices oBiz = new BrlSRV.brServices();
                        oBiz.UpdServiceLog(Program.Service, SrvLog, Program._UserLog);
                        Program._SendMail = true;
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
        private WslAfipFElect.enRespuestaCAE GetCAE(EDL.enInvoice Invoice)
        {
            string wsAfipCuit = Program.Service.InitParams.Where(x => x.ParamName == "WsAfipCuit").First().ParamValue.ToString();
            int wsIvaID = Convert.ToInt32(Program.Service.InitParams.Where(x => x.ParamName == "WsIvaID").First().ParamValue.ToString());
            string CertificatePath = Program.Service.InitParams.Where(x => x.ParamName == "CertificatePath").First().ParamValue.ToString();
            string FCE= Program.Service.InitParams.Where(x => x.ParamName == "FCE").First().ParamValue.ToString();
            string FCECBU = Program.Service.InitParams.Where(x => x.ParamName == "FCECBU").First().ParamValue.ToString();
            string FCECBUAlias = Program.Service.InitParams.Where(x => x.ParamName == "FCECBUAlias").First().ParamValue.ToString();
            WslAfipFElect.enRespuestaCAE RetVal = new WslAfipFElect.enRespuestaCAE();
            try
            {
                WslAfipFElect.ClientTest clienttest = new WslAfipFElect.ClientTest(
                   System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                   System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                   System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrlTest"),
                  CertificatePath, Program.Service.Testing, wsAfipCuit, "WS");

                WslAfipFElect.Client client = new WslAfipFElect.Client(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrl"),
                   CertificatePath, Program.Service.Testing, wsAfipCuit, "WS");

                WslAfipFElect.enFacturas Facturas = new WslAfipFElect.enFacturas();
                Facturas.Cab.CantReg = 1;
                Facturas.Cab.PtoVta = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipPtoVta"));
                Brl256.brAfipFCE oBiz = new Brl256.brAfipFCE();
                if (FCE == "1")
                {
                    Facturas.Cab.FCE = oBiz.GetValid(Invoice.Cuit.ToString(), Invoice.DocDate, Invoice.Amount, "WS");
                }
                #region TipoComprobante
                Facturas.Cab.CbteTipo = GetCbteTipo(Facturas.Cab.FCE, Invoice.DocLet, Invoice.Doc);
                //switch (wsIvaID)
                //{
                //    case 1: // Responsable Inscripto
                //        if (Invoice.IvaID < 3)
                //        {
                //            switch (Invoice.Doc)
                //            {
                //                case "FC":
                //                    Facturas.Cab.CbteTipo = 1;
                //                    break;
                //                case "ND":
                //                    Facturas.Cab.CbteTipo = 2;
                //                    break;
                //                case "NC":
                //                    Facturas.Cab.CbteTipo = 3;
                //                    break;
                //                case "RE":
                //                    Facturas.Cab.CbteTipo = 4;
                //                    break;
                //                case "NV":
                //                    Facturas.Cab.CbteTipo = 5;
                //                    break;
                //            }
                //        }
                //        else
                //        {
                //            switch (Invoice.Doc)
                //            {
                //                case "FC":
                //                    Facturas.Cab.CbteTipo = 6;
                //                    break;
                //                case "ND":
                //                    Facturas.Cab.CbteTipo = 7;
                //                    break;
                //                case "NC":
                //                    Facturas.Cab.CbteTipo = 8;
                //                    break;
                //                case "RE":
                //                    Facturas.Cab.CbteTipo = 9;
                //                    break;
                //                case "NV":
                //                    Facturas.Cab.CbteTipo = 10;
                //                    break;
                //            }
                //        }
                //        break;
                //    case 4: // Exento
                //        switch (Invoice.Doc)
                //        {
                //            case "FC":
                //                Facturas.Cab.CbteTipo = 11;
                //                break;
                //            case "ND":
                //                Facturas.Cab.CbteTipo = 12;
                //                break;
                //            case "NC":
                //                Facturas.Cab.CbteTipo = 13;
                //                break;
                //        }
                //        break;
                //}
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

                #region Opcionales
                if (Facturas.Cab.FCE)
                {
                    WslAfipFElect.enFacturaOpcionales Opc1 = new WslAfipFElect.enFacturaOpcionales();
                    Opc1.Id = "2101";
                    Opc1.Valor = FCECBU;
                        //"3300004410040004121063";
                    Det.Opcionales.Add(Opc1);
                    WslAfipFElect.enFacturaOpcionales Opc2 = new WslAfipFElect.enFacturaOpcionales();
                    Opc2.Id = "2102";
                    Opc2.Valor = FCECBUAlias;
                        //"GRUPO.BOSCH.BSF";
                    Det.Opcionales.Add(Opc2);
                }
                #endregion


                Facturas.Det.Add(Det);

                if (Program.Service.Testing)
                    RetVal = clienttest.GetCae(Facturas);
                else
                    RetVal = client.GetCae(Facturas);


                //RetVal.Autorizado = true;
                //RetVal.CAE = "69429183109561";
                //RetVal.CAEVto = "20191018";
                //RetVal.CbteTipo = 211;
                //RetVal.CbteNro = 2;
            }
            catch (Exception ex)
            {
                RetVal.Errores.Add(new WslAfipFElect.enRespuestaError() { Code = "99", Msg = ex.Message });
            }
            return RetVal;
        }
        #endregion

        #region GetCbteTipo
        private int GetCbteTipo(bool FCE, string ComprobanteLetra, string Comprobante)
        {
            int RetVal = 0;
            switch (ComprobanteLetra)
            {
                case "A":
                    switch (Comprobante)
                    {
                        case "FC":
                            RetVal = FCE ? 201 : 1;
                            break;
                        case "ND":
                            RetVal = FCE ? 202 : 2;
                            break;
                        case "NC":
                            RetVal = FCE ? 203 : 3;
                            break;
                        case "RE":
                            RetVal = 4;
                            break;
                        case "VC":
                            RetVal = 5;
                            break;
                    }
                    break;
                case "B":
                    switch (Comprobante)
                    {
                        case "FC":
                            RetVal = FCE ? 206 : 6;
                            break;
                        case "ND":
                            RetVal = FCE ? 207 : 7;
                            break;
                        case "NC":
                            RetVal = FCE ? 208 : 8;
                            break;
                        case "RE":
                            RetVal = 9;
                            break;
                        case "VC":
                            RetVal = 10;
                            break;
                    }
                    break;
                case "C":
                    switch (Comprobante)
                    {
                        case "FC":
                            RetVal = FCE ? 211 : 11;
                            break;
                        case "ND":
                            RetVal = FCE ? 212 : 12;
                            break;
                        case "NC":
                            RetVal = FCE ? 213 : 13;
                            break;
                        case "RE":
                            RetVal = 15;
                            break;
                    }
                    break;
                case "E":
                    switch (Comprobante)
                    {
                        case "FC":
                            RetVal = 19;
                            break;
                        case "ND":
                            RetVal = 20;
                            break;
                        case "NC":
                            RetVal = 21;
                            break;
                    }
                    break;
                case "R":
                    RetVal = 91;
                    break;
            }
            return RetVal;
        }
        #endregion
    }
}
