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
    public partial class ucTesting2 : Wpf256.bcChildWindow
    {

        public ucTesting2()
        {
            DataContext = new App256.cmTesting2();
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            App256.cmTesting2 obj = (App256.cmTesting2)DataContext;
            obj.Testing = false;
            obj.Cuit = "33695415139";
        }
        #endregion

        #region btnCuit
        private void btnCuit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                App256.cmTesting2 obj = (App256.cmTesting2)DataContext;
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
    }

    #region cmTesting2
    public class cmTesting2 : Edl256.cmBaseINPC
    {
        private bool _testing;
        private string _cuit;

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
    }
    #endregion
}