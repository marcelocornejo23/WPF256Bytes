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
    public partial class ucTesting3 : Wpf256.bcChildWindow
    {

        public ucTesting3()
        {
            DataContext = new App256.cmTesting3();
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            App256.cmTesting3 obj = (App256.cmTesting3)DataContext;
            obj.Testing = false;
            obj.CuitEmisor = "33695415139";
            obj.Cae = "68459940777501";
            obj.DocDate = DateTime.ParseExact("20181108", "yyyyMMdd", null);
            obj.DocL = "C";
            obj.Doc = "FC";
            obj.DocPto = 3;
            obj.DocNum = 301;
            obj.Importe = (decimal)5980.40;
            obj.CuitReceptor = "30999003156";
        }
        #endregion

        #region btnCae
        private void btnCae_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App256.cmTesting3 obj = (App256.cmTesting3)DataContext;
                if (obj.Testing)
                {
                    WslAfipCdCae.ClientTest client = new WslAfipCdCae.ClientTest(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWscdc"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrlTest"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePathTest"),
                        obj.Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCuit"),
                        Wpf256.bcApplication._UserLog);
                    MessageBox.Show(client.GetCae(obj.CuitEmisor, obj.Fecha, obj.CuitReceptor, obj.DocL, obj.Doc, obj.DocPto, obj.DocNum, obj.Importe, obj.Cae));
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
                    MessageBox.Show(client.GetCae(obj.CuitEmisor, obj.Fecha, obj.CuitReceptor, obj.DocL, obj.Doc, obj.DocPto, obj.DocNum, obj.Importe, obj.Cae));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
    }

    #region cmTesting3
    public class cmTesting3 : Edl256.cmBaseINPC
    {
        private bool _testing;
        private DateTime _docdate;
        private string _cuitemisor;
        private string _cuitreceptor;
        private string _cae;
        private string _docl;
        private string _doc;
        private int _docpto;
        private int _docnum;
        private decimal _importe;

        public bool Testing
        {
            get { return _testing; }
            set { _testing = value; RaisePropertyChanged("Testing"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set
            {
                _docdate = value;
                RaisePropertyChanged("DocDate");
                RaisePropertyChanged("Fecha");
            }
        }
        public string Fecha
        {
            get
            {
                string RetVal = "";
                RetVal = Wpf256.BaseHelper.DateToYYYYMMDD(DocDate);
                return RetVal;
            }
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
        public decimal Importe
        {
            get { return _importe; }
            set { _importe = value; RaisePropertyChanged("Importe"); }
        }
    }
    #endregion
}