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
using WslSNT.ServiceReference;

namespace App256
{
    public partial class ucTesting5 : Wpf256.bcChildWindow
    {

        public ucTesting5()
        {
            DataContext = new App256.cmTesting5();
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            App256.cmTesting5 obj = (App256.cmTesting5)DataContext;
        }
        #endregion

        #region btnSNT13
        private void btnSNT13_Click(object sender, RoutedEventArgs e)
        {
            App256.cmTesting5 obj = (App256.cmTesting5)DataContext;
            pgbProcess13.Begin(20);
            try
            {
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                pgbProcess13.Update(10);
                getCatalogoElectronicoByGTINResponse response = client.GetCatalogoElectronicoByGTIN(obj.CUIT13, obj.GTIN13,
                    obj.Descripcion13, obj.idMonodroga13, obj.Pagina13, obj.Renglones13);
                pgbProcess13.End();
                if (response.@return.errores != null)
                {
                    Wpf256.CustomControls.TaskDialog.Show("FALLO LA CONEXION AL SNT",
                        response.@return.errores[0]._d_error.ToString(), Wpf256.CustomControls.TaskDialogIcon.Error);
                }
                else
                {
                    string Msg = "NO SE OBTUVIERON DATOS";
                    if (response.@return.list != null)
                    {
                        string XmlCollection = Brl256.brHelper.SerializeObjectToXML(response.@return.list);
                        Msg = "REGISTROS OBTENIDOS: " + response.@return.list.Count().ToString() +
                            Environment.NewLine + Environment.NewLine + XmlCollection;
                    }

                    Wpf256.CustomControls.TaskDialog.Show("LA CONEXION AL SNT FUE EXITOSA", Msg,
                        Wpf256.CustomControls.TaskDialogIcon.Information);
                }
            }
            catch (Exception ex)
            {
                pgbProcess13.End();
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
        #endregion

    }

    #region cmTesting5
    public class cmTesting5 : Edl256.cmBaseINPC
    {
        #region 13
        private string _cuit13 = "";
        private string _gtin13 = "";
        private string _descripcion13 = "";
        private string _idmonodroga13 = "";
        private long _pagina13 = 1;
        private long _renglones13 = 100;
        public string CUIT13
        {
            get { return _cuit13; }
            set { _cuit13 = value; RaisePropertyChanged("CUIT13"); }
        }
        public string GTIN13
        {
            get { return _gtin13; }
            set { _gtin13 = value; RaisePropertyChanged("GTIN13"); }
        }
        public string Descripcion13
        {
            get { return _descripcion13; }
            set { _descripcion13 = value; RaisePropertyChanged("Descripcion13"); }
        }
        public string idMonodroga13
        {
            get { return _idmonodroga13; }
            set { _idmonodroga13 = value; RaisePropertyChanged("idMonodroga13"); }
        }
        public long Pagina13
        {
            get { return _pagina13; }
            set { _pagina13 = value; RaisePropertyChanged("Pagina13"); }
        }
        public long Renglones13
        {
            get { return _renglones13; }
            set { _renglones13 = value; RaisePropertyChanged("Renglones13"); }
        }
        #endregion
    }
    #endregion
}