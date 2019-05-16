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

namespace AppDBF
{
    public partial class ucClipper1 : Wpf256.bcChildWindow
    {

        public ucClipper1()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {

        }
        #endregion

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Daldbf.ClipperSQL oDal = new Daldbf.ClipperSQL();
            oDal.UpdData("C:\\BOSCHCLIP\\DBF\\", "ACFBOS", "[dbf].[uspUpdalfACF]");
        }
    }
}