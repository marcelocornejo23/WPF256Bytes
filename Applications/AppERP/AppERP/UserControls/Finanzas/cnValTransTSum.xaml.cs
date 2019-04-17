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

namespace AppERP
{
    public partial class cnValTransTSum : Wpf256.ucDocExp
    {
        public cnValTransTSum()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)this.DataContext;
                dtgDetail.ItemsSource = obj.TranTSumm;
            }
        }
        #endregion

        #region Set
        public override void Set(bool Expand, string Param1, string Param2)
        {
            base.Set(Expand, Param1, Param2);
            dtgDetail.Height = Expand ? Convert.ToInt32(Param2) : Convert.ToInt32(Param1);
        }
        #endregion

        private void DtgDetail_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocBankStatements objDoc = (EdlERP.Finanzas.cmDocBankStatements)this.DataContext;
            EdlERP.Finanzas.dgTranTSumm obj = (EdlERP.Finanzas.dgTranTSumm)dtgDetail.Items[dtgDetail.SelectedIndex];
            if(String.IsNullOrEmpty(obj.BankName))
            {
                obj.BankName = "c" + objDoc.BankName;
            }
        }

        private void DtgDetail_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            //EdlERP.Finanzas.cmDocBankStatements objDoc = (EdlERP.Finanzas.cmDocBankStatements)this.DataContext;
            //EdlERP.Finanzas.dgTranTSumm obj = (EdlERP.Finanzas.dgTranTSumm)dtgDetail.Items[dtgDetail.SelectedIndex];
            //if (String.IsNullOrEmpty(obj.BankName))
            //{
            //    obj.BankName = "a"+objDoc.BankName;
            //}
        }

        private void DtgDetail_DataGridColumEdit(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocBankStatements objDoc = (EdlERP.Finanzas.cmDocBankStatements)this.DataContext;
            EdlERP.Finanzas.dgTranTSumm obj = (EdlERP.Finanzas.dgTranTSumm)dtgDetail.Items[dtgDetail.SelectedIndex];
            if (String.IsNullOrEmpty(obj.BankName))
            {
                obj.BankName = "b" + objDoc.BankName;
            }
        }
    }
}
