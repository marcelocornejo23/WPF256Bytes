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
    public partial class cnGridSProdAlt : Wpf256.cnPopup
    {
        public cnGridSProdAlt()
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
                        EdlDRO.Ventas.cmDocSal objDoc = (EdlDRO.Ventas.cmDocSal)cnChild.DataContext;
                        EdlDRO.dgProdPreDetail obj = (EdlDRO.dgProdPreDetail)ucp.DataContext;
                        if (objDoc != null & obj != null)
                        {
                            if (obj.ProdAlt.Count == 0)
                            {
                                BrlDRO.Ventas.brProducts oBrl = new BrlDRO.Ventas.brProducts();
                                try
                                {
                                    oBrl.GetProductsAlt(obj.ProdAlt, objDoc.DocTyp, objDoc.DocID, objDoc.CustomerID, 
                                        objDoc.FacTypeID, objDoc.FacItemID, 
                                        objDoc.DesTyp, objDoc.DesID, obj.PBase, objDoc.PerUtiSug,
                                        obj.ProductID, objDoc.StockID, Wpf256.bcApplication._UserLog);
                                }
                                catch (Exception exCmd)
                                {
                                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                                }
                            }
                            dtgProdsAlt.ItemsSource = obj.ProdAlt;
                        }
                    }
                    catch { }
                }
            }
        }
        #endregion
    }
}
