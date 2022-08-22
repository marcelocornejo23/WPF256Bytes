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
    public partial class cnPackagesSup : UserControl
    {
        public cnPackagesSup()
        {
            InitializeComponent();
        }

        #region SetAgent
        public void SetAgent(int SupplierID, int AgenteID)
        {
            AgentID.UpdList(SupplierID, AgenteID, true, true);
        }
        #endregion

        #region AgentID
        private void AgentID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            Wpf256.cnChildToolBar ucParent = Wpf256.ControlsHelper.FindParentcnChildToolBar(this);
            if (ucParent != null)
            {
                EdlDRO.cmDocPackage objDoc = (EdlDRO.cmDocPackage)ucParent._oEntContext;
                if (ucParent.FormAction == Wpf256.Forms.Action.Insert || ucParent.FormAction == Wpf256.Forms.Action.Update)
                {
                    objDoc.AgentName = AgentID.oEntity.AgentName;
                    objDoc.Address = AgentID.oEntity.AgentAddress;
                    objDoc.AddressNote = AgentID.oEntity.AgentAddressNote;
                    objDoc.CityID = AgentID.oEntity.CityID;
                    objDoc.CityName = AgentID.oEntity.AgentCityName;
                    objDoc.PostalCode = AgentID.oEntity.AgentPostalCode;
                    objDoc.ProvCode = AgentID.oEntity.AgentProvCode;
                    objDoc.AgentGln = AgentID.oEntity.AgentGln;
                    objDoc.AgentCuit = AgentID.oEntity.AgentCuit;
                    objDoc.AgentExcepVentas = AgentID.oEntity.ExcepVentas;
                    objDoc.AgentExcepCompras = AgentID.oEntity.ExcepCompras;
                }
                if (objDoc.AgentID != 0)
                {
                    AppDRO.cnDocsPackages cn = (AppDRO.cnDocsPackages)ucParent;
                    cn.SetCarrierID(objDoc.AgentID, objDoc.CityID, objDoc.CarrierID, true);
                }
            }
        }
        #endregion

        #region SetEnabled
        public void SetEnabled(bool IsEnabled)
        {
            Supplier.SetCtrEnabled(IsEnabled);
            AgentID.IsEnabled = IsEnabled;
        }
        #endregion
    }
}
