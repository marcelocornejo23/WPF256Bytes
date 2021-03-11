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
    public partial class cnValTaxesTReg : Wpf256.ucDocExp
    {
        public cnValTaxesTReg()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                try
                {
                    EdlERP.Finanzas.cmDocFincBase obj = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
                    dtgDetail.ItemsSource = obj.TaxesBook;
                }
                catch { }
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

        #region dtgDetail_DataGridCellValue
        private void dtgDetail_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            EdlERP.Acreedores.cmDocPayments obj = (EdlERP.Acreedores.cmDocPayments)this.DataContext;
            if ((bool)obj.RetManual)
            {
                foreach (EdlERP.Finanzas.dgTaxesBook item in obj.TaxesBook.Where(x => x.TaxTypeID == obj.TaxTypeIngBID))
                {
                    foreach (EdlERP.cmRetPasIngBrutos iter in obj.RetIngBrutos)
                    {
                        if (item.TaxID == iter.TaxID)
                        {
                            iter.AmountRet = item.AmountTax;
                            break;
                        }
                    }
                }
                foreach (EdlERP.Finanzas.dgTaxesBook item in obj.TaxesBook.Where(x => x.TaxTypeID == obj.TaxTypeGciaID))
                {
                    foreach (EdlERP.cmRetPasGanancias iter in obj.RetGanancias)
                    {
                        if (item.TaxTypeID == obj.TaxTypeGciaID)
                        {
                            iter.AmountRet = item.AmountTax;
                            break;
                        }
                    }
                }
            }
            obj.TaxesBookRaise();
        }
        #endregion
    }
}
