using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
using WslSNT.ServiceReference;

namespace App256
{
    public partial class ucTesting9 : Wpf256.bcChildWindow
    {
        private App256.cmTesting9 obj;
        public ucTesting9()
        {
            DataContext = new App256.cmTesting9();
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            obj = (App256.cmTesting9)DataContext;
            obj.TransNum = 454546878;
        }
        #endregion

        #region btnSNTser
        private void btnSNTser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                long idTransaccion = Convert.ToInt64(obj.TransNum);
                WslSNT.Service client = new WslSNT.Service(
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUrl"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTwsPass"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTUser"),
                    System.Configuration.ConfigurationManager.AppSettings.Get("wsSNTPass"));
                sendCancelacTransaccResponse response =client.SendCancelacTransacc(obj.TransNum);
                string MSG = "";
                MSG= response.@return.errores!=null? response.@return.errores[0]._d_error.ToString():"OK "+ response.@return.codigoTransaccion.ToString();
                MessageBox.Show(MSG);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        #endregion
    }

    #region cmTesting9
    public class cmTesting9 : Edl256.cmBaseINPC
    {
        private long _transnum;

        public long TransNum
        {
            get { return _transnum; }
            set { _transnum = value; RaisePropertyChanged("TransNum"); }
        }
    }
    #endregion
}

