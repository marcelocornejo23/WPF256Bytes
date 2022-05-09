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
        private EdlDRO.cmDocPackage objDoc;
        public cnDocsPackages()
        {
            _UpdateTabDetail = true;
            _IsCnDocs = true;
            EdlDRO.cmDocPackage def = new EdlDRO.cmDocPackage();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            EdlDRO.cmDocPackage nef = new EdlDRO.cmDocPackage();
            Edl256.InpcHelper.ResetProperties(nef);
            nef.ShipTypeID = 5;
            _oNewContext = nef;
            _oEntContext = new EdlDRO.cmDocPackage();
            _oBrl = new BrlDRO.brDocsPackages();
            InitializeComponent();
            objDoc = (EdlDRO.cmDocPackage)_oEntContext;
            dtgDetail.ItemsSource = objDoc.Detail;
            Loaded += OnLoaded;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            cnVar.Visibility = objDoc.ShipTypeID == 0 || objDoc.ShipTypeID > 4 ? Visibility.Visible : Visibility.Collapsed;
            cnCus.Visibility = objDoc.ShipTypeID == 1 || objDoc.ShipTypeID == 4 ? Visibility.Visible : Visibility.Collapsed;
            cnSup.Visibility = objDoc.ShipTypeID == 2 || objDoc.ShipTypeID == 3 ? Visibility.Visible : Visibility.Collapsed;
        }
        #endregion

        #region ShipTypeID
        private void ShipTypeID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            cnVar.Visibility = objDoc.ShipTypeID == 0 || objDoc.ShipTypeID > 4 ? Visibility.Visible : Visibility.Collapsed;
            cnCus.Visibility = objDoc.ShipTypeID == 1 || objDoc.ShipTypeID == 4 ? Visibility.Visible : Visibility.Collapsed;
            cnSup.Visibility = objDoc.ShipTypeID == 2 || objDoc.ShipTypeID == 3 ? Visibility.Visible : Visibility.Collapsed;
            dtgDetail.Visibility = objDoc.ShipTypeID == 5 || objDoc.ShipTypeID == 0 ? Visibility.Collapsed : Visibility.Visible;
            PackID.Margin = objDoc.ShipTypeID == 5 || objDoc.ShipTypeID == 0 ? new Thickness(275, 0, 0, 0) : new Thickness(345, 0, 0, 0);
            grd4.Margin = objDoc.ShipTypeID == 5 || objDoc.ShipTypeID == 0 ? new Thickness(0, 5, 0, 0) : new Thickness(35, 5, 0, 0);
            grd5.Margin = objDoc.ShipTypeID == 5 || objDoc.ShipTypeID == 0 ? new Thickness(0, 5, 0, 0) : new Thickness(35, 5, 0, 0);
            if (ShipTypeID.IsEnabled)
            {
                bool IsEnabled = objDoc.ShipTypeID == 5 || FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update ? true : false;
                DeliveryPayment.IsEnabled = IsEnabled;
                LargeVolumes.IsEnabled = IsEnabled;
                ColdType.IsEnabled = IsEnabled;
                Priority.IsEnabled = IsEnabled;
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            switch (objDoc.ShipTypeID)
            {
                case 1:
                case 4:
                    EdlERP.cmCustomer oCustomer = (EdlERP.cmCustomer)oEntity;
                    objDoc.Entity = oCustomer;
                    cnCus.SetAgent(objDoc.CustomerID, objDoc.AgentID);
                    break;
                case 2:
                case 3:
                    EdlERP.cmSupplier oSupplier = (EdlERP.cmSupplier)oEntity;
                    objDoc.Entity = oSupplier;
                    cnSup.SetAgent(objDoc.SupplierID, objDoc.AgentID);
                    break;
            }
        }
        #endregion

        #region SetCarrierID
        public void SetCarrierID(int AgentID, int CityID, int CarrierIX, bool NotDispatch)
        {
            bool SelItem = true;
            CarrierID.UpdList(AgentID, CityID, CarrierIX, NotDispatch, true, SelItem);
        }
        #endregion

        #region CarrierID
        private void CarrierID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            objDoc.CarrierDeliveryPayment = CarrierID.oEntity.DeliveryPayment;
            objDoc.CarrierLargeVolumes = CarrierID.oEntity.LargeVolumes;
        }
        #endregion

        #region ItemDetail
        public override void ItemDetailShow()
        {
            if (objDoc.PackID != 0)
            {
                BrlDRO.brDocsPackages oBrl = new BrlDRO.brDocsPackages();
                try
                {
                    oBrl.GetDetail(objDoc, Wpf256.bcApplication._UserLog);
                    //SOLO PERMITE EDITAR EL CLIENTE Y EL AGENTE
                    //SI LOS REMITOS SON LOS QUE NO SE TRAZARON
                    //Y LA ETIQUETA SOLO CONTIENE ESTE TIPO DE REMITOS
                    if (FormAction == Wpf256.Forms.Action.Update)
                    {
                        ShipTypeID.IsEnabled = false;
                        bool IsEnabled = true;
                        foreach (EdlDRO.dgPackDet item in objDoc.Detail)
                        {
                            if (item.IsLocked)
                            {
                                IsEnabled = false;
                                break;
                            }
                        }
                        if (!IsEnabled)
                        {
                            switch (objDoc.ShipTypeID)
                            {
                                case 1:
                                case 4:
                                    cnCus.SetEnabled(IsEnabled);
                                    break;
                                case 2:
                                case 3:
                                    cnSup.SetEnabled(IsEnabled);
                                    break;
                            }
                        }
                    }
                }
                catch (Exception exCmd)
                {
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region ItemPrint
        public override void ItemPrint(bool Preview, string OtherDocs = null)
        {

        }
        #endregion

        #region AfterAddItem
        public override void AfterAddItem()
        {
            if (_AddRetVal.Length >= 12)
            {
                objDoc.PackID = Convert.ToInt32(_AddRetVal.Substring(0, 12));
            }
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

