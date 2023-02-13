using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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

namespace AppDRO
{
    public partial class cnTempPTenderDoc : UserControl
    {
        private EdlDRO.Ventas.cmTender objDat;
        public cnTempPTenderDoc()
        {
            EdlDRO.Ventas.cmTender def = new EdlDRO.Ventas.cmTender();
            Edl256.InpcHelper.ResetProperties(def);
            this.DataContext = def;
            InitializeComponent();
            objDat = (EdlDRO.Ventas.cmTender)this.DataContext;
        }

        #region BtnSearch_Click
        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string TenderNum = objDat.TenderNum;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion
    }
}