using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
    public partial class cnRegsCarrierDelivery : Wpf256.cnRegs
    {
        public cnRegsCarrierDelivery()
        {
            _oEntContext = new EdlERP.Deudores.cmDocInvDes();
            EdlERP.Deudores.cmDocInvDes def = new EdlERP.Deudores.cmDocInvDes();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            dtgParent.ItemsSource = obj.Detail;
            dtgParent._Action = Wpf256.Forms.Action.Update;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent._Action = Wpf256.Forms.Action.Insert;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
                CarrierID.IsEnabled = true;
                CarrierZoneID.IsEnabled = true;
                ProvinceID.IsEnabled = true;
                CityID.IsEnabled = true;
                SearchType.IsEnabled = true;
                btnSearch.IsEnabled = true;
                dtgParent.IsEnabled = false;
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region ValidBeginProcess
        public override string ValidBeginProcess()
        {
            string RetVal = "";
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;

            return RetVal;
        }
        #endregion

        #region Process
        public override string Process()
        {
            string RetVal = "";
            try
            {
                pgbBegin(10);
                EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
                pgbUpdate(5);
                BrlDRO.brCarrierCoverage oBrl = new BrlDRO.brCarrierCoverage();
                RetVal = oBrl.UpdData(obj, Wpf256.bcApplication._UserLog);
                pgbEnd();
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region CarrierID_RaiseValueChanged
        private void CarrierID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {
            btnSearch.IsEnabled = true;
        }
        #endregion

        #region CarrierZoneID_RaiseValueChanged
        private void CarrierZoneID_RaiseValueChanged(object sender, RoutedEventArgs e)
        {

        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            dtgParent.IsEnabled = true;
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            //obj.Detail.Add(new EdlERP.Deudores.dgInvDesDetail());
        }
        #endregion

        #region dtgParent_DataGridCellValue
        private void dtgParent_DataGridCellValue(object sender, RoutedEventArgs e)
        {
            //EdlERP.enParameters par = (EdlERP.enParameters)_oParameters;
            //EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
            //if (FormAction == Wpf256.Forms.Action.Insert || FormAction == Wpf256.Forms.Action.Update)
            //{
            //    obj.ItemsList();
            //}
            //if (_IvaTasas.Count > 0)
            //{
            //    obj.IvaTaxID = par.IvaTaxIDSal;
            //    obj.Taxes = _Taxes;
            //    int Item = 0;
            //    for (int i = 0; i < obj.Detail.Count; i++)
            //    {
            //        Item++;
            //        obj.Detail[i].Item = Item;
            //        if (_IvaTasaID != 0)
            //        {
            //            if (obj.Detail[i].IvaTasaID == 0)
            //                obj.Detail[i].IvaTasaID = _IvaTasaID;
            //            obj.Detail[i].IvaTasa = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.Tasa).Single();
            //            obj.Detail[i].IvaTypeID = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.IvaTypeID).Single();
            //            obj.Detail[i].IvaTasaName = _IvaTasas.Where(x => x.IvaTasaID == obj.Detail[i].IvaTasaID).Select(x => x.Name).Single();
            //        }
            //    }
            //}
        }
        #endregion
        public override void Debug()
        {
            EdlERP.Deudores.cmDocInvDes obj = (EdlERP.Deudores.cmDocInvDes)_oEntContext;
        }
    }
}

