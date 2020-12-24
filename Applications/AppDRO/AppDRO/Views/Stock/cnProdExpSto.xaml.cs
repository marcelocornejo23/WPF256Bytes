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

namespace AppDRO
{
    public partial class cnProdExpSto : UserControl
    {
        public cnProdExpSto()
        {
            InitializeComponent();
        }
        public void GetProdExpSto()
        {
            Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
            if (cnChild != null)
            {
                EdlDRO.cmDroDocs objDoc = (EdlDRO.cmDroDocs)cnChild.DataContext;
                Wpf256.CustomControls.bcDataGrid dgParent = Wpf256.ControlsHelper.FindParentbcDataGrid(this);
                EdlDRO.dgProdPreDetail obj = (EdlDRO.dgProdPreDetail)dgParent.Items[dgParent.SelectedIndex];
                BrlDRO.brProductsInf oBrl = new BrlDRO.brProductsInf();
                try
                {
                    oBrl.GetProdExpDisp(obj.ProdsSto, objDoc.StockID, obj.ProductID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                dtgProdsSto.ItemsSource = obj.ProdsSto;
                dtgProdsSto.Columns[0].Header = obj.ProdsSto[0].VtoDat0;
                dtgProdsSto.Columns[1].Header = obj.ProdsSto[0].VtoDat1;
                dtgProdsSto.Columns[2].Header = obj.ProdsSto[0].VtoDat2;
                dtgProdsSto.Columns[3].Header = obj.ProdsSto[0].VtoDat3;
                dtgProdsSto.Columns[4].Header = obj.ProdsSto[0].VtoDat4;
            }
        }

    }
}
