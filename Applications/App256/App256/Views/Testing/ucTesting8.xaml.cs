using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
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
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Win32.TaskScheduler;
using QRCoder;
using WslSNT.ServiceReference;
namespace App256
{
    public partial class ucTesting8 : Wpf256.bcChildWindow
    {

        public ucTesting8()
        {
            DataContext = new App256.cmTesting8();
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            App256.cmTesting8 obj = (App256.cmTesting8)DataContext;
            cmQRBarCodeAfip oQR = new cmQRBarCodeAfip()
            {
                DocDate = DateTime.Now,
                CuitEmisor = "23178498479",
                DocPto = 3,
                CbteTipo = 6,
                DocNum = 58,
                Amount = (decimal)3596.36,
                CuitReceptor = "33695415139",
                Cae = "70417054367476"
            };
            obj.QRText = oQR.QRText;
        }
        #endregion

        #region btnQR
        private void btnQR_Click(object sender, RoutedEventArgs e)
        {
            App256.cmTesting8 obj = (App256.cmTesting8)DataContext;
            try
            {
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrData = qrGenerator.CreateQrCode(obj.QRText, QRCodeGenerator.ECCLevel.H);
                QRCode qrCode = new QRCode(qrData);
                Bitmap qrBitmap = qrCode.GetGraphic(8, System.Drawing.Color.Black, System.Drawing.Color.White, false);
                QRImage.Source = imageSourceForImageControl(qrBitmap);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        public ImageSource imageSourceForImageControl(Bitmap bitmap)
        {
            using (MemoryStream memory = new MemoryStream())
            {
                bitmap.Save(memory, System.Drawing.Imaging.ImageFormat.Bmp);
                memory.Position = 0;
                BitmapImage bitmapimage = new BitmapImage();
                bitmapimage.BeginInit();
                bitmapimage.StreamSource = memory;
                bitmapimage.CacheOption = BitmapCacheOption.OnLoad;
                bitmapimage.EndInit();

                return bitmapimage;
            }
        }
    }

    #region cmTesting8
    public class cmTesting8 : Edl256.cmBaseINPC
    {
        private string _qrtext;

        public string QRText
        {
            get { return _qrtext; }
            set { _qrtext = value; RaisePropertyChanged("QRText"); }
        }

    }
    #endregion

    #region cmQRBarCodeAfip
    public class cmQRBarCodeAfip : Edl256.cmBaseINPC
    {
        #region Fields
        private string _version = "1";
        private DateTime _docdate;
        private string _cuitemisor;
        private int _docpto;
        private int _docnum;
        private int _cbtetipo;
        private decimal _amount;
        private string _currency = "PES";
        private decimal _quotation = 1;
        private string _doctype = "80";
        private string _cuitreceptor;
        private string _tipocodaut = "E";
        private string _cae;
        #endregion

        #region Properties
        public string Version
        {
            get { return _version; }
            set { _version = value; RaisePropertyChanged("Version"); }
        }
        public DateTime DocDate
        {
            get { return _docdate; }
            set { _docdate = value; RaisePropertyChanged("DocDate"); }
        }
        public string CuitEmisor
        {
            get { return _cuitemisor; }
            set { _cuitemisor = value; RaisePropertyChanged("CuitEmisor"); }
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
        public decimal Amount
        {
            get { return _amount; }
            set { _amount = value; RaisePropertyChanged("Amount"); }
        }
        public string Currency
        {
            get { return _currency; }
            set { _currency = value; RaisePropertyChanged("Currency"); }
        }
        public decimal Quotation
        {
            get { return _quotation; }
            set { _quotation = value; RaisePropertyChanged("Quotation"); }
        }
        public string DocType
        {
            get { return _doctype; }
            set { _doctype = value; RaisePropertyChanged("DocType"); }
        }
        public string CuitReceptor
        {
            get { return _cuitreceptor; }
            set { _cuitreceptor = value; RaisePropertyChanged("CuitReceptor"); }
        }
        public string TipoCodAut
        {
            get { return _tipocodaut; }
            set { _tipocodaut = value; RaisePropertyChanged("TipoCodAut"); }
        }
        public string Cae
        {
            get { return _cae; }
            set
            {
                _cae = value; RaisePropertyChanged("Cae");
                RaisePropertyChanged("QRAfipText");
            }
        }
        #endregion

        #region QRText
        public string QRText
        {
            get
            {
                string RetVal = "";
                string URL = "https://www.afip.gob.ar/fe/qr/?p=";
                string JSonText = "{" +
                    "\"ver\":" + Version.ToString().Trim() + "," +
                    "\"fecha\":\"" + Edl256.Helper.DateToYYYY_MM_DD(DocDate).Replace("/","-") + "\"," +
                    "\"cuit\":" + CuitEmisor.ToString().Trim() + "," +
                    "\"ptoVta\":" + DocPto.ToString().Trim() + "," +
                    "\"tipoCmp\":" + CbteTipo.ToString().Trim() + "," +
                    "\"nroCmp\":" + DocNum.ToString().Trim() + "," +
                    "\"importe\":" + Amount.ToString().Trim().Replace(",",".") + "," +
                    "\"moneda\":\"" + Currency.ToString().Trim() + "\"," +
                    "\"ctz\":" + DocPto.ToString().Trim() + "," +
                    "\"tipoDocRec\":" + DocType.ToString().Trim() + "," +
                    "\"nroDocRec\":" + CuitReceptor.ToString().Trim() + "," +
                    "\"tipoCodAut\":\"" + TipoCodAut.ToString().Trim() + "\"," +
                    "\"codAut\":" + Cae.ToString().Trim() + "," +
                    "}";
                string Base64Text = Edl256.Helper.Base64Encode(JSonText);
                RetVal = URL + Base64Text;
                return RetVal;
            }
        }
        #endregion
    }
    #endregion
}