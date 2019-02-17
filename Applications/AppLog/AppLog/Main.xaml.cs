using System;
using System.Collections.Generic;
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

namespace AppLog
{
    public partial class Main : Wpf256.bcLogonWindow
    {
        System.ComponentModel.BackgroundWorker SetResources = new System.ComponentModel.BackgroundWorker();
        public Main()
        {
            DataContext = new enResources();
            Loaded += OnLoaded;
            InitializeComponent();
            SetResources.DoWork += new System.ComponentModel.DoWorkEventHandler(SetResources_DoWork);
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            SetResources.RunWorkerAsync(this);
        }

        private void BtnContinue_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        #region SetResources_DoWork
        private void SetResources_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            var win = (Wpf256.bcLogonWindow)e.Argument;
            this.Dispatcher.Invoke(() =>
            {
                NetworkResources.GetResources(win);
            });
        }
        #endregion
    }
}
