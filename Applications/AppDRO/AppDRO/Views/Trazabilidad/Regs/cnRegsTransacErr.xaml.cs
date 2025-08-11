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
        private Edl256.cmBaseINPC _oEntity;

        EdlDRO.Trazabilidad.rgTransacErr objReg;
        List<SntDRO.dgTransmission> objTrans = new List<SntDRO.dgTransmission>();
        public cnRegsTransacErr()
        {
            _oEntContext = new EdlDRO.Trazabilidad.rgTransacErr();
            EdlDRO.Trazabilidad.rgTransacErr def = new EdlDRO.Trazabilidad.rgTransacErr();
            Edl256.InpcHelper.ResetProperties(def);
            _oDefContext = def;
            def.TransTypeID = 2;
            def.MaxTransmits = 1000;
            def.ErrTransDate = DateTime.Now;
            def.Continuo = false;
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
                if (_oEntity != null)
                {
                    ValEntity(_oEntity);
                }
                objReg.Doc = "  ";
                objReg.FindType = " ";
                objReg.ProcType = "R";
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
            var Query = objReg.Detail.Where(x => x.Process).ToList();
            if (Query == null || Query.Count == 0)
                RetVal = "NO HA SELECCIONADO NINGUNA SERIE PARA PROCESAR";
            if(String.IsNullOrEmpty(RetVal) & objReg.ProcType=="C")
            {
                if(objReg.ErrTransDate <= new DateTime(2011, 12, 14) || objReg.ErrTransNum==0)
                {
                    RetVal = "DEBE INGRESAR LA FECHA Y NUMERO DE TRANSACCION APROBADA";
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
                foreach (SntDRO.dgTransmission item in objReg.Detail.Where(x => x.Process).ToList())
                {
                    item.State = objReg.ProcType;
                    item.Note = objReg.Note;
                    if(objReg.ProcType=="C")
                    {
                        item.ErrTransDate = objReg.ErrTransDateTime;
                        item.ErrTransNum=objReg.ErrTransNum;
                    }
                }
                BrlDRO.Trazabilidad.brRegTransacErr oBrl = new BrlDRO.Trazabilidad.brRegTransacErr();
                if (objReg.ProcType == "R")
                {
                    objTrans.Clear();
                    string idprev = "";
                    string idcurr = "";
                    int series = 0;
                    foreach (SntDRO.dgTransmission item in objReg.Detail.Where(x => x.Process).ToList())
                    {
                        idcurr = item.Doc + item.DocID.ToString().Trim();
                        if (objReg.TransTypeID < 3)
                        {
                            idcurr = idcurr + item.ProductID.ToString().Trim() +
                                item.BatchID.ToString().Trim();
                            if (objReg.TransTypeID == 1)
                                idcurr = idcurr + item.SerialID.ToString().Trim();
                        }
                        if (objTrans.Count > 0 & (idprev != idcurr || series > objReg.MaxTransmits))
                        {
                            series = 0;
                            Transmission(objReg.ProcType);
                            objTrans.Clear();
                        }
                        idprev = idcurr;
                        objTrans.Add(item);
                        series++;
                    }
                    if(objTrans.Count>0)
                    {
                        Transmission(objReg.ProcType);
                        objTrans.Clear();
                    }
                }
                else
                {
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
        private void Transmission(string ProcType)
        {
            try
            {
                if (objTrans.Count > 0)
                {
                    SntDRO.brTransUpd oBrl = new SntDRO.brTransUpd();
                    oBrl.InfData(ProcType, objReg.Continuo, objTrans, Wpf256.bcApplication.AppTesting, Wpf256.bcApplication._UserLog);
                    for (int i = 0; i < objTrans.Count; i++)
                    {
                        objReg.Detail.Where(x => x.Doc == objTrans[i].Doc &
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
            if (objReg.Doc == "  " & objReg.DocNum == 0 & objReg.SAgentID == 0 & objReg.PAgentID == 0 &
                objReg.ProductID == 0 & objReg.SerialID == 0 & objReg.TransNum == 0 & objReg.ErrorID == 0)
            {
                Wpf256.CustomControls.TaskDialog.Show("NO SE HA ESPECIFICADO NINGUN PARAMETRO DE BUSQUEDA");
            }
            else
            {
                BrlDRO.Trazabilidad.brRegTransacErr oBrl = new BrlDRO.Trazabilidad.brRegTransacErr();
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
                            switch(ctrl.Name)
                            {
                                case "ErrTransDate":
                                    ctrl.IsEnabled = objReg.ProcType == "C" ? true : false;
                                    break;
                                case "ErrTransNum":
                                    ctrl.IsEnabled = objReg.ProcType == "C" ? true : false;
                                    break;
                                default:
                                    ctrl.IsEnabled = false;
                                    break;
                            }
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
                    pgbEnd();
                    Wpf256.CustomControls.TaskDialog.ShowWarning(exCmd);
                }
            }
        }
        #endregion

        #region dtgParent_MouseDoubleClick
        private void dtgParent_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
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

        #region GetEntity
        public override void GetEntity(Edl256.cmBaseINPC oEntity)
        {
            ValEntity(oEntity);
        }
        private void ValEntity(Edl256.cmBaseINPC oEntity)
        {
            try
            {
                _oEntity = oEntity;
                switch (objReg.FiltType)
                {
                    case 2:
                        EdlDRO.cmPAgent oPAgent = (EdlDRO.cmPAgent)oEntity;
                        if (oPAgent.Name != null)
                        {
                            objReg.PAgentID = oPAgent.AgentID;
                            objReg.Cuit = oPAgent.Cuit;
                            objReg.Gln = oPAgent.Gln;
                            objReg.ATypeID = oPAgent.ATypeID;
                        }
                        else
                        {
                            objReg.SAgentID = 0;
                            objReg.PAgentID = 0;
                        }
                        break;
                    case 3:
                        EdlDRO.cmProduct oProduct = (EdlDRO.cmProduct)oEntity;
                        if (oProduct.Name != null)
                        {
                            objReg.Gtin = oProduct.Gtin;
                        }
                        else
                        {
                            objReg.Gtin = "";
                        }
                        break;
                    case 4:
                        break;
                    default:
                        EdlDRO.cmSAgent oSAgent = (EdlDRO.cmSAgent)oEntity;
                        if (oSAgent.Name != null)
                        {
                            objReg.SAgentID = oSAgent.AgentID;
                            objReg.Cuit = oSAgent.Cuit;
                            objReg.Gln = oSAgent.Gln;
                            objReg.ATypeID = oSAgent.ATypeID;
                        }
                        else
                        {
                            objReg.SAgentID = 0;
                            objReg.PAgentID = 0;
                        }
                        break;
                }
            }
            catch { }
        }

        #endregion

        #region FiltType_ValueChanged
        private void FiltType_ValueChanged(object sender, RoutedEventArgs e)
        {
            try
            {
                objReg.AgentID = 0;
                objReg.SAgentID = 0;
                objReg.PAgentID = 0;
                objReg.ProductID = 0;
                objReg.SerialID = 0;
                Customers.Visibility = objReg.FiltType < 2 ? Visibility.Visible : Visibility.Collapsed;
                Suppliers.Visibility = objReg.FiltType == 2 ? Visibility.Visible : Visibility.Collapsed;
                Products.Visibility = objReg.FiltType == 3 ? Visibility.Visible : Visibility.Collapsed;
                ProdSerials.Visibility = objReg.FiltType == 4 ? Visibility.Visible : Visibility.Collapsed;
            }
            catch { }
        }
        #endregion

        #region ProcType_HandlerValueChanged
        private void ProcType_HandlerValueChanged(object sender, RoutedEventArgs e)
        {
            ErrTransDate.IsEnabled = objReg.ProcType == "C" ? true : false;
            ErrTransHour.IsEnabled = objReg.ProcType == "C" ? true : false;
            ErrTransMinute.IsEnabled = objReg.ProcType == "C" ? true : false;
            ErrTransNum.IsEnabled = objReg.ProcType == "C" ? true : false;
        }
        #endregion
        public override void Debug()
        {
        }
    }
}

