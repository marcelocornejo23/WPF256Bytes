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
    public partial class cnRegsTransacAnn : Wpf256.cnRegs
    {
        private bool _clickprocess;
        EdlDRO.Trazabilidad.rgTransacErr objReg;
        List<SntDRO.dgTransmission> objTrans = new List<SntDRO.dgTransmission>();
        public cnRegsTransacAnn()
        {
            _oEntContext = new EdlDRO.Trazabilidad.rgTransacErr();
            EdlDRO.Trazabilidad.rgTransacErr def = new EdlDRO.Trazabilidad.rgTransacErr();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            EnabledErrProcess = false;
            Loaded += OnLoaded;
            InitializeComponent();
            objReg = (EdlDRO.Trazabilidad.rgTransacErr)_oEntContext;
            dtgParent.ItemsSource = objReg.Detail;
        }

        #region OnLoaded
        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            dtgParent.FormAction = Wpf256.Forms.Action.Insert;
            Init();
        }
        #endregion

        #region Init
        public override void Init()
        {
            try
            {
                objReg.Doc = "  ";
                objReg.FindType = " ";
                objReg.ProcType = "T";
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
            var Query = objReg.Detail.Where(x => x.Process || x.InfTransNum > 0).ToList();
            if (Query == null || Query.Count == 0)
                RetVal = "NO HA SELECCIONADO NINGUNA SERIE PARA PROCESAR";
            else
            {
                if (objReg.ProcType == "T")
                {
                    foreach (SntDRO.dgTransmission item in objReg.Detail.Where(x => x.Process))
                    {
                        foreach (SntDRO.dgTransmission itex in objReg.Detail.Where(x => !x.Process))
                        {
                            if (item.TransNum == itex.TransNum)
                            {
                                RetVal = "EXISTEN OTRAS SERIES CON EL MISMO NUMERO DE TRANSACCION" + Environment.NewLine + "DEBERAN ANULARSE MANUALMENTE EN LA PAGINA DE ANMAT";
                                break;
                            }
                        }
                    }
                }
            }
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
                pgbUpdate(5);
                BrlDRO.Trazabilidad.brRegTransacAnn oBrl = new BrlDRO.Trazabilidad.brRegTransacAnn();
                if (objReg.ProcType == "T")
                {
                    objTrans.Clear();
                    string idprev = "";
                    string idcurr = "";
                    foreach (SntDRO.dgTransmission item in objReg.Detail.Where(x => x.Process).ToList())
                    {
                        idcurr = item.Doc + item.DocID.ToString().Trim() + item.TransNum.ToString().Trim();
                        if (objTrans.Count > 0 & (idprev != idcurr))
                        {
                            Transmission();
                            objTrans.Clear();
                        }
                        idprev = idcurr;
                        item.State = "A";
                        item.Note = objReg.Note;
                        objTrans.Add(item);
                    }
                    if (objTrans.Count > 0)
                    {
                        Transmission();
                        objTrans.Clear();
                    }
                }
                else
                {
                    foreach (SntDRO.dgTransmission item in objReg.Detail.Where(x => x.InfTransNum>0).ToList())
                    {
                        item.State = "A";
                        item.Note = objReg.Note;
                        item.InfErrMsg = "";
                    }
                    oBrl.UpdData(objReg.Detail, Wpf256.bcApplication._UserLog);
                }
                pgbEnd();
                ErrMsg = objReg.SumQtyErr > 0 ? objReg.SumMsgErr : "";
            }
            catch (Exception exCmd)
            {
                throw (exCmd);
            }
            return RetVal;
        }
        #endregion

        #region Transmission
        private void Transmission()
        {
            try
            {
                if (objTrans.Count > 0)
                {
                    SntDRO.brTransUpd oBrl = new SntDRO.brTransUpd();
                    oBrl.AnuData(objTrans, Wpf256.bcApplication.AppTesting, Wpf256.bcApplication._UserLog);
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
            if ((objReg.Doc == "  " || objReg.DocNum == 0) & objReg.TransNum == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("DEBE ESPECIFICARSE EL COMPROBANTE O NUMERO DE TRANSACCION");
            }
            else
            {
                BrlDRO.Trazabilidad.brRegTransacAnn oBrl = new BrlDRO.Trazabilidad.brRegTransacAnn();
                try
                {
                    pgbBegin(3);
                    pgbUpdate(1);
                    oBrl.GetData(objReg, Wpf256.bcApplication._UserLog);
                    pgbUpdate(2);
                    if (objReg.Detail.Count == 0)
                    {
                        pgbEnd();
                        Wpf256.CustomControls.TaskDialog.Show("NO SE HA ENCONTRADO NINGUN REGISTRO");
                    }
                    else
                    {
                        pgbEnd();
                        foreach (Wpf256.CustomControls.ccLblBase ctrl in ControlsHelper.FindLogicalChildren<Wpf256.CustomControls.ccLblBase>(this))
                        {
                            ctrl.IsEnabled = false;
                        }
                        Note.IsEnabled = true;
                        btnSearch.IsEnabled = false;
                        Wpf256.bcChildWindow chw = Wpf256.ControlsHelper.FindParentChildWindow(this);
                        if (chw != null)
                        {
                            Wpf256.ucRegs ucr = (Wpf256.ucRegs)chw;
                            ucr.btnEnabled(true, true);
                        }
                        ProcType.IsEnabled = true;
                        dtgParent.IsReadOnly = false;
                    }
                }
                catch (Exception exCmd)
                {
                    pgbEnd();
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region dtgParent_MouseDoubleClick
        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            dtgParent.Columns[8].IsReadOnly = objReg.ProcType == "T" ? true : false;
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
            if (dtg == null || dtg.Name != "dtgParent")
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
                if (columnHeader.DisplayIndex == 6)
                {
                    objReg.Detail.Update(x => x.Process = _clickprocess).ToList();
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
            if (dtgParent.SelectedIndex != -1)
            {
                int DocID = objReg.Detail[dtgParent.SelectedIndex].DocID;
                int SerialID = objReg.Detail[dtgParent.SelectedIndex].SerialID;
                string Flag = objReg.Detail[dtgParent.SelectedIndex].Flag;
                var Query = objReg.Detail.Where(x => x.DocID == DocID & x.SerialID == SerialID).ToList();
                foreach (DataGrid dtg in Wpf256.ControlsHelper.FindLogicalChildren<DataGrid>(e.DetailsElement))
                {
                    dtg.ItemsSource = Query;
                    if (dtg.Name == "dtgErrorDetail2")
                    {
                        dtg.Visibility = Flag == "red" ? Visibility.Visible : Visibility.Collapsed;
                    }
                }
            }
        }
        #endregion

        #region dtgParent_DataGridBeginEdit
        private void dtgParent_DataGridBeginEdit(object sender, RoutedEventArgs e)
        {
            dtgParent.Columns[8].IsReadOnly = objReg.ProcType == "T" ? true : false;
        }
        #endregion

        #region ProcType_HandlerValueChanged
        private void ProcType_HandlerValueChanged(object sender, RoutedEventArgs e)
        {

        }
        #endregion
        public override void Debug()
        {
        }
    }
}

