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
    public partial class cnTempSTenderPro : UserControl
    {
        public cnTempSTenderPro(Edl256.cmBaseINPC oEntContext)
        {
            DataContext = oEntContext;
            Loaded += OnLoaded;
            InitializeComponent();
        }

        #region Loaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Wpf256.bcEditWindow Win = Window.GetWindow(this) as Wpf256.bcEditWindow;
            if (Win != null)
            {
                try
                {
                    Wpf256.Forms.Action FormAction = Win.oINPC.FormAction;
                    EdlDRO.Ventas.cmDocTender objDoc = (EdlDRO.Ventas.cmDocTender)Win.oINPC.DataContext;
                    bool ctrlsEnabled = FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
                    foreach (Wpf256.CustomControls.ccLblBase ctrl in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
                    {
                        bool ctrlEnabled= ctrlsEnabled;
                        if (ctrlsEnabled)
                        {
                            switch (ctrl.Name)
                            {
                                case "UnitPrice":
                                case "UnidPrice":
                                    ctrlEnabled = objDoc.EnabledPBase ? true : false;
                                    break;
                                case "PDisc1":
                                case "PDisc2":
                                    ctrlEnabled = objDoc.EnabledPCost ? true : false;
                                    break;
                                case "UnitPCost":
                                case "UnidPCost":
                                    ctrlEnabled = objDoc.EnabledPCost ? true : false;
                                    break;
                                case "Disc1":
                                    ctrlEnabled = objDoc.EnabledDisc1 ? true : false;
                                    break;
                                case "Disc2":
                                    ctrlEnabled = objDoc.EnabledDisc2 ? true : false;
                                    break;
                                case "PUtil":
                                    ctrlEnabled = objDoc.EnabledPUtil ? true : false;
                                    break;
                                case "Price":
                                case "PriceUnid":
                                    ctrlEnabled = objDoc.EnabledPrice ? true : false;
                                    break;
                            }
                        }
                        ctrl.IsEnabled = !ctrl.cntIsEnabled? false: ctrlEnabled;
                        ctrl.SetLblForeground(ctrl.IsEnabled ? Brushes.Red : Brushes.Black);
                    }
                }
                catch { }
            }
        }
        #endregion
    }
}
