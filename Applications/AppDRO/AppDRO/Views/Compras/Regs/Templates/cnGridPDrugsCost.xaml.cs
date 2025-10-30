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
    public partial class cnGridPDrugsCost : UserControl
    {
        public cnGridPDrugsCost()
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
                        EdlDRO.Compras.cmDocPur obj = (EdlDRO.Compras.cmDocPur)cnChild.DataContext;
                        obj.SuppSttID = obj.SuppSttID != 0 ? obj.SuppSttID : obj.SupplierID;
                        SuppSttID.DataContext = cnChild.DataContext;
                        SuppSttID.UpdList(obj.SuppSttID);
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
        private void btnProdsPur_Click(object sender, RoutedEventArgs e)
        {
            popProdsPur.Visibility = Visibility.Visible;
            foreach (Wpf256.ucPopEnt btn in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.ucPopEnt>(popProdsPur))
            {
                btn.Expand();
                break;
            }
        }
        private void btnProdsTen_Click(object sender, RoutedEventArgs e)
        {
            foreach (Wpf256.ucPopEnt btn in Wpf256.ControlsHelper.FindVisualChildren<Wpf256.ucPopEnt>(popProdsTen))
            {
                btn.Expand();
                break;
            }
        }
    }
}
