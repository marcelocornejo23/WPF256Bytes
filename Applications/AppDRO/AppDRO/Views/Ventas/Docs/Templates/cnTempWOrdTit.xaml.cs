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
    public partial class cnTempWOrdTit : UserControl
    {
        private EdlDRO.Ventas.cmDocOrder objDoc;
        public cnTempWOrdTit()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            Set();
        }

        public void Set()
        {
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            Wpf256.ucPopup ucp = Wpf256.ControlsHelper.FindParentucPopup(this);
            if (ucp != null)
            {
                if (ucp._oEntContext != null || ucParent != null)
                {
                    if (ucp._oEntContext != null)
                        objDoc = (EdlDRO.Ventas.cmDocOrder)ucp._oEntContext;
                    else
                        objDoc = (EdlDRO.Ventas.cmDocOrder)ucParent._oEntContext;
                    if (objDoc != null)
                    {
                        if (objDoc.Stages.Count == 0)
                        {
                            for (int i = 0; i < 8; i++)
                            {
                                objDoc.Stages.Add(new Edl256.cmStage());
                            }
                        }
                        lblReg.SetLblForeground(Brushes.White);
                        //lblReg.SetLblForeground(objDoc.Stages[0].UpdUser == "" ? Brushes.Black : Wpf256.bcApplication.ReportHeaderForeground);
                        lblReg.SetLblBackground(objDoc.Stages[0].UpdUser == "" ? Brushes.White : Wpf256.bcApplication.ReportHeaderBackground);
                        lblRes.SetLblForeground(objDoc.Stages[1].UpdUser == "" ? Brushes.Black : Wpf256.bcApplication.ReportHeaderForeground);
                        lblRes.SetLblBackground(objDoc.Stages[1].UpdUser == "" ? Brushes.White : Wpf256.bcApplication.ReportHeaderBackground);
                        lblPla.SetLblForeground(objDoc.Stages[2].UpdUser == "" ? Brushes.Black : Wpf256.bcApplication.ReportHeaderForeground);
                        lblPla.SetLblBackground(objDoc.Stages[2].UpdUser == "" ? Brushes.White : Wpf256.bcApplication.ReportHeaderBackground);
                        lblPro.SetLblForeground(objDoc.Stages[3].UpdUser == "" ? Brushes.Black : Wpf256.bcApplication.ReportHeaderForeground);
                        lblPro.SetLblBackground(objDoc.Stages[3].UpdUser == "" ? Brushes.White : Wpf256.bcApplication.ReportHeaderBackground);
                        lblPre.SetLblForeground(objDoc.Stages[4].UpdUser == "" ? Brushes.Black : Wpf256.bcApplication.ReportHeaderForeground);
                        lblPre.SetLblBackground(objDoc.Stages[4].UpdUser == "" ? Brushes.White : Wpf256.bcApplication.ReportHeaderBackground);
                        lblFac.SetLblForeground(objDoc.Stages[5].UpdUser == "" ? Brushes.Black : Wpf256.bcApplication.ReportHeaderForeground);
                        lblFac.SetLblBackground(objDoc.Stages[5].UpdUser == "" ? Brushes.White : Wpf256.bcApplication.ReportHeaderBackground);
                        lblDes.SetLblForeground(objDoc.Stages[6].UpdUser == "" ? Brushes.Black : Wpf256.bcApplication.ReportHeaderForeground);
                        lblDes.SetLblBackground(objDoc.Stages[6].UpdUser == "" ? Brushes.White : Wpf256.bcApplication.ReportHeaderBackground);
                        lblEnt.SetLblForeground(objDoc.Stages[7].UpdUser == "" ? Brushes.Black : Wpf256.bcApplication.ReportHeaderForeground);
                        lblEnt.SetLblBackground(objDoc.Stages[7].UpdUser == "" ? Brushes.White : Wpf256.bcApplication.ReportHeaderBackground);
                    }
                }
            }
        }
    }
}
