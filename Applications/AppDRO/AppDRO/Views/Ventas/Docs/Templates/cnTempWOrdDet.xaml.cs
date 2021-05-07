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
    public partial class cnTempWOrdDet : UserControl
    {
        private EdlDRO.Ventas.cmDocOrder objDoc;
        public cnTempWOrdDet()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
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
                        if (objDoc.Stages.Count != 8)
                        {
                            int count = objDoc.Stages.Count;
                            for (int i = 0; i < 8 - count; i++)
                            {
                                objDoc.Stages.Add(new Edl256.cmStage());
                            }
                        }
                        lblRegDate.Key = objDoc.Stages[0].strDate;
                        lblResDate.Key = objDoc.Stages[1].strDate;
                        lblPlaDate.Key = objDoc.Stages[2].strDate;
                        lblProDate.Key = objDoc.Stages[3].strDate;
                        lblPreDate.Key = objDoc.Stages[4].strDate;
                        lblFacDate.Key = objDoc.Stages[5].strDate;
                        lblDesDate.Key = objDoc.Stages[6].strDate;
                        lblEntDate.Key = objDoc.Stages[7].strDate;
                        lblRegHour.Key = objDoc.Stages[0].strHour;
                        lblResHour.Key = objDoc.Stages[1].strHour;
                        lblPlaHour.Key = objDoc.Stages[2].strHour;
                        lblProHour.Key = objDoc.Stages[3].strHour;
                        lblPreHour.Key = objDoc.Stages[4].strHour;
                        lblFacHour.Key = objDoc.Stages[5].strHour;
                        lblDesHour.Key = objDoc.Stages[6].strHour;
                        lblEntHour.Key = objDoc.Stages[7].strHour;
                        lblRegUser.Key = objDoc.Stages[0].UpdUser;
                        lblResUser.Key = objDoc.Stages[1].UpdUser;
                        lblPlaUser.Key = objDoc.Stages[2].UpdUser;
                        lblProUser.Key = objDoc.Stages[3].UpdUser;
                        lblPreUser.Key = objDoc.Stages[4].UpdUser;
                        lblFacUser.Key = objDoc.Stages[5].UpdUser;
                        lblDesUser.Key = objDoc.Stages[6].UpdUser;
                        lblEntUser.Key = objDoc.Stages[7].UpdUser;
                        lblRegUser.ToolTip = objDoc.Stages[0].UpdUser;
                        lblResUser.ToolTip = objDoc.Stages[1].UpdUser;
                        lblPlaUser.ToolTip = objDoc.Stages[2].UpdUser;
                        lblProUser.ToolTip = objDoc.Stages[3].UpdUser;
                        lblPreUser.ToolTip = objDoc.Stages[4].UpdUser;
                        lblFacUser.ToolTip = objDoc.Stages[5].UpdUser;
                        lblDesUser.ToolTip = objDoc.Stages[6].UpdUser;
                        lblEntUser.ToolTip = objDoc.Stages[7].UpdUser;
                    }
                }
            }
        }
    }
}
