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
            obj.Testing = true;
            obj.TransNum = "454546878";
        }
        #endregion

    }

    #region cmTesting5
    public class cmTesting5 : Edl256.cmBaseINPC
    {
        private bool _testing;
        private string _transnum;

        public bool Testing
        {
            get { return _testing; }
            set { _testing = value; RaisePropertyChanged("Testing"); }
        }
        public string TransNum
        {
            get { return _transnum; }
            set { _transnum = value; RaisePropertyChanged("TransNum"); }
        }
    }
    #endregion
}