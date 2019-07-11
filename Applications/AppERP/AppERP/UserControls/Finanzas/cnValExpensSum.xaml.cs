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
    public partial class cnValExpensSum : Wpf256.ucDocExp
    {
        public cnValExpensSum()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                try
                {
                    EdlERP.Finanzas.cmDocBankStatements obj = (EdlERP.Finanzas.cmDocBankStatements)this.DataContext;
                    dtgDetail.ItemsSource = obj.ExpenSumm;
                }
                catch { }
            }
        }

        public override void Set(bool Expand, string Param1, string Param2)
        {
            base.Set(Expand, Param1, Param2);
            dtgDetail.Height = Expand ? Convert.ToInt32(Param2) : Convert.ToInt32(Param1);
        }

        #region dtgDetail_DataGridCellValue
        private void dtgDetail_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            //EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            //EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            //if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            //{
            //    obj.ItemsList();
            //}
            //if (par.IvaTasas.Count > 0)
            //{
            //    obj.IvaTaxID = par.IvaTaxIDSal;
            //    obj.Taxes = par.Taxes;
            //    int Item = 0;
            //    for (int i = 0; i < obj.Detail.Count; i++)
            //    {
            //        Item++;
            //        obj.Detail[i].Item = Item;
            //        if (par.IvaTasaID != 0)
            //        {
            //            if (obj.Detail[i].IvaTasaID == 0)
            //                obj.Detail[i].IvaTasaID = par.IvaTasaID;
            //            obj.Detail[i].IvaTasa = par.IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.Tasa).Single();
            //            obj.Detail[i].IvaTypeID = par.IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.IvaTypeID).Single();
            //            obj.Detail[i].IvaTasaName = par.IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.Name).Single();
            //        }
            //    }
            //}
        }
        #endregion

        #region dtgDetail_RowDelete
        private void dtgDetail_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            //EdlERP.Deudores.cmDocInvDes objDoc = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            //objDoc.Detail.RemoveAt(dtgParent.SelectedIndex);
            //objDoc.ItemsList();
        }
        #endregion
    }
}
