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
            _oEntContext = new EdlDRO.cmCarrierDelivery();
            EdlDRO.cmCarrierDelivery def = new EdlDRO.cmCarrierDelivery();
            Wpf256.InpcHelper.ResetProperties(def);
            def.SearchType = 1;
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
            dtgDetail.ItemsSource = obj.Detail;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgDetail._Action = Wpf256.Forms.Action.Insert;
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
                EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
                CarrierID.IsEnabled = true;
                ProvinceID.IsEnabled = true;
                CityID.IsEnabled = true;
                SearchType.IsEnabled = true;
                btnSearch.IsEnabled = true;
                dtgDetail.IsEnabled = false;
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
            EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;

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
                EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
                pgbUpdate(5);
                BrlDRO.brCarrierDelivery oBrl = new BrlDRO.brCarrierDelivery();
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

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
            CarrierID.IsEnabled = false;
            ProvinceID.IsEnabled = false;
            CityID.IsEnabled = false;
            SearchType.IsEnabled = false;
            btnSearch.IsEnabled = false;
            dtgDetail.IsEnabled = true;
            Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
            if (chw != null)
            {
                Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                ucr.btnEnabled(true, true);
            }
            BrlDRO.brCarrierDelivery oBrl = new BrlDRO.brCarrierDelivery();
            try
            {
                oBrl.GetData(obj.Coverage,
                    obj.ProvinceID, obj.CityID, obj.CarrierID, obj.SearchType,
                    Wpf256.bcApplication._UserLog);
                obj.SetDetail();
            }
            catch (Exception exCmd)
            {
                Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
            }
        }
        #endregion

        #region dtgDetail_RowDetailsVisibilityChanged
        private void dtgDetail_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            //try
            //{
            //    Wpf256.CustomControls.ceDataGrid dgp = (Wpf256.CustomControls.ceDataGrid)sender;
            //    foreach (Wpf256.CustomControls.ceDataGrid ctrl in Wpf256.ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ceDataGrid>(e.DetailsElement))
            //    {
            //        EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
            //        int i = dtgDetail.SelectedIndex;
            //        if (i > -1)
            //        {
            //            ctrl.ItemsSource = obj.Detail[i].Carriers;
            //        }
            //    }
            //}
            //catch { }
            DataGrid dgp = (DataGrid)sender;
            EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
            foreach (Wpf256.CustomControls.bcDataGrid dtg in Wpf256.ControlsHelper.FindVisualChildren<DataGrid>(e.DetailsElement))
            {
                try
                {
                    dtg.SetCtrls(Wpf256.Forms.Action.Insert, false);
                    dtg.ItemsSource = obj.Detail[dtgDetail.SelectedIndex].Carriers;
                }
                catch { }
            }
        }
        #endregion

        #region dtgDetail_SelectionChanged
        private void dtgDetail_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
            int i = dtgDetail.SelectedIndex;
            if (i > -1)
            {

            }
        }
        #endregion

        #region dtgDetail_Active_Events
        private void dtgDetail_Active_Events(object sender, RoutedEventArgs e)
        {
            SetTemplate();
        }
        private void SetTemplate()
        {
            EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
            int i = dtgDetail.SelectedIndex;
            if (i > -1)
            {
                EdlDRO.dgDeliveryDetail item = obj.Detail[i];

            }
        }
        #endregion

        #region dtgDetail_MouseDoubleClick
        private void dtgDetail_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            dtgDetail_MouseClick(e, false);
        }
        private void dtgDetail_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgDetail_MouseClick(e, true);
        }
        private void dtgDetail_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
            EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                int IndexCol = columnHeader.DisplayIndex;

            }
        }
        #endregion

        #region TemplateParamValueChanged
        private void TemplateParam_ValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;

        }
        #endregion

        #region dtgCarrier_MouseDoubleClick
        private void dtgCarrier_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgCarrier_MouseClick(e, true);
        }
        private void dtgCarrier_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
            EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                int IndexCol = columnHeader.DisplayIndex;

            }
        }
        #endregion

        #region dtgDetCarrier_MouseDoubleClick
        private void dtgDetCarrier_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgDetCarrier_MouseClick(e, true);
        }
        private void dtgDetCarrier_MouseClick(MouseButtonEventArgs e, bool Enabled)
        {
            EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridCell) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                int IndexCol = columnHeader.DisplayIndex;

            }
        }
        #endregion


        public override void Debug()
        {
            EdlDRO.cmCarrierDelivery obj = (EdlDRO.cmCarrierDelivery)_oEntContext;
        }
    }
}

