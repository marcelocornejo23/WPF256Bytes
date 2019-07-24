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
            obj.Testing = false;
        }
        #endregion

        #region btnAfip
        private void btnAfip_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string RetVal = "";
                App256.cmTesting8 obj = (App256.cmTesting8)DataContext;
                if (obj.Testing)
                {
                    WslAfipFElect.ClientTest client = new WslAfipFElect.ClientTest(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsfe"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaa"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipWsaaUrlTest"),
                        System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCertificatePathTest"),
                        obj.Testing, System.Configuration.ConfigurationManager.AppSettings.Get("wsAfipCuit"),
                        Wpf256.bcApplication._UserLog);
                    RetVal = "NO ACTUALIZA LAS TABLAS EN MODO TESTING";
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
                    RetVal = client.UpdParameters();
                }
                MessageBox.Show(RetVal);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
    }

    #region cmTesting8
    public class cmTesting8 : Edl256.cmBaseINPC
    {
        private bool _testing;
        private string _cuit;

        public bool Testing
        {
            get { return _testing; }
            set { _testing = value; RaisePropertyChanged("Testing"); }
        }

    }
    #endregion
}