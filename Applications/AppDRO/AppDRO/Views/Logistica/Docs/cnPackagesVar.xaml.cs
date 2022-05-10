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
    public partial class cnPackagesVar : UserControl
    {
        public cnPackagesVar()
        {
            InitializeComponent();
        }

        #region CityID
        private void CityID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                if (ucParent.FormAction == Wpf256.Forms.Action.Insert || ucParent.FormAction == Wpf256.Forms.Action.Update)
                {
                    EdlDRO.cmDocPackage objDoc = (EdlDRO.cmDocPackage)ucParent._oEntContext;
                    if (objDoc.CityID == 0) objDoc.CarrierID = 0;
                    objDoc.CityName = CityID.oEntity.Name;
                    objDoc.PostalCode = CityID.oEntity.PostalCode;
                    objDoc.ProvCode = CityID.oEntity.ProvCode;
                    AppDRO.cnDocsPackages cn = (AppDRO.cnDocsPackages)ucParent;
                    cn.SetCarrierID(objDoc.AgentID, objDoc.CityID, objDoc.CarrierID, false);
                }
            }
        }
        #endregion
    }
}
