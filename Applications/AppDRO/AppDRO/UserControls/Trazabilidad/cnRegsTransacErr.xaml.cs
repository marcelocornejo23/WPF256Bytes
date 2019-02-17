using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    public partial class cnRegsTransacErr : Wpf256.cnRegs
    {
        private bool _clickprocess;
        private int _rowheightmin = 20;
        private int _rowheightmax = 100;
        private Edl256.cmBaseINPC _oEntity;

        List<SntDRO.dgTransmission> objTrans = new List<SntDRO.dgTransmission>();
        public cnRegsTransacErr()
        {
            _oEntContext = new EdlDRO.Trazabilidad.rgTransacErr();
            EdlDRO.Trazabilidad.rgTransacErr def = new EdlDRO.Trazabilidad.rgTransacErr();
            Wpf256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            Loaded += OnLoaded;
            InitializeComponent();
            EdlDRO.Trazabilidad.rgTransacErr obj = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
            dtgParent.ItemsSource = obj.Detail;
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
                if (_oEntity != null)
                {
                    ValEntity(_oEntity);
                }
                EdlDRO.Trazabilidad.rgTransacErr obj = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
                obj.Doc = "  ";
                obj.FindType = " ";
                obj.ProcType = "R";
                _clickprocess = true;
                Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                if (chw != null)
                {
                    Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                    ucr.btnEnabled(false, false);
                }
                foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
                {
                    ctrl.IsEnabled = true;
                }
                btnSearch.IsEnabled = true;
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
            EdlDRO.Trazabilidad.rgTransacErr obj = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
            var Query = obj.Detail.Where(x => x.Process).ToList();
            if (Query == null || Query.Count == 0)
                RetVal = "NO HA SELECCIONADO NINGUNA SERIE PARA PROCESAR";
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
                EdlDRO.Trazabilidad.rgTransacErr obj = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
                pgbUpdate(5);
                foreach (SntDRO.dgTransmission item in obj.Detail.Where(x => x.Process).ToList())
                {
                    item.State = obj.ProcType;
                    item.Note = obj.Note;
                }
                BrlDRO.Trazabilidad.brRegTransacErr oBrl = new BrlDRO.Trazabilidad.brRegTransacErr();
                if (obj.ProcType == "R")
                {
                    foreach (SntDRO.dgTransmission item in obj.Detail.Where(x => x.Process).ToList())
                    {
                        objTrans.Clear();
                        objTrans.Add(item);
                        Transmission(obj.ProcType);
                    }
                }
                else
                {
                    oBrl.UpdData(obj.Detail, Wpf256.bcApplication._UserLog);
                }
                pgbEnd();
                ErrMsg = obj.SumQtyErr > 0 ? "ERRORES" : "";
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region Transmission
        private void Transmission(string ProcType)
        {
            try
            {
                if (objTrans.Count > 0)
                {
                    SntDRO.brTransUpd oBrl = new SntDRO.brTransUpd();
                    oBrl.InfData(ProcType, objTrans, Wpf256.bcApplication._UserLog);
                    EdlDRO.Trazabilidad.rgTransacErr obj = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
                    for (int i = 0; i < objTrans.Count; i++)
                    {
                        obj.Detail.Where(x => x.Doc == objTrans[i].Doc &
                            x.DocID == objTrans[i].DocID &
                            x.SerialID == objTrans[i].SerialID)
                            .Update(x => x.InfTransNum = objTrans[i].InfTransNum)
                            .Update(x => x.InfErrMsg = objTrans[i].InfErrMsg);
                    }
                }
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
        }
        #endregion

        #region btnSearch
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            EdlDRO.Trazabilidad.rgTransacErr obj = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
            if (obj.Doc == "  " & obj.DocNum == 0 & obj.SLogAgentID == 0 & obj.PLogAgentID == 0 &
                obj.ProductID == 0 & obj.SerialID == 0 & obj.TransNum == 0 & obj.ErrorID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("NO SE HA ESPECIFICADO NINGUN PARAMETRO DE BUSQUEDA");
            }
            else
            {
                BrlDRO.Trazabilidad.brRegTransacErr oBrl = new BrlDRO.Trazabilidad.brRegTransacErr();
                try
                {
                    oBrl.GetData(obj, Wpf256.bcApplication._UserLog);
                    if (obj.Detail.Count == 0)
                        Wpf256.CustomControls.TaskDialog.Show("NO SE HA ENCONTRADO NINGUN REGISTRO");
                    else
                    {
                        foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
                        {
                            ctrl.IsEnabled = false;
                        }
                        ProcType.IsEnabled = true;
                        Note.IsEnabled = true;
                        btnSearch.IsEnabled = false;
                        Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                        if (chw != null)
                        {
                            Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                            ucr.btnEnabled(true, true);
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

        #region dtgParent_MouseDoubleClick
        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            EdlDRO.Trazabilidad.rgTransacErr obj = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
            #region control
            //solo permite el doble click sobre las filas del grid principal
            //impide que se consideren los dobleclik sobre las filas de las
            //grillas que contiene el templatedetail
            DependencyObject deg = (DependencyObject)e.OriginalSource;
            while ((deg != null) & !(deg is DataGrid))
            {
                deg = VisualTreeHelper.GetParent(deg);
            }
            DataGrid dtg = deg as DataGrid;
            if (dtg.Name != "dtgParent")
                return;
            #endregion
            DependencyObject dep = (DependencyObject)e.OriginalSource;
            while ((dep != null) & !(dep is DataGridRow) & !(dep is DataGridColumnHeader))
            {
                dep = VisualTreeHelper.GetParent(dep);
            }
            if (dep == null)
                return;
            if (dep is DataGridColumnHeader)
            {
                // selecciono o deselecciono toda la columna numero tres
                DataGridColumnHeader columnHeader = dep as DataGridColumnHeader;
                if (columnHeader.DisplayIndex == 3)
                {
                    obj.Detail.Update(x => x.Process = _clickprocess).ToList();
                    _clickprocess = !_clickprocess;
                }
            }
            else
            {
                // si hago dobleckik en la fila, la deselecciono y como el 
                // templatedetail tiene la condicion q se muestra si la fila
                // fue seleccionada, esto provoca que se oculte el template
                if (dep is DataGridRow)
                {
                    dtg.SelectedIndex = -1;
                }
            }
        }
        #endregion

        #region dtgParent_RowDetailsVisibilityChanged
        private void dtgParent_RowDetailsVisibilityChanged(object sender, DataGridRowDetailsEventArgs e)
        {
            EdlDRO.Trazabilidad.rgTransacErr obj = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
            if (dtgParent.SelectedIndex != -1)
            {
                int DocID = obj.Detail[dtgParent.SelectedIndex].DocID;
                int SerialID = obj.Detail[dtgParent.SelectedIndex].SerialID;
                string Flag = obj.Detail[dtgParent.SelectedIndex].Flag;
                var Query = obj.Detail.Where(x => x.DocID == DocID & x.SerialID == SerialID).ToList();
                foreach (DataGrid dtg in Wpf256.ControlsHelper.FindLogicalChildren<DataGrid>(e.DetailsElement))
                {
                    dtg.ItemsSource = Query;
                    if (dtg.Name == "dtgErrorDetail3")
                    {
                        dtg.Visibility = Flag=="red" ? Visibility.Visible : Visibility.Collapsed;
                    }
                }
                var rows = Wpf256.DataGridHelper.GetDataGridRows(dtgParent);
                foreach (DataGridRow row in rows)
                {
                    row.Height = dtgParent.SelectedIndex != row.GetIndex() ? _rowheightmin : _rowheightmax + (Flag == "red" ? 40 : 0);
                }
            }
            else
            {
                var rows = Wpf256.DataGridHelper.GetDataGridRows(dtgParent);
                foreach (DataGridRow row in rows)
                {
                    row.Height = dtgParent.SelectedIndex != row.GetIndex() ? _rowheightmin : _rowheightmax;
                }
            }
        }
        #endregion

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            ValEntity(oEntity);
        }
        private void ValEntity(Edl256.cmBaseINPC oEntity)
        {
            _oEntity = oEntity;
            EdlDRO.Trazabilidad.rgTransacErr obj = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
            switch (obj.FiltType)
            {
                case 2:
                    EdlDRO.cmPLogAgent oPLogAgent = (EdlDRO.cmPLogAgent)oEntity;
                    if (oPLogAgent.Name != null)
                    {
                        obj.PLogAgentID = oPLogAgent.LogAgentID;
                        obj.Cuit = oPLogAgent.Cuit;
                        obj.Gln = oPLogAgent.Gln;
                        obj.ATypeID = oPLogAgent.ATypeID;
                    }
                    else
                    {
                        obj.SLogAgentID = 0;
                        obj.PLogAgentID = 0;
                    }
                    break;
                case 3:
                    EdlDRO.cmProduct oProduct = (EdlDRO.cmProduct)oEntity;
                    if (oProduct.Name != null)
                    {
                        obj.Gtin = oProduct.Gtin;
                    }
                    else
                    {
                        obj.Gtin = "";
                    }
                    break;
                case 4:
                    break;
                default:
                    EdlDRO.cmSLogAgent oSLogAgent = (EdlDRO.cmSLogAgent)oEntity;
                    if (oSLogAgent.Name != null)
                    {
                        obj.SLogAgentID = oSLogAgent.LogAgentID;
                        obj.Cuit = oSLogAgent.Cuit;
                        obj.Gln = oSLogAgent.Gln;
                        obj.ATypeID = oSLogAgent.ATypeID;
                    }
                    else
                    {
                        obj.SLogAgentID = 0;
                        obj.PLogAgentID = 0;
                    }
                    break;
            }
        }

        #endregion

        #region FiltType_ValueChanged
        private void FiltType_ValueChanged(object sender, RoutedEventArgs e)
        {
            EdlDRO.Trazabilidad.rgTransacErr obj = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
            Customers.Visibility = obj.FiltType < 2 ? Visibility.Visible : Visibility.Collapsed;
            Suppliers.Visibility = obj.FiltType == 2 ? Visibility.Visible : Visibility.Collapsed;
            Products.Visibility = obj.FiltType == 3 ? Visibility.Visible : Visibility.Collapsed;
            ProdSerials.Visibility = obj.FiltType == 4 ? Visibility.Visible : Visibility.Collapsed;
        }
        #endregion

        public override void Debug()
        {
            EdlDRO.Trazabilidad.rgTransacErr obj = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
        }
    }
}

