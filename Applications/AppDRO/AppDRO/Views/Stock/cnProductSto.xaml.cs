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
    public partial class cnProductSto : UserControl
    {
        public cnProductSto()
        {
            InitializeComponent();
        }
        public void GetProductSto()
        {
            Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
            if (cnChild != null)
            {
                EdlDRO.cmDroDocs objDoc = (EdlDRO.cmDroDocs)cnChild.DataContext;
                Wpf256.CustomControls.bcDataGrid dgParent = Wpf256.ControlsHelper.FindParentbcDataGrid(this);
                EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)dgParent.Items[dgParent.SelectedIndex];
                BrlDRO.brProductsInf oBrl = new BrlDRO.brProductsInf();
                try
                {
                    oBrl.GetProductsSto(obj.ProdSto, objDoc.StockID, obj.ProductID, Wpf256.bcApplication._UserLog);
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
                dtgProductSto.ItemsSource = obj.ProdSto;
            }
        }
    }
}
