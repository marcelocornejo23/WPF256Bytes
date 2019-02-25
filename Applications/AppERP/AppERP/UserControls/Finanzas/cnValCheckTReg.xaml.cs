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

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                EdlERP.Finanzas.cmDocFincBase obj = (EdlERP.Finanzas.cmDocFincBase)ucp.DataContext;
                if (obj != null)
                {
                    this.DataContext = obj;
                    dtgDetail.ItemsSource = obj.ChecTBook;
                    //if (obj.EntriesDetail != null)
                    //{
                    //    double HeaderHeight = 0;
                    //    var headersPresenter = Wpf256.ControlsHelper.FindVisualChild<DataGridColumnHeadersPresenter>(dtgEntriesDetail);
                    //    if (headersPresenter != null) HeaderHeight = headersPresenter.ActualHeight;
                    //    if (obj.EntriesDetail.Count > 0)
                    //    {
                    //        DataGridRow row = Wpf256.DataGridHelper.GetRow(dtgEntriesDetail, 0);
                    //        if (row != null) dtgEntriesDetail.Height = ((obj.EntriesDetail.Count - 1) * row.ActualHeight) + (HeaderHeight * 2);
                    //    }
                    //}
                }
            }
            //if (this.DataContext != null)
            //{
            //    EdlERP.Finanzas.cmDocFincBase obj = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
            //    dtgDetail.CanUserAddRows = false;
            //    dtgDetail.ItemsSource = obj.ChecTBook;
            //    dtgDetail.CanUserAddRows = true;
            //}
        }

        public override void SetDataContext()
        {
            base.SetDataContext();
        }
        public override void Set(bool Expand, string Param1, string Param2)
        {
            base.Set(Expand, Param1, Param2);
            dtgDetail.Height = Expand ? Convert.ToInt32(Param2) : Convert.ToInt32(Param1);
        }

        #region dtgDetail_RowDelete
        private void dtgDetail_DataGridRowDelete(object sender, RoutedEventArgs e)
        {
            EdlERP.Finanzas.cmDocFincBase obj = (EdlERP.Finanzas.cmDocFincBase)this.DataContext;
            obj.ChecTBook.RemoveAt(dtgDetail.SelectedIndex);
            obj.ItemsList();
        }
        #endregion
    }
}
