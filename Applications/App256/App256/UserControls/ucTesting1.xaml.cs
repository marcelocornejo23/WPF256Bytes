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
    public partial class ucTesting1 : Wpf256.bcChildWindow
    {

        public ucTesting1()
        {
            DataContext = new App256.cmTesting1();
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            App256.cmTesting1 obj = (App256.cmTesting1)DataContext;
            obj.Testing = false;
            obj.Cuit = "33695415139";
            obj.Cae = "68359669907855";
            obj.TransNum = "454546878";
        }
        #endregion

        #region btnCuit
        private void btnCuit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App256.cmTesting1 obj = (App256.cmTesting1)DataContext;
                if (obj.Testing)
                {
                    WslAfipPCuit.ClientTest client = new WslAfipPCuit.ClientTest(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWaws"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrlTest"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePathTest"),
                        obj.Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCuit"),
                        Wpf256.bcApplication._UserLog);
                    MessageBox.Show(client.GetCuit(obj.Cuit));
                }
                else
                {
                    WslAfipPCuit.Client client = new WslAfipPCuit.Client(
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWaws"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePath"),
                        obj.Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCuit"),
                        Wpf256.bcApplication._UserLog);
                    MessageBox.Show(client.GetCuit(obj.Cuit));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnCae
        private void btnCae_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App256.cmTesting1 obj = (App256.cmTesting1)DataContext;
                //string Cuit = "23178498479";
                //string Fecha = "20180830";
                //string DocL = "A";
                //string Doc = "FC";
                //int DocPto = 2;
                //long DocNum = 12;
                //decimal Amount = (decimal)184.05;
                //string CuitCliente = "33695415139";

                string Cuit = "33695415139";
                string Fecha = "20181108";
                string DocL = "C";
                string Doc = "FC";
                int DocPto = 3;
                long DocNum = 301;
                decimal Amount = (decimal)5980.40;
                string CuitCliente = "30999003156";
                obj.Cae = "68459940777501";

                if (obj.Testing)
                {
                    WslAfipCdCae.ClientTest client = new WslAfipCdCae.ClientTest(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWscdc"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrlTest"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePathTest"),
                        obj.Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCuit"),
                        Wpf256.bcApplication._UserLog);
                    MessageBox.Show(client.GetCae(Cuit, Fecha, CuitCliente, DocL, Doc, DocPto, DocNum, Amount, obj.Cae));
                }
                else
                {
                    WslAfipCdCae.Client client = new WslAfipCdCae.Client(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWscdc"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrl"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePath"),
                        obj.Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCuit"),
                        Wpf256.bcApplication._UserLog);
                    MessageBox.Show(client.GetCae(Cuit, Fecha, CuitCliente, DocL, Doc, DocPto, DocNum, Amount, obj.Cae));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnFe
        private void btnFe_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                WslAfipFElect.enFacturas Facturas = new WslAfipFElect.enFacturas();
                Facturas.Cab.CbteTipo = 7;
                Facturas.Cab.CantReg = 1;
                Facturas.Cab.PtoVta = 3;

                WslAfipFElect.enFacturaTributos Trib = new WslAfipFElect.enFacturaTributos();

                WslAfipFElect.enFacturaIva Iva1 = new WslAfipFElect.enFacturaIva();
                Iva1.Id = 5;
                Iva1.BaseImp = (decimal)10.00;
                Iva1.Importe = (decimal)2.10;

                WslAfipFElect.enFacturaDet Det = new WslAfipFElect.enFacturaDet();
                Det.CbteFch = DateTime.Now;
                Det.FchVtoPago = DateTime.Parse("15/10/2018");
                Det.FchServDesde = DateTime.Parse("01/05/2018");
                Det.FchServHasta = DateTime.Parse("30/06/2018");
                Det.Concepto = 2;
                Det.DocTipo = 80;
                Det.DocNro = 33695415139;
                Det.CbteDesde = 1;
                Det.CbteHasta = 1;
                Det.ImpTotal = (decimal)12.10;
                Det.ImpTotConc = 0;
                Det.ImpNeto = (decimal)10.00;
                Det.ImpIVA = (decimal)2.10;
                Det.ImpTrib = 0;
                Det.ImpOpEx = 0;
                Det.MonId = "PES";
                Det.MonCotiz = (decimal)1;

                //Det.Tributos.Add(Trib);
                Det.Iva.Add(Iva1);
                Facturas.Det.Add(Det);

                //MessageBox.Show(client.GetCae(Facturas));

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnFeHomologacion
        private void btnFeHomologacion_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                WslAfipFElect.enFacturas Facturas = new WslAfipFElect.enFacturas();
                Facturas.Cab.CbteTipo = 1;
                Facturas.Cab.CantReg = 1;
                Facturas.Cab.PtoVta = 2;

                WslAfipFElect.enFacturaTributos Trib = new WslAfipFElect.enFacturaTributos();
                Trib.Id = 3;
                Trib.Desc = "Impuesto Municipal Matanza";
                Trib.BaseImp = 150;
                Trib.Alic = (decimal)5.2;
                Trib.Importe = (decimal)7.8;

                WslAfipFElect.enFacturaIva Iva1 = new WslAfipFElect.enFacturaIva();
                Iva1.Id = 5;
                Iva1.BaseImp = 100;
                Iva1.Importe = 21;

                WslAfipFElect.enFacturaIva Iva2 = new WslAfipFElect.enFacturaIva();
                Iva2.Id = 4;
                Iva2.BaseImp = 50;
                Iva2.Importe = (decimal)5.25;

                WslAfipFElect.enFacturaDet Det = new WslAfipFElect.enFacturaDet();
                Det.CbteFch = DateTime.Now;
                Det.FchVtoPago = DateTime.Now;
                Det.Concepto = 1;
                Det.DocTipo = 80;
                Det.DocNro = 33695415139;
                Det.CbteDesde = 1;
                Det.CbteHasta = 1;
                Det.ImpTotal = (decimal)184.05;
                Det.ImpTotConc = 0;
                Det.ImpNeto = (decimal)150;
                Det.ImpIVA = (decimal)26.25;
                Det.ImpTrib = (decimal)7.8;
                Det.ImpOpEx = 0;
                Det.MonId = "PES";
                Det.MonCotiz = (decimal)1;

                Det.Tributos.Add(Trib);
                Det.Iva.Add(Iva1);
                Det.Iva.Add(Iva2);
                Facturas.Det.Add(Det);

                //MessageBox.Show(client.GetCae(Facturas));

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnFePar
        private void btnFePar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                //WslAfipFElect.Client client = new WslAfipFElect.Client(
                //    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                //    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                //    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrl"),
                //    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePath"),
                //    System.Configuration.ConfigurationManager.AppSettings.Get("Cuit"),
                //    Wpf256.bcApplication._UserLog);


                //MessageBox.Show(client.UpdParameters());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnSNTweb
        private void btnSNTweb_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App256.cmTesting1 obj = (App256.cmTesting1)DataContext;
                long idTransaccion = Convert.ToInt64(obj.TransNum);
                WslSNT.Client client = new WslSNT.Client(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                MessageBox.Show(client.CancelTransac(idTransaccion));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region btnSNTser
        private void btnSNTser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App256.cmTesting1 obj = (App256.cmTesting1)DataContext;
                long idTransaccion = Convert.ToInt64(obj.TransNum);
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                MessageBox.Show(client.CancelTransac(idTransaccion));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
    }

    #region cmTesting1
    public class cmTesting1 : Edl256.cmBaseINPC
    {
        private bool _testing;
        private string _cuit;
        private string _cae;
        private string _transnum;

        public bool Testing
        {
            get { return _testing; }
            set { _testing = value; RaisePropertyChanged("Testing"); }
        }
        public string Cuit
        {
            get { return _cuit; }
            set { _cuit = value; RaisePropertyChanged("Cuit"); }
        }
        public string Cae
        {
            get { return _cae; }
            set { _cae = value; RaisePropertyChanged("Cae"); }
        }
        public string TransNum
        {
            get { return _transnum; }
            set { _transnum = value; RaisePropertyChanged("TransNum"); }
        }
    }
    #endregion
}