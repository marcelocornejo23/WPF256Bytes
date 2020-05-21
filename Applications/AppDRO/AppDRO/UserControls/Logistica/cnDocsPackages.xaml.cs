using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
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
using Wpf256;

namespace AppDRO
{
    public partial class cnDocsPackages : Wpf256.cnDocs
    {
        public cnDocsPackages()
        {
            _IsCnDocs = true;
            EdlDRO.cmPackage def = new EdlDRO.cmPackage();
            Wpf256.InpcHelper.ResetProperties(def);
            def.ShipTypeID = 5;
            _oDefContext = def;
            _oEntContext = new EdlDRO.cmPackage();
            _oBrl = new BrlERP.Acreedores.brDocsInvDes();
            InitializeComponent();
            EdlDRO.cmPackage obj = (EdlDRO.cmPackage)_oEntContext;
        }

        #region ShipTypeID
        private void ShipTypeID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            if (ShipTypeID.IsEnabled)
            {
                EdlDRO.cmPackage obj = (EdlDRO.cmPackage)_oEntContext;
                dtgDetail.Visibility = obj.ShipTypeID == 5 ? Visibility.Collapsed : Visibility.Visible;
                bool enabled = obj.ShipTypeID == 5 ? true : false;
                LogAgentName.IsEnabled = enabled;
                EntityName.IsEnabled = enabled;
                Address.IsEnabled = enabled;
                AddressNote.IsEnabled = enabled;
                CityID.IsEnabled = enabled;
                PostalCode.IsEnabled = enabled;
                DeliveryPayment.IsEnabled = enabled;
                LargeVolumes.IsEnabled = enabled;
                ColdType.IsEnabled = enabled;
                Priority.IsEnabled = enabled;
            }
        }
        #endregion

        #region CarrierID
        private void CarrierID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {

        }
        #endregion
        public override void ItemPrint(bool Preview, string OtherDocs = null)
        {
            int a = 1;
        }
        public override void Debug()
        {
            EdlDRO.cmPackage obj = (EdlDRO.cmPackage)_oEntContext;
        }
    }
}

