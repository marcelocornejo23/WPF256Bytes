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
        private string DbfPath = "C:\\BOSCHCLIP\\DBF\\";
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

        private void BtnACF_Click(object sender, RoutedEventArgs e)
        {
            ClipperToSql("ACFBOS", "[dbf].[uspUpdalfAcfBOS]");
            ClipperToSql("LABBOS", "[dbf].[uspUpdalfLABBOS]");
            ClipperToSql("MONBOS", "[dbf].[uspUpdalfMONBOS]");
        }
        private void BtnCTP_Click(object sender, RoutedEventArgs e)
        {
            ClipperToSql("CTPBOS", "[dbf].[uspUpdproCtpBOS]");
        }

        private void ClipperToSql(string DbfName, string SpName)
        {
            try
            {
                DalDBF.ClipperSQL oDal = new DalDBF.ClipperSQL();
                int Rows = oDal.UpdData(DbfPath, DbfName, SpName, Wpf256.bcApplication._UserLog);
                Wpf256.CustomControls.TaskDialog.Show("ACTUALIZACION CLIPPER A SQL", "SE OBTUVIERON " + Rows.ToString().Trim() + " REGISTROS DESDE " + DbfName);
            }
            catch (Exception ex)
            {
                Wpf256.CustomControls.TaskDialog.ShowException(ex);
            }
        }
    }
}