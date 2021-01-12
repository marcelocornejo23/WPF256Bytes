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
    public partial class cnGridSProducts : UserControl
    {
        public cnGridSProducts()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Wpf256.cnChildForm cnChild = Wpf256.ControlsHelper.FindParentcnChildForm(this);
                if (cnChild != null)
                {
                    if (dkpEditDetail.Visibility == Visibility.Visible)
                    {
                        EdlDRO.Ventas.cmDocSal obj = (EdlDRO.Ventas.cmDocSal)cnChild.DataContext;
                        obj.CustSttID = obj.CustSttID != 0 ? obj.CustSttID : obj.CustomerID;
                        CustSttID.DataContext = cnChild.DataContext;
                        CustSttID.UpdList(obj.CustSttID);
                        foreach (cnProductSto cnp in Wpf256.ControlsHelper.FindVisualChildren<cnProductSto>(this))
                        {
                            cnp.GetProductSto();
                            break;
                        }
                    }
                }
            }
            catch { }
        }

        private void btnProdsStt_Click(object sender, RoutedEventArgs e)
        {
            foreach (Wpf256.ucPopEnt btn in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.ucPopEnt>(popProdsStt))
            {
                btn.Expand();
                break;
            }
        }
        private void btnProdsAlt_Click(object sender, RoutedEventArgs e)
        {
            popProdsAlt.Visibility = Visibility.Visible;
            foreach (Wpf256.ucPopEnt btn in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.ucPopEnt>(popProdsAlt))
            {
                btn.Expand();
                break;
            }
        }
    }
}
