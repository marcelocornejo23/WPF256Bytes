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
    public partial class ucTesting00 : Wpf256.bcChildWindow
    {
        CAE.enEmisor Emisor;
        public ucTesting00()
        {
            DataContext = new CAE.enInvoice();
            Emisor = new CAE.enEmisor();
            InitializeComponent();
            Loaded += OnLoaded;
            RtbInputFile.Drop += RtbInputFile_Drop;
            RtbInputFile.PreviewDragOver += RtbInputFile_PreviewDragOver;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Emisor.Testing = false;
            Emisor.DocPto = 3;
            Emisor.Cuit = "33695415139";
            Emisor.IvaID = 4;
            Emisor.FCE = true;
            Emisor.CertificatePath = "C:\\256Bytes\\Certificates\\DrogueriaBosch\\DrogBosch.pfx";
            Emisor.CertificatePathTest = "C:\\256Bytes\\Certificates\\256BytesTesting\\256Bytes.pfx";
            Emisor.Cbu = "3300004410040004121063";
            Emisor.CbuAlias = "GRUPO.BOSCH.BSF";
            CAE.enInvoice obj = (CAE.enInvoice)DataContext;
            obj.DocLet = "C";
            obj.Doc = "NC";
            obj.DocPto = 3;
            obj.FCE = true;
            obj.DocDate = DateTime.Now;
            obj.ExpDate = DateTime.Now;
            obj.AsocCbteTipo = 211;
            obj.AsocDoc = "FC";
            obj.AsocDocPto = 3;

            //obj.Cuit = 30546057328;
            //obj.Amount = (decimal)243637.68;
            //obj.AsocDocNum = 24;
            //obj.AsocCbteFch = DateTime.ParseExact("20191126", "yyyyMMdd", null);

            obj.Cuit = 30546022524;
            obj.Amount = (decimal)292266.80;
            obj.AsocDocNum = 111;
            obj.AsocCbteFch = DateTime.ParseExact("20200318", "yyyyMMdd", null);
        }
        #endregion

        #region btnCae
        private void btnCae_Click(object sender, RoutedEventArgs e)
        {
            string Msg = "";
            try
            {
                CAE.enInvoice obj = (CAE.enInvoice)DataContext;
                obj.Cae = "";
                obj.CaeVto = DateTime.ParseExact("20010101", "yyyyMMdd", null);
                obj.DocNum = 0;


                AfipCAE client = new AfipCAE();
                WslAfipFElect.enRespuestaCAE RetVal = client.GetCAE(Emisor, obj);

                if (RetVal.Autorizado)
                {
                    obj.Cae = RetVal.CAE;
                    obj.CaeVto = Bdl256.fnHelper.ConvertToYYYYMMDDDateTime(RetVal.CAEVto);
                    obj.DocNum = RetVal.CbteNro;
                    obj.CbteTipo = RetVal.CbteTipo;
                    Msg = "CAE: " + obj.Cae + Environment.NewLine +
                        "CAEVTO: " + RetVal.CAEVto + Environment.NewLine +
                        "CBTENRO: " + Bdl256.fnHelper.StrZero(obj.DocNum, 8) + Environment.NewLine +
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

        private void RtbInputFile_PreviewDragOver(object sender, DragEventArgs e)
        {
            e.Handled = true;
        }

        private void RtbInputFile_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // Note that you can have more than one file.
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                var file = files[0];
                //HandleFile(file);
            }
            if (e.Data.GetDataPresent("FileGroupDescriptorW")) // Outlook
            {
                var oOutLookObj = new Wpf256.Helpers.OutlookDataObject(e.Data);
                string[] StrFiles = (string[])oOutLookObj.GetData("FileGroupDescriptorW");
                MemoryStream[] contentStream = (MemoryStream[])oOutLookObj.GetData("FileContents");
                // Do intended work...
            }
        }

        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            Uri uri = new Uri(addressTextBox.Text, UriKind.Absolute);
            myBrowser.Source = uri;
        }
    }
}