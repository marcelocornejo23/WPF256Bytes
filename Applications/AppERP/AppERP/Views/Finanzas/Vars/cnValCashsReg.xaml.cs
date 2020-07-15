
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
    public partial class cnValCashsReg : Wpf256.ucDocExp
    {
        public cnValCashsReg()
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
                    dtgDetail.ItemsSource = obj.CashsBook;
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
            EdlERP.Finanzas.cmDocFincBase obj = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
            obj.CashsBookRaise();
        }
        #endregion

        #region MouseRightButtonDown
        private void DtgDetail_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (!dtgDetail.IsReadOnly)
            {
                EdlERP.Finanzas.cmDocFincBase objDoc = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
                if (objDoc.DocTyp == "RE" || objDoc.DocTyp == "OP")
                {
                    EdlERP.Finanzas.cmDocFincBInv obj = (EdlERP.Finanzas.cmDocFincBInv)this.DataContext;
                    foreach (EdlERP.Finanzas.dgCashsBook item in obj.CashsBook)
                    {
                        if (item.CashID == 0)
                        {
                            item.Amount = obj.AmountDif * -1;
                            obj.CashsBookRaise();
                            break;
                        }
                    }
                }
            }
        }
        #endregion
    }
}
