using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace App256
{
    public partial class ucTesting0 : Wpf256.bcChildWindow
    {

        public ucTesting0()
        {
            DataContext = new App256.cmTesting0();
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            App256.cmTesting0 obj = (App256.cmTesting0)DataContext;
            obj.Testing = true;
            obj.CuitEmisor = "23178498479";
            obj.CuitReceptor = "30545859935";
            obj.DocL = "A";
            obj.Doc = "FC";
            obj.DocPto = 2;
        }
        #endregion

        #region btnCae
        private void btnCae_Click(object sender, RoutedEventArgs e)
        {
            string Msg = "";
            try
            {
                App256.cmTesting4 obj = (App256.cmTesting4)DataContext;
                obj.Cae = "";
                obj.CaeVto = DateTime.ParseExact("20010101", "yyyyMMdd", null);
                obj.DocNum = 0;

                WslAfipFElect.enFacturas Facturas = new WslAfipFElect.enFacturas();
                Facturas.Cab.CantReg = 1;
                Facturas.Cab.PtoVta = obj.DocPto;
                Facturas.Cab.ComprobanteLetra = obj.DocL;
                Facturas.Cab.Comprobante = obj.Doc;

                WslAfipFElect.enFacturaTributos Trib = new WslAfipFElect.enFacturaTributos();

                WslAfipFElect.enFacturaIva Iva1 = new WslAfipFElect.enFacturaIva();
                Iva1.Id = 5;
                Iva1.BaseImp = obj.ImpNeto1;
                Iva1.Importe = obj.ImpIva1;
                WslAfipFElect.enFacturaIva Iva2 = new WslAfipFElect.enFacturaIva();
                Iva2.Id = 4;
                Iva2.BaseImp = obj.ImpNeto2;
                Iva2.Importe = obj.ImpIva2;

                WslAfipFElect.enFacturaDet Det = new WslAfipFElect.enFacturaDet();
                Det.CbteFch = obj.DocDate;
                Det.FchVtoPago = obj.DocVto;
                Det.FchServDesde = obj.PerIni;
                Det.FchServHasta = obj.PerEnd;
                Det.Concepto = 2;
                Det.DocTipo = 80;
                Det.DocNro = Convert.ToInt64(obj.CuitReceptor);
                Det.CbteDesde = 1;
                Det.CbteHasta = 1;
                Det.ImpTotal = obj.ImpTotal;
                Det.ImpTotConc = obj.ImpTotConc;
                Det.ImpNeto = obj.ImpNeto1 + obj.ImpNeto2;
                Det.ImpIVA = obj.ImpIva1 + obj.ImpIva2;
                Det.ImpTrib = obj.ImpTrib;
                Det.ImpOpEx = obj.ImpOpeEx;
                Det.MonId = "PES";
                Det.MonCotiz = (decimal)1;
                // al menos en el webservice de testing si informo un cuit que no existe en la bd de afip, rechaza
                // si el cuit esta bloqueado igual aprueba el cae
                // si el calculo de base imponible, impuesto y tasa es incorrecto igual devuelve el cae 
                if (obj.ImpTrib > 0)
                {
                    Det.Tributos.Add(new WslAfipFElect.enFacturaTributos() { Id = obj.IdTrib, Desc = "PERCEPCION", Importe = obj.ImpTrib, BaseImp = Det.ImpNeto, Alic = 1 });
                }
                if (obj.ImpIva1 > 0)
                {
                    Det.Iva.Add(Iva1);
                }
                if (obj.ImpIva2 > 0)
                {
                    Det.Iva.Add(Iva2);
                }

                if (System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipFCE").ToUpper()=="TRUE")
                {
                    if (obj.FCE)
                        Facturas.Cab.FCE = obj.FCE;
                    else
                    {
                        Brl256.brAfipFCE oBiz = new Brl256.brAfipFCE();
                        Facturas.Cab.FCE = oBiz.GetValid(obj.CuitReceptor, obj.DocDate, obj.ImpTotal, Wpf256.bcApplication._UserLog);
                        if (Facturas.Cab.FCE & obj.Doc == "FC")
                        {
                            List<Edl256.enFCEOpcionales> Opcionales = oBiz.GetOpcionales(Wpf256.bcApplication._UserLog);
                            foreach (Edl256.enFCEOpcionales item in Opcionales)
                            {
                                Det.Opcionales.Add(new WslAfipFElect.enFacturaOpcionales()
                                {
                                    Id = item.id,
                                    Valor = item.valor
                                });
                            }
                        }
                    }
                }

                Facturas.Det.Add(Det);

                WslAfipFElect.enRespuestaCAE RetVal = null;
                if (obj.Testing)
                {
                    WslAfipFElect.ClientTest client = new WslAfipFElect.ClientTest(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrlTest"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePathTest"),
                        obj.Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCuit"),
                        Wpf256.bcApplication._UserLog);
                    RetVal = client.GetCae(Facturas);
                }
                else
                {
                    WslAfipFElect.Client client = new WslAfipFElect.Client(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePath"),
                        obj.Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCuit"),
                        Wpf256.bcApplication._UserLog);
                    RetVal = client.GetCae(Facturas);
                }

                if (RetVal.Autorizado)
                {
                    obj.Cae = RetVal.CAE;
                    obj.CaeVto = Bdl256.fnHelper.ConvertToYYYYMMDDDateTime(RetVal.CAEVto);
                    obj.DocNum = RetVal.CbteNro;
                    obj.CbteTipo = RetVal.CbteTipo;
                    Msg = "CAE: " + obj.Cae + Environment.NewLine +
                        "CAEVTO: " + RetVal.CAEVto + Environment.NewLine +
                        "CBTENRO: " + Bdl256.fnHelper.StrZero(obj.DocNum, 8) + Environment.NewLine+
                        "CBTETIPO: " + Bdl256.fnHelper.StrZero(obj.CbteTipo, 3);
                }
                else
                {
                    if (RetVal.Errores != null)
                    {
                        Msg = "ERRORES: " + Environment.NewLine;
                        foreach (WslAfipFElect.enRespuestaError err in RetVal.Errores)
                        {
                            Msg = Msg + err.Code + " " + err.Msg + Environment.NewLine;
                        }
                    }
                    if (RetVal.Observaciones != null)
                    {
                        Msg = Msg + "OBSERVACIONES: " + Environment.NewLine;
                        foreach (WslAfipFElect.enRespuestaObs obs in RetVal.Observaciones)
                        {
                            Msg = Msg + obs.Obs + Environment.NewLine;
                        }
                    }
                }
                MessageBox.Show(Msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
    }

    #region cmTesting0
    public class cmTesting0 : Edl256.cmBaseINPC
    {
        private bool _testing;
        private DateTime _docdate;
        private DateTime _docvto;
        private DateTime _perini;
        private DateTime _perend;
        private string _cuitemisor;
        private string _cuitreceptor;
        private string _cae;
        private DateTime _caevto;
        private string _docl;
        private string _doc;
        private int _docpto;
        private int _docnum;
        private int _cbtetipo;
        private bool _fce;
        private decimal _imptotal;
        private decimal _imptotconc;
        private decimal _impneto1;
        private decimal _impiva1;
        private decimal _tasiva1 = (decimal)21.00;
        private decimal _impneto2;
        private decimal _impiva2;
        private decimal _tasiva2 = (decimal)10.50;
        private int _idtrib = 7;
        private decimal _imptrib;
        private decimal _impopex;
        private string _monid = "PES";
        private decimal _moncotiz = 1;

        public bool Testing
        {
            get { return _testing; }
            set { _testing = value; RaisePropertyChanged("Testing"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public DateTime DocVto
        {
            get { return _docvto; }
            set { _docvto = value; RaisePropertyChanged("DocVto"); }
        }
        public DateTime PerIni
        {
            get { return _perini; }
            set { _perini = value; RaisePropertyChanged("PerIni"); }
        }
        public DateTime PerEnd
        {
            get { return _perend; }
            set { _perend = value; RaisePropertyChanged("PerEnd"); }
        }
        public string CuitEmisor
        {
            get { return _cuitemisor; }
            set { _cuitemisor = value; RaisePropertyChanged("CuitEmisor"); }
        }
        public string CuitReceptor
        {
            get { return _cuitreceptor; }
            set { _cuitreceptor = value; RaisePropertyChanged("CuitReceptor"); }
        }
        public string Cae
        {
            get { return _cae; }
            set { _cae = value; RaisePropertyChanged("Cae"); }
        }
        public DateTime CaeVto
        {
            get { return _caevto; }
            set { _caevto = value; RaisePropertyChanged("CaeVto"); }
        }
        public string DocL
        {
            get { return _docl; }
            set { _docl = value; RaisePropertyChanged("DocL"); }
        }
        public string Doc
        {
            get { return _doc; }
            set { _doc = value; RaisePropertyChanged("Doc"); }
        }
        public int DocPto
        {
            get { return _docpto; }
            set { _docpto = value; RaisePropertyChanged("DocPto"); }
        }
        public int DocNum
        {
            get { return _docnum; }
            set { _docnum = value; RaisePropertyChanged("DocNum"); }
        }
        public int CbteTipo
        {
            get { return _cbtetipo; }
            set { _cbtetipo = value; RaisePropertyChanged("CbteTipo"); }
        }
        public bool FCE
        {
            get { return _fce; }
            set { _fce = value; RaisePropertyChanged("FCE"); }
        }
        public decimal ImpTotal
        {
            get { return _imptotal; }
            set { _imptotal = value; RaisePropertyChanged("ImpTotal"); }
        }
        public decimal ImpTotConc
        {
            get { return _imptotconc; }
            set { _imptotconc = value; RaisePropertyChanged("ImpTotConc"); }
        }
        public decimal ImpNeto1
        {
            get { return _impneto1; }
            set { _impneto1 = value; RaisePropertyChanged("ImpNeto1"); }
        }
        public decimal ImpIva1
        {
            get { return _impiva1; }
            set { _impiva1 = value; RaisePropertyChanged("ImpIva1"); }
        }
        public decimal TasIva1
        {
            get { return _tasiva1; }
            set { _tasiva1 = value; RaisePropertyChanged("TasIva1"); }
        }
        public decimal ImpNeto2
        {
            get { return _impneto2; }
            set { _impneto2 = value; RaisePropertyChanged("ImpNeto2"); }
        }
        public decimal ImpIva2
        {
            get { return _impiva2; }
            set { _impiva2 = value; RaisePropertyChanged("ImpIva2"); }
        }
        public decimal TasIva2
        {
            get { return _tasiva2; }
            set { _tasiva2 = value; RaisePropertyChanged("TasIva2"); }
        }
        public int IdTrib
        {
            get { return _idtrib; }
            set { _idtrib = value; RaisePropertyChanged("IdTrib"); }
        }
        public decimal ImpTrib
        {
            get { return _imptrib; }
            set { _imptrib = value; RaisePropertyChanged("ImpTrib"); }
        }
        public decimal ImpOpeEx
        {
            get { return _impopex; }
            set { _impopex = value; RaisePropertyChanged("ImpOpeEx"); }
        }
        public string MonID
        {
            get { return _monid; }
            set { _monid = value; RaisePropertyChanged("MonID"); }
        }
        public decimal MonCotinz
        {
            get { return _moncotiz; }
            set { _moncotiz = value; RaisePropertyChanged("MonCotiz"); }
        }
    }
    #endregion
}