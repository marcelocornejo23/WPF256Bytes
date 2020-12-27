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
    public partial class cnProductExp : UserControl
    {
        public cnProductExp()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(ucp.ucParent);
                if (cnChild != null)
                {
                    try
                    {
                        EdlDRO.cmDroDocs objDoc = (EdlDRO.cmDroDocs)cnChild.DataContext;
                        EdlDRO.dgProdInfDetail obj = (EdlDRO.dgProdInfDetail)ucp.DataContext;
                        if (objDoc != null & obj != null)
                        {
                            if (obj.ProdExp.Count == 0)
                            {
                                BrlDRO.brProductsInf oBrl = new BrlDRO.brProductsInf();
                                try
                                {
                                    oBrl.GetProductsExp(obj.ProdExp, objDoc.StockID, obj.ProductID, Wpf256.bcApplication._UserLog);
                                }
                                catch (Exception exCmd)
                                {
                                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                                }
                            }
                            double height = 120;
                            if (obj.ProdExp.Count + 1 > 5) height = (obj.ProdExp.Count + 1) * 20;
                            dtgProductExp.Height = height;
                            dtgProductExp.ItemsSource = obj.ProdExp;
                        }
                    }
                    catch { }
                }
            }
        }
        #endregion
    }
}
