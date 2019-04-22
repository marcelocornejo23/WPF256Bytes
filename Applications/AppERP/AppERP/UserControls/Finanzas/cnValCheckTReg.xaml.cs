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
    public partial class cnValCheckTReg : Wpf256.ucDocExp
    {
        public cnValCheckTReg()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                EdlERP.Finanzas.cmDocFincBase obj = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
                dtgDetail.ItemsSource = obj.ChecTBook;
                dtgDetail.CanUserAddRows = obj.DocTyp == "DP" ? false : true;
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

        #region dtgDetail_RowDelete
        private void dtgDetail_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocFincBase obj = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
            obj.ChecTBook.RemoveAt(dtgDetail.SelectedIndex);
            obj.ItemsList();
        }
        #endregion

        #region Cbo_RaiseValueChanged
        private void Cbo_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (this.DataContext != null)
            {
                EdlERP.Finanzas.cmDocFincBase objDoc = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
                if (objDoc.ChecTBook.Count > 0) objDoc.ChecTBook[objDoc.ChecTBook.Count - 1].Own = objDoc.OwnChecks;
            }
        }
        #endregion
    }
}
